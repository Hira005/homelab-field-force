using HomeLab.Api.Dtos;
using HomeLab.Api.Middleware;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HomeLab.Api.Models;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api/jobs")]
[Authorize]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobs;

    public JobsController(IJobService jobs)
    {
        _jobs = jobs;
    }

    // The logged-in user's id and role come from the token.
    private int CurrentUserId =>
        int.TryParse(User.FindFirst("sub")?.Value, out var id)
            ? id
            : throw new AppException(401, "You are not logged in");

    private string CurrentRole => User.FindFirst("role")?.Value ?? "";

    /// <summary>All jobs, filtered by date range, status or technician (day and week views).</summary>
    [HttpGet]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<List<JobResponse>>> GetAll(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] string? status, [FromQuery] int? staffId)
    {
        return Ok(await _jobs.QueryAsync(from, to, status, staffId));
    }

    /// <summary>My jobs for one day (default today), in the order they should be done.</summary>
    [HttpGet("mine")]
    [Authorize(Roles = "field_staff")]
    public async Task<ActionResult<List<JobResponse>>> Mine([FromQuery] DateTime? date)
    {
        return Ok(await _jobs.MineAsync(CurrentUserId, date ?? DateTime.Today));
    }

    /// <summary>One job. Field staff can only open their own.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobResponse>> GetOne(int id)
    {
        return Ok(await _jobs.GetAsync(id, CurrentUserId, CurrentRole));
    }

    /// <summary>Create a job. If assignedTo is given the job starts as assigned.</summary>
    [HttpPost]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<JobResponse>> Create(CreateJobRequest request)
    {
        var job = await _jobs.CreateAsync(request, CurrentUserId);
        return Created($"/api/jobs/{job.Id}", job);
    }

    /// <summary>Edit a job. Send the version you read; 409 if someone else saved first.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<JobResponse>> Update(int id, UpdateJobRequest request)
    {
        return Ok(await _jobs.UpdateAsync(id, request));
    }

    /// <summary>Delete a job. Only allowed while it is created or assigned.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "admin,planner")]
    public async Task<IActionResult> Delete(int id)
    {
        await _jobs.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Give the job to a technician. Send the version you read; 409 if it changed.</summary>
    [HttpPost("{id:int}/assign")]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<JobResponse>> Assign(int id, AssignRequest request)
    {
        return Ok(await _jobs.AssignAsync(id, request, CurrentUserId));
    }

        /// <summary>The technician arrives and starts the job (only from assigned).</summary>
    [HttpPost("{id:int}/start")]
    [Authorize(Roles = "field_staff")]
    public async Task<ActionResult<JobResponse>> StartJob(int id)
    {
        return Ok(await _jobs.StartAsync(id, CurrentUserId));
    }

    /// <summary>Finish the job (only from started, and only after the report is saved).</summary>
    [HttpPost("{id:int}/complete")]
    [Authorize(Roles = "field_staff")]
    public async Task<ActionResult<JobResponse>> CompleteJob(int id)
    {
        return Ok(await _jobs.CompleteAsync(id, CurrentUserId));
    }

    /// <summary>The visit could not be done (only from started, a reason is required).</summary>
    [HttpPost("{id:int}/fail")]
    [Authorize(Roles = "field_staff")]
    public async Task<ActionResult<JobResponse>> FailJob(int id, FailRequest request)
    {
        return Ok(await _jobs.FailAsync(id, request, CurrentUserId));
    }

    /// <summary>Every status change of this job, oldest first.</summary>
    [HttpGet("{id:int}/history")]
    [Authorize(Roles = "admin,planner")]
    public async Task<ActionResult<List<JobHistoryEntry>>> History(int id)
    {
        return Ok(await _jobs.HistoryAsync(id));
    }
}