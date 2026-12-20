using HomeLab.Api.Dtos;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api/jobs/{jobId:int}/report")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports)
    {
        _reports = reports;
    }

    // Photo and signature links must work from another website, so they include the server address.
    private string BaseUrl => $"{Request.Scheme}://{Request.Host}";

    /// <summary>Save the visit report: notes, sampleId, one or more photos and the customer signature.</summary>
    [HttpPost]
    [Authorize(Roles = "field_staff")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ReportResponse>> Submit(int jobId, [FromForm] SubmitReportRequest request)
    {
        var report = await _reports.SaveAsync(jobId, request, User.GetUserId(), BaseUrl);
        return Created($"/api/jobs/{jobId}/report", report);
    }

    /// <summary>Read a saved report. Field staff can only read reports of their own jobs.</summary>
    [HttpGet]
    public async Task<ActionResult<ReportResponse>> Get(int jobId)
    {
        var role = User.FindFirst("role")?.Value ?? "";
        return Ok(await _reports.GetAsync(jobId, User.GetUserId(), role, BaseUrl));
    }
}