using HomeLab.Api.Dtos;
using HomeLab.Api.Middleware;
using HomeLab.Api.Models;
using HomeLab.Api.Repositories;

namespace HomeLab.Api.Services;

public interface IReportService
{
    Task<ReportResponse> SaveAsync(int jobId, SubmitReportRequest request, int userId, string baseUrl);
    Task<ReportResponse> GetAsync(int jobId, int userId, string role, string baseUrl);
}

/// <summary>The report rules. The controller only passes data in and out.</summary>
public class ReportService : IReportService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
    private const long MaxFileBytes = 5 * 1024 * 1024;   // 5 MB per image
    private const int MaxPhotos = 5;

    private readonly IReportRepository _reports;
    private readonly IJobRepository _jobs;
    private readonly IFileStorage _files;

    public ReportService(IReportRepository reports, IJobRepository jobs, IFileStorage files)
    {
        _reports = reports;
        _jobs = jobs;
        _files = files;
    }

    public async Task<ReportResponse> SaveAsync(int jobId, SubmitReportRequest request, int userId, string baseUrl)
    {
        var job = await _jobs.GetByIdAsync(jobId) ?? throw Fail.NotFound("Job");

        if (job.AssignedTo != userId)
            throw new AppException(403, "This job is not assigned to you");
        if (job.Status != JobStatus.Started)
            throw Fail.Conflict($"A report can only be saved while the job is started (this job is {job.Status}).");
        if (await _reports.GetByJobIdAsync(jobId) is not null)
            throw Fail.Conflict("A report was already saved for this job.");

        // Check every field first, so the app can show each message under the right field.
        var errors = new Dictionary<string, string[]>();
        var photos = request.Photos ?? new List<IFormFile>();

        if (photos.Count == 0)
            errors["photos"] = new[] { "Add at least one photo of the sample tube" };
        else if (photos.Count > MaxPhotos)
            errors["photos"] = new[] { $"Add at most {MaxPhotos} photos" };
        else
        {
            foreach (var photo in photos)
            {
                var problem = CheckImage(photo);
                if (problem is not null) { errors["photos"] = new[] { problem }; break; }
            }
        }

        if (request.Signature is null)
            errors["signature"] = new[] { "The customer signature is required" };
        else
        {
            var problem = CheckImage(request.Signature);
            if (problem is not null) errors["signature"] = new[] { problem };
        }

        var notes = request.Notes?.Trim();
        if (notes is { Length: > 2000 })
            errors["notes"] = new[] { "Notes must be 2000 characters or fewer" };

        var sampleId = request.SampleId?.Trim();
        if (sampleId is { Length: > 50 })
            errors["sampleId"] = new[] { "Sample id must be 50 characters or fewer" };

        if (errors.Count > 0)
            throw new AppException(400, "Validation failed", errors);

        // Save the files, then the database rows. If anything fails, remove the files again.
        var savedFiles = new List<string>();
        try
        {
            var photoPaths = new List<string>();
            foreach (var photo in photos)
            {
                var path = await _files.SaveAsync(photo, "reports");
                savedFiles.Add(path);
                photoPaths.Add(path);
            }

            var signaturePath = await _files.SaveAsync(request.Signature!, "signatures");
            savedFiles.Add(signaturePath);

            var report = new JobReport
            {
                JobId = jobId,
                Notes = notes,
                SampleId = sampleId,
                SignaturePath = signaturePath,
                CreatedBy = userId,
                PhotoPaths = photoPaths
            };
            report.Id = await _reports.InsertAsync(report);
            return ToResponse(report, baseUrl);
        }
        catch
        {
            foreach (var path in savedFiles) _files.Delete(path);
            throw;
        }
    }

    public async Task<ReportResponse> GetAsync(int jobId, int userId, string role, string baseUrl)
    {
        var job = await _jobs.GetByIdAsync(jobId) ?? throw Fail.NotFound("Job");

        if (role == "field_staff" && job.AssignedTo != userId)
            throw new AppException(403, "This job is not assigned to you");

        var report = await _reports.GetByJobIdAsync(jobId) ?? throw Fail.NotFound("Report");
        return ToResponse(report, baseUrl);
    }

    // ---------- helpers ----------

    /// <summary>Returns a message if the file is not an acceptable image, otherwise null.</summary>
    private static string? CheckImage(IFormFile file)
    {
        if (file.Length == 0) return "The file is empty";
        if (file.Length > MaxFileBytes) return "Each image must be 5 MB or smaller";

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension)) return "Only .jpg and .png images are allowed";

        // Look at the first bytes: a real JPEG starts with FF D8 FF, a real PNG with 89 50 4E 47.
        using var stream = file.OpenReadStream();
        var header = new byte[4];
        var read = stream.Read(header, 0, 4);
        var isJpeg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = read >= 4 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;

        return isJpeg || isPng ? null : "This file is not a real JPG or PNG image";
    }

    private static ReportResponse ToResponse(JobReport report, string baseUrl) => new()
    {
        Id = report.Id,
        Notes = report.Notes,
        SampleId = report.SampleId,
        PhotoUrls = report.PhotoPaths.Select(p => $"{baseUrl}/uploads/{p}").ToList(),
        SignatureUrl = $"{baseUrl}/uploads/{report.SignaturePath}"
    };
}