using ProfileEditor.Contracts.Models;

namespace ProfileEditor.Api.Data;

/// <summary>
/// Repository interface for organisation profiles
/// </summary>
public interface IOrganisationRepository
{
    Task<OrganisationProfile?> GetAsync(string odsCode, CancellationToken cancellationToken = default);
    Task<List<OrganisationProfile>> ListAsync(List<string> odsCodes, CancellationToken cancellationToken = default);
    Task<OrganisationProfile> CreateAsync(OrganisationProfile profile, CancellationToken cancellationToken = default);
    Task<OrganisationProfile> UpdateAsync(OrganisationProfile profile, CancellationToken cancellationToken = default);
    Task DeleteAsync(string odsCode, CancellationToken cancellationToken = default);
    Task<List<OrganisationProfile>> SearchAsync(string query, CancellationToken cancellationToken = default);
}
