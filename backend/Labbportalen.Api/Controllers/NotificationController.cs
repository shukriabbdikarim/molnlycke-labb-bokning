using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Researcher)]
[Route("api/notifications")]
public class NotificationController : ControllerBase
{
    private readonly NotificationService _service;

    public NotificationController(NotificationService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("my")]
    public async Task<IActionResult> MyNotifications()
    {
        return Ok(await _service.GetOwnAsync(UserId));
    }

    [HttpPatch("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        if (!await _service.MarkReadAsync(id, UserId))
            return NotFound(new { message = "Notisen finns inte." });

        return NoContent();
    }
}
