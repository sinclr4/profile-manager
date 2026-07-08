using ProfileEditor.Contracts.Models;

namespace ProfileEditor.Api.Data;

/// <summary>
/// Repository interface for users
/// </summary>
public interface IUserRepository
{
    Task<User?> GetAsync(string userId, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User> CreateAsync(User user, CancellationToken cancellationToken = default);
    Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task DeleteAsync(string userId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Repository interface for reference data
/// </summary>
public interface IReferenceDataRepository
{
    Task<List<ServiceCatalogueEntry>> GetServicesAsync(CancellationToken cancellationToken = default);
    Task<ServiceCatalogueEntry?> GetServiceAsync(string code, CancellationToken cancellationToken = default);
    Task<List<FacilityCatalogueEntry>> GetFacilitiesAsync(CancellationToken cancellationToken = default);
    Task<List<OrganisationTypeCatalogueEntry>> GetOrganisationTypesAsync(CancellationToken cancellationToken = default);
    Task<ServiceCatalogueEntry> CreateServiceAsync(ServiceCatalogueEntry service, CancellationToken cancellationToken = default);
    Task<ServiceCatalogueEntry> UpdateServiceAsync(ServiceCatalogueEntry service, CancellationToken cancellationToken = default);
    Task DeleteServiceAsync(string code, CancellationToken cancellationToken = default);
}
