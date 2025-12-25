using Healthcare.Domain.IdentityContext.Entities;
using Healthcare.Domain.IdentityContext.Repositories;
using Healthcare.Domain.IdentityContext.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for User aggregate root.
///
/// DDD Pattern: Repository Implementation
/// SOLID: Dependency Inversion
/// </summary>
public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context)
        : base(context) { }

    public async Task<User?> GetByEmailAsync(
        Email email,
        CancellationToken cancellationToken = default
    )
    {
        return await _dbSet
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(
        Email email,
        CancellationToken cancellationToken = default
    )
    {
        return await _dbSet.AnyAsync(u => u.Email.Value == email.Value, cancellationToken);
    }

    public async Task<IEnumerable<User>> GetByRoleAsync(
        Role role,
        CancellationToken cancellationToken = default
    )
    {
        return await _dbSet.Where(u => u.Role == role.Name).ToListAsync(cancellationToken);
    }
}
