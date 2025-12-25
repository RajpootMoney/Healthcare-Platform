using Healthcare.Domain.Common;

namespace Healthcare.Domain.IdentityContext.Entities;

/// <summary>
/// Role entity in IdentityContext.
/// 
/// DDD Pattern: Entity (not aggregate root, part of User aggregate)
/// - Represents a role in the system
/// - Used for RBAC (Role-Based Access Control)
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages role information
/// </summary>
public class Role : Entity
{
    /// <summary>
    /// Role name (e.g., "Admin", "Doctor", "Patient").
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Role description.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Permissions associated with this role.
    /// </summary>
    public ICollection<Permission> Permissions { get; private set; } = new List<Permission>();

    private Role() : base() { }

    public Role(string name, string description) : base()
    {
        Name = name;
        Description = description;
    }

    /// <summary>
    /// Adds a permission to this role.
    /// </summary>
    public void AddPermission(Permission permission)
    {
        if (!Permissions.Contains(permission))
        {
            Permissions.Add(permission);
        }
    }

    /// <summary>
    /// Removes a permission from this role.
    /// </summary>
    public void RemovePermission(Permission permission)
    {
        Permissions.Remove(permission);
    }
}

