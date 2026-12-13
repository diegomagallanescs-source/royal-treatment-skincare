using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Interfaces;

namespace RoyalTreatment.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/v1/admin/appointments")]
public sealed class AppointmentsController(IAppointmentService appointments) : ControllerBase
{
    /// <summary>Appointments in a studio-local date range (inclusive), e.g. ?from=2027-01-03&amp;to=2027-01-09.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminAppointmentDto>>> List(
        [FromQuery] string? from, [FromQuery] string? to, [FromQuery] bool includeCancelled, CancellationToken ct) =>
        Ok(await appointments.ListAsync(from, to, includeCancelled, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AdminAppointmentDto>> Get(Guid id, CancellationToken ct) =>
        Ok(await appointments.GetAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<AdminAppointmentDto>> Create([FromBody] AdminAppointmentRequest request, CancellationToken ct)
    {
        var created = await appointments.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AdminAppointmentDto>> Update(Guid id, [FromBody] AdminAppointmentRequest request, CancellationToken ct) =>
        Ok(await appointments.UpdateAsync(id, request, ct));

    /// <summary>Soft delete: the appointment is marked Cancelled and its time frees up.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await appointments.DeleteAsync(id, ct);
        return NoContent();
    }
}
