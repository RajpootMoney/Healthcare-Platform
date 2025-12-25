namespace Healthcare.Domain.Common;

/// <summary>
/// Base entity class following DDD principles.
/// All domain entities inherit from this base class.
/// 
/// SOLID Principles:
/// - Single Responsibility: This class is responsible only for providing base entity functionality
/// - Open/Closed: Can be extended by derived entities without modification
/// 
/// DDD Pattern: Entity - objects with unique identity
/// </summary>
public abstract class Entity
{
    /// <summary>
    /// Unique identifier for the entity.
    /// In DDD, entities are identified by their ID, not by their attributes.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Timestamp when the entity was created.
    /// Used for audit purposes.
    /// </summary>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>
    /// Timestamp when the entity was last updated.
    /// Used for audit purposes.
    /// </summary>
    public DateTime? UpdatedAt { get; protected set; }

    protected Entity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    protected Entity(Guid id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the entity as updated.
    /// This method encapsulates the update logic (Encapsulation principle).
    /// </summary>
    public void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Equality comparison based on entity ID.
    /// In DDD, two entities are equal if they have the same ID.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not Entity other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}

