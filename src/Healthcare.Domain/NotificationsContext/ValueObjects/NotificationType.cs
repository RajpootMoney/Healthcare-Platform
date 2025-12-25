namespace Healthcare.Domain.NotificationsContext.ValueObjects;

/// <summary>
/// Notification type enumeration.
/// 
/// DDD Pattern: Value Object (enum-based)
/// </summary>
public enum NotificationType
{
    AppointmentReminder,
    AppointmentCancelled,
    AppointmentConfirmed,
    LabResultReady,
    PaymentReceived,
    InvoiceGenerated,
    SystemAlert,
    General
}

