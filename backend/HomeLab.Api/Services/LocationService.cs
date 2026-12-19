using HomeLab.Api.Dtos;
using HomeLab.Api.Middleware;
using HomeLab.Api.Models;
using HomeLab.Api.Repositories;

namespace HomeLab.Api.Services;

public interface ILocationService
{
    Task<DutyResponse> SetDutyAsync(int userId, bool onDuty);
    Task SavePingAsync(int userId, LocationPingRequest request);
    Task<List<LocationCurrent>> CurrentAsync();
}

/// <summary>The privacy rules: only on-duty staff are tracked, and only recent positions are shown.</summary>
public class LocationService : ILocationService
{
    private const int ShowPositionsForMinutes = 15;

    private readonly ILocationRepository _locations;
    private readonly IUserRepository _users;
    private readonly int _retentionDays;

    public LocationService(ILocationRepository locations, IUserRepository users, IConfiguration config)
    {
        _locations = locations;
        _users = users;
        _retentionDays = config.GetValue("Location:RetentionDays", 7);
    }

    public async Task<DutyResponse> SetDutyAsync(int userId, bool onDuty)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user is null || !user.IsActive)
            throw new AppException(401, "You are not logged in");

        await _locations.SetDutyAsync(userId, onDuty);
        return new DutyResponse { OnDuty = onDuty };
    }

    public async Task SavePingAsync(int userId, LocationPingRequest request)
    {
        // Pings are stored in UTC, so every clock in the system agrees.
        var recordedAt = (request.RecordedAt ?? DateTime.UtcNow).ToUniversalTime();

        if (recordedAt > DateTime.UtcNow.AddMinutes(5))
            throw Fail.Validation("recordedAt", "The time cannot be in the future");
        if (recordedAt < DateTime.UtcNow.AddDays(-_retentionDays))
            throw Fail.Validation("recordedAt", $"The time is older than {_retentionDays} days");

        var saved = await _locations.InsertPingIfOnDutyAsync(
            userId, request.Latitude!.Value, request.Longitude!.Value, request.Accuracy, recordedAt);

        // Off duty: nothing was saved.
        if (!saved)
            throw Fail.Conflict("You are off duty, so your location was not saved.");
    }

    public async Task<List<LocationCurrent>> CurrentAsync()
    {
        var positions = await _locations.GetCurrentAsync(DateTime.UtcNow.AddMinutes(-ShowPositionsForMinutes));

        // Mark the time as UTC so the JSON ends with Z, as docs/api-list.md says.
        foreach (var position in positions)
            position.RecordedAt = DateTime.SpecifyKind(position.RecordedAt, DateTimeKind.Utc);

        return positions;
    }
}