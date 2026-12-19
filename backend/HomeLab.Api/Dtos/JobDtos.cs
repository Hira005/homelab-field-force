using System.ComponentModel.DataAnnotations;
using HomeLab.Api.Models;

namespace HomeLab.Api.Dtos;

/// <summary>A job as the websites see it (same shape as docs/api-list.md).</summary>
public class JobResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int SiteId { get; set; }
    public string SiteAddress { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string Date { get; set; } = "";
    public string WindowStart { get; set; } = "";
    public string WindowEnd { get; set; } = "";
    public string Priority { get; set; } = "";
    public int? AssignedTo { get; set; }
    public string? AssignedToName { get; set; }
    public string Status { get; set; } = "";
    public string? FailureReason { get; set; }
    public int Version { get; set; }

    public static JobResponse From(Job j) => new()
    {
        Id = j.Id,
        Title = j.Title,
        Description = j.Description,
        SiteId = j.SiteId,
        SiteAddress = j.SiteAddress,
        Latitude = j.Latitude,
        Longitude = j.Longitude,
        ContactName = j.ContactName,
        ContactPhone = j.ContactPhone,
        Date = j.ScheduledDate.ToString("yyyy-MM-dd"),
        WindowStart = j.WindowStart.ToString(@"hh\:mm"),
        WindowEnd = j.WindowEnd.ToString(@"hh\:mm"),
        Priority = j.Priority,
        AssignedTo = j.AssignedTo,
        AssignedToName = j.AssignedToName,
        Status = j.Status,
        FailureReason = j.FailureReason,
        Version = j.Version
    };
}

public class CreateJobRequest
{
    [Required(ErrorMessage = "Title is required"), MaxLength(150)]
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choose a site")]
    public int SiteId { get; set; }
    [Required(ErrorMessage = "Date is required")]
    public string Date { get; set; } = "";
    [Required(ErrorMessage = "Window start is required")]
    public string WindowStart { get; set; } = "";
    [Required(ErrorMessage = "Window end is required")]
    public string WindowEnd { get; set; } = "";
    public string Priority { get; set; } = "normal";
    public int? AssignedTo { get; set; }
}

public class UpdateJobRequest : CreateJobRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Version is required")]
    public int Version { get; set; }
}

public class AssignRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a technician")]
    public int StaffId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Version is required")]
    public int Version { get; set; }
}

public class FailRequest
{
    [Required(ErrorMessage = "A reason is required")]
    public string Reason { get; set; } = "";
}