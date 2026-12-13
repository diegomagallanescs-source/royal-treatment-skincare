using System.Globalization;

namespace RoyalTreatment.Core.Time;

/// <summary>
/// Converts between the studio's local wall-clock time and UTC.
/// The API speaks studio-local "yyyy-MM-dd" / "HH:mm"; the database stores UTC.
/// </summary>
public sealed class StudioTime(TimeZoneInfo zone)
{
    public TimeZoneInfo Zone { get; } = zone;

    public static StudioTime FromId(string ianaId) => new(TimeZoneInfo.FindSystemTimeZoneById(ianaId));

    public DateTime ToUtc(DateOnly date, TimeOnly time)
    {
        var local = DateTime.SpecifyKind(date.ToDateTime(time), DateTimeKind.Unspecified);
        // A time skipped by a DST jump doesn't exist; push it forward an hour.
        if (Zone.IsInvalidTime(local)) local = local.AddHours(1);
        return TimeZoneInfo.ConvertTimeToUtc(local, Zone);
    }

    public DateTime ToLocal(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

    public DateTimeOffset ToOffset(DateTime utc)
    {
        var local = ToLocal(utc);
        return new DateTimeOffset(local, Zone.GetUtcOffset(local));
    }

    public DateOnly Today(DateTime utcNow) => DateOnly.FromDateTime(ToLocal(utcNow));

    /// <summary>UTC instant of local midnight at the start of the date.</summary>
    public DateTime StartOfDayUtc(DateOnly date) => ToUtc(date, TimeOnly.MinValue);

    // ── Parsing / formatting the API's text formats ──

    public static bool TryParseDate(string? text, out DateOnly date) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    public static bool TryParseTime(string? text, out TimeOnly time) =>
        TimeOnly.TryParseExact(text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

    public static string FormatDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public static string FormatTime(TimeOnly time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);
}

public static class Labels
{
    public static string Duration(int minutes)
    {
        var h = minutes / 60;
        var m = minutes % 60;
        return (h, m) switch
        {
            (0, _) => $"{m} min",
            (_, 0) => $"{h} hr",
            _ => $"{h} hr {m} min",
        };
    }

    public static string Price(int cents, bool from)
    {
        if (cents == 0 && !from) return "FREE";
        var amount = cents % 100 == 0
            ? (cents / 100).ToString("N0", CultureInfo.InvariantCulture)
            : (cents / 100m).ToString("N2", CultureInfo.InvariantCulture);
        return from ? $"Starting at ${amount}" : $"${amount}";
    }
}
