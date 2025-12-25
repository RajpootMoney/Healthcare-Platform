using Healthcare.Domain.LabContext.Entities;
using Healthcare.Domain.LabContext.Repositories;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Persistence.Repositories;

public class LabOrderRepository : BaseRepository<LabOrder>, ILabOrderRepository
{
    public LabOrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<LabOrder>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(lo => lo.Tests)
            .Where(lo => lo.PatientId == patientId)
            .OrderByDescending(lo => lo.OrderDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<LabOrder?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(lo => lo.Tests)
            .FirstOrDefaultAsync(lo => lo.OrderNumber == orderNumber, cancellationToken);
    }

    public async Task<IEnumerable<LabOrder>> GetPendingOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(lo => lo.Tests)
            .Where(lo => lo.Status == Domain.LabContext.ValueObjects.LabOrderStatus.Pending ||
                        lo.Status == Domain.LabContext.ValueObjects.LabOrderStatus.Submitted)
            .ToListAsync(cancellationToken);
    }
}

