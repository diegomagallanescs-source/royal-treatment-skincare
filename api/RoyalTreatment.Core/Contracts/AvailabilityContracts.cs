namespace RoyalTreatment.Core.Contracts;

/// <summary>Open start times for one day. Times are studio-local "HH:mm".</summary>
public sealed record AvailabilityDayDto(
    string Date,
    bool IsOpen,
    string? OpenTime,
    string? CloseTime,
    IReadOnlyList<string> Slots);

public sealed record AvailabilityResponse(
    string TimeZone,
    int TotalMinutes,
    string DurationLabel,
    int TotalPriceCents,
    string TotalPriceLabel,
    IReadOnlyList<AvailabilityDayDto> Days);
