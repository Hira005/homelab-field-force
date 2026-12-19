namespace HomeLab.Api.Models;

/// <summary>A technician's latest position, and the job they are on (if any).</summary>
public class LocationCurrent
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime RecordedAt { get; set; }
    public int? CurrentJobId { get; set; }
    public string? CurrentJobTitle { get; set; }
}