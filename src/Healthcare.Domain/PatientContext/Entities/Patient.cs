using Healthcare.Domain.Common;
using Healthcare.Domain.PatientContext.ValueObjects;

namespace Healthcare.Domain.PatientContext.Entities;

/// <summary>
/// Patient aggregate root in PatientContext.
/// 
/// DDD Pattern: Aggregate Root
/// - Patient is the aggregate root for patient management
/// - Encapsulates patient data and related entities (MedicalHistory, Allergies, Medications)
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages patient information and related medical data
/// - Encapsulation: Patient data is protected, only accessible through methods
/// </summary>
public class Patient : AggregateRoot
{
    /// <summary>
    /// Reference to the user account (from IdentityContext).
    /// In a microservices architecture, this would be a UserId.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Patient's first name.
    /// </summary>
    public string FirstName { get; private set; } = string.Empty;

    /// <summary>
    /// Patient's last name.
    /// </summary>
    public string LastName { get; private set; } = string.Empty;

    /// <summary>
    /// Patient's date of birth.
    /// </summary>
    public DateTime DateOfBirth { get; private set; }

    /// <summary>
    /// Patient's gender.
    /// </summary>
    public Gender Gender { get; private set; }

    /// <summary>
    /// Patient's phone number.
    /// </summary>
    public PhoneNumber? PhoneNumber { get; private set; }

    /// <summary>
    /// Patient's address.
    /// </summary>
    public Address? Address { get; private set; }

    /// <summary>
    /// Patient's emergency contact information.
    /// </summary>
    public EmergencyContact? EmergencyContact { get; private set; }

    /// <summary>
    /// Patient's blood type.
    /// </summary>
    public string? BloodType { get; private set; }

    /// <summary>
    /// Medical history entries for this patient.
    /// 
    /// DDD Pattern: Entity Collection within Aggregate
    /// - MedicalHistory is part of Patient aggregate
    /// - Maintains consistency boundary
    /// </summary>
    public ICollection<MedicalHistory> MedicalHistories { get; private set; } = new List<MedicalHistory>();

    /// <summary>
    /// Allergies for this patient.
    /// </summary>
    public ICollection<Allergy> Allergies { get; private set; } = new List<Allergy>();

    /// <summary>
    /// Current medications for this patient.
    /// </summary>
    public ICollection<Medication> Medications { get; private set; } = new List<Medication>();

    private Patient() : base() { }

    /// <summary>
    /// Factory method to create a new patient.
    /// 
    /// DDD Pattern: Factory Method
    /// - Ensures patient is created in valid state
    /// </summary>
    public static Patient Create(
        Guid userId,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        Gender gender,
        PhoneNumber? phoneNumber = null,
        Address? address = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));
        if (dateOfBirth > DateTime.UtcNow)
            throw new ArgumentException("Date of birth cannot be in the future", nameof(dateOfBirth));

        return new Patient
        {
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = dateOfBirth,
            Gender = gender,
            PhoneNumber = phoneNumber,
            Address = address
        };
    }

    /// <summary>
    /// Adds a medical history entry.
    /// 
    /// SOLID: Encapsulation - medical history is managed through aggregate root
    /// </summary>
    public void AddMedicalHistory(MedicalHistory history)
    {
        if (history == null)
            throw new ArgumentNullException(nameof(history));

        MedicalHistories.Add(history);
        MarkAsUpdated();
    }

    /// <summary>
    /// Adds an allergy.
    /// </summary>
    public void AddAllergy(Allergy allergy)
    {
        if (allergy == null)
            throw new ArgumentNullException(nameof(allergy));

        if (!Allergies.Any(a => a.Name.Equals(allergy.Name, StringComparison.OrdinalIgnoreCase)))
        {
            Allergies.Add(allergy);
            MarkAsUpdated();
        }
    }

    /// <summary>
    /// Adds a medication.
    /// </summary>
    public void AddMedication(Medication medication)
    {
        if (medication == null)
            throw new ArgumentNullException(nameof(medication));

        Medications.Add(medication);
        MarkAsUpdated();
    }

    /// <summary>
    /// Updates patient's contact information.
    /// </summary>
    public void UpdateContactInfo(PhoneNumber? phoneNumber, Address? address, EmergencyContact? emergencyContact)
    {
        PhoneNumber = phoneNumber;
        Address = address;
        EmergencyContact = emergencyContact;
        MarkAsUpdated();
    }

    /// <summary>
    /// Updates patient's blood type.
    /// </summary>
    public void UpdateBloodType(string? bloodType)
    {
        BloodType = bloodType;
        MarkAsUpdated();
    }

    /// <summary>
    /// Calculates patient's age.
    /// </summary>
    public int GetAge()
    {
        var today = DateTime.UtcNow;
        var age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }
}

