using Healthcare.Domain.Common;
using Healthcare.Domain.LabContext.Entities;

namespace Healthcare.Domain.LabContext.Repositories;

/// <summary>
/// Repository interface for LabOrder aggregate root.
/// 
/// DDD Pattern: Repository
/// SOLID: Dependency Inversion
/// </summary>
public interface ILabOrderRepository : IRepository<LabOrder>
{
    Task<IEnumerable<LabOrder>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<LabOrder?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<LabOrder>> GetPendingOrdersAsync(CancellationToken cancellationToken = default);
}

