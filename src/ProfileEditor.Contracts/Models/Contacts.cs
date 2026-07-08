namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Primary contact details
/// </summary>
public record PrimaryContact
{
    public string? Telephone { get; init; }
    public string? Email { get; init; }
    public string? Website { get; init; }
    public string? Fax { get; init; }
}

/// <summary>
/// Contact details container (supports multiple contact types)
/// </summary>
public record Contacts
{
    /// <summary>
    /// Primary contact (all org types)
    /// </summary>
    public PrimaryContact? Primary { get; init; }
    
    /// <summary>
    /// PALS contact (HOS only)
    /// </summary>
    public PrimaryContact? Pals { get; init; }
    
    /// <summary>
    /// Outpatient appointments contact (TRU Acute only)
    /// </summary>
    public PrimaryContact? OutpatientAppointments { get; init; }
    
    /// <summary>
    /// Trust services contact (TRU Acute, HealthAndCare, MentalHealth)
    /// </summary>
    public PrimaryContact? TrustServices { get; init; }
}

/// <summary>
/// GeoJSON Point for location data
/// </summary>
public record GeoJsonPoint
{
    public string Type { get; init; } = "Point";
    
    /// <summary>
    /// [longitude, latitude]
    /// </summary>
    public required double[] Coordinates { get; init; }
}

/// <summary>
/// Organisation address
/// </summary>
public record Address
{
    public string? Line1 { get; init; }
    public string? Line2 { get; init; }
    public string? Line3 { get; init; }
    public string? City { get; init; }
    public string? County { get; init; }
    public required string Postcode { get; init; }
    
    /// <summary>
    /// GeoJSON point for geo-queries
    /// </summary>
    public GeoJsonPoint? Location { get; init; }
}
