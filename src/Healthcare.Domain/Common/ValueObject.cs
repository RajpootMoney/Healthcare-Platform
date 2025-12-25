namespace Healthcare.Domain.Common;

/// <summary>
/// Base class for Value Objects in DDD.
/// 
/// Value Objects are immutable objects defined by their attributes, not identity.
/// They have no identity and are compared by value.
/// 
/// SOLID Principles:
/// - Single Responsibility: Handles value object equality comparison
/// - Open/Closed: Can be extended by derived value objects
/// 
/// DDD Pattern: Value Object - objects without identity, defined by attributes
/// Examples: Money, Address, Email, PhoneNumber
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// Gets the atomic values that define this value object.
    /// Used for equality comparison.
    /// </summary>
    protected abstract IEnumerable<object> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj == null || obj.GetType() != GetType())
            return false;

        var other = (ValueObject)obj;
        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Select(x => x?.GetHashCode() ?? 0)
            .Aggregate((x, y) => x ^ y);
    }

    public static bool operator ==(ValueObject? left, ValueObject? right)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    public static bool operator !=(ValueObject? left, ValueObject? right)
    {
        return !(left == right);
    }
}

