using Healthcare.Domain.Common;

namespace Healthcare.Domain.PatientContext.Entities;

/// <summary>
/// Allergy entity.
/// 
/// DDD Pattern: Entity (part of Patient aggregate)
/// </summary>
public class Allergy : Entity
{
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = null!;

    /// <summary>
    /// Name of the allergen.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Severity of the allergy (e.g., "Mild", "Moderate", "Severe").
    /// </summary>
    public string Severity { get; private set; } = string.Empty;

    /// <summary>
    /// Reaction description.
    /// </summary>
    public string? Reaction { get; private set; }

    /// <summary>
    /// Date when allergy was diagnosed.
    /// </summary>
    public DateTime? DiagnosedDate { get; private set; }

    private Allergy() : base() { }

    public Allergy(
        Patient patient,
        string name,
        string severity,
        string? reaction = null,
        DateTime? diagnosedDate = null) : base()
    {
        Patient = patient;
        PatientId = patient.Id;
        Name = name;
        Severity = severity;
        Reaction = reaction;
        DiagnosedDate = diagnosedDate ?? DateTime.UtcNow;
    }

    /// <summary>
    /// Updates allergy information.
    /// </summary>
    public void Update(string severity, string? reaction)
    {
        Severity = severity;
        Reaction = reaction;
        MarkAsUpdated();
    }
}

