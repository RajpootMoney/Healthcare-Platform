using Healthcare.Domain.Common.Events;

namespace Healthcare.Domain.AppointmentsContext.Events;

/// <summary>
/// Domain event raised when an appointment is created.
/// 
/// DDD Pattern: Domain Event
/// - Represents something important that happened in the domain
/// - Used to trigger side effects (e.g., notifications)
/// </summary>
public class AppointmentCreatedEvent : IDomainEvent
{
    public Guid AppointmentId { get; }
    public Guid PatientId { get; }
    public Guid DoctorId { get; }
    public DateTime AppointmentTime { get; }
    public DateTime OccurredOn { get; }

    public AppointmentCreatedEvent(Guid appointmentId, Guid patientId, Guid doctorId, DateTime appointmentTime)
    {
        AppointmentId = appointmentId;
        PatientId = patientId;
        DoctorId = doctorId;
        AppointmentTime = appointmentTime;
        OccurredOn = DateTime.UtcNow;
    }
}

