namespace Healthcare.Domain.NotificationsContext.ValueObjects;

/// <summary>
/// Notification channel enumeration.
/// 
/// DDD Pattern: Value Object (enum-based)
/// </summary>
public enum NotificationChannel
{
    Email,
    SMS,
    Internal, // In-app notification
    Push
}

