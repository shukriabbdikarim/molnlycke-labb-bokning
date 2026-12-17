using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/trainings")]
public class TrainingController : ControllerBase
{
    private readonly TrainingService _service;

    public TrainingController(TrainingService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    [Authorize(Roles = Roles.LabManager)]
    public async Task<IActionResult> List()
    {
        return Ok(await _service.ListAsync(
            UserId, Roles.LabManager));
    }

    [HttpGet("my")]
    [Authorize(Roles = Roles.Researcher)]
    public async Task<IActionResult> MyTrainings()
    {
        return Ok(await _service.ListAsync(
            UserId, Roles.Researcher));
    }

    [HttpGet("researchers")]
    [Authorize(Roles = Roles.LabManager)]
    public async Task<IActionResult> Researchers()
    {
        return Ok(await _service.GetResearchersAsync());
    }

    [HttpPatch("{id:int}/revoke")]
    [Authorize(Roles = Roles.LabManager)]
    public async Task<IActionResult> Revoke(int id)
    {
        var result = await _service.RevokeAsync(
            id, UserId, Roles.LabManager);

        if (result.StatusCode == 204)
            return NoContent();

        return StatusCode(result.StatusCode,
            new { message = result.Message });
    }

    [HttpPost]
    [Authorize(Roles = Roles.LabManager)]
    public async Task<IActionResult> Grant(
        GrantTrainingRequest request)
    {
        var result = await _service.GrantAsync(
            UserId, Roles.LabManager, request);

        return StatusCode(result.StatusCode, result);
    }
}

