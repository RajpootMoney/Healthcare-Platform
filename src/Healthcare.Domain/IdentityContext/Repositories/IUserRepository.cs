using Healthcare.Domain.Common;
using Healthcare.Domain.IdentityContext.Entities;
using Healthcare.Domain.IdentityContext.ValueObjects;

namespace Healthcare.Domain.IdentityContext.Repositories;

/// <summary>
/// Repository interface for User aggregate root.
/// 
/// DDD Pattern: Repository
/// - Abstracts data access for User aggregate
/// - Only works with aggregate roots
/// 
/// SOLID Principles:
/// - Dependency Inversion: Domain depends on abstraction
/// - Interface Segregation: Specific interface for User operations
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>
    /// Finds a user by email address.
    /// </summary>
    Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if an email is already registered.
    /// </summary>
    Task<bool> EmailExistsAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets users by role.
    /// </summary>
    Task<IEnumerable<User>> GetByRoleAsync(Role role, CancellationToken cancellationToken = default);
}

