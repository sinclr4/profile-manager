namespace ProfileEditor.Contracts.Dtos;

/// <summary>
/// Paginated response wrapper
/// </summary>
public class PaginatedResponse<T>
{
    public required List<T> Items { get; init; }
    public string? ContinuationToken { get; init; }
    public int? TotalCount { get; init; }
}

/// <summary>
/// Update contacts request
/// </summary>
public class UpdateContactsRequest
{
    public string? Telephone { get; init; }
    public string? Email { get; init; }
    public string? Website { get; init; }
    public string? Fax { get; init; }
}

/// <summary>
/// Update opening times request
/// </summary>
public class UpdateOpeningTimesRequest
{
    public required List<Models.DayOpeningHours> Hours { get; init; }
}

/// <summary>
/// Update bank holidays request
/// </summary>
public class UpdateBankHolidaysRequest
{
    public required List<Models.BankHolidayOverride> Overrides { get; init; }
}

/// <summary>
/// Update temporary changes request
/// </summary>
public class UpdateTemporaryChangesRequest
{
    public required List<Models.TemporaryChange> Changes { get; init; }
}

/// <summary>
/// Update published services request
/// </summary>
public class UpdatePublishedServicesRequest
{
    public required List<Models.PublishedService> Services { get; init; }
}

/// <summary>
/// Update facilities request
/// </summary>
public class UpdateFacilitiesRequest
{
    public required List<Models.Facility> Facilities { get; init; }
}

/// <summary>
/// Create clinic request
/// </summary>
public class CreateClinicRequest
{
    public required string Name { get; init; }
    public required Models.CohortType CohortType { get; init; }
    public required List<Models.ServiceReference> Services { get; init; }
    public required string ValidFrom { get; init; }
    public required string ValidTo { get; init; }
    public required List<Models.DayOpeningHours> WeeklySchedule { get; init; }
    public Models.AgeRange? AgeRange { get; init; }
}

/// <summary>
/// Update clinic request
/// </summary>
public class UpdateClinicRequest : CreateClinicRequest
{
}

/// <summary>
/// Assign user to organisation request
/// </summary>
public class AssignUserRequest
{
    public required string Email { get; init; }
    public required Models.UserRole Role { get; init; }
}

/// <summary>
/// Update user role request
/// </summary>
public class UpdateUserRoleRequest
{
    public required Models.UserRole Role { get; init; }
}

/// <summary>
/// Organisation summary for list views
/// </summary>
public class OrganisationSummary
{
    public required string OdsCode { get; init; }
    public required string OrganisationName { get; init; }
    public required string OrganisationType { get; init; }
    public required string Status { get; init; }
    public string? City { get; init; }
    public string? Postcode { get; init; }
}

/// <summary>
/// Dashboard state response
/// </summary>
public class DashboardStateResponse
{
    public required string OdsCode { get; init; }
    public required string OrganisationName { get; init; }
    public required string OrganisationType { get; init; }
    public required Dictionary<string, FeatureCard> Features { get; init; }
    public required Models.LastUpdatedDates LastUpdated { get; init; }
}

/// <summary>
/// Feature card for dashboard
/// </summary>
public class FeatureCard
{
    public required string Name { get; init; }
    public required bool Enabled { get; init; }
    public string? DisabledReason { get; init; }
    public required string Status { get; init; }
    public DateTime? LastUpdated { get; init; }
}
