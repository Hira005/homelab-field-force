using HomeLab.Api.Models;
using HomeLab.Api.Repositories;

namespace HomeLab.Api.Services;

public interface IDashboardService
{
    Task<DashboardCounts> GetAsync(DateTime? date);
}

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboard;

    public DashboardService(IDashboardRepository dashboard)
    {
        _dashboard = dashboard;
    }

    // Job dates and time windows are the lab's local clock times, so "now" is local time too.
    public Task<DashboardCounts> GetAsync(DateTime? date) =>
        _dashboard.GetCountsAsync(date ?? DateTime.Today, DateTime.Now);
}