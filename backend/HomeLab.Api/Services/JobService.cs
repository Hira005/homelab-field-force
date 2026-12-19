using System.Globalization;
using HomeLab.Api.Dtos;
using HomeLab.Api.Middleware;
using HomeLab.Api.Models;
using HomeLab.Api.Repositories;

namespace HomeLab.Api.Services;

public interface IJobService
{
    Task<List<JobResponse>> QueryAsync(DateTime? from, DateTime? to, string? status, int? staffId);
    Task<List<JobResponse>> MineAsync(int userId, DateTime date);
    Task<JobResponse> GetAsync(int id, int userId, string role);
    Task<JobResponse> CreateAsync(CreateJobRequest request, int userId);
    Task<JobResponse> UpdateAsync(int id, UpdateJobRequest request);
    Task DeleteAsync(int id);
    Task<JobResponse> AssignAsync(int id, AssignRequest request, int userId);
    Task<JobResponse> StartAsync(int id, int userId);
    Task<JobResponse> CompleteAsync(int id, int userId);
    Task<JobResponse> FailAsync(int id, FailRequest request, int userId);
    Task<List<JobHistoryEntry>> HistoryAsync(int id);
}

/// <summary>The job rules. The controller only passes data in and out.</summary>
public class JobService : IJobService
{
    private static readonly string[] Priorities = { "low", "normal", "high" };
    private const string ConflictMessage = "Someone else changed this job. Reload it and try again.";

    private readonly IJobRepository _jobs;
    private readonly IUserRepository _users;

    public JobService(IJobRepository jobs, IUserRepository users)
    {
        _jobs = jobs;
        _users = users;
    }

    public async Task<List<JobResponse>> QueryAsync(DateTime? from, DateTime? to, string? status, int? staffId)
    {
        var jobs = await _jobs.QueryAsync(from, to, status, staffId);
        return jobs.Select(JobResponse.From).ToList();
    }

    public async Task<List<JobResponse>> MineAsync(int userId, DateTime date)
    {
        var jobs = await _jobs.QueryMineAsync(userId, date);
        return jobs.Select(JobResponse.From).ToList();
    }

    public async Task<JobResponse> GetAsync(int id, int userId, string role)
    {
        var job = await GetOrThrowAsync(id);

        // Field staff may only open their own jobs.
        if (role == "field_staff" && job.AssignedTo != userId)
            throw new AppException(403, "This job is not assigned to you");

        return JobResponse.From(job);
    }

    public async Task<JobResponse> CreateAsync(CreateJobRequest request, int userId)
    {
        var job = await BuildJobAsync(request, checkAssignee: true);
        job.AssignedTo = request.AssignedTo;
        job.Status = request.AssignedTo.HasValue ? JobStatus.Assigned : JobStatus.Created;

        var id = await _jobs.InsertAsync(job, userId);
        return JobResponse.From(await GetOrThrowAsync(id));
    }

    public async Task<JobResponse> UpdateAsync(int id, UpdateJobRequest request)
    {
        var existing = await GetOrThrowAsync(id);
        if (existing.Status != JobStatus.Created && existing.Status != JobStatus.Assigned)
            throw new AppException(409, $"A {existing.Status} job cannot be edited.");

        // Assigning is done through the assign endpoint, so assignedTo is ignored here.
        var job = await BuildJobAsync(request, checkAssignee: false);
        job.Id = id;

        // The version check: only saves if nobody changed the job since this planner opened it.
        var saved = await _jobs.UpdateAsync(job, request.Version);
        if (!saved) throw new AppException(409, ConflictMessage);

        return JobResponse.From(await GetOrThrowAsync(id));
    }

    public async Task DeleteAsync(int id)
    {
        var job = await GetOrThrowAsync(id);
        if (job.Status != JobStatus.Created && job.Status != JobStatus.Assigned)
            throw new AppException(409, $"A {job.Status} job cannot be deleted.");

        if (!await _jobs.DeleteAsync(id))
            throw new AppException(409, ConflictMessage);
    }

    public async Task<JobResponse> AssignAsync(int id, AssignRequest request, int userId)
    {
        var job = await GetOrThrowAsync(id);

        if (!JobStatus.CanMove(job.Status, JobStatus.Assigned))
            throw new AppException(409, $"A {job.Status} job cannot be assigned.");

        var (staff, error) = await FindTechnicianAsync(request.StaffId);
        if (staff is null)
            throw new AppException(400, "Validation failed",
                new Dictionary<string, string[]> { ["staffId"] = new[] { error! } });

        var saved = await _jobs.AssignAsync(id, staff.Id, request.Version, job.Status, userId,
            $"Assigned to {staff.FullName}");
        if (!saved) throw new AppException(409, ConflictMessage);

        return JobResponse.From(await GetOrThrowAsync(id));
    }

        public async Task<JobResponse> StartAsync(int id, int userId)
    {
        var job = await GetOwnJobAsync(id, userId);
        EnsureCanMove(job, JobStatus.Started, "started");
        await ChangeStatusAsync(job, JobStatus.Started, null, userId, "Started on site");
        return JobResponse.From(await GetOrThrowAsync(id));
    }

    public async Task<JobResponse> CompleteAsync(int id, int userId)
    {
        var job = await GetOwnJobAsync(id, userId);
        EnsureCanMove(job, JobStatus.Completed, "completed");

        // A job can only be completed once its visit report is saved.
        if (!await _jobs.ReportExistsAsync(id))
            throw Fail.Conflict("Save the visit report before completing the job.");

        await ChangeStatusAsync(job, JobStatus.Completed, null, userId, "Completed");
        return JobResponse.From(await GetOrThrowAsync(id));
    }

    public async Task<JobResponse> FailAsync(int id, FailRequest request, int userId)
    {
        var reason = (request.Reason ?? "").Trim();
        if (reason.Length == 0)
            throw Fail.Validation("reason", "A reason is required");
        if (reason.Length > 255)
            throw Fail.Validation("reason", "The reason must be 255 characters or fewer");

        var job = await GetOwnJobAsync(id, userId);
        EnsureCanMove(job, JobStatus.Failed, "marked as failed");
        await ChangeStatusAsync(job, JobStatus.Failed, reason, userId, reason);
        return JobResponse.From(await GetOrThrowAsync(id));
    }

    public async Task<List<JobHistoryEntry>> HistoryAsync(int id)
    {
        await GetOrThrowAsync(id);
        return await _jobs.GetHistoryAsync(id);
    }

    // A technician can only change a job that is assigned to them.
    private async Task<Job> GetOwnJobAsync(int id, int userId)
    {
        var job = await GetOrThrowAsync(id);
        if (job.AssignedTo != userId)
            throw new AppException(403, "This job is not assigned to you");
        return job;
    }

    // The one place that applies the status rules (see JobStatus.CanMove).
    private static void EnsureCanMove(Job job, string target, string verb)
    {
        if (!JobStatus.CanMove(job.Status, target))
            throw Fail.Conflict($"A {job.Status} job cannot be {verb}.");
    }

    private async Task ChangeStatusAsync(Job job, string target, string? failureReason, int userId, string note)
    {
        var saved = await _jobs.ChangeStatusAsync(job.Id, job.Status, target, failureReason, userId, note);
        if (!saved) throw new AppException(409, ConflictMessage);   // someone changed it at the same moment
    }

    // ---------- helpers ----------

    private async Task<Job> GetOrThrowAsync(int id) =>
        await _jobs.GetByIdAsync(id) ?? throw new AppException(404, "Job not found");

    /// <summary>A technician must exist, be active and have the field_staff role.</summary>
    private async Task<(User? Staff, string? Error)> FindTechnicianAsync(int userId)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user is null || !user.IsActive || user.Role != "field_staff")
            return (null, "Choose an active technician");
        return (user, null);
    }

    /// <summary>Checks the request fields and turns them into a Job. Bad input becomes a 400 with field names.</summary>
    private async Task<Job> BuildJobAsync(CreateJobRequest r, bool checkAssignee)
    {
        var errors = new Dictionary<string, string[]>();

        if (!DateTime.TryParseExact(r.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            errors["date"] = new[] { "Use the format 2026-12-18" };

        if (!TimeSpan.TryParseExact(r.WindowStart, @"hh\:mm", CultureInfo.InvariantCulture, out var start))
            errors["windowStart"] = new[] { "Use the format 08:00" };

        if (!TimeSpan.TryParseExact(r.WindowEnd, @"hh\:mm", CultureInfo.InvariantCulture, out var end))
            errors["windowEnd"] = new[] { "Use the format 09:00" };

        if (!errors.ContainsKey("windowStart") && !errors.ContainsKey("windowEnd") && end <= start)
            errors["windowEnd"] = new[] { "The end time must be after the start time" };

        var priority = (r.Priority ?? "normal").ToLowerInvariant();
        if (!Priorities.Contains(priority))
            errors["priority"] = new[] { "Priority must be low, normal or high" };

        if (!await _jobs.SiteExistsAsync(r.SiteId))
            errors["siteId"] = new[] { "This site does not exist" };

        if (checkAssignee && r.AssignedTo.HasValue)
        {
            var (_, error) = await FindTechnicianAsync(r.AssignedTo.Value);
            if (error is not null) errors["assignedTo"] = new[] { error };
        }

        if (errors.Count > 0)
            throw new AppException(400, "Validation failed", errors);

        return new Job
        {
            Title = r.Title.Trim(),
            Description = r.Description,
            SiteId = r.SiteId,
            ScheduledDate = date,
            WindowStart = start,
            WindowEnd = end,
            Priority = priority
        };
    }
}