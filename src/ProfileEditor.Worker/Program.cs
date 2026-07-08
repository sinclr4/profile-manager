using ProfileEditor.ServiceDefaults;
using ProfileEditor.Worker;

var builder = Host.CreateApplicationBuilder(args);

// Add service defaults
builder.AddServiceDefaults();

// Note: Aspire will inject CosmosClient and ServiceBusClient via connection strings
// These are registered automatically when using Aspire.Microsoft.Azure.Cosmos
// and Aspire.Azure.Messaging.ServiceBus packages

// Add worker services
builder.Services.AddHostedService<ChangeFeedProcessor>();
builder.Services.AddHostedService<NotificationWorker>();
builder.Services.AddHostedService<CleanupWorker>();

var host = builder.Build();
host.Run();
