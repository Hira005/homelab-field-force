namespace HomeLab.Api.Dtos;

/// <summary>The multipart form the phone sends. Everything is optional here so that
/// our own checks can report each problem under the right field name.</summary>
public class SubmitReportRequest
{
    public string? Notes { get; set; }
    public string? SampleId { get; set; }
    public List<IFormFile>? Photos { get; set; }
    public IFormFile? Signature { get; set; }
}

public class ReportResponse
{
    public int Id { get; set; }
    public string? Notes { get; set; }
    public string? SampleId { get; set; }
    public List<string> PhotoUrls { get; set; } = new();
    public string SignatureUrl { get; set; } = "";
}