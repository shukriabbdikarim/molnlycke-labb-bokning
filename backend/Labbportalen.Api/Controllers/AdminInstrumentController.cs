using System.Security.Claims;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/instruments")]
public class AdminInstrumentController : ControllerBase
{
    private readonly AdminInstrumentService _service;

    public AdminInstrumentController(
        AdminInstrumentService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> Create(
        AdminInstrumentRequest request)
    {
        var result = await _service.CreateAsync(request);

        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, AdminInstrumentRequest request)
    {
        var result = await _service.UpdateAsync(id, request);

        if (result.StatusCode == 204)
            return NoContent();

        return StatusCode(result.StatusCode,
            new { message = result.Message });
    }

    [HttpPatch("{id:int}/retire")]
    public async Task<IActionResult> Retire(int id)
    {
        var result = await _service.RetireAsync(id, UserId);

        if (result.StatusCode == 204)
            return NoContent();

        return StatusCode(result.StatusCode,
            new { message = result.Message });
    }
}
