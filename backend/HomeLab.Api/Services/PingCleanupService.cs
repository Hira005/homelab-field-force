using HomeLab.Api.Repositories;

namespace HomeLab.Api.Services;

/// <summary>Runs in the background and deletes old location pings, so we do not keep them forever.</summary>
public class PingCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<PingCleanupService> _logger;
    private readonly int _retentionDays;

    public PingCleanupService(IServiceScopeFactory scopes, ILogger<PingCleanupService> logger, IConfiguration config)
    {
        _scopes = scopes;
        _logger = logger;
        _retentionDays = config.GetValue("Location:RetentionDays", 7);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var locations = scope.ServiceProvider.GetRequiredService<ILocationRepository>();
                var deleted = await locations.DeleteOlderThanAsync(DateTime.UtcNow.AddDays(-_retentionDays));
                _logger.LogInformation("Ping cleanup: deleted {Count} pings older than {Days} days", deleted, _retentionDays);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ping cleanup failed");   // try again at the next round
            }

            try { await Task.Delay(TimeSpan.FromHours(6), stoppingToken); }
            catch (OperationCanceledException) { }
        }
    }
}