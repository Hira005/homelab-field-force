using HomeLab.Api.Dtos;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api/sites")]
[Authorize(Roles = "admin,planner")]
public class SitesController : ControllerBase
{
    private readonly ISiteService _sites;

    public SitesController(ISiteService sites)
    {
        _sites = sites;
    }

    /// <summary>List sites. Use ?customerId= to get the addresses of one customer.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SiteDto>>> GetAll([FromQuery] int? customerId)
    {
        return Ok(await _sites.GetAllAsync(customerId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SiteDto>> Get(int id)
    {
        return Ok(await _sites.GetAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<SiteDto>> Create(SiteRequest request)
    {
        var created = await _sites.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SiteDto>> Update(int id, SiteRequest request)
    {
        return Ok(await _sites.UpdateAsync(id, request));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _sites.DeleteAsync(id);
        return NoContent();
    }
}
