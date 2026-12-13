namespace RoyalTreatment.Core.Enums;

// Stored as strings in the database, so reordering these never corrupts data.

public enum AppointmentStatus
{
    Booked,
    Cancelled,
    Completed,
}

public enum AppointmentSource
{
    Online,
    Admin,
}
