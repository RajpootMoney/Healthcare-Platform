using System.Linq.Expressions;

namespace Healthcare.Domain.Common;

/// <summary>
/// Generic repository interface following Repository pattern.
/// 
/// Repository Pattern (DDD):
/// - Abstracts data access logic
/// - Provides collection-like interface for aggregates
/// - Only works with aggregate roots
/// 
/// SOLID Principles:
/// - Interface Segregation: Defines only repository operations
/// - Dependency Inversion: Domain depends on abstraction, not implementation
/// </summary>
/// <typeparam name="T">Aggregate root type</typeparam>
public interface IRepository<T> where T : AggregateRoot
{
    /// <summary>
    /// Gets an aggregate by its ID.
    /// </summary>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all aggregates.
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds aggregates matching a predicate.
    /// </summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new aggregate to the repository.
    /// </summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing aggregate.
    /// </summary>
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes an aggregate from the repository.
    /// </summary>
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if an aggregate exists by ID.
    /// </summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

