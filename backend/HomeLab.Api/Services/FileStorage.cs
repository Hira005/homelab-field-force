namespace HomeLab.Api.Services;

public interface IFileStorage
{
    /// <summary>Saves the file under uploads/{folder} and returns its path, like "reports/abc.jpg".</summary>
    Task<string> SaveAsync(IFormFile file, string folder);
    void Delete(string relativePath);
}

/// <summary>Writes uploaded files to the uploads folder. Only this class touches the disk.</summary>
public class FileStorage : IFileStorage
{
    private readonly string _root;

    public FileStorage(IWebHostEnvironment env)
    {
        _root = Path.Combine(env.ContentRootPath, "uploads");
    }

    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        // The extension was already checked against a short allowed list by the service.
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var name = $"{Guid.NewGuid():N}{extension}";   // random name, never the user's own

        var directory = Path.Combine(_root, folder);
        Directory.CreateDirectory(directory);

        using var stream = File.Create(Path.Combine(directory, name));
        await file.CopyToAsync(stream);

        return $"{folder}/{name}";
    }

    public void Delete(string relativePath)
    {
        var full = Path.Combine(_root, relativePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full)) File.Delete(full);
    }
}