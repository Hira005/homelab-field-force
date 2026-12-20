using HomeLab.Api.Models;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "admin,planner")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    /// <summary>Completed, in progress, overdue and unassigned jobs. The date defaults to today.</summary>
    [HttpGet]
    public async Task<ActionResult<DashboardCounts>> Get([FromQuery] DateTime? date)
    {
        return Ok(await _dashboard.GetAsync(date));
    }
}