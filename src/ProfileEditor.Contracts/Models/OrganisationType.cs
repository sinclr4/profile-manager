namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Organisation type classification
/// </summary>
public class OrganisationType
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? SubType { get; init; }
}

/// <summary>
/// Organisation type identifiers
/// </summary>
public static class OrganisationTypes
{
    public const string GPPractice = "GPB";
    public const string Dentist = "DEN";
    public const string Pharmacy = "PHA";
    public const string Hospital = "HOS";
    public const string Trust = "TRU";
    public const string Optician = "OPT";
    public const string Clinic = "CLI";
    public const string VaccinationCentre = "VAC";
    public const string IndependentTrust = "IND";
    public const string SocialCare = "SCL";
    public const string GDOS = "GDOS";
}

/// <summary>
/// Pharmacy sub-types
/// </summary>
public static class PharmacySubTypes
{
    public const string Community = "Community";
    public const string DistanceSelling = "DistanceSelling";
}

/// <summary>
/// Trust sub-types
/// </summary>
public static class TrustSubTypes
{
    public const string AcuteTrust = "Acute Trust";
    public const string HealthAndCareTrust = "HealthAndCare Trust";
    public const string MentalHealthTrust = "MentalHealth Trust";
}
