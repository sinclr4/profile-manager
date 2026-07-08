namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Dentist accepting patients category
/// </summary>
public class DentistAcceptingCategory
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    
    /// <summary>
    /// "Yes" | "No"
    /// </summary>
    public required string Accepting { get; init; }
}

/// <summary>
/// Dentist category IDs
/// </summary>
public static class DentistCategories
{
    public const int Adults = 1;
    public const int FreeExemptCare = 2;
    public const int Children = 3;
    public const int UrgentDentalCare = 4;
    public const int ReferralOnly = 5;
}

/// <summary>
/// Accepting patients status
/// </summary>
public class AcceptingPatients
{
    /// <summary>
    /// GP accepting patients (GPB only): "Yes" | "No" | null
    /// </summary>
    public string? Gp { get; init; }
    
    /// <summary>
    /// Dentist accepting patients categories (DEN only)
    /// </summary>
    public List<DentistAcceptingCategory>? Dentist { get; init; }
    
    public DateTime? LastUpdated { get; init; }
}

/// <summary>
/// GP Registration details (GPB only)
/// </summary>
public class GpRegistration
{
    public bool IsEpsEnabled { get; init; }
    
    /// <summary>
    /// Catchment area boundary data (GeoJSON or custom format)
    /// </summary>
    public object? CatchmentArea { get; init; }
    
    public DateTime? LastUpdated { get; init; }
}

/// <summary>
/// Parent organisation reference
/// </summary>
public class ParentOrganisation
{
    public required string OdsCode { get; init; }
    public required string Name { get; init; }
}

/// <summary>
/// External organisation references
/// </summary>
public class ExternalReferences
{
    public List<string> Ccg { get; init; } = [];
    public List<string> Trusts { get; init; } = [];
    public List<string> CcgLocalAuthority { get; init; } = [];
    public List<string> RelatedIaptCcgs { get; init; } = [];
}

/// <summary>
/// Last updated dates for each profile section
/// </summary>
public class LastUpdatedDates
{
    public DateTime? OpeningTimes { get; init; }
    public DateTime? BankHolidayOpeningTimes { get; init; }
    public DateTime? TemporaryChangesOpeningTimes { get; init; }
    public DateTime? DentistsAcceptingPatients { get; init; }
    public DateTime? Facilities { get; init; }
    public DateTime? Services { get; init; }
    public DateTime? ContactDetails { get; init; }
    public DateTime? AcceptingPatients { get; init; }
    public DateTime? GpRegistration { get; init; }
    public DateTime? ServiceLevelOpeningTimes { get; init; }
    public DateTime? OutpatientAppointments { get; init; }
    public DateTime? TrustServices { get; init; }
}
