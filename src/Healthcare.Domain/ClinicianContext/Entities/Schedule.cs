using Healthcare.Domain.Common;

namespace Healthcare.Domain.ClinicianContext.Entities;

/// <summary>
/// Schedule entity for doctor availability.
/// 
/// DDD Pattern: Entity (part of Doctor aggregate)
/// </summary>
public class Schedule : Entity
{
    public Guid DoctorId { get; private set; }
    public Doctor Doctor { get; private set; } = null!;

    public DayOfWeek DayOfWeek { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public bool IsAvailable { get; private set; }

    private Schedule() : base() { }

    public Schedule(
        Doctor doctor,
        DayOfWeek dayOfWeek,
        TimeSpan startTime,
        TimeSpan endTime,
        bool isAvailable = true) : base()
    {
        Doctor = doctor;
        DoctorId = doctor.Id;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        IsAvailable = isAvailable;
    }

    public void UpdateAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
        MarkAsUpdated();
    }
}

