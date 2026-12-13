namespace RoyalTreatment.Core.Entities;

/// <summary>A bookable treatment or add-on. The database is the source of truth.</summary>
public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string? Description { get; set; }

    public int DurationMinutes { get; set; }

    /// <summary>Price in cents. 0 = free.</summary>
    public int PriceCents { get; set; }

    /// <summary>True when the price is a "Starting at" price (final price set in studio).</summary>
    public bool PriceFrom { get; set; }

    public bool IsAddOn { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
