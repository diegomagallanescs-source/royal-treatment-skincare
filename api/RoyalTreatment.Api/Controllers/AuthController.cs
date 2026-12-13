using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using RoyalTreatment.Api.Auth;
using RoyalTreatment.Api.Contracts;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Errors;

namespace RoyalTreatment.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IOptions<AdminOptions> admin, ILogger<AuthController> logger) : ControllerBase
{
    private const string InvalidCredentials = "Invalid username or password.";

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var options = admin.Value;
        if (string.IsNullOrEmpty(options.Username) || string.IsNullOrEmpty(options.PasswordHash))
        {
            logger.LogError("Admin account is not configured (Admin:Username / Admin:PasswordHash).");
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new ErrorResponse(ErrorCodes.ServerError, "Login is not available right now."));
        }

        // Always run the password check, even for a wrong username, so response
        // time does not reveal whether the username exists.
        var usernameOk = FixedTimeEquals(request.Username, options.Username);
        var passwordOk = PasswordHashing.Verify(request.Password, options.PasswordHash);

        if (!usernameOk || !passwordOk)
        {
            logger.LogWarning("Failed admin login from {Ip}", HttpContext.Connection.RemoteIpAddress);
            return Unauthorized(new ErrorResponse(ErrorCodes.Unauthorized, InvalidCredentials));
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, options.Username), new Claim(ClaimTypes.Role, "Admin")],
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = false });

        return Ok(new AdminSessionResponse(options.Username));
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new AdminSessionResponse(User.Identity?.Name ?? ""));

    private static bool FixedTimeEquals(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(a)),
            SHA256.HashData(Encoding.UTF8.GetBytes(b)));
}
