using HomeLab.Api.Middleware;

namespace HomeLab.Api.Services;

/// <summary>Short helpers for the errors services throw most often.</summary>
public static class Fail
{
    public static AppException Validation(string field, string message) =>
        new(400, "Validation failed", new Dictionary<string, string[]> { [field] = new[] { message } });

    public static AppException NotFound(string what) =>
        new(404, $"{what} not found");

    public static AppException Conflict(string message, string? field = null) =>
        new(409, message, field is null
            ? null
            : new Dictionary<string, string[]> { [field] = new[] { message } });

    /// <summary>Used when MySQL refuses a delete because other rows still point to it.</summary>
    public static AppException InUse(string what) =>
        new(409, $"This {what} cannot be deleted because other records still use it");
}
