using Healthcare.Domain.Common.Events;

namespace Healthcare.Domain.AppointmentsContext.Events;

/// <summary>
/// Domain event raised when an appointment is cancelled.
/// 
/// DDD Pattern: Domain Event
/// </summary>
public class AppointmentCancelledEvent : IDomainEvent
{
    public Guid AppointmentId { get; }
    public Guid PatientId { get; }
    public Guid DoctorId { get; }
    public DateTime AppointmentTime { get; }
    public string? Reason { get; }
    public DateTime OccurredOn { get; }

    public AppointmentCancelledEvent(
        Guid appointmentId,
        Guid patientId,
        Guid doctorId,
        DateTime appointmentTime,
        string? reason = null)
    {
        AppointmentId = appointmentId;
        PatientId = patientId;
        DoctorId = doctorId;
        AppointmentTime = appointmentTime;
        Reason = reason;
        OccurredOn = DateTime.UtcNow;
    }
}

