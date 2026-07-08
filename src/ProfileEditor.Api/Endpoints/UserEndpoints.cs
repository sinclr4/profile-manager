using Microsoft.AspNetCore.Mvc;
using ProfileEditor.Api.Services;
using ProfileEditor.Contracts.Dtos;
using System.Security.Claims;

namespace ProfileEditor.Api.Endpoints;

/// <summary>
/// User API endpoints
/// </summary>
public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        // Get current user profile
        group.MapGet("/me", async (
            ClaimsPrincipal user,
            IUserService service,
            CancellationToken ct) =>
        {
            var userId = user.FindFirst("oid")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Results.Unauthorized();
            }

            var profile = await service.GetAsync(userId, ct);
            if (profile == null)
            {
                // Create user on first sign-in
                var email = user.FindFirst("email")?.Value ?? user.FindFirst(ClaimTypes.Email)?.Value ?? "";
                var displayName = user.FindFirst("name")?.Value ?? user.FindFirst(ClaimTypes.Name)?.Value ?? "";
                var idp = user.FindFirst("idp")?.Value ?? "local";

                profile = await service.CreateOrUpdateUserAsync(userId, email, displayName, idp, ct);
            }

            return Results.Ok(profile);
        });

        // Get user's organisations
        group.MapGet("/me/organisations", async (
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
            return Results.Ok(organisations);
        });

        // Assign user to organisation
        group.MapPost("/{odsCode}/users", async (
            string odsCode,
            [FromBody] AssignUserRequest request,
            IUserService service,
            ClaimsPrincipal currentUser,
            CancellationToken ct) =>
        {
            try
            {
                var assignedBy = currentUser.FindFirst("email")?.Value ?? "system";
                var user = await service.AssignUserToOrganisationAsync(odsCode, request.Email, request.Role, assignedBy, ct);
                return Results.Ok(user);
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

        // Update user role
        group.MapPut("/{odsCode}/users/{userId}/role", async (
            string odsCode,
            string userId,
            [FromBody] UpdateUserRoleRequest request,
            IUserService service,
            CancellationToken ct) =>
        {
            try
            {
                var user = await service.UpdateUserRoleAsync(userId, odsCode, request.Role, ct);
                return Results.Ok(user);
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

        // Remove user from organisation
        group.MapDelete("/{odsCode}/users/{userId}", async (
            string odsCode,
            string userId,
            IUserService service,
            CancellationToken ct) =>
        {
            try
            {
                var user = await service.RemoveUserFromOrganisationAsync(userId, odsCode, ct);
                return Results.NoContent();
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
