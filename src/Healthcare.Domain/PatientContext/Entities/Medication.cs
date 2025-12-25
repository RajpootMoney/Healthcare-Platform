using Healthcare.Domain.Common;

namespace Healthcare.Domain.PatientContext.Entities;

/// <summary>
/// Medication entity.
/// 
/// DDD Pattern: Entity (part of Patient aggregate)
/// </summary>
public class Medication : Entity
{
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = null!;

    /// <summary>
    /// Medication name.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Dosage information.
    /// </summary>
    public string Dosage { get; private set; } = string.Empty;

    /// <summary>
    /// Frequency of administration.
    /// </summary>
    public string Frequency { get; private set; } = string.Empty;

    /// <summary>
    /// Start date of medication.
    /// </summary>
    public DateTime StartDate { get; private set; }

    /// <summary>
    /// End date of medication (null if ongoing).
    /// </summary>
    public DateTime? EndDate { get; private set; }

    /// <summary>
    /// Prescribing doctor.
    /// </summary>
    public string? PrescribedBy { get; private set; }

    /// <summary>
    /// Additional notes.
    /// </summary>
    public string? Notes { get; private set; }

    private Medication() : base() { }

    public Medication(
        Patient patient,
        string name,
        string dosage,
        string frequency,
        DateTime startDate,
        DateTime? endDate = null,
        string? prescribedBy = null,
        string? notes = null) : base()
    {
        Patient = patient;
        PatientId = patient.Id;
        Name = name;
        Dosage = dosage;
        Frequency = frequency;
        StartDate = startDate;
        EndDate = endDate;
        PrescribedBy = prescribedBy;
        Notes = notes;
    }

    /// <summary>
    /// Updates medication information.
    /// </summary>
    public void Update(string dosage, string frequency, DateTime? endDate, string? notes)
    {
        Dosage = dosage;
        Frequency = frequency;
        EndDate = endDate;
        Notes = notes;
        MarkAsUpdated();
    }

    /// <summary>
    /// Checks if medication is currently active.
    /// </summary>
    public bool IsActive()
    {
        var now = DateTime.UtcNow;
        return StartDate <= now && (EndDate == null || EndDate >= now);
    }
}

