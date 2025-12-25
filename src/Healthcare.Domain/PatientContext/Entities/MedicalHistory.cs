using Healthcare.Domain.Common;

namespace Healthcare.Domain.PatientContext.Entities;

/// <summary>
/// Medical history entry entity.
/// 
/// DDD Pattern: Entity (part of Patient aggregate)
/// - Belongs to Patient aggregate root
/// - Cannot exist without Patient
/// 
/// SOLID Principles:
/// - Single Responsibility: Represents a medical history entry
/// </summary>
public class MedicalHistory : Entity
{
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = null!;

    /// <summary>
    /// Date of the medical event.
    /// </summary>
    public DateTime EventDate { get; private set; }

    /// <summary>
    /// Type of medical event (e.g., "Surgery", "Diagnosis", "Treatment").
    /// </summary>
    public string EventType { get; private set; } = string.Empty;

    /// <summary>
    /// Description of the medical event.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Doctor who recorded this entry.
    /// </summary>
    public string? RecordedBy { get; private set; }

    private MedicalHistory() : base() { }

    public MedicalHistory(
        Patient patient,
        DateTime eventDate,
        string eventType,
        string description,
        string? recordedBy = null) : base()
    {
        Patient = patient;
        PatientId = patient.Id;
        EventDate = eventDate;
        EventType = eventType;
        Description = description;
        RecordedBy = recordedBy;
    }

    /// <summary>
    /// Updates the medical history entry.
    /// </summary>
    public void Update(string eventType, string description, string? recordedBy = null)
    {
        EventType = eventType;
        Description = description;
        RecordedBy = recordedBy;
        MarkAsUpdated();
    }
}

