using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Time;

namespace RoyalTreatment.Services.Schedule;

public sealed class ScheduleService(IScheduleRepository repo, IClock clock, StudioTime studio) : IScheduleService
{
    private const int MaxNoteLength = 100;

    /// <summary>Longest special-hours range added in one go.</summary>
    public const int MaxRangeDays = 366;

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

        // Optional end date turns this into a range (e.g. a week off). Same date = one day.
        var endDate = date;
        if (!string.IsNullOrWhiteSpace(request.EndDate))
        {
            if (!StudioTime.TryParseDate(request.EndDate, out endDate)) errors["endDate"] = "Choose an end date.";
            else if (errors.Count == 0 && endDate < date) errors["endDate"] = "The end date must be on or after the start date.";
            else if (errors.Count == 0 && endDate.DayNumber - date.DayNumber + 1 > MaxRangeDays)
                errors["endDate"] = $"Choose at most {MaxRangeDays} days at a time.";
        }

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

        // Nothing is saved if any day in the range already has special hours
        var clashes = await repo.GetOverridesAsync(date, endDate, ct);
        if (clashes.Count > 0)
        {
            var list = string.Join(", ", clashes.Take(3).Select(c => c.Date.ToString("MMM d", System.Globalization.CultureInfo.InvariantCulture)));
            throw BookingException.Validation("date",
                $"{list}{(clashes.Count > 3 ? " and others" : "")} already {(clashes.Count == 1 ? "has" : "have")} special hours. Remove {(clashes.Count == 1 ? "it" : "them")} first.");
        }

        var now = clock.UtcNow;
        var cleanNote = string.IsNullOrEmpty(note) ? null : note;
        var days = new List<ScheduleOverride>();
        for (var d = date; d <= endDate; d = d.AddDays(1))
        {
            days.Add(new ScheduleOverride
            {
                Date = d,
                IsClosed = request.IsClosed,
                OpenTime = open,
                CloseTime = close,
                Note = cleanNote,
                CreatedAt = now,
            });
        }

        await repo.AddOverridesAsync(days, ct);
        return await GetScheduleAsync(ct);
    }

    public async Task<ScheduleDto> RemoveOverrideAsync(string date, CancellationToken ct = default) =>
        await RemoveOverridesAsync(date, date, ct);

    public async Task<ScheduleDto> RemoveOverridesAsync(string from, string? to, CancellationToken ct = default)
    {
        if (!StudioTime.TryParseDate(from, out var start)) throw BookingException.Validation("from", "Invalid date.");
        var end = start;
        if (!string.IsNullOrWhiteSpace(to) && !StudioTime.TryParseDate(to, out end))
            throw BookingException.Validation("to", "Invalid date.");
        if (end < start) throw BookingException.Validation("to", "The end date must be on or after the start date.");

        if (await repo.RemoveOverridesAsync(start, end, ct) == 0)
            throw BookingException.NotFound("No special dates were found in that range.");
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
