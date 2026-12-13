namespace RoyalTreatment.Core.Contracts;

/// <summary>
/// Public booking request. The client sends only its choices: which services,
/// which studio-local date/time, and who is coming. Durations and prices are
/// always looked up on the server.
/// </summary>
public sealed class CreateBookingRequest
{
    public int ServiceId { get; set; }
    public List<int>? AddOnIds { get; set; }

    /// <summary>Studio-local date, "yyyy-MM-dd".</summary>
    public string? Date { get; set; }

    /// <summary>Studio-local start time, "HH:mm".</summary>
    public string? StartTime { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }

    /// <summary>Honeypot: hidden in the UI. Humans leave it empty; bots fill it in.</summary>
    public string? Website { get; set; }
}

public sealed record BookingItemDto(
    int ServiceId,
    string Name,
    int DurationMinutes,
    string DurationLabel,
    string PriceLabel,
    bool IsAddOn);

public sealed record BookingDto(
    string ConfirmationCode,
    string ManageToken,
    string Status,
    string FirstName,
    string LastName,
    string Date,
    string StartTime,
    string EndTime,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    int TotalMinutes,
    string DurationLabel,
    string TotalPriceLabel,
    IReadOnlyList<BookingItemDto> Items,
    bool CanCancel,
    string? CancelPolicy);
