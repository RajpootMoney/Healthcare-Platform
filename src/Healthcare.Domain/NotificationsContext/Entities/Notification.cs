using Healthcare.Domain.Common;
using Healthcare.Domain.NotificationsContext.ValueObjects;

namespace Healthcare.Domain.NotificationsContext.Entities;

/// <summary>
/// Notification aggregate root in NotificationsContext.
/// 
/// DDD Pattern: Aggregate Root
/// </summary>
public class Notification : AggregateRoot
{
    public Guid UserId { get; private set; }
    public NotificationType Type { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
    public DateTime? ReadAt { get; private set; }
    public DateTime SentAt { get; private set; }
    public string? ExternalId { get; private set; } // ID from email/SMS provider

    private Notification() : base() { }

    public static Notification Create(
        Guid userId,
        NotificationType type,
        NotificationChannel channel,
        string subject,
        string message)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject cannot be empty", nameof(subject));
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be empty", nameof(message));

        return new Notification
        {
            UserId = userId,
            Type = type,
            Channel = channel,
            Subject = subject,
            Message = message,
            IsRead = false,
            SentAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Marks the notification as read.
    /// </summary>
    public void MarkAsRead()
    {
        if (!IsRead)
        {
            IsRead = true;
            ReadAt = DateTime.UtcNow;
            MarkAsUpdated();
        }
    }

    /// <summary>
    /// Sets the external ID from the notification provider.
    /// </summary>
    public void SetExternalId(string externalId)
    {
        ExternalId = externalId;
        MarkAsUpdated();
    }
}

