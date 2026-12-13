namespace RoyalTreatment.Api.Auth;

/// <summary>
/// The single admin account. There is no registration: the account exists only here.
/// In production set these with environment variables (Admin__Username, Admin__PasswordHash).
/// </summary>
public sealed class AdminOptions
{
    public const string Section = "Admin";

    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}
