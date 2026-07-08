namespace ProfileEditor.Contracts.Models;

/// <summary>
/// User role enumeration
/// </summary>
public enum UserRole
{
    Editor = 1,
    CommentResponder = 2,
    ProfileManager = 3,
    ServiceDesk = 4,
    DataManagerEditor = 5,
    DataManagerViewer = 6,
    SuperUser = 7
}

/// <summary>
/// Organisation assignment for a user
/// </summary>
public record OrganisationAssignment
{
    public required string OdsCode { get; init; }
    public required string OrganisationName { get; init; }
    public required UserRole Role { get; init; }
    public bool Inherited { get; init; }
    public string? InheritedFromOdsCode { get; init; }
    public DateTime AssignedAt { get; init; }
    public required string AssignedBy { get; init; }
}

/// <summary>
/// Account classification
/// </summary>
public enum AccountClassification
{
    NhsMail,
    NhsMailMigrated,
    Local,
    LocalMigrated
}

/// <summary>
/// User document (Cosmos DB)
/// Partition key: userId
/// </summary>
public record User
{
    public required string Id { get; init; }
    public required string UserId { get; init; }
    public required string Email { get; init; }
    public required string DisplayName { get; init; }
    
    /// <summary>
    /// Identity provider (e.g., "NHSMailADFS", "local")
    /// </summary>
    public required string IdentityProvider { get; init; }
    
    public AccountClassification AccountClassification { get; init; }
    
    /// <summary>
    /// Organisation-level role assignments
    /// </summary>
    public List<OrganisationAssignment> OrganisationAssignments { get; init; } = [];
    
    /// <summary>
    /// Global roles (SuperUser, ServiceDesk, DataManager)
    /// </summary>
    public List<UserRole> GlobalRoles { get; init; } = [];
    
    public DateTime? LastLogin { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    
    public string? ETag { get; init; }
}

/// <summary>
/// Helper methods for role checks
/// </summary>
public static class UserRoleExtensions
{
    public static bool IsGlobalRole(this UserRole role) =>
        role is UserRole.SuperUser 
            or UserRole.ServiceDesk 
            or UserRole.DataManagerEditor 
            or UserRole.DataManagerViewer;
    
    public static bool CanManageUsers(this UserRole role) =>
        role is UserRole.ProfileManager 
            or UserRole.ServiceDesk 
            or UserRole.SuperUser;
    
    public static bool CanEditData(this UserRole role) =>
        role is UserRole.Editor 
            or UserRole.CommentResponder 
            or UserRole.ProfileManager 
            or UserRole.ServiceDesk 
            or UserRole.SuperUser;
}
