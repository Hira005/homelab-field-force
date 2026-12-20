using HomeLab.Api.Dtos;
using HomeLab.Api.Models;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class LocationController : ControllerBase
{
    private readonly ILocationService _location;

    public LocationController(ILocationService location)
    {
        _location = location;
    }

    /// <summary>Go on duty or off duty. Location is only accepted while on duty.</summary>
    [HttpPost("duty")]
    [Authorize(Roles = "field_staff")]
    public async Task<ActionResult<DutyResponse>> SetDuty(DutyRequest request)
    {
        return Ok(await _location.SetDutyAsync(User.GetUserId(), request.OnDuty));
    }

    /// <summary>Send my position. 409 (and nothing saved) if I am not on duty.</summary>
    [HttpPost("locations")]
    [Authorize(Roles = "field_staff")]
    public async Task<IActionResult> SendLocation(LocationPingRequest request)
    {
        await _location.SavePingAsync(User.GetUserId(), request);
        return NoContent();
    }

    /// <summary>Where each on-duty technician is now, and the job they are on.</summary>
    [HttpGet("locations/current")]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<List<LocationCurrent>>> Current()
    {
        return Ok(await _location.CurrentAsync());
    }
}