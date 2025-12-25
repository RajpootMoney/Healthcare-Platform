using Healthcare.Domain.Common;
using Healthcare.Domain.PatientContext.Entities;

namespace Healthcare.Domain.PatientContext.Repositories;

/// <summary>
/// Repository interface for Patient aggregate root.
/// 
/// DDD Pattern: Repository
/// SOLID: Dependency Inversion
/// </summary>
public interface IPatientRepository : IRepository<Patient>
{
    /// <summary>
    /// Finds a patient by user ID.
    /// </summary>
    Task<Patient?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches patients by name.
    /// </summary>
    Task<IEnumerable<Patient>> SearchByNameAsync(string searchTerm, CancellationToken cancellationToken = default);
}

