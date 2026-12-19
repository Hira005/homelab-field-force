using HomeLab.Api.Dtos;
using HomeLab.Api.Middleware;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    /// <summary>Log in with email and password. Returns a token to send on every other call.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        return Ok(await _auth.LoginAsync(request));
    }

    /// <summary>Who am I? Works for any logged-in role.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<MeResponse>> Me()
    {
        var sub = User.FindFirst("sub")?.Value;
        if (!int.TryParse(sub, out var userId))
            throw new AppException(401, "You are not logged in");

        return Ok(await _auth.GetMeAsync(userId));
    }
}
