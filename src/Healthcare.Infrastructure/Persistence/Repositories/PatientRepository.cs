using Healthcare.Domain.PatientContext.Entities;
using Healthcare.Domain.PatientContext.Repositories;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for Patient aggregate root.
/// 
/// DDD Pattern: Repository Implementation
/// SOLID: Dependency Inversion
/// </summary>
public class PatientRepository : BaseRepository<Patient>, IPatientRepository
{
    public PatientRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Patient?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.MedicalHistories)
            .Include(p => p.Allergies)
            .Include(p => p.Medications)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public async Task<IEnumerable<Patient>> SearchByNameAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.FirstName.Contains(searchTerm) || p.LastName.Contains(searchTerm))
            .ToListAsync(cancellationToken);
    }
}

