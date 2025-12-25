using Healthcare.Domain.AppointmentsContext.Entities;
using Healthcare.Domain.AppointmentsContext.Repositories;
using Healthcare.Domain.AppointmentsContext.ValueObjects;
using Healthcare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Persistence.Repositories;

public class AppointmentRepository : BaseRepository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.PatientId == patientId)
            .OrderBy(a => a.TimeSlot.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.DoctorId == doctorId)
            .OrderBy(a => a.TimeSlot.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.TimeSlot.StartTime >= startDate && a.TimeSlot.StartTime <= endDate)
            .OrderBy(a => a.TimeSlot.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasConflictingAppointmentAsync(
        Guid doctorId,
        DateTime startTime,
        DateTime endTime,
        Guid? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Where(a => a.DoctorId == doctorId &&
                       a.Status != AppointmentStatus.Cancelled &&
                       ((a.TimeSlot.StartTime <= startTime && a.TimeSlot.EndTime > startTime) ||
                        (a.TimeSlot.StartTime < endTime && a.TimeSlot.EndTime >= endTime) ||
                        (a.TimeSlot.StartTime >= startTime && a.TimeSlot.EndTime <= endTime)));

        if (excludeAppointmentId.HasValue)
        {
            query = query.Where(a => a.Id != excludeAppointmentId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }
}

