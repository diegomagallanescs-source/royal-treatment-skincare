using System.ComponentModel.DataAnnotations;

namespace RoyalTreatment.Api.Contracts;

public sealed class LoginRequest
{
    [Required, StringLength(64)]
    public string Username { get; set; } = "";

    [Required, StringLength(128)]
    public string Password { get; set; } = "";
}

public sealed record AdminSessionResponse(string Username);

public sealed record ErrorResponse(string Message);
