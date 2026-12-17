using Labbportalen.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Labbportalen.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Authorize]
public class AuthController(
    AuthService auth,
    JwtService jwt) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await auth.LoginAsync(request);

        if (user is null)
            return Unauthorized(new
            {
                message = "Fel e-postadress eller lösenord."
            });

        return Ok(jwt.CreateToken(user));
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var id))
            return Unauthorized();

        var user = await auth.GetUserAsync(id);
        return user is null ? Unauthorized() : Ok(user);
    }
}
