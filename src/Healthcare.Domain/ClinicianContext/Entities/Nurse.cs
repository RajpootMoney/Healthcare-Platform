using Healthcare.Domain.Common;

namespace Healthcare.Domain.ClinicianContext.Entities;

/// <summary>
/// Nurse entity in ClinicianContext.
/// 
/// DDD Pattern: Entity (could be aggregate root, but simplified here)
/// </summary>
public class Nurse : AggregateRoot
{
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string LicenseNumber { get; private set; } = string.Empty;
    public string? Department { get; private set; }

    private Nurse() : base() { }

    public static Nurse Create(
        Guid userId,
        string firstName,
        string lastName,
        string licenseNumber,
        string? department = null)
    {
        return new Nurse
        {
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            LicenseNumber = licenseNumber,
            Department = department
        };
    }

    public string GetFullName() => $"{FirstName} {LastName}";
}

