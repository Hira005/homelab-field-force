using Dapper;
using HomeLab.Api.Data;
using HomeLab.Api.Models;

namespace HomeLab.Api.Repositories;

public interface ILocationRepository
{
    Task SetDutyAsync(int userId, bool onDuty);
    Task<bool> InsertPingIfOnDutyAsync(int userId, double latitude, double longitude, float? accuracy, DateTime recordedAtUtc);
    Task<List<LocationCurrent>> GetCurrentAsync(DateTime sinceUtc);
    Task<int> DeleteOlderThanAsync(DateTime cutoffUtc);
}

/// <summary>All SQL for duty and location pings lives here.</summary>
public class LocationRepository : ILocationRepository
{
    private readonly IDbConnectionFactory _factory;

    public LocationRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task SetDutyAsync(int userId, bool onDuty)
    {
        using var connection = _factory.CreateConnection();
        await connection.ExecuteAsync(
            "UPDATE users SET on_duty = @OnDuty WHERE id = @UserId",
            new { UserId = userId, OnDuty = onDuty });
    }

    /// <summary>Saves the ping only if the user is on duty right now. The check and the save are one statement.</summary>
    public async Task<bool> InsertPingIfOnDutyAsync(int userId, double latitude, double longitude,
        float? accuracy, DateTime recordedAtUtc)
    {
        using var connection = _factory.CreateConnection();
        var rows = await connection.ExecuteAsync(@"
            INSERT INTO location_pings (user_id, latitude, longitude, accuracy_m, recorded_at)
            SELECT id, @Latitude, @Longitude, @Accuracy, @RecordedAt
            FROM users
            WHERE id = @UserId AND on_duty = 1 AND is_active = 1",
            new { UserId = userId, Latitude = latitude, Longitude = longitude, Accuracy = accuracy, RecordedAt = recordedAtUtc });
        return rows > 0;
    }

    /// <summary>The latest ping of every technician who is on duty and pinged recently.</summary>
    public async Task<List<LocationCurrent>> GetCurrentAsync(DateTime sinceUtc)
    {
        using var connection = _factory.CreateConnection();
        var rows = await connection.QueryAsync<LocationCurrent>(@"
            SELECT u.id AS user_id, u.full_name, p.latitude, p.longitude, p.recorded_at,
                   j.id AS current_job_id, j.title AS current_job_title
            FROM users u
            JOIN location_pings p ON p.id = (
                SELECT p2.id FROM location_pings p2
                WHERE p2.user_id = u.id
                ORDER BY p2.recorded_at DESC, p2.id DESC
                LIMIT 1)
            LEFT JOIN jobs j ON j.id = (
                SELECT j2.id FROM jobs j2
                WHERE j2.assigned_to = u.id AND j2.status = 'started'
                ORDER BY j2.window_start
                LIMIT 1)
            WHERE u.on_duty = 1 AND u.is_active = 1 AND p.recorded_at >= @Since
            ORDER BY u.full_name",
            new { Since = sinceUtc });
        return rows.ToList();
    }

    public async Task<int> DeleteOlderThanAsync(DateTime cutoffUtc)
    {
        using var connection = _factory.CreateConnection();
        return await connection.ExecuteAsync(
            "DELETE FROM location_pings WHERE recorded_at < @Cutoff", new { Cutoff = cutoffUtc });
    }
}