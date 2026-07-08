namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Service treatment
/// </summary>
public class Treatment
{
    public required string Name { get; init; }
}

/// <summary>
/// Service-specific contact
/// </summary>
public class ServiceContact
{
    public required string Method { get; init; }
    public required string Value { get; init; }
    public string? Availability { get; init; }
}

/// <summary>
/// Key-value metadata for services
/// </summary>
public class KeyValueData
{
    public required string Key { get; init; }
    public required string Value { get; init; }
}

/// <summary>
/// Published service
/// </summary>
public class PublishedService
{
    /// <summary>
    /// Service code (validated against reference data)
    /// </summary>
    public required string Code { get; init; }
    
    /// <summary>
    /// Service name (denormalised from catalogue)
    /// </summary>
    public required string Name { get; init; }
    
    /// <summary>
    /// Organisation-specific description override
    /// </summary>
    public string? Description { get; init; }
    
    /// <summary>
    /// Treatments offered
    /// </summary>
    public List<Treatment> Treatments { get; init; } = [];
    
    /// <summary>
    /// Service-specific contacts
    /// </summary>
    public List<ServiceContact> Contacts { get; init; } = [];
    
    /// <summary>
    /// Flexible key-value metadata
    /// </summary>
    public List<KeyValueData> KeyValueData { get; init; } = [];
    
    /// <summary>
    /// When the service was added
    /// </summary>
    public DateTime AddedAt { get; init; }
}

/// <summary>
/// UEC service
/// </summary>
public class UecService
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public List<ServiceContact> Contacts { get; init; } = [];
    public DateTime AddedAt { get; init; }
}

/// <summary>
/// Services container
/// </summary>
public class Services
{
    public List<PublishedService> Published { get; init; } = [];
    public List<UecService> Uec { get; init; } = [];
    public DateTime? LastUpdated { get; init; }
}

/// <summary>
/// Facility
/// </summary>
public class Facility
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string GroupName { get; init; }
    
    /// <summary>
    /// "Yes" | "No" | "Don't know"
    /// </summary>
    public required string Value { get; init; }
}

/// <summary>
/// Facility values
/// </summary>
public static class FacilityValues
{
    public const string Yes = "Yes";
    public const string No = "No";
    public const string DontKnow = "Don't know";
}
