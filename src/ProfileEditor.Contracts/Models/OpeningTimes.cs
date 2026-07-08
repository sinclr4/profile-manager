namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Time slot with opening and closing times
/// </summary>
public class TimeSlot
{
    /// <summary>
    /// Opening time in HH:mm format (24-hour)
    /// </summary>
    public required string Opens { get; init; }
    
    /// <summary>
    /// Closing time in HH:mm format (24-hour)
    /// </summary>
    public required string Closes { get; init; }
}

/// <summary>
/// Day of week opening times
/// </summary>
public class DayOpeningHours
{
    /// <summary>
    /// Day of week (Monday-Sunday)
    /// </summary>
    public required string DayOfWeek { get; init; }
    
    /// <summary>
    /// Whether the organisation is open on this day
    /// </summary>
    public required bool IsOpen { get; init; }
    
    /// <summary>
    /// Time slots for the day (can have multiple sessions)
    /// </summary>
    public List<TimeSlot> TimeSlots { get; init; } = [];
}

/// <summary>
/// Bank holiday override
/// </summary>
public class BankHolidayOverride
{
    /// <summary>
    /// Bank holiday date (ISO 8601)
    /// </summary>
    public required string Date { get; init; }
    
    /// <summary>
    /// Bank holiday name (from GOV.UK API)
    /// </summary>
    public required string Name { get; init; }
    
    /// <summary>
    /// Whether open on this bank holiday
    /// </summary>
    public required bool IsOpen { get; init; }
    
    /// <summary>
    /// Time slots if open
    /// </summary>
    public List<TimeSlot> TimeSlots { get; init; } = [];
}

/// <summary>
/// Temporary opening time change
/// </summary>
public class TemporaryChange
{
    /// <summary>
    /// Date of temporary change (ISO 8601)
    /// </summary>
    public required string Date { get; init; }
    
    /// <summary>
    /// Reason for change (optional)
    /// </summary>
    public string? Reason { get; init; }
    
    /// <summary>
    /// Whether open on this date
    /// </summary>
    public required bool IsOpen { get; init; }
    
    /// <summary>
    /// Time slots if open
    /// </summary>
    public List<TimeSlot> TimeSlots { get; init; } = [];
}

/// <summary>
/// Clinic cohort type
/// </summary>
public class CohortType
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}

/// <summary>
/// Age range specification
/// </summary>
public class AgeRange
{
    /// <summary>
    /// From age in days (~50 years = 18250 days)
    /// </summary>
    public required int FromAgeDays { get; init; }
    
    /// <summary>
    /// To age in days (null = no upper limit)
    /// </summary>
    public int? ToAgeDays { get; init; }
}

/// <summary>
/// Service-level opening times (clinics)
/// </summary>
public class Clinic
{
    /// <summary>
    /// Auto-increment clinic ID (per organisation)
    /// </summary>
    public required int ClinicId { get; init; }
    
    /// <summary>
    /// Clinic name
    /// </summary>
    public required string Name { get; init; }
    
    /// <summary>
    /// Target cohort
    /// </summary>
    public required CohortType CohortType { get; init; }
    
    /// <summary>
    /// Services offered at this clinic
    /// </summary>
    public List<ServiceReference> Services { get; init; } = [];
    
    /// <summary>
    /// Valid from date (ISO 8601)
    /// </summary>
    public required string ValidFrom { get; init; }
    
    /// <summary>
    /// Valid to date (ISO 8601)
    /// </summary>
    public required string ValidTo { get; init; }
    
    /// <summary>
    /// Weekly schedule (subset of days)
    /// </summary>
    public List<DayOpeningHours> WeeklySchedule { get; init; } = [];
    
    /// <summary>
    /// Age range restriction
    /// </summary>
    public AgeRange? AgeRange { get; init; }
    
    /// <summary>
    /// Last updated timestamp
    /// </summary>
    public DateTime LastUpdated { get; init; }
}

/// <summary>
/// Service reference (code and name)
/// </summary>
public class ServiceReference
{
    public required string Code { get; init; }
    public required string Name { get; init; }
}

/// <summary>
/// Container for all opening times
/// </summary>
public record OpeningTimes
{
    /// <summary>
    /// Standard weekly hours (all 7 days always present)
    /// </summary>
    public List<DayOpeningHours> StandardWeeklyHours { get; init; } = [];
    
    /// <summary>
    /// GP surgery hours (GPB only, all 7 days)
    /// </summary>
    public List<DayOpeningHours>? GpSurgeryHours { get; init; }
    
    /// <summary>
    /// Bank holiday overrides
    /// </summary>
    public List<BankHolidayOverride> BankHolidayOverrides { get; init; } = [];
    
    /// <summary>
    /// Temporary changes (ad-hoc date overrides)
    /// </summary>
    public List<TemporaryChange> TemporaryChanges { get; init; } = [];
    
    /// <summary>
    /// Last updated timestamps
    /// </summary>
    public OpeningTimesLastUpdated LastUpdated { get; init; } = new();
}

/// <summary>
/// Last updated timestamps for opening times sections
/// </summary>
public class OpeningTimesLastUpdated
{
    public DateTime? StandardHours { get; init; }
    public DateTime? BankHolidays { get; init; }
    public DateTime? TemporaryChanges { get; init; }
}
