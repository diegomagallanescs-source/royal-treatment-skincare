using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RoyalTreatment.Api.Auth;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Interfaces;

namespace RoyalTreatment.Api.Controllers;

[ApiController]
[Route("api/v1/services")]
[EnableRateLimiting(RateLimitPolicies.PublicRead)]
public sealed class CatalogController(ICatalogService catalog) : ControllerBase
{
    /// <summary>All active treatments and add-ons, in display order.</summary>
    [HttpGet]
    public async Task<ActionResult<CatalogResponse>> Get(CancellationToken ct)
    {
        // Browsers/CDNs may reuse this for a minute; it changes rarely
        Response.Headers.CacheControl = "public, max-age=60";
        return Ok(await catalog.GetCatalogAsync(ct));
    }
}
