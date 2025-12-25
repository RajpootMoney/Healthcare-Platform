namespace Healthcare.Domain.Common.Events;

/// <summary>
/// Marker interface for domain events.
/// 
/// Domain Events represent something important that happened in the domain.
/// They are used to trigger side effects in other bounded contexts or aggregates.
/// 
/// DDD Pattern: Domain Events
/// - Used for eventual consistency between aggregates
/// - Decouple aggregates from each other
/// - Enable event-driven architecture
/// 
/// Note: This interface will be adapted to MediatR INotification in the Application layer.
/// Domain layer remains pure and framework-independent.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// When the event occurred.
    /// </summary>
    DateTime OccurredOn { get; }
}

