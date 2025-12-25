using Healthcare.Domain.Common;
using Healthcare.Domain.Common.Events;
using Healthcare.Domain.AppointmentsContext.Events;
using Healthcare.Domain.AppointmentsContext.ValueObjects;

namespace Healthcare.Domain.AppointmentsContext.Entities;

/// <summary>
/// Appointment aggregate root in AppointmentsContext.
/// 
/// DDD Pattern: Aggregate Root
/// - Appointment manages its own consistency
/// - Raises domain events for side effects
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages appointment lifecycle
/// - Open/Closed: Can be extended without modification
/// </summary>
public class Appointment : AggregateRoot
{
    public Guid PatientId { get; private set; }
    public Guid DoctorId { get; private set; }

    /// <summary>
    /// Time slot for the appointment.
    /// 
    /// DDD Pattern: Value Object
    /// </summary>
    public TimeSlot TimeSlot { get; private set; } = null!;

    /// <summary>
    /// Appointment status.
    /// 
    /// DDD Pattern: Value Object (enum-based)
    /// </summary>
    public AppointmentStatus Status { get; private set; }

    /// <summary>
    /// Reason for the appointment.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Notes about the appointment.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Duration in minutes.
    /// </summary>
    public int DurationMinutes { get; private set; }

    private Appointment() : base() { }

    /// <summary>
    /// Factory method to create a new appointment.
    /// 
    /// DDD Pattern: Factory Method
    /// - Ensures appointment is created in valid state
    /// - Raises domain event
    /// </summary>
    public static Appointment Create(
        Guid patientId,
        Guid doctorId,
        TimeSlot timeSlot,
        string? reason = null,
        int durationMinutes = 30)
    {
        if (timeSlot.StartTime < DateTime.UtcNow)
            throw new ArgumentException("Appointment cannot be scheduled in the past", nameof(timeSlot));

        var appointment = new Appointment
        {
            PatientId = patientId,
            DoctorId = doctorId,
            TimeSlot = timeSlot,
            Status = AppointmentStatus.Scheduled,
            Reason = reason,
            DurationMinutes = durationMinutes
        };

        // DDD Pattern: Domain Event
        // Raise event when appointment is created
        appointment.RaiseDomainEvent(new AppointmentCreatedEvent(
            appointment.Id,
            appointment.PatientId,
            appointment.DoctorId,
            appointment.TimeSlot.StartTime));

        return appointment;
    }

    /// <summary>
    /// Cancels the appointment.
    /// 
    /// DDD Pattern: Domain Event
    /// - Raises event when appointment is cancelled
    /// </summary>
    public void Cancel(string? reason = null)
    {
        if (Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Appointment is already cancelled");

        if (Status == AppointmentStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed appointment");

        Status = AppointmentStatus.Cancelled;
        Notes = reason;
        MarkAsUpdated();

        // DDD Pattern: Domain Event
        RaiseDomainEvent(new AppointmentCancelledEvent(
            Id,
            PatientId,
            DoctorId,
            TimeSlot.StartTime,
            reason));
    }

    /// <summary>
    /// Confirms the appointment.
    /// </summary>
    public void Confirm()
    {
        if (Status != AppointmentStatus.Scheduled)
            throw new InvalidOperationException("Only scheduled appointments can be confirmed");

        Status = AppointmentStatus.Confirmed;
        MarkAsUpdated();
    }

    /// <summary>
    /// Marks the appointment as completed.
    /// </summary>
    public void Complete(string? notes = null)
    {
        if (Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Cannot complete a cancelled appointment");

        Status = AppointmentStatus.Completed;
        Notes = notes;
        MarkAsUpdated();
    }

    /// <summary>
    /// Reschedules the appointment.
    /// </summary>
    public void Reschedule(TimeSlot newTimeSlot)
    {
        if (Status == AppointmentStatus.Completed)
            throw new InvalidOperationException("Cannot reschedule a completed appointment");

        if (Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Cannot reschedule a cancelled appointment");

        if (newTimeSlot.StartTime < DateTime.UtcNow)
            throw new ArgumentException("New appointment time cannot be in the past", nameof(newTimeSlot));

        TimeSlot = newTimeSlot;
        Status = AppointmentStatus.Scheduled;
        MarkAsUpdated();
    }
}

