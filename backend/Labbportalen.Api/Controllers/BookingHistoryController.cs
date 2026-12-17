using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/bookings")]
public class BookingHistoryController : ControllerBase
{
    private readonly BookingHistoryService _service;

    public BookingHistoryController(
        BookingHistoryService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string UserRole =>
        User.FindFirstValue("role")
            ?? User.FindFirstValue(ClaimTypes.Role)
            ?? string.Empty;

    [HttpGet("my")]
    [Authorize(Roles = Roles.Researcher)]
    public async Task<IActionResult> MyBookings()
    {
        return Ok(await _service.GetOwnAsync(UserId));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Researcher + "," + Roles.LabManager)]
    public async Task<IActionResult> GetBooking(int id)
    {
        var booking = await _service.GetAccessibleAsync(
            id, UserId, UserRole);

        if (booking is null)
            return NotFound(new { message = "Bokningen finns inte." });

        return Ok(booking);
    }

    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = Roles.Researcher)]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _service.CancelAsync(
            id, UserId, UserRole);

        if (result.StatusCode == 204)
            return NoContent();

        return StatusCode(result.StatusCode,
            new { message = result.Message });
    }
}
