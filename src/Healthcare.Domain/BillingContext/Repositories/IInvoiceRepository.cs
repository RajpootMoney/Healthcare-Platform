using Healthcare.Domain.Common;
using Healthcare.Domain.BillingContext.Entities;

namespace Healthcare.Domain.BillingContext.Repositories;

/// <summary>
/// Repository interface for Invoice aggregate root.
/// 
/// DDD Pattern: Repository
/// SOLID: Dependency Inversion
/// </summary>
public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<IEnumerable<Invoice>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<Invoice>> GetOverdueInvoicesAsync(CancellationToken cancellationToken = default);
}

