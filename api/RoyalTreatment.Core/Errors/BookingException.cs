namespace RoyalTreatment.Core.Errors;

/// <summary>Stable error codes the front end switches on. Never rename these.</summary>
public static class ErrorCodes
{
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string SlotUnavailable = "SLOT_UNAVAILABLE";
    public const string OutsideHours = "OUTSIDE_HOURS";
    public const string TooSoon = "TOO_SOON";
    public const string TooFarAhead = "TOO_FAR_AHEAD";
    public const string InThePast = "IN_THE_PAST";
    public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";
    public const string NotFound = "NOT_FOUND";
    public const string AlreadyCancelled = "ALREADY_CANCELLED";
    public const string CancelTooLate = "CANCEL_TOO_LATE";
    public const string RateLimited = "RATE_LIMITED";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string ServerError = "SERVER_ERROR";
}

/// <summary>
/// An expected, user-facing failure. The API turns it into
/// { code, message, fields } with the given HTTP status.
/// </summary>
public class BookingException(
    string code,
    string message,
    int statusCode,
    IReadOnlyDictionary<string, string>? fields = null) : Exception(message)
{
    public string Code { get; } = code;
    public int StatusCode { get; } = statusCode;
    public IReadOnlyDictionary<string, string>? Fields { get; } = fields;

    public static BookingException Validation(IReadOnlyDictionary<string, string> fields) =>
        new(ErrorCodes.ValidationFailed, "Please fix the highlighted fields.", 400, fields);

    public static BookingException Validation(string field, string message) =>
        Validation(new Dictionary<string, string> { [field] = message });

    public static BookingException NotFound(string message) =>
        new(ErrorCodes.NotFound, message, 404);

    public static BookingException SlotUnavailable() =>
        new(ErrorCodes.SlotUnavailable, "That time was just booked. Please choose another time.", 409);

    public static BookingException Rule(string code, string message) =>
        new(code, message, 422);
}

/// <summary>Thrown by the repository when the database overlap constraint rejects an insert/update.</summary>
public class SlotConflictException : Exception;

/// <summary>Thrown by the repository when a unique value (idempotency key, code) already exists.</summary>
public class DuplicateKeyException(string constraint) : Exception(constraint)
{
    public string Constraint { get; } = constraint;
}
