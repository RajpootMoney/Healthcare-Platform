using Healthcare.Domain.Common;
using Healthcare.Domain.ClinicianContext.Entities;

namespace Healthcare.Domain.ClinicianContext.Repositories;

/// <summary>
/// Repository interface for Doctor aggregate root.
/// 
/// DDD Pattern: Repository
/// SOLID: Dependency Inversion
/// </summary>
public interface IDoctorRepository : IRepository<Doctor>
{
    Task<Doctor?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specializationName, CancellationToken cancellationToken = default);
}

