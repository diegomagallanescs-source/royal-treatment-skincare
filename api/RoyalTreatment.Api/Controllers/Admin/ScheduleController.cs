using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Interfaces;

namespace RoyalTreatment.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/v1/admin/schedule")]
public sealed class ScheduleController(IScheduleService schedule) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ScheduleDto>> Get(CancellationToken ct) =>
        Ok(await schedule.GetScheduleAsync(ct));

    [HttpPut("weekly")]
    public async Task<ActionResult<ScheduleDto>> SaveWeekly([FromBody] SaveWeeklyHoursRequest request, CancellationToken ct) =>
        Ok(await schedule.SaveWeeklyAsync(request, ct));

    [HttpPost("overrides")]
    public async Task<ActionResult<ScheduleDto>> AddOverride([FromBody] AddOverrideRequest request, CancellationToken ct) =>
        Ok(await schedule.AddOverrideAsync(request, ct));

    [HttpDelete("overrides/{date}")]
    public async Task<ActionResult<ScheduleDto>> RemoveOverride(string date, CancellationToken ct) =>
        Ok(await schedule.RemoveOverrideAsync(date, ct));
}
