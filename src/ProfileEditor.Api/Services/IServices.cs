using ProfileEditor.Contracts.Models;
using ProfileEditor.Contracts.Dtos;

namespace ProfileEditor.Api.Services;

/// <summary>
/// Organisation service interface
/// </summary>
public interface IOrganisationService
{
    Task<OrganisationProfile?> GetAsync(string odsCode, CancellationToken cancellationToken = default);
    Task<List<OrganisationSummary>> ListUserOrganisationsAsync(string userId, CancellationToken cancellationToken = default);
    Task<DashboardStateResponse> GetDashboardStateAsync(string odsCode, OrganisationType orgType, CancellationToken cancellationToken = default);
    Task<OrganisationProfile> UpdateOpeningTimesAsync(string odsCode, List<DayOpeningHours> hours, string section, CancellationToken cancellationToken = default);
    Task<OrganisationProfile> UpdateContactsAsync(string odsCode, string contactType, UpdateContactsRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// User service interface
/// </summary>
public interface IUserService
{
    Task<User?> GetAsync(string userId, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User> CreateOrUpdateUserAsync(string objectId, string email, string displayName, string idp, CancellationToken cancellationToken = default);
    Task<User> AssignUserToOrganisationAsync(string odsCode, string email, UserRole role, string assignedBy, CancellationToken cancellationToken = default);
    Task<User> UpdateUserRoleAsync(string userId, string odsCode, UserRole newRole, CancellationToken cancellationToken = default);
    Task<User> RemoveUserFromOrganisationAsync(string userId, string odsCode, CancellationToken cancellationToken = default);
}

/// <summary>
/// Feature flag service interface
/// </summary>
public interface IFeatureService
{
    Task<bool> IsFeatureEnabledAsync(string featureName, string orgTypeId, string? subType, string? country, CancellationToken cancellationToken = default);
    Task<Dictionary<string, FeatureCard>> GetFeaturesForOrganisationAsync(OrganisationType orgType, string? country, CancellationToken cancellationToken = default);
}
