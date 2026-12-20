namespace HomeLab.Api.Models;

/// <summary>One job row, plus the site and technician details we join in.</summary>
public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int SiteId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public TimeSpan WindowStart { get; set; }
    public TimeSpan WindowEnd { get; set; }
    public string Priority { get; set; } = "normal";
    public int? AssignedTo { get; set; }
    public string Status { get; set; } = JobStatus.Created;
    public string? FailureReason { get; set; }
    public int Version { get; set; }
    public int CreatedBy { get; set; }

    // These come from joining the sites and users tables.
    public string SiteAddress { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? AssignedToName { get; set; }
}