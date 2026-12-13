using System.Text.RegularExpressions;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Time;

namespace RoyalTreatment.Services.Common;

/// <summary>Validated customer details and studio-local date/time.</summary>
public sealed record AppointmentInput(
    string FirstName,
    string LastName,
    string Phone,
    DateOnly Date,
    TimeOnly StartTime);

/// <summary>
/// Collects every field error at once so the UI can highlight all of them,
/// instead of failing on the first one. Field keys match the JSON request names.
/// </summary>
public static partial class InputValidator
{
    public const int MaxNameLength = 50;
    public const int MaxNotesLength = 500;

    [GeneratedRegex(@"^[\p{L}][\p{L}\p{M}' .\-]*$")]
    private static partial Regex NamePattern();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    public static AppointmentInput Validate(
        string? firstName, string? lastName, string? phone, string? date, string? startTime,
        Dictionary<string, string>? errors = null)
    {
        errors ??= [];

        var first = CleanName(firstName, "firstName", "first name", errors);
        var last = CleanName(lastName, "lastName", "last name", errors);
        var digits = NormalizePhone(phone);
        if (digits is null) errors["phone"] = "Enter a valid 10-digit phone number.";

        if (!StudioTime.TryParseDate(date, out var d)) errors["date"] = "Choose a date.";
        if (!StudioTime.TryParseTime(startTime, out var t)) errors["startTime"] = "Choose a start time.";

        if (errors.Count > 0) throw BookingException.Validation(errors);
        return new AppointmentInput(first!, last!, digits!, d, t);
    }

    public static string? CleanNotes(string? notes, Dictionary<string, string> errors)
    {
        var trimmed = notes?.Trim();
        if (string.IsNullOrEmpty(trimmed)) return null;
        if (trimmed.Length > MaxNotesLength) errors["notes"] = $"Notes must be {MaxNotesLength} characters or fewer.";
        return trimmed;
    }

    /// <summary>Returns 10 digits, or null if it isn't a valid US number.</summary>
    public static string? NormalizePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return null;
        var digits = new string(phone.Where(char.IsAsciiDigit).ToArray());
        if (digits.Length == 11 && digits[0] == '1') digits = digits[1..];
        if (digits.Length != 10) return null;
        // NANP: area code and exchange can't start with 0 or 1
        if (digits[0] is '0' or '1' || digits[3] is '0' or '1') return null;
        return digits;
    }

    public static string FormatPhone(string digits) =>
        digits.Length == 10 ? $"({digits[..3]}) {digits[3..6]}-{digits[6..]}" : digits;

    private static string? CleanName(string? value, string key, string label, Dictionary<string, string> errors)
    {
        var cleaned = Whitespace().Replace(value?.Trim() ?? "", " ");
        if (cleaned.Length == 0)
        {
            errors[key] = $"Enter your {label}.";
            return null;
        }
        if (cleaned.Length > MaxNameLength)
        {
            errors[key] = $"Keep the {label} under {MaxNameLength} characters.";
            return null;
        }
        if (!NamePattern().IsMatch(cleaned))
        {
            errors[key] = $"Use letters only for the {label}.";
            return null;
        }
        return cleaned;
    }
}
