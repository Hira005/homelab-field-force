using HomeLab.Api.Dtos;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    /// <summary>List users. Use ?role=field_staff to get only technicians.</summary>
    [HttpGet]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll([FromQuery] string? role)
    {
        return Ok(await _users.GetAllAsync(role));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<UserDto>> Get(int id)
    {
        return Ok(await _users.GetAsync(id));
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<UserDto>> Create(CreateUserRequest request)
    {
        var created = await _users.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<UserDto>> Update(int id, UpdateUserRequest request)
    {
        return Ok(await _users.UpdateAsync(id, request));
    }

    /// <summary>Switches the user off. The row stays, so old jobs keep their owner.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _users.DeactivateAsync(id, User.GetUserId());
        return NoContent();
    }
}
