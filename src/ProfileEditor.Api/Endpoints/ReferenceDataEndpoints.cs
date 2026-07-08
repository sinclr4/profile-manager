using ProfileEditor.Api.Data;

namespace ProfileEditor.Api.Endpoints;

/// <summary>
/// Reference data API endpoints
/// </summary>
public static class ReferenceDataEndpoints
{
    public static void MapReferenceDataEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/reference-data")
            .WithTags("Reference Data")
            .RequireAuthorization();

        // Get all services
        group.MapGet("/services", async (
            IReferenceDataRepository repository,
            CancellationToken ct) =>
        {
            var services = await repository.GetServicesAsync(ct);
            return Results.Ok(services);
        });

        // Get service by code
        group.MapGet("/services/{code}", async (
            string code,
            IReferenceDataRepository repository,
            CancellationToken ct) =>
        {
            var service = await repository.GetServiceAsync(code, ct);
            return service != null ? Results.Ok(service) : Results.NotFound();
        });

        // Get all facilities
        group.MapGet("/facilities", async (
            IReferenceDataRepository repository,
            CancellationToken ct) =>
        {
            var facilities = await repository.GetFacilitiesAsync(ct);
            return Results.Ok(facilities);
        });

        // Get all organisation types
        group.MapGet("/organisation-types", async (
            IReferenceDataRepository repository,
            CancellationToken ct) =>
        {
            var orgTypes = await repository.GetOrganisationTypesAsync(ct);
            return Results.Ok(orgTypes);
        });

        // Get bank holidays (cached from GOV.UK API)
        group.MapGet("/bank-holidays", async (CancellationToken ct) =>
        {
            // TODO: Implement GOV.UK API integration with caching
            // For now, return empty list
            return Results.Ok(new { EnglandAndWales = new { Events = new List<object>() } });
        });
    }
}
