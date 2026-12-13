namespace RoyalTreatment.Api.Auth;

public static class RateLimitPolicies
{
    /// <summary>5 login attempts per minute per IP address.</summary>
    public const string Login = "login";
}
