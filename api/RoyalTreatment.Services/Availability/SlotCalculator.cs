using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Time;

namespace RoyalTreatment.Services.Availability;

/// <summary>A booked time range in UTC.</summary>
public readonly record struct BusyRange(DateTime StartUtc, DateTime EndUtc);

/// <summary>
/// Pure slot math, no I/O, so it's fully unit-testable.
/// A start time is offered when the whole treatment (plus buffer) fits inside
/// opening hours and doesn't touch any existing appointment (plus buffer).
/// </summary>
public static class SlotCalculator
{
    public static List<TimeOnly> ComputeSlots(
        DateOnly date,
        DayHours hours,
        IReadOnlyCollection<BusyRange> busy,
        int durationMinutes,
        int intervalMinutes,
        int bufferMinutes,
        DateTime earliestStartUtc,
        StudioTime studio)
    {
        var slots = new List<TimeOnly>();
        if (!hours.IsOpen || durationMinutes <= 0 || intervalMinutes <= 0) return slots;

        var open = hours.Open.Hour * 60 + hours.Open.Minute;
        var close = hours.Close.Hour * 60 + hours.Close.Minute;

        for (var m = open; m + durationMinutes <= close; m += intervalMinutes)
        {
            var time = new TimeOnly(m / 60, m % 60);
            var startUtc = studio.ToUtc(date, time);
            if (startUtc < earliestStartUtc) continue;

            var endUtc = startUtc.AddMinutes(durationMinutes);
            if (!Overlaps(startUtc, endUtc, busy, bufferMinutes)) slots.Add(time);
        }
        return slots;
    }

    /// <summary>True if [start, end) collides with any busy range, keeping a buffer after each appointment.</summary>
    public static bool Overlaps(DateTime startUtc, DateTime endUtc, IEnumerable<BusyRange> busy, int bufferMinutes)
    {
        foreach (var b in busy)
        {
            if (startUtc < b.EndUtc.AddMinutes(bufferMinutes) && b.StartUtc < endUtc.AddMinutes(bufferMinutes))
                return true;
        }
        return false;
    }
}
