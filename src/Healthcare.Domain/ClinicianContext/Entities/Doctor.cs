using Healthcare.Domain.Common;

namespace Healthcare.Domain.ClinicianContext.Entities;

/// <summary>
/// Doctor aggregate root in ClinicianContext.
/// 
/// DDD Pattern: Aggregate Root
/// - Doctor is the aggregate root for clinician management
/// </summary>
public class Doctor : AggregateRoot
{
    /// <summary>
    /// Reference to the user account.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Doctor's first name.
    /// </summary>
    public string FirstName { get; private set; } = string.Empty;

    /// <summary>
    /// Doctor's last name.
    /// </summary>
    public string LastName { get; private set; } = string.Empty;

    /// <summary>
    /// Medical license number.
    /// </summary>
    public string LicenseNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Specializations for this doctor.
    /// </summary>
    public ICollection<Specialization> Specializations { get; private set; } = new List<Specialization>();

    /// <summary>
    /// Schedule entries for this doctor.
    /// </summary>
    public ICollection<Schedule> Schedules { get; private set; } = new List<Schedule>();

    private Doctor() : base() { }

    public static Doctor Create(
        Guid userId,
        string firstName,
        string lastName,
        string licenseNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("License number cannot be empty", nameof(licenseNumber));

        return new Doctor
        {
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            LicenseNumber = licenseNumber
        };
    }

    /// <summary>
    /// Adds a specialization to the doctor.
    /// </summary>
    public void AddSpecialization(Specialization specialization)
    {
        if (specialization == null)
            throw new ArgumentNullException(nameof(specialization));

        if (!Specializations.Contains(specialization))
        {
            Specializations.Add(specialization);
            MarkAsUpdated();
        }
    }

    /// <summary>
    /// Adds a schedule entry.
    /// </summary>
    public void AddSchedule(Schedule schedule)
    {
        if (schedule == null)
            throw new ArgumentNullException(nameof(schedule));

        Schedules.Add(schedule);
        MarkAsUpdated();
    }

    public string GetFullName() => $"{FirstName} {LastName}";
}

