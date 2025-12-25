namespace Healthcare.Application.Patients.DTOs;

/// <summary>
/// DTO for Patient entity.
/// 
/// DDD Pattern: DTO
/// - Transfers patient data across layers
/// - Prevents exposing domain entities
/// </summary>
public class PatientDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? BloodType { get; set; }
    public int Age { get; set; }
    public List<AllergyDto> Allergies { get; set; } = new();
    public List<MedicationDto> Medications { get; set; } = new();
}

public class AllergyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string? Reaction { get; set; }
}

public class MedicationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
}

