namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Organisation profile document (Cosmos DB)
/// Partition key: odsCode
/// </summary>
public record OrganisationProfile
{
    // ── Identity & Classification ──
    public required string Id { get; init; }
    public required string OdsCode { get; init; }
    public required string OrganisationName { get; init; }
    public required OrganisationType OrganisationType { get; init; }
    
    /// <summary>
    /// Visible | Hidden | Closed
    /// </summary>
    public required string Status { get; init; }
    
    public bool IsForSyndication { get; init; }
    
    /// <summary>
    /// England | Wales | IOM | NI
    /// </summary>
    public string? Country { get; init; }
    
    public int? PimsOrganisationId { get; init; }

    // ── Address & Geolocation ──
    public required Address Address { get; init; }

    // ── Contacts ──
    public Contacts Contacts { get; init; } = new();

    // ── Opening Times ──
    public OpeningTimes OpeningTimes { get; init; } = new();

    // ── Services ──
    public Services Services { get; init; } = new();

    // ── Clinics ──
    public List<Clinic> Clinics { get; init; } = [];

    // ── Facilities ──
    public List<Facility> Facilities { get; init; } = [];

    // ── Accepting Patients ──
    public AcceptingPatients? AcceptingPatients { get; init; }

    // ── GP Registration (GPB only) ──
    public GpRegistration? GpRegistration { get; init; }

    // ── Organisational Relationships ──
    public ParentOrganisation? ParentOrganisation { get; init; }
    public List<string> Aliases { get; init; } = [];

    // ── External References ──
    public ExternalReferences ExternalReferences { get; init; } = new();

    // ── GSD / Metrics (preserved as-is) ──
    public object? Gsd { get; init; }
    public List<object> Metrics { get; init; } = [];

    // ── Metadata ──
    public LastUpdatedDates LastUpdatedDates { get; init; } = new();
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    
    /// <summary>
    /// Cosmos DB ETag for optimistic concurrency
    /// </summary>
    public string? ETag { get; init; }
}

/// <summary>
/// Organisation status values
/// </summary>
public static class OrganisationStatus
{
    public const string Visible = "Visible";
    public const string Hidden = "Hidden";
    public const string Closed = "Closed";
}

/// <summary>
/// Country values
/// </summary>
public static class Countries
{
    public const string England = "England";
    public const string Wales = "Wales";
    public const string IsleOfMan = "IOM";
    public const string NorthernIreland = "NI";
}
