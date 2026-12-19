namespace HomeLab.Api.Models;

/// <summary>The four numbers on the office dashboard.</summary>
public class DashboardCounts
{
    public int CompletedToday { get; set; }
    public int InProgress { get; set; }
    public int Overdue { get; set; }
    public int Unassigned { get; set; }
}