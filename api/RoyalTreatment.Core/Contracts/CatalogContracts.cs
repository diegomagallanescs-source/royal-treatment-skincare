namespace RoyalTreatment.Core.Contracts;

public sealed record ServiceDto(
    int Id,
    string Name,
    string Category,
    string? Description,
    int DurationMinutes,
    string DurationLabel,
    int PriceCents,
    bool PriceFrom,
    string PriceLabel,
    bool IsAddOn,
    bool IsFeatured);

public sealed record CatalogResponse(
    IReadOnlyList<string> Categories,
    IReadOnlyList<ServiceDto> Services);
