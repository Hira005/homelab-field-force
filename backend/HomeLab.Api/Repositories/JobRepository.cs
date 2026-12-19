using System.Data;
using Dapper;
using HomeLab.Api.Data;
using HomeLab.Api.Models;

namespace HomeLab.Api.Repositories;

public interface IJobRepository
{
    Task<Job?> GetByIdAsync(int id);
    Task<List<Job>> QueryAsync(DateTime? from, DateTime? to, string? status, int? staffId);
    Task<List<Job>> QueryMineAsync(int userId, DateTime date);
    Task<bool> SiteExistsAsync(int siteId);
    Task<int> InsertAsync(Job job, int userId);
    Task<bool> UpdateAsync(Job job, int expectedVersion);
    Task<bool> AssignAsync(int jobId, int staffId, int expectedVersion, string oldStatus, int userId, string note);
    Task<bool> ChangeStatusAsync(int jobId, string oldStatus, string newStatus, string? failureReason, int userId, string? note);
    Task<bool> DeleteAsync(int id);
    Task<bool> ReportExistsAsync(int jobId);
    Task<List<JobHistoryEntry>> GetHistoryAsync(int jobId);
}

/// <summary>All SQL for jobs lives here, and only here.</summary>
public class JobRepository : IJobRepository
{
    // Every job query returns the same columns: the job, its site and the technician's name.
    private const string SelectJob = @"
        SELECT j.id, j.title, j.description, j.site_id, j.scheduled_date, j.window_start, j.window_end,
               j.priority, j.assigned_to, j.status, j.failure_reason, j.version, j.created_by,
               s.address AS site_address, s.latitude, s.longitude, s.contact_name, s.contact_phone,
               u.full_name AS assigned_to_name
        FROM jobs j
        JOIN sites s ON s.id = j.site_id
        LEFT JOIN users u ON u.id = j.assigned_to";

    private readonly IDbConnectionFactory _factory;

    public JobRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<Job?> GetByIdAsync(int id)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Job>(
            SelectJob + " WHERE j.id = @Id", new { Id = id });
    }

    public async Task<List<Job>> QueryAsync(DateTime? from, DateTime? to, string? status, int? staffId)
    {
        using var connection = _factory.CreateConnection();
        var jobs = await connection.QueryAsync<Job>(
            SelectJob + @"
            WHERE (@From IS NULL OR j.scheduled_date >= @From)
              AND (@To IS NULL OR j.scheduled_date <= @To)
              AND (@Status IS NULL OR j.status = @Status)
              AND (@StaffId IS NULL OR j.assigned_to = @StaffId)
            ORDER BY j.scheduled_date, j.window_start",
            new { From = from, To = to, Status = status, StaffId = staffId });
        return jobs.ToList();
    }

    public async Task<List<Job>> QueryMineAsync(int userId, DateTime date)
    {
        using var connection = _factory.CreateConnection();
        var jobs = await connection.QueryAsync<Job>(
            SelectJob + @"
            WHERE j.assigned_to = @UserId AND j.scheduled_date = @Date
            ORDER BY j.window_start, FIELD(j.priority, 'high', 'normal', 'low')",
            new { UserId = userId, Date = date.Date });
        return jobs.ToList();
    }

    public async Task<bool> SiteExistsAsync(int siteId)
    {
        using var connection = _factory.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM sites WHERE id = @Id", new { Id = siteId });
        return count > 0;
    }

    /// <summary>Saves the job and its first history row(s) together, or nothing at all.</summary>
    public async Task<int> InsertAsync(Job job, int userId)
    {
        using var connection = _factory.CreateConnection();
        connection.Open();
        using var tx = connection.BeginTransaction();

        var id = await connection.ExecuteScalarAsync<int>(@"
            INSERT INTO jobs (title, description, site_id, scheduled_date, window_start, window_end,
                              priority, assigned_to, status, created_by)
            VALUES (@Title, @Description, @SiteId, @ScheduledDate, @WindowStart, @WindowEnd,
                    @Priority, @AssignedTo, @Status, @CreatedBy);
            SELECT LAST_INSERT_ID();",
            new
            {
                job.Title, job.Description, job.SiteId, job.ScheduledDate, job.WindowStart,
                job.WindowEnd, job.Priority, job.AssignedTo, job.Status, CreatedBy = userId
            }, tx);

        await AddHistoryAsync(connection, tx, id, null, JobStatus.Created, userId, "Job created");
        if (job.Status == JobStatus.Assigned)
            await AddHistoryAsync(connection, tx, id, JobStatus.Created, JobStatus.Assigned, userId, "Assigned when created");

        tx.Commit();
        return id;
    }

    /// <summary>Edits a job only if nobody else changed it since the planner opened it (version check).</summary>
    public async Task<bool> UpdateAsync(Job job, int expectedVersion)
    {
        using var connection = _factory.CreateConnection();
        var rows = await connection.ExecuteAsync(@"
            UPDATE jobs
            SET title = @Title, description = @Description, site_id = @SiteId,
                scheduled_date = @ScheduledDate, window_start = @WindowStart, window_end = @WindowEnd,
                priority = @Priority, version = version + 1
            WHERE id = @Id AND version = @ExpectedVersion AND status IN ('created', 'assigned')",
            new
            {
                job.Id, job.Title, job.Description, job.SiteId, job.ScheduledDate,
                job.WindowStart, job.WindowEnd, job.Priority, ExpectedVersion = expectedVersion
            });
        return rows > 0;
    }

    public async Task<bool> AssignAsync(int jobId, int staffId, int expectedVersion, string oldStatus, int userId, string note)
    {
        using var connection = _factory.CreateConnection();
        connection.Open();
        using var tx = connection.BeginTransaction();

        var rows = await connection.ExecuteAsync(@"
            UPDATE jobs
            SET assigned_to = @StaffId, status = 'assigned', version = version + 1
            WHERE id = @JobId AND version = @ExpectedVersion AND status IN ('created', 'assigned')",
            new { JobId = jobId, StaffId = staffId, ExpectedVersion = expectedVersion }, tx);

        if (rows == 0) return false;   // someone else got there first; nothing is saved

        await AddHistoryAsync(connection, tx, jobId, oldStatus, JobStatus.Assigned, userId, note);
        tx.Commit();
        return true;
    }

    /// <summary>Moves the status one step, but only if the job is still in the status we expect.</summary>
    public async Task<bool> ChangeStatusAsync(int jobId, string oldStatus, string newStatus,
        string? failureReason, int userId, string? note)
    {
        using var connection = _factory.CreateConnection();
        connection.Open();
        using var tx = connection.BeginTransaction();

        var rows = await connection.ExecuteAsync(@"
            UPDATE jobs
            SET status = @New, failure_reason = @Reason, version = version + 1
            WHERE id = @JobId AND status = @Old",
            new { JobId = jobId, Old = oldStatus, New = newStatus, Reason = failureReason }, tx);

        if (rows == 0) return false;

        await AddHistoryAsync(connection, tx, jobId, oldStatus, newStatus, userId, note);
        tx.Commit();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = _factory.CreateConnection();
        connection.Open();
        using var tx = connection.BeginTransaction();

        await connection.ExecuteAsync("DELETE FROM job_status_history WHERE job_id = @Id", new { Id = id }, tx);
        var rows = await connection.ExecuteAsync(
            "DELETE FROM jobs WHERE id = @Id AND status IN ('created', 'assigned')", new { Id = id }, tx);

        if (rows == 0) return false;   // not deleted, so the history delete is thrown away too
        tx.Commit();
        return true;
    }

        public async Task<bool> ReportExistsAsync(int jobId)
    {
        using var connection = _factory.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM job_reports WHERE job_id = @JobId", new { JobId = jobId });
        return count > 0;
    }

    public async Task<List<JobHistoryEntry>> GetHistoryAsync(int jobId)
    {
        using var connection = _factory.CreateConnection();
        var rows = await connection.QueryAsync<JobHistoryEntry>(@"
            SELECT h.old_status, h.new_status, u.full_name AS changed_by, h.changed_at, h.note
            FROM job_status_history h
            JOIN users u ON u.id = h.changed_by
            WHERE h.job_id = @JobId
            ORDER BY h.changed_at, h.id",
            new { JobId = jobId });
        return rows.ToList();
    }
    
    // History rows are only ever added, never changed or deleted (except when a whole job is deleted).
    private static Task AddHistoryAsync(IDbConnection connection, IDbTransaction tx, int jobId,
        string? oldStatus, string newStatus, int userId, string? note) =>
        connection.ExecuteAsync(@"
            INSERT INTO job_status_history (job_id, old_status, new_status, changed_by, note)
            VALUES (@JobId, @Old, @New, @UserId, @Note)",
            new { JobId = jobId, Old = oldStatus, New = newStatus, UserId = userId, Note = note }, tx);
}