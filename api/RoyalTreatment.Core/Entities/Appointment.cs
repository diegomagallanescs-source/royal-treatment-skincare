using RoyalTreatment.Core.Enums;

namespace RoyalTreatment.Core.Entities;

public class Appointment
{
    public Guid Id { get; set; }

    /// <summary>Short code shown to the customer, e.g. RT-7K3QX2.</summary>
    public string ConfirmationCode { get; set; } = "";

    /// <summary>Random secret in the customer's private manage/cancel link.</summary>
    public string ManageToken { get; set; } = "";

    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";

    /// <summary>10 digits, no formatting.</summary>
    public string Phone { get; set; } = "";

    /// <summary>UTC. Stored as timestamptz.</summary>
    public DateTime StartsAt { get; set; }

    /// <summary>UTC. StartsAt + TotalMinutes. The overlap constraint uses [StartsAt, EndsAt).</summary>
    public DateTime EndsAt { get; set; }

    public int TotalMinutes { get; set; }
    public int TotalPriceCents { get; set; }

    /// <summary>True when any item has a "Starting at" price.</summary>
    public bool TotalPriceFrom { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;
    public AppointmentSource Source { get; set; }

    public string? Notes { get; set; }

    /// <summary>Client-supplied key so a retried request doesn't book twice.</summary>
    public string? IdempotencyKey { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    public List<AppointmentItem> Items { get; set; } = [];
}
