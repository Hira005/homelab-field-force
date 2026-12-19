namespace HomeLab.Api.Models;

/// <summary>One row of job_reports, plus the photo paths from job_report_photos.</summary>
public class JobReport
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string? Notes { get; set; }
    public string? SampleId { get; set; }
    public string SignaturePath { get; set; } = "";
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> PhotoPaths { get; set; } = new();
}