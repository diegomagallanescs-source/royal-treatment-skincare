using Microsoft.Extensions.Options;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Options;
using RoyalTreatment.Core.Time;

namespace RoyalTreatment.Services.Availability;

public sealed class AvailabilityService(
    ICatalogService catalog,
    IScheduleService schedule,
    IAppointmentRepository appointments,
    IClock clock,
    StudioTime studio,
    IOptions<BookingOptions> options) : IAvailabilityService
{
    private BookingOptions Rules => options.Value;

    public async Task<AvailabilityResponse> GetAvailabilityAsync(
        int serviceId, IReadOnlyCollection<int>? addOnIds, string? from, string? to, CancellationToken ct = default)
    {
        var selection = await catalog.ResolveAsync(serviceId, addOnIds, ct);

        var now = clock.UtcNow;
        var today = studio.Today(now);
        var lastBookable = today.AddDays(Rules.MaxAdvanceDays);

        var start = StudioTime.TryParseDate(from, out var f) ? f : today;
        var end = StudioTime.TryParseDate(to, out var t) ? t : start.AddDays(6);
        if (end < start) throw BookingException.Validation("to", "The end date must be after the start date.");
        if (end.DayNumber - start.DayNumber + 1 > Rules.MaxAvailabilityRangeDays)
            throw BookingException.Validation("to", $"Ask for at most {Rules.MaxAvailabilityRangeDays} days at a time.");

        var hours = await schedule.GetHoursAsync(start, end, ct);

        // One query for every appointment in the range (a day of padding covers buffers)
        var busy = (await appointments.GetBookedOverlappingAsync(
                studio.StartOfDayUtc(start).AddDays(-1), studio.StartOfDayUtc(end.AddDays(1)).AddDays(1), ct))
            .Select(a => new BusyRange(a.StartsAt, a.EndsAt))
            .ToList();

        var earliest = now.AddMinutes(Rules.MinNoticeMinutes);
        var days = new List<AvailabilityDayDto>();

        for (var d = start; d <= end; d = d.AddDays(1))
        {
            var h = hours[d];
            var bookableDay = d >= today && d <= lastBookable;
            var slots = bookableDay
                ? SlotCalculator.ComputeSlots(d, h, busy, selection.TotalMinutes, Rules.SlotIntervalMinutes, Rules.BufferMinutes, earliest, studio)
                : [];

            days.Add(new AvailabilityDayDto(
                StudioTime.FormatDate(d),
                h.IsOpen,
                h.IsOpen ? StudioTime.FormatTime(h.Open) : null,
                h.IsOpen ? StudioTime.FormatTime(h.Close) : null,
                slots.Select(StudioTime.FormatTime).ToList()));
        }

        return new AvailabilityResponse(
            Rules.TimeZone,
            selection.TotalMinutes,
            Labels.Duration(selection.TotalMinutes),
            selection.TotalPriceCents,
            Labels.Price(selection.TotalPriceCents, selection.TotalPriceFrom),
            days);
    }

    public async Task EnsureBookableAsync(SlotRequest slot, CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        var startUtc = studio.ToUtc(slot.Date, slot.StartTime);
        var endUtc = startUtc.AddMinutes(slot.DurationMinutes);

        if (slot.EnforceCustomerRules)
        {
            if (startUtc <= now)
                throw BookingException.Rule(ErrorCodes.InThePast, "That time has already passed. Please choose another time.");
            if (startUtc < now.AddMinutes(Rules.MinNoticeMinutes))
                throw BookingException.Rule(ErrorCodes.TooSoon,
                    $"Online bookings need at least {Labels.Duration(Rules.MinNoticeMinutes)} notice. Please choose a later time or call us.");
            if (slot.Date > studio.Today(now).AddDays(Rules.MaxAdvanceDays))
                throw BookingException.Rule(ErrorCodes.TooFarAhead,
                    $"You can book up to {Rules.MaxAdvanceDays} days ahead. Please choose an earlier date.");
        }

        if (!slot.AllowOutsideHours)
        {
            var hours = (await schedule.GetHoursAsync(slot.Date, slot.Date, ct))[slot.Date];
            if (!hours.IsOpen)
                throw BookingException.Rule(ErrorCodes.OutsideHours, "We're closed that day. Please choose another date.");

            var endLocal = slot.StartTime.AddMinutes(slot.DurationMinutes, out var wrapped);
            if (slot.StartTime < hours.Open || wrapped > 0 || endLocal > hours.Close)
                throw BookingException.Rule(ErrorCodes.OutsideHours,
                    "That time doesn't fit within our open hours for that day. Please choose another time.");

            // Customers can only pick the offered start times
            if (slot.EnforceCustomerRules)
            {
                var offset = (slot.StartTime - hours.Open).TotalMinutes;
                if (offset % Rules.SlotIntervalMinutes != 0)
                    throw BookingException.Validation("startTime", "Please choose one of the listed times.");
            }
        }

        var buffer = Rules.BufferMinutes;
        var nearby = await appointments.GetBookedOverlappingAsync(startUtc.AddMinutes(-buffer), endUtc.AddMinutes(buffer), ct);
        var busy = nearby
            .Where(a => a.Id != slot.IgnoreAppointmentId)
            .Select(a => new BusyRange(a.StartsAt, a.EndsAt));

        if (SlotCalculator.Overlaps(startUtc, endUtc, busy, buffer))
            throw BookingException.SlotUnavailable();
    }
}
