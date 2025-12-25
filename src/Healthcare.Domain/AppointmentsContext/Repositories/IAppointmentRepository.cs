using Healthcare.Domain.Common;
using Healthcare.Domain.AppointmentsContext.Entities;
using Healthcare.Domain.AppointmentsContext.ValueObjects;

namespace Healthcare.Domain.AppointmentsContext.Repositories;

/// <summary>
/// Repository interface for Appointment aggregate root.
/// 
/// DDD Pattern: Repository
/// SOLID: Dependency Inversion
/// </summary>
public interface IAppointmentRepository : IRepository<Appointment>
{
    Task<IEnumerable<Appointment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status, CancellationToken cancellationToken = default);
    Task<bool> HasConflictingAppointmentAsync(Guid doctorId, DateTime startTime, DateTime endTime, Guid? excludeAppointmentId = null, CancellationToken cancellationToken = default);
}

