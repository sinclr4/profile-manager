using ProfileEditor.Contracts.Models;
using ProfileEditor.Contracts.Dtos;

namespace ProfileEditor.Api.Services;

/// <summary>
/// Feature flag service implementation
/// </summary>
public class FeatureService : IFeatureService
{
    private readonly IConfiguration _configuration;

    public FeatureService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<bool> IsFeatureEnabledAsync(
        string featureName, 
        string orgTypeId, 
        string? subType, 
        string? country, 
        CancellationToken cancellationToken = default)
    {
        // For now, use a simple configuration-based approach
        // In production, this would query Azure App Configuration with OrgType filter
        var key = $"Features:{featureName}:{orgTypeId}";
        if (!string.IsNullOrEmpty(subType))
        {
            key += $":{subType}";
        }

        var enabled = _configuration.GetValue<bool>(key, GetDefaultFeatureState(featureName, orgTypeId, subType));
        return Task.FromResult(enabled);
    }

    public async Task<Dictionary<string, FeatureCard>> GetFeaturesForOrganisationAsync(
        OrganisationType orgType, 
        string? country, 
        CancellationToken cancellationToken = default)
    {
        var features = new Dictionary<string, FeatureCard>();

        // Core features (always enabled)
        features["ViewProfile"] = new FeatureCard
        {
            Name = "View Profile Dashboard",
            Enabled = true,
            Status = "Available",
            LastUpdated = DateTime.UtcNow
        };

        features["EditPrimaryContacts"] = new FeatureCard
        {
            Name = "Edit Primary Contacts",
            Enabled = true,
            Status = "Available",
            LastUpdated = DateTime.UtcNow
        };

        features["EditStandardOpeningTimes"] = new FeatureCard
        {
            Name = "Edit Standard Opening Times",
            Enabled = true,
            Status = "Available",
            LastUpdated = DateTime.UtcNow
        };

        // Hospital-specific features
        if (orgType.Id == OrganisationTypes.Hospital)
        {
            features["EditPalsContacts"] = new FeatureCard
            {
                Name = "Edit PALS Contacts",
                Enabled = true,
                Status = "Available",
                LastUpdated = DateTime.UtcNow
            };
        }

        // Trust-specific features
        if (orgType.Id == OrganisationTypes.Trust && orgType.SubType == TrustSubTypes.AcuteTrust)
        {
            features["EditOutpatientContacts"] = new FeatureCard
            {
                Name = "Edit Outpatient Contacts",
                Enabled = true,
                Status = "Available",
                LastUpdated = DateTime.UtcNow
            };
        }

        // GP-specific features
        if (orgType.Id == OrganisationTypes.GPPractice)
        {
            features["EditGpSurgeryHours"] = new FeatureCard
            {
                Name = "Edit GP Surgery Hours",
                Enabled = true,
                Status = "Available",
                LastUpdated = DateTime.UtcNow
            };

            features["GpAcceptingPatients"] = new FeatureCard
            {
                Name = "GP Accepting Patients",
                Enabled = true,
                Status = "Available",
                LastUpdated = DateTime.UtcNow
            };

            features["GpRegistration"] = new FeatureCard
            {
                Name = "GP Registration",
                Enabled = true,
                Status = "Available",
                LastUpdated = DateTime.UtcNow
            };
        }

        // Dentist-specific features
        if (orgType.Id == OrganisationTypes.Dentist)
        {
            features["DentistAcceptingPatients"] = new FeatureCard
            {
                Name = "Dentist Accepting Patients",
                Enabled = true,
                Status = "Available",
                LastUpdated = DateTime.UtcNow
            };
        }

        // Distance-selling pharmacy restrictions
        if (orgType.Id == OrganisationTypes.Pharmacy && orgType.SubType == PharmacySubTypes.DistanceSelling)
        {
            features["EditPublishedServices"] = new FeatureCard
            {
                Name = "Edit Published Services",
                Enabled = false,
                DisabledReason = "Not available for distance-selling pharmacies",
                Status = "Disabled",
                LastUpdated = null
            };
        }
        else
        {
            features["EditPublishedServices"] = new FeatureCard
            {
                Name = "Edit Published Services",
                Enabled = true,
                Status = "Available",
                LastUpdated = DateTime.UtcNow
            };
        }

        // Feature-flagged capabilities (UEC, clinics, service details)
        var uecEnabled = await IsFeatureEnabledAsync("EditUecServices", orgType.Id, orgType.SubType, country, cancellationToken);
        features["EditUecServices"] = new FeatureCard
        {
            Name = "Edit UEC Services",
            Enabled = uecEnabled,
            Status = uecEnabled ? "Available" : "Disabled",
            LastUpdated = uecEnabled ? DateTime.UtcNow : null
        };

        return features;
    }

    private bool GetDefaultFeatureState(string featureName, string orgTypeId, string? subType)
    {
        // Default feature matrix based on spec
        return (featureName, orgTypeId, subType) switch
        {
            ("EditPublishedServices", OrganisationTypes.Pharmacy, PharmacySubTypes.DistanceSelling) => false,
            ("EditUecServices", _, _) => false, // Feature flag controlled
            ("ManageClinics", OrganisationTypes.VaccinationCentre, _) => true,
            ("ManageClinics", _, _) => false, // Feature flag controlled
            _ => true
        };
    }
}
