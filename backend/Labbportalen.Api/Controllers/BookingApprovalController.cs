using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.LabManager)]
[Route("api/bookings")]
public class BookingApprovalController : ControllerBase
{
    private readonly BookingApprovalService _service;

    public BookingApprovalController(
        BookingApprovalService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List()
    {
        return Ok(await _service.ListAsync(UserId, false));
    }

    [HttpGet("pending")]
    public async Task<IActionResult> Pending()
    {
        return Ok(await _service.ListAsync(UserId, true));
    }

    [HttpPatch("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        return await Decide(id, true);
    }

    [HttpPatch("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        return await Decide(id, false);
    }

    private async Task<IActionResult> Decide(
        int id, bool approve)
    {
        var result = await _service.DecideAsync(
            id, UserId, Roles.LabManager, approve);

        if (result.StatusCode == 204)
            return NoContent();

        return StatusCode(result.StatusCode,
            new { message = result.Message });
    }
}
