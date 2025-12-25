using Healthcare.Domain.Common;

namespace Healthcare.Domain.IdentityContext.Entities;

/// <summary>
/// Join entity for many-to-many relationship between User and Role.
/// 
/// DDD Pattern: Entity
/// - Represents the relationship between users and roles
/// </summary>
public class UserRole : Entity
{
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    public Guid RoleId { get; private set; }
    public Role Role { get; private set; } = null!;

    private UserRole() : base() { }

    public UserRole(User user, Role role) : base()
    {
        User = user;
        UserId = user.Id;
        Role = role;
        RoleId = role.Id;
    }
}

