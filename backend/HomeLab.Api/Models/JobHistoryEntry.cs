namespace HomeLab.Api.Models;

/// <summary>One row of a job's status trail.</summary>
public class JobHistoryEntry
{
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = "";
    public string ChangedBy { get; set; } = "";
    public DateTime ChangedAt { get; set; }
    public string? Note { get; set; }
}