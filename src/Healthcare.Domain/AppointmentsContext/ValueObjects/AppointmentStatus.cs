namespace Healthcare.Domain.AppointmentsContext.ValueObjects;

/// <summary>
/// Appointment status enumeration.
/// 
/// DDD Pattern: Value Object (enum-based)
/// </summary>
public enum AppointmentStatus
{
    Scheduled,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    NoShow
}

