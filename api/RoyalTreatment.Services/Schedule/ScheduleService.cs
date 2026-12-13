using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Time;

namespace RoyalTreatment.Services.Schedule;

public sealed class ScheduleService(IScheduleRepository repo, IClock clock, StudioTime studio) : IScheduleService
{
    private const int MaxNoteLength = 100;

    public async Task<ScheduleDto> GetScheduleAsync(CancellationToken ct = default)
    {
        var weekly = await repo.GetWeeklyAsync(ct);
        // Show today and onward; past special dates no longer matter
        var today = studio.Today(clock.UtcNow);
        var overrides = await repo.GetOverridesAsync(today, today.AddYears(2), ct);

        return new ScheduleDto(
            Enumerable.Range(0, 7).Select(d =>
            {
                var w = weekly.FirstOrDefault(x => x.DayOfWeek == d);
                return w is null
                    ? new WeeklyHoursDto(d, false, "10:00", "18:00")
                    : new WeeklyHoursDto(d, w.IsOpen, StudioTime.FormatTime(w.OpenTime), StudioTime.FormatTime(w.CloseTime));
            }).ToList(),
            overrides.OrderBy(o => o.Date).Select(o => new ScheduleOverrideDto(
                StudioTime.FormatDate(o.Date),
                o.IsClosed,
                o.OpenTime is { } open ? StudioTime.FormatTime(open) : null,
                o.CloseTime is { } close ? StudioTime.FormatTime(close) : null,
                o.Note)).ToList());
    }

    public async Task<ScheduleDto> SaveWeeklyAsync(SaveWeeklyHoursRequest request, CancellationToken ct = default)
    {
        var days = request.Days ?? [];
        var errors = new Dictionary<string, string>();

        if (days.Count != 7 || days.Select(d => d.DayOfWeek).Distinct().Count() != 7 || days.Any(d => d.DayOfWeek is < 0 or > 6))
            throw BookingException.Validation("days", "Send all seven days of the week.");

        var entities = new List<WeeklyHours>();
        foreach (var d in days)
        {
            var key = $"days.{d.DayOfWeek}";
            if (!StudioTime.TryParseTime(d.OpenTime, out var open) || !StudioTime.TryParseTime(d.CloseTime, out var close))
            {
                errors[key] = "Use HH:mm times.";
                continue;
            }
            if (d.IsOpen && close <= open) errors[key] = "Closing time must be after opening time.";
            entities.Add(new WeeklyHours
            {
                DayOfWeek = d.DayOfWeek,
                IsOpen = d.IsOpen,
                OpenTime = open,
                CloseTime = close,
                UpdatedAt = clock.UtcNow,
            });
        }
        if (errors.Count > 0) throw BookingException.Validation(errors);

        await repo.SaveWeeklyAsync(entities, ct);
        return await GetScheduleAsync(ct);
    }

    public async Task<ScheduleDto> AddOverrideAsync(AddOverrideRequest request, CancellationToken ct = default)
    {
        var errors = new Dictionary<string, string>();
        if (!StudioTime.TryParseDate(request.Date, out var date)) errors["date"] = "Choose a date.";
        else if (date < studio.Today(clock.UtcNow)) errors["date"] = "Choose today or a future date.";

        TimeOnly? open = null, close = null;
        if (!request.IsClosed)
        {
            if (!StudioTime.TryParseTime(request.OpenTime, out var o) || !StudioTime.TryParseTime(request.CloseTime, out var c))
                errors["openTime"] = "Set both opening and closing times.";
            else if (c <= o)
                errors["closeTime"] = "Closing time must be after opening time.";
            else
                (open, close) = (o, c);
        }

        var note = request.Note?.Trim();
        if (note?.Length > MaxNoteLength) errors["note"] = $"Keep the note under {MaxNoteLength} characters.";
        if (errors.Count > 0) throw BookingException.Validation(errors);

        if (await repo.OverrideExistsAsync(date, ct))
            throw BookingException.Validation("date", "That date already has special hours. Remove it first.");

        await repo.AddOverrideAsync(new ScheduleOverride
        {
            Date = date,
            IsClosed = request.IsClosed,
            OpenTime = open,
            CloseTime = close,
            Note = string.IsNullOrEmpty(note) ? null : note,
            CreatedAt = clock.UtcNow,
        }, ct);
        return await GetScheduleAsync(ct);
    }

    public async Task<ScheduleDto> RemoveOverrideAsync(string date, CancellationToken ct = default)
    {
        if (!StudioTime.TryParseDate(date, out var d)) throw BookingException.Validation("date", "Invalid date.");
        if (!await repo.RemoveOverrideAsync(d, ct)) throw BookingException.NotFound("That special date wasn't found.");
        return await GetScheduleAsync(ct);
    }

    public async Task<IReadOnlyDictionary<DateOnly, DayHours>> GetHoursAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var weekly = (await repo.GetWeeklyAsync(ct)).ToDictionary(w => w.DayOfWeek);
        var overrides = (await repo.GetOverridesAsync(from, to, ct)).ToDictionary(o => o.Date);
        var result = new Dictionary<DateOnly, DayHours>();

        for (var d = from; d <= to; d = d.AddDays(1))
        {
            if (overrides.TryGetValue(d, out var o))
            {
                result[d] = o.IsClosed || o.OpenTime is null || o.CloseTime is null
                    ? new DayHours(false, default, default, o.Note)
                    : new DayHours(true, o.OpenTime.Value, o.CloseTime.Value, o.Note);
            }
            else if (weekly.TryGetValue((int)d.DayOfWeek, out var w) && w.IsOpen)
            {
                result[d] = new DayHours(true, w.OpenTime, w.CloseTime, null);
            }
            else
            {
                result[d] = new DayHours(false, default, default, null);
            }
        }
        return result;
    }
}
