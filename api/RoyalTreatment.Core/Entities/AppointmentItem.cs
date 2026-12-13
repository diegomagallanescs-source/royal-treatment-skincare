namespace RoyalTreatment.Core.Entities;

/// <summary>
/// One service within an appointment (the main treatment or an add-on).
/// Name, minutes and price are copied at booking time so later price or
/// duration changes never rewrite history.
/// </summary>
public class AppointmentItem
{
    public Guid Id { get; set; }
    public Guid AppointmentId { get; set; }
    public int ServiceId { get; set; }

    public string ServiceName { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int PriceCents { get; set; }
    public bool PriceFrom { get; set; }
    public bool IsAddOn { get; set; }
    public int SortOrder { get; set; }
}
