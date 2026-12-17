using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Researcher + "," +
    Roles.LabManager + "," + Roles.Admin)]
public class CatalogController(ICatalogRepository catalog)
    : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirst("sub")!.Value);

    private string Role =>
        User.FindFirst("role")!.Value;

    [HttpGet("/api/laboratories")]
    public async Task<IActionResult> Laboratories()
    {
        return Ok(await catalog.GetLaboratoriesAsync(
            UserId, Role));
    }

    [HttpGet("/api/instruments")]
    public async Task<IActionResult> Instruments(
        [FromQuery] int? laboratoryId)
    {
        if (laboratoryId.HasValue)
        {
            var labs = await catalog.GetLaboratoriesAsync(
                UserId, Role);

            if (!labs.Any(l => l.Id == laboratoryId.Value))
                return NotFound();
        }

        return Ok(await catalog.GetInstrumentsAsync(
            UserId, Role, laboratoryId));
    }

    [HttpGet("/api/instruments/{id:int}")]
    public async Task<IActionResult> Instrument(int id)
    {
        var instruments = await catalog.GetInstrumentsAsync(
            UserId, Role, null);

        var instrument = instruments.FirstOrDefault(i => i.Id == id);

        return instrument is null ? NotFound() : Ok(instrument);
    }
}
