using Microsoft.AspNetCore.Mvc;
using ProfileEditor.Api.Services;
using ProfileEditor.Contracts.Dtos;
using System.Security.Claims;

namespace ProfileEditor.Api.Endpoints;

/// <summary>
/// Organisation API endpoints
/// </summary>
public static class OrganisationEndpoints
{
    public static void MapOrganisationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/organisations")
            .WithTags("Organisations")
            .RequireAuthorization();

        // List user's organisations
        group.MapGet("/", async (
            ClaimsPrincipal user,
            IOrganisationService service,
            CancellationToken ct) =>
        {
            var userId = user.FindFirst("oid")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Results.Unauthorized();
            }

            var organisations = await service.ListUserOrganisationsAsync(userId, ct);
            return Results.Ok(new PaginatedResponse<OrganisationSummary>
            {
                Items = organisations,
                ContinuationToken = null,
                TotalCount = organisations.Count
            });
        });

        // Get organisation profile
        group.MapGet("/{odsCode}", async (
            string odsCode,
            IOrganisationService service,
            CancellationToken ct) =>
        {
            var profile = await service.GetAsync(odsCode, ct);
            return profile != null ? Results.Ok(profile) : Results.NotFound();
        });

        // Get dashboard state
        group.MapGet("/{odsCode}/dashboard", async (
            string odsCode,
            IOrganisationService service,
            CancellationToken ct) =>
        {
            var profile = await service.GetAsync(odsCode, ct);
            if (profile == null)
            {
                return Results.NotFound();
            }

            var dashboard = await service.GetDashboardStateAsync(odsCode, profile.OrganisationType, ct);
            return Results.Ok(dashboard);
        });

        // Update primary contacts
        group.MapPut("/{odsCode}/contacts/{contactType}", async (
            string odsCode,
            string contactType,
            [FromBody] UpdateContactsRequest request,
            IOrganisationService service,
            CancellationToken ct) =>
        {
            try
            {
                var updated = await service.UpdateContactsAsync(odsCode, contactType, request, ct);
                return Results.Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new ProblemDetails
                {
                    Type = "https://profiles.nhs.uk/errors/not-found",
                    Title = "Not Found",
                    Status = 404,
                    Detail = ex.Message
                });
            }
        });

        // Update standard opening times
        group.MapPut("/{odsCode}/opening-times/standard-hours", async (
            string odsCode,
            [FromBody] UpdateOpeningTimesRequest request,
            IOrganisationService service,
            CancellationToken ct) =>
        {
            try
            {
                var updated = await service.UpdateOpeningTimesAsync(odsCode, request.Hours, "standard", ct);
                return Results.Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new ProblemDetails
                {
                    Type = "https://profiles.nhs.uk/errors/not-found",
                    Title = "Not Found",
                    Status = 404,
                    Detail = ex.Message
                });
            }
        });

        // Update GP surgery hours
        group.MapPut("/{odsCode}/opening-times/gp-surgery-hours", async (
            string odsCode,
            [FromBody] UpdateOpeningTimesRequest request,
            IOrganisationService service,
            CancellationToken ct) =>
        {
            try
            {
                var updated = await service.UpdateOpeningTimesAsync(odsCode, request.Hours, "gp-surgery", ct);
                return Results.Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new ProblemDetails
                {
                    Type = "https://profiles.nhs.uk/errors/not-found",
                    Title = "Not Found",
                    Status = 404,
                    Detail = ex.Message
                });
            }
        });
    }
}
