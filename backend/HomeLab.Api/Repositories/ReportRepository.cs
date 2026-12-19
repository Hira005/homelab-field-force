using Dapper;
using HomeLab.Api.Data;
using HomeLab.Api.Models;

namespace HomeLab.Api.Repositories;

public interface IReportRepository
{
    Task<JobReport?> GetByJobIdAsync(int jobId);
    Task<int> InsertAsync(JobReport report);
}

/// <summary>All SQL for job_reports and job_report_photos lives here.</summary>
public class ReportRepository : IReportRepository
{
    private readonly IDbConnectionFactory _factory;

    public ReportRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<JobReport?> GetByJobIdAsync(int jobId)
    {
        using var connection = _factory.CreateConnection();

        var report = await connection.QuerySingleOrDefaultAsync<JobReport>(@"
            SELECT id, job_id, notes, sample_id, signature_path, created_by, created_at
            FROM job_reports WHERE job_id = @JobId",
            new { JobId = jobId });
        if (report is null) return null;

        var photos = await connection.QueryAsync<string>(
            "SELECT file_path FROM job_report_photos WHERE report_id = @Id ORDER BY id",
            new { report.Id });
        report.PhotoPaths = photos.ToList();
        return report;
    }

    /// <summary>Saves the report and all its photos together, or nothing at all.</summary>
    public async Task<int> InsertAsync(JobReport report)
    {
        using var connection = _factory.CreateConnection();
        connection.Open();
        using var tx = connection.BeginTransaction();

        var id = await connection.ExecuteScalarAsync<int>(@"
            INSERT INTO job_reports (job_id, notes, sample_id, signature_path, created_by)
            VALUES (@JobId, @Notes, @SampleId, @SignaturePath, @CreatedBy);
            SELECT LAST_INSERT_ID();",
            new { report.JobId, report.Notes, report.SampleId, report.SignaturePath, report.CreatedBy }, tx);

        foreach (var path in report.PhotoPaths)
        {
            await connection.ExecuteAsync(
                "INSERT INTO job_report_photos (report_id, file_path) VALUES (@ReportId, @Path)",
                new { ReportId = id, Path = path }, tx);
        }

        tx.Commit();
        return id;
    }
}