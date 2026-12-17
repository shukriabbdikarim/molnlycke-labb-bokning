using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/fault-reports")]
public class FaultController : ControllerBase
{
    private readonly FaultService _service;

    public FaultController(FaultService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Authorize(Roles = Roles.Researcher)]
    public async Task<IActionResult> Create(
        CreateFaultReportRequest request)
    {
        var result = await _service.CreateAsync(
            UserId, Roles.Researcher, request);

        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    [Authorize(Roles = Roles.LabManager)]
    public async Task<IActionResult> List()
    {
        return Ok(await _service.ListAsync(UserId));
    }
}
