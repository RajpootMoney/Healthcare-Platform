using Healthcare.Domain.Common;
using Healthcare.Domain.NotificationsContext.Entities;

namespace Healthcare.Domain.NotificationsContext.Repositories;

/// <summary>
/// Repository interface for Notification aggregate root.
/// 
/// DDD Pattern: Repository
/// SOLID: Dependency Inversion
/// </summary>
public interface INotificationRepository : IRepository<Notification>
{
    Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}

