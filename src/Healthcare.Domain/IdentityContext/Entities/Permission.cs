using Healthcare.Domain.Common;

namespace Healthcare.Domain.IdentityContext.Entities;

/// <summary>
/// Permission entity in IdentityContext.
/// 
/// DDD Pattern: Entity
/// - Represents a permission in the RBAC system
/// - Fine-grained access control
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages permission information
/// </summary>
public class Permission : Entity
{
    /// <summary>
    /// Permission name (e.g., "Patients.Read", "Appointments.Create").
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Permission description.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    private Permission() : base() { }

    public Permission(string name, string description) : base()
    {
        Name = name;
        Description = description;
    }
}

