using Dapper;
using HomeLab.Api.Data;
using HomeLab.Api.Models;

namespace HomeLab.Api.Repositories;

public interface IDashboardRepository
{
    Task<DashboardCounts> GetCountsAsync(DateTime date, DateTime now);
}

/// <summary>The dashboard numbers are counted by MySQL, not by downloading every job.</summary>
public class DashboardRepository : IDashboardRepository
{
    private readonly IDbConnectionFactory _factory;

    public DashboardRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<DashboardCounts> GetCountsAsync(DateTime date, DateTime now)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleAsync<DashboardCounts>(@"
            SELECT
              COUNT(CASE WHEN status = 'completed' AND scheduled_date = @Date THEN 1 END) AS completed_today,
              COUNT(CASE WHEN status = 'started'   AND scheduled_date = @Date THEN 1 END) AS in_progress,
              COUNT(CASE WHEN status IN ('created', 'assigned', 'started')
                          AND TIMESTAMP(scheduled_date, window_end) < @Now THEN 1 END)  AS overdue,
              COUNT(CASE WHEN status = 'created' AND assigned_to IS NULL
                          AND scheduled_date = @Date THEN 1 END)                         AS unassigned
            FROM jobs",
            new { Date = date.Date, Now = now });
    }
}