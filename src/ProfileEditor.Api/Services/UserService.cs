using ProfileEditor.Api.Data;
using ProfileEditor.Contracts.Models;

namespace ProfileEditor.Api.Services;

/// <summary>
/// User service implementation
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IOrganisationRepository _organisationRepository;

    public UserService(IUserRepository repository, IOrganisationRepository organisationRepository)
    {
        _repository = repository;
        _organisationRepository = organisationRepository;
    }

    public async Task<User?> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _repository.GetAsync(userId, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _repository.GetByEmailAsync(email, cancellationToken);
    }

    public async Task<User> CreateOrUpdateUserAsync(
        string objectId, 
        string email, 
        string displayName, 
        string idp, 
        CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetAsync(objectId, cancellationToken);
        
        if (existing != null)
        {
            var updated = existing with
            {
                DisplayName = displayName,
                LastLogin = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            return await _repository.UpdateAsync(updated, cancellationToken);
        }

        var user = new User
        {
            Id = objectId,
            UserId = objectId,
            Email = email,
            DisplayName = displayName,
            IdentityProvider = idp,
            AccountClassification = idp == "local" ? AccountClassification.Local : AccountClassification.NhsMail,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            LastLogin = DateTime.UtcNow
        };

        return await _repository.CreateAsync(user, cancellationToken);
    }

    public async Task<User> AssignUserToOrganisationAsync(
        string odsCode, 
        string email, 
        UserRole role, 
        string assignedBy, 
        CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByEmailAsync(email, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException($"User with email {email} not found");
        }

        var org = await _organisationRepository.GetAsync(odsCode, cancellationToken);
        if (org == null)
        {
            throw new InvalidOperationException($"Organisation {odsCode} not found");
        }

        var assignment = new OrganisationAssignment
        {
            OdsCode = odsCode,
            OrganisationName = org.OrganisationName,
            Role = role,
            Inherited = false,
            InheritedFromOdsCode = null,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = assignedBy
        };

        var assignments = user.OrganisationAssignments.ToList();
        assignments.Add(assignment);

        var updated = user with
        {
            OrganisationAssignments = assignments,
            UpdatedAt = DateTime.UtcNow
        };

        return await _repository.UpdateAsync(updated, cancellationToken);
    }

    public async Task<User> UpdateUserRoleAsync(
        string userId, 
        string odsCode, 
        UserRole newRole, 
        CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetAsync(userId, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException($"User {userId} not found");
        }

        var assignments = user.OrganisationAssignments.ToList();
        var assignmentIndex = assignments.FindIndex(a => a.OdsCode == odsCode);
        
        if (assignmentIndex == -1)
        {
            throw new InvalidOperationException($"User {userId} not assigned to organisation {odsCode}");
        }

        assignments[assignmentIndex] = assignments[assignmentIndex] with { Role = newRole };

        var updated = user with
        {
            OrganisationAssignments = assignments,
            UpdatedAt = DateTime.UtcNow
        };

        return await _repository.UpdateAsync(updated, cancellationToken);
    }

    public async Task<User> RemoveUserFromOrganisationAsync(
        string userId, 
        string odsCode, 
        CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetAsync(userId, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException($"User {userId} not found");
        }

        var assignments = user.OrganisationAssignments
            .Where(a => a.OdsCode != odsCode)
            .ToList();

        var updated = user with
        {
            OrganisationAssignments = assignments,
            UpdatedAt = DateTime.UtcNow
        };

        return await _repository.UpdateAsync(updated, cancellationToken);
    }
}
