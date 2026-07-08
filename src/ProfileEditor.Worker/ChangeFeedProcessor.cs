using Microsoft.Azure.Cosmos;
using Azure.Messaging.ServiceBus;

namespace ProfileEditor.Worker;

/// <summary>
/// Change feed processor worker
/// Watches organisation document changes and publishes to Service Bus
/// </summary>
public class ChangeFeedProcessor : BackgroundService
{
    private readonly ILogger<ChangeFeedProcessor> _logger;
    private readonly CosmosClient _cosmosClient;
    private readonly ServiceBusClient _serviceBusClient;
    private readonly IConfiguration _configuration;

    public ChangeFeedProcessor(
        ILogger<ChangeFeedProcessor> logger,
        CosmosClient cosmosClient,
        ServiceBusClient serviceBusClient,
        IConfiguration configuration)
    {
        _logger = logger;
        _cosmosClient = cosmosClient;
        _serviceBusClient = serviceBusClient;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Change Feed Processor starting at: {time}", DateTimeOffset.Now);

        var databaseName = _configuration["CosmosDb:DatabaseName"] ?? "ProfileEditor";
        var monitoredContainer = _cosmosClient.GetContainer(databaseName, "organisations");
        var leaseContainer = _cosmosClient.GetContainer(databaseName, "leases");

        var changeFeedProcessor = monitoredContainer
            .GetChangeFeedProcessorBuilder<dynamic>("profileChangeFeedProcessor", HandleChangesAsync)
                .WithInstanceName("worker-instance-1")
                .WithLeaseContainer(leaseContainer)
                .Build();

        await changeFeedProcessor.StartAsync();
        _logger.LogInformation("Change Feed Processor started");

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (TaskCanceledException)
        {
            _logger.LogInformation("Change Feed Processor stopping");
        }
        finally
        {
            await changeFeedProcessor.StopAsync();
        }
    }

    private async Task HandleChangesAsync(
        ChangeFeedProcessorContext context,
        IReadOnlyCollection<dynamic> changes,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing {count} changes", changes.Count);

        var sender = _serviceBusClient.CreateSender("nhsukupdates");

        foreach (var change in changes)
        {
            try
            {
                string odsCode = change.odsCode;
                string docId = change.id;
                
                var message = new ServiceBusMessage(System.Text.Json.JsonSerializer.Serialize(new
                {
                    OdsCode = odsCode,
                    ChangeType = "ProfileUpdated",
                    Timestamp = DateTime.UtcNow
                }));

                await sender.SendMessageAsync(message, cancellationToken);
                _logger.LogInformation("Published change for ODS code: {odsCode}", odsCode);
            }
            catch (Exception ex)
            {
                string docId = change.id?.ToString() ?? "unknown";
                _logger.LogError(ex, "Error processing change for document {id}", docId);
            }
        }

        await sender.DisposeAsync();
    }
}
