namespace ProfileEditor.Worker;

/// <summary>
/// Notification worker
/// Sends dentist verification emails daily at 05:30 UTC
/// </summary>
public class NotificationWorker : BackgroundService
{
    private readonly ILogger<NotificationWorker> _logger;
    private readonly IConfiguration _configuration;
    private static readonly TimeSpan _scheduledTime = new(5, 30, 0); // 05:30 UTC

    public NotificationWorker(
        ILogger<NotificationWorker> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Worker starting at: {time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var nextRun = now.Date.Add(_scheduledTime);
            
            if (now > nextRun)
            {
                nextRun = nextRun.AddDays(1);
            }

            var delay = nextRun - now;
            _logger.LogInformation("Notification Worker will run in {delay} at {nextRun}", delay, nextRun);

            try
            {
                await Task.Delay(delay, stoppingToken);
                await ProcessNotificationsAsync(stoppingToken);
            }
            catch (TaskCanceledException)
            {
                _logger.LogInformation("Notification Worker stopping");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in notification worker");
            }
        }
    }

    private async Task ProcessNotificationsAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing dentist notifications at: {time}", DateTimeOffset.Now);

        // TODO: Implement dentist notification logic
        // 1. Query dentists with stale "accepting patients" data
        // 2. Generate verification tokens
        // 3. Send emails via SendGrid/Azure Communication Services
        // 4. Store notification records in Cosmos DB

        await Task.CompletedTask;
    }
}

/// <summary>
/// Cleanup worker
/// Removes expired temporary changes daily
/// </summary>
public class CleanupWorker : BackgroundService
{
    private readonly ILogger<CleanupWorker> _logger;
    private readonly IConfiguration _configuration;
    private static readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

    public CleanupWorker(
        ILogger<CleanupWorker> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Cleanup Worker starting at: {time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_checkInterval, stoppingToken);
                await CleanupExpiredDataAsync(stoppingToken);
            }
            catch (TaskCanceledException)
            {
                _logger.LogInformation("Cleanup Worker stopping");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in cleanup worker");
            }
        }
    }

    private async Task CleanupExpiredDataAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Cleaning up expired data at: {time}", DateTimeOffset.Now);

        // TODO: Implement cleanup logic
        // 1. Query all organisations
        // 2. Remove expired temporary changes (date < today)
        // 3. Update documents in Cosmos DB

        await Task.CompletedTask;
    }
}
