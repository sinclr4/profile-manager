using ProfileEditor.Api.Data;
using ProfileEditor.Contracts.Models;
using ProfileEditor.Contracts.Dtos;

namespace ProfileEditor.Api.Services;

/// <summary>
/// Organisation service implementation
/// </summary>
public class OrganisationService : IOrganisationService
{
    private readonly IOrganisationRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly IFeatureService _featureService;

    public OrganisationService(
        IOrganisationRepository repository, 
        IUserRepository userRepository,
        IFeatureService featureService)
    {
        _repository = repository;
        _userRepository = userRepository;
        _featureService = featureService;
    }

    public async Task<OrganisationProfile?> GetAsync(string odsCode, CancellationToken cancellationToken = default)
    {
        return await _repository.GetAsync(odsCode, cancellationToken);
    }

    public async Task<List<OrganisationSummary>> ListUserOrganisationsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetAsync(userId, cancellationToken);
        if (user == null)
        {
            return [];
        }

        var odsCodes = user.OrganisationAssignments.Select(a => a.OdsCode).ToList();
        var profiles = await _repository.ListAsync(odsCodes, cancellationToken);

        return profiles.Select(p => new OrganisationSummary
        {
            OdsCode = p.OdsCode,
            OrganisationName = p.OrganisationName,
            OrganisationType = p.OrganisationType.Name,
            Status = p.Status,
            City = p.Address.City,
            Postcode = p.Address.Postcode
        }).ToList();
    }

    public async Task<DashboardStateResponse> GetDashboardStateAsync(
        string odsCode, 
        OrganisationType orgType, 
        CancellationToken cancellationToken = default)
    {
        var profile = await _repository.GetAsync(odsCode, cancellationToken);
        if (profile == null)
        {
            throw new InvalidOperationException($"Organisation {odsCode} not found");
        }

        var features = await _featureService.GetFeaturesForOrganisationAsync(
            orgType, 
            profile.Country, 
            cancellationToken);

        return new DashboardStateResponse
        {
            OdsCode = profile.OdsCode,
            OrganisationName = profile.OrganisationName,
            OrganisationType = profile.OrganisationType.Name,
            Features = features,
            LastUpdated = profile.LastUpdatedDates
        };
    }

    public async Task<OrganisationProfile> UpdateOpeningTimesAsync(
        string odsCode, 
        List<DayOpeningHours> hours, 
        string section, 
        CancellationToken cancellationToken = default)
    {
        var profile = await _repository.GetAsync(odsCode, cancellationToken);
        if (profile == null)
        {
            throw new InvalidOperationException($"Organisation {odsCode} not found");
        }

        // Create updated profile with new opening times
        var updatedProfile = profile with
        {
            OpeningTimes = section switch
            {
                "standard" => profile.OpeningTimes with { StandardWeeklyHours = hours },
                "gp-surgery" => profile.OpeningTimes with { GpSurgeryHours = hours },
                _ => profile.OpeningTimes
            },
            UpdatedAt = DateTime.UtcNow
        };

        return await _repository.UpdateAsync(updatedProfile, cancellationToken);
    }

    public async Task<OrganisationProfile> UpdateContactsAsync(
        string odsCode, 
        string contactType, 
        UpdateContactsRequest request, 
        CancellationToken cancellationToken = default)
    {
        var profile = await _repository.GetAsync(odsCode, cancellationToken);
        if (profile == null)
        {
            throw new InvalidOperationException($"Organisation {odsCode} not found");
        }

        var newContact = new PrimaryContact
        {
            Telephone = request.Telephone,
            Email = request.Email,
            Website = request.Website,
            Fax = request.Fax
        };

        var updatedContacts = contactType.ToLowerInvariant() switch
        {
            "primary" => profile.Contacts with { Primary = newContact },
            "pals" => profile.Contacts with { Pals = newContact },
            "outpatientappointments" => profile.Contacts with { OutpatientAppointments = newContact },
            "trustservices" => profile.Contacts with { TrustServices = newContact },
            _ => profile.Contacts
        };

        var updatedProfile = profile with
        {
            Contacts = updatedContacts,
            UpdatedAt = DateTime.UtcNow
        };

        return await _repository.UpdateAsync(updatedProfile, cancellationToken);
    }
}
