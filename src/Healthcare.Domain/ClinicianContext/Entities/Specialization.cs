using Healthcare.Domain.Common;

namespace Healthcare.Domain.ClinicianContext.Entities;

/// <summary>
/// Specialization entity.
/// 
/// DDD Pattern: Entity
/// </summary>
public class Specialization : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private Specialization() : base() { }

    public Specialization(string name, string description) : base()
    {
        Name = name;
        Description = description;
    }
}

