namespace Healthcare.Infrastructure.Persistence.UnitOfWork;

/// <summary>
/// Unit of Work pattern interface.
/// 
/// DDD Pattern: Unit of Work
/// - Ensures transactional consistency
/// - Groups multiple repository operations into a single transaction
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages database transactions
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Saves all changes made in this unit of work.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a new transaction.
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

