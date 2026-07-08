namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Reference data type discriminator
/// </summary>
public static class ReferenceDataTypes
{
    public const string Service = "service";
    public const string Facility = "facility";
    public const string OrganisationType = "organisationType";
    public const string ServiceGroup = "serviceGroup";
}

/// <summary>
/// Service catalogue entry (reference data)
/// Partition key: "service"
/// </summary>
public class ServiceCatalogueEntry
{
    public required string Id { get; init; }
    public string Type { get; init; } = ReferenceDataTypes.Service;
    public required string Code { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public string? ServiceClass { get; init; }
    public string? ServiceType { get; init; }
    public string? GroupId { get; init; }
    public string? GroupName { get; init; }
    public string? CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public bool IsVisibleInAz { get; init; }
    public int SortOrder { get; init; }
}

/// <summary>
/// Facility catalogue entry (reference data)
/// Partition key: "facility"
/// </summary>
public class FacilityCatalogueEntry
{
    public required string Id { get; init; }
    public string Type { get; init; } = ReferenceDataTypes.Facility;
    public required int FacilityId { get; init; }
    public required string Name { get; init; }
    public required string GroupName { get; init; }
    public int SortOrder { get; init; }
    public List<string> ApplicableOrgTypes { get; init; } = [];
}

/// <summary>
/// Organisation type catalogue entry (reference data)
/// Partition key: "organisationType"
/// </summary>
public class OrganisationTypeCatalogueEntry
{
    public required string Id { get; init; }
    public string Type { get; init; } = ReferenceDataTypes.OrganisationType;
    public required string TypeId { get; init; }
    public required string Name { get; init; }
    public required string DisplayName { get; init; }
    public List<string> SubTypes { get; init; } = [];
    public bool IsDeleted { get; init; }
}

/// <summary>
/// Bank holiday from GOV.UK API
/// </summary>
public class BankHoliday
{
    public required string Date { get; init; }
    public required string Title { get; init; }
    public bool Bunting { get; init; }
}

/// <summary>
/// Bank holiday division (England and Wales, Scotland, Northern Ireland)
/// </summary>
public class BankHolidayDivision
{
    public required string Division { get; init; }
    public List<BankHoliday> Events { get; init; } = [];
}

/// <summary>
/// GOV.UK bank holidays response
/// </summary>
public class BankHolidaysResponse
{
    public BankHolidayDivision? EnglandAndWales { get; init; }
    public BankHolidayDivision? Scotland { get; init; }
    public BankHolidayDivision? NorthernIreland { get; init; }
}
