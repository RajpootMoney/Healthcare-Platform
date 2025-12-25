using Healthcare.Domain.Common.Events;

namespace Healthcare.Domain.Common;

/// <summary>
/// Base class for Aggregate Roots in DDD.
/// 
/// Aggregate Roots are the entry points to aggregates.
/// They maintain consistency boundaries and handle domain events.
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages aggregate consistency and domain events
/// - Open/Closed: Can be extended by derived aggregate roots
/// 
/// DDD Pattern: Aggregate Root - the single entry point to an aggregate
/// Only aggregate roots can be loaded from repositories.
/// </summary>
public abstract class AggregateRoot : Entity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Domain events raised by this aggregate root.
    /// Domain events represent something important that happened in the domain.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected AggregateRoot() : base()
    {
    }

    protected AggregateRoot(Guid id) : base(id)
    {
    }

    /// <summary>
    /// Adds a domain event to the collection.
    /// Domain events are raised when important business logic occurs.
    /// 
    /// DDD Pattern: Domain Events - represent something that happened in the domain
    /// </summary>
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Clears all domain events.
    /// Called after events are published to prevent duplicate processing.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

