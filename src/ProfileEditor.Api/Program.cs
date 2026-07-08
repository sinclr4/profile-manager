using ProfileEditor.ServiceDefaults;
using ProfileEditor.Api.Data;
using ProfileEditor.Api.Services;
using ProfileEditor.Api.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults (OpenTelemetry, health checks, resilience)
builder.AddServiceDefaults();

// Add Entra External ID authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization();

// Note: Aspire will inject CosmosClient and ServiceBusClient via connection strings
// These are registered automatically when using Aspire.Microsoft.Azure.Cosmos
// and Aspire.Azure.Messaging.ServiceBus packages

// Add problem details
builder.Services.AddProblemDetails();

// Add repositories
builder.Services.AddSingleton<IOrganisationRepository, OrganisationRepository>();
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IReferenceDataRepository, ReferenceDataRepository>();

// Add services
builder.Services.AddScoped<IOrganisationService, OrganisationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFeatureService, FeatureService>();

// Add CORS for Blazor WASM
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Map health checks
app.MapDefaultEndpoints();

// Use CORS
app.UseCors();

// Use authentication & authorization
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Map API endpoints
app.MapOrganisationEndpoints();
app.MapUserEndpoints();
app.MapReferenceDataEndpoints();

app.Run();
