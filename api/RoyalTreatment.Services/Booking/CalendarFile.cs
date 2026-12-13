using System.Globalization;
using System.Text;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Options;

namespace RoyalTreatment.Services.Booking;

/// <summary>Builds an iCalendar (.ics) file — works with Apple Calendar, Google Calendar and Outlook.</summary>
public static class CalendarFile
{
    public static string Build(Appointment a, StudioOptions studio, DateTime utcNow)
    {
        var services = string.Join(", ", a.Items.OrderBy(i => i.SortOrder).Select(i => i.ServiceName));
        var manageUrl = $"{studio.PublicSiteUrl.TrimEnd('/')}/#/booking/{a.ManageToken}";
        var description =
            $"{services}\nConfirmation: {a.ConfirmationCode}\n" +
            $"Need to change or cancel? {manageUrl}\nQuestions: {studio.Phone}";

        var sb = new StringBuilder();
        void Line(string text) => sb.Append(Fold(text)).Append("\r\n");

        Line("BEGIN:VCALENDAR");
        Line("VERSION:2.0");
        Line("PRODID:-//Royal Treatment Skincare//Booking//EN");
        Line("CALSCALE:GREGORIAN");
        Line("METHOD:PUBLISH");
        Line("BEGIN:VEVENT");
        Line($"UID:{a.Id}@royaltreatmentskincare");
        Line($"DTSTAMP:{Utc(utcNow)}");
        Line($"DTSTART:{Utc(a.StartsAt)}");
        Line($"DTEND:{Utc(a.EndsAt)}");
        Line($"SUMMARY:{Escape($"{studio.Name}: {services}")}");
        Line($"DESCRIPTION:{Escape(description)}");
        if (!string.IsNullOrWhiteSpace(studio.Address)) Line($"LOCATION:{Escape(studio.Address)}");
        Line("BEGIN:VALARM");
        Line("TRIGGER:-PT24H");
        Line("ACTION:DISPLAY");
        Line($"DESCRIPTION:{Escape($"Tomorrow: {studio.Name}")}");
        Line("END:VALARM");
        Line("END:VEVENT");
        Line("END:VCALENDAR");
        return sb.ToString();
    }

    private static string Utc(DateTime dt) =>
        DateTime.SpecifyKind(dt, DateTimeKind.Utc).ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);

    private static string Escape(string value) => value
        .Replace("\\", "\\\\")
        .Replace(";", "\\;")
        .Replace(",", "\\,")
        .Replace("\r", "")
        .Replace("\n", "\\n");

    /// <summary>RFC 5545: lines longer than 75 octets are folded with CRLF + space.</summary>
    private static string Fold(string line)
    {
        if (Encoding.UTF8.GetByteCount(line) <= 75) return line;
        var sb = new StringBuilder();
        var count = 0;
        foreach (var ch in line)
        {
            var size = Encoding.UTF8.GetByteCount(ch.ToString());
            if (count + size > 74)
            {
                sb.Append("\r\n ");
                count = 1;
            }
            sb.Append(ch);
            count += size;
        }
        return sb.ToString();
    }
}
