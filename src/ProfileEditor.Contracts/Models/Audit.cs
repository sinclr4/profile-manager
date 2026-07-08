namespace ProfileEditor.Contracts.Models;

/// <summary>
/// Change author details
/// </summary>
public class ChangedBy
{
    public required string UserId { get; init; }
    public required string Email { get; init; }
    public required string Role { get; init; }
}

/// <summary>
/// Audit entry (change feed target)
/// Partition key: odsCode
/// </summary>
public class AuditEntry
{
    public required string Id { get; init; }
    public required string OdsCode { get; init; }
    public required string EntityType { get; init; }
    
    /// <summary>
    /// Create | Update | Delete
    /// </summary>
    public required string ChangeType { get; init; }
    
    /// <summary>
    /// Dot-path to changed section (e.g., "OpeningTimes.StandardHours")
    /// </summary>
    public required string Section { get; init; }
    
    public required ChangedBy ChangedBy { get; init; }
    public DateTime Timestamp { get; init; }
    
    /// <summary>
    /// Snapshot of changed section before
    /// </summary>
    public object? PreviousValue { get; init; }
    
    /// <summary>
    /// Snapshot of changed section after
    /// </summary>
    public object? NewValue { get; init; }
    
    public required string CorrelationId { get; init; }
}

/// <summary>
/// Notification type
/// </summary>
public enum NotificationType
{
    DentistVerification
}

/// <summary>
/// Notification template type
/// </summary>
public enum TemplateType
{
    AboutToExpire,
    Expired,
    VeryOutOfDate
}

/// <summary>
/// Notification status
/// </summary>
public enum NotificationStatus
{
    Pending,
    Validated,
    Expired
}

/// <summary>
/// Notification document (verification tokens)
/// Partition key: odsCode
/// </summary>
public class Notification
{
    public required string Id { get; init; }
    public required string OdsCode { get; init; }
    public NotificationType Type { get; init; }
    public required string UserId { get; init; }
    public required string TokenId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime ExpiresAt { get; init; }
    public NotificationStatus Status { get; init; }
    public TemplateType TemplateType { get; init; }
    
    /// <summary>
    /// Cosmos TTL in seconds (7 days auto-cleanup)
    /// </summary>
    public int Ttl { get; init; } = 604800;
}
