using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize]
public class BookingController : ControllerBase
{
    private readonly BookingService _service;

    public BookingController(BookingService service)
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

    [HttpPost("/api/bookings")]
    [Authorize(Roles = Roles.Researcher)]
    public async Task<IActionResult> Create(
        CreateBookingRequest request)
    {
        var result = await _service.CreateAsync(
            UserId, UserRole, request);

        if (result.Booking is not null)
            return StatusCode(result.StatusCode, result.Booking);

        return StatusCode(result.StatusCode,
            new { message = result.Message });
    }

    [HttpGet("/api/instruments/{id:int}/availability")]
    [Authorize(Roles = Roles.Researcher + "," + Roles.LabManager)]
    public async Task<IActionResult> Availability(int id)
    {
        var result = await _service.AvailabilityAsync(
            id, UserId, UserRole);

        if (result.StatusCode != 200)
            return StatusCode(result.StatusCode);

        return Ok(result.Slots);
    }
}
