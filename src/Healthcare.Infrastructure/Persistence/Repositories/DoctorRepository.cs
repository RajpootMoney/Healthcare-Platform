using Healthcare.Domain.ClinicianContext.Entities;
using Healthcare.Domain.ClinicianContext.Repositories;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Persistence.Repositories;

public class DoctorRepository : BaseRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Doctor?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Specializations)
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);
    }

    public async Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specializationName, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Specializations)
            .Where(d => d.Specializations.Any(s => s.Name == specializationName))
            .ToListAsync(cancellationToken);
    }
}

