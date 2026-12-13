using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RoyalTreatment.Api.Auth;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Interfaces;

namespace RoyalTreatment.Api.Controllers;

[ApiController]
[Route("api/v1/availability")]
[EnableRateLimiting(RateLimitPolicies.PublicRead)]
public sealed class AvailabilityController(IAvailabilityService availability) : ControllerBase
{
    /// <summary>
    /// Open start times for a treatment + add-ons.
    /// GET /api/v1/availability?serviceId=3&amp;addOnIds=4&amp;addOnIds=30&amp;from=2027-01-04&amp;to=2027-01-10
    /// (addOnIds may also be comma-separated: addOnIds=4,30)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<AvailabilityResponse>> Get(
        [FromQuery] int serviceId,
        [FromQuery] string[]? addOnIds,
        [FromQuery] string? from,
        [FromQuery] string? to,
        CancellationToken ct)
    {
        var ids = QueryIds.Parse(addOnIds);
        return Ok(await availability.GetAvailabilityAsync(serviceId, ids, from, to, ct));
    }
}

internal static class QueryIds
{
    /// <summary>Accepts ?ids=1&amp;ids=2 and ?ids=1,2. Non-numbers are a validation error.</summary>
    public static List<int> Parse(string[]? values)
    {
        var result = new List<int>();
        foreach (var part in (values ?? []).SelectMany(v => v.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
        {
            if (!int.TryParse(part, out var id) || id <= 0)
                throw Core.Errors.BookingException.Validation("addOnIds", "Invalid add-on.");
            result.Add(id);
        }
        return result;
    }
}
