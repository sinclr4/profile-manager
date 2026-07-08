var builder = DistributedApplication.CreateBuilder(args);

// ── Cosmos DB ──
var cosmosDb = builder.AddConnectionString("cosmosdb");

// ── Azure Service Bus ──
var serviceBus = builder.AddConnectionString("servicebus");

// ── Azure App Configuration (Feature Flags) ──
var appConfig = builder.AddConnectionString("appconfig");

// ── Azure Key Vault ──
var keyVault = builder.AddConnectionString("keyvault");

// ── Azure Blob Storage ──
var blobStorage = builder.AddConnectionString("blobstorage");

// ── API ──
var api = builder.AddProject("api", "../ProfileEditor.Api/ProfileEditor.Api.csproj")
    .WithReference(cosmosDb)
    .WithReference(serviceBus)
    .WithReference(appConfig)
    .WithReference(keyVault)
    .WithReference(blobStorage)
    .WithExternalHttpEndpoints();

// ── Worker ──
builder.AddProject("worker", "../ProfileEditor.Worker/ProfileEditor.Worker.csproj")
    .WithReference(cosmosDb)
    .WithReference(serviceBus)
    .WithReference(appConfig)
    .WithReference(keyVault)
    .WithReference(blobStorage);

// ── Web (Blazor WASM) ──
builder.AddProject("web", "../ProfileEditor.Web/ProfileEditor.Web.csproj")
    .WithReference(api)
    .WithExternalHttpEndpoints();

builder.Build().Run();
