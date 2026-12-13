using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RoyalTreatment.Api.Auth;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Interfaces;

namespace RoyalTreatment.Api.Controllers;

/// <summary>
/// Public booking. A booking is identified only by its random manage token,
/// which the customer receives on the confirmation screen.
/// </summary>
[ApiController]
[Route("api/v1/bookings")]
public sealed class BookingsController(IBookingService bookings) : ControllerBase
{
    /// <summary>Book an appointment. Send an Idempotency-Key header so retries don't double-book.</summary>
    [HttpPost]
    [EnableRateLimiting(RateLimitPolicies.BookingWrite)]
    public async Task<ActionResult<BookingDto>> Create(
        [FromBody] CreateBookingRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        var booking = await bookings.CreateAsync(request, idempotencyKey, ct);
        return StatusCode(StatusCodes.Status201Created, booking);
    }

    [HttpGet("{token}")]
    [EnableRateLimiting(RateLimitPolicies.PublicRead)]
    public async Task<ActionResult<BookingDto>> Get(string token, CancellationToken ct) =>
        Ok(await bookings.GetAsync(token, ct));

    [HttpPost("{token}/cancel")]
    [EnableRateLimiting(RateLimitPolicies.BookingWrite)]
    public async Task<ActionResult<BookingDto>> Cancel(string token, CancellationToken ct) =>
        Ok(await bookings.CancelAsync(token, ct));

    /// <summary>"Add to calendar" file for Apple Calendar, Google Calendar and Outlook.</summary>
    [HttpGet("{token}/calendar.ics")]
    [EnableRateLimiting(RateLimitPolicies.PublicRead)]
    public async Task<IActionResult> Calendar(string token, CancellationToken ct)
    {
        var ics = await bookings.GetCalendarFileAsync(token, ct);
        return File(Encoding.UTF8.GetBytes(ics), "text/calendar; charset=utf-8", "royal-treatment-appointment.ics");
    }
}
