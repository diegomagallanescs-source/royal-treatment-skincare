namespace RoyalTreatment.Api.Auth;

/// <summary>Per-IP rate limits. Configured in Program.cs.</summary>
public static class RateLimitPolicies
{
    /// <summary>5 login attempts per minute.</summary>
    public const string Login = "login";

    /// <summary>Catalog, availability, booking lookups: 120 per minute.</summary>
    public const string PublicRead = "public-read";

    /// <summary>Creating/cancelling bookings: 10 per 10 minutes.</summary>
    public const string BookingWrite = "booking-write";
}
