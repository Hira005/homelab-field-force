using System.ComponentModel.DataAnnotations;

namespace HomeLab.Api.Dtos;

public class DutyRequest
{
    public bool OnDuty { get; set; }
}

public class DutyResponse
{
    public bool OnDuty { get; set; }
}

public class LocationPingRequest
{
    [Required(ErrorMessage = "Latitude is required")]
    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
    public double? Latitude { get; set; }

    [Required(ErrorMessage = "Longitude is required")]
    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
    public double? Longitude { get; set; }

    [Range(0, 100000, ErrorMessage = "Accuracy must be a positive number of metres")]
    public float? Accuracy { get; set; }

    /// <summary>When the phone took the reading. Optional; defaults to now.</summary>
    public DateTime? RecordedAt { get; set; }
}