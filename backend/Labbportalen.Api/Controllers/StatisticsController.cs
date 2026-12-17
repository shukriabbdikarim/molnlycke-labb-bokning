using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.LabManager)]
[Route("api/statistics")]
public class StatisticsController : ControllerBase
{
    private readonly StatisticsService _service;

    public StatisticsController(StatisticsService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("utilization")]
    public async Task<IActionResult> Utilization(
        [FromQuery] int laboratoryId,
        [FromQuery] DateOnly? weekStart)
    {
        if (laboratoryId <= 0 ||
            !weekStart.HasValue ||
            weekStart.Value.Year < 1900 ||
            weekStart.Value.Year > 9998)
            return BadRequest(new
            {
                message = "Välj laboratorium och en giltig vecka."
            });

        var result = await _service.GetAsync(
            UserId, laboratoryId, weekStart.Value);

        if (result is null)
            return NotFound(new
            {
                message = "Laboratoriet finns inte."
            });

        return Ok(result);
    }
}
