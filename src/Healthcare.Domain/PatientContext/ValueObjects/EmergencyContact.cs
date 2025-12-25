using Healthcare.Domain.Common;

namespace Healthcare.Domain.PatientContext.ValueObjects;

/// <summary>
/// Emergency contact value object.
/// 
/// DDD Pattern: Value Object
/// </summary>
public class EmergencyContact : ValueObject
{
    public string Name { get; }
    public string Relationship { get; }
    public string PhoneNumber { get; }

    private EmergencyContact(string name, string relationship, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty", nameof(name));
        if (string.IsNullOrWhiteSpace(relationship))
            throw new ArgumentException("Relationship cannot be empty", nameof(relationship));
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number cannot be empty", nameof(phoneNumber));

        Name = name;
        Relationship = relationship;
        PhoneNumber = phoneNumber;
    }

    public static EmergencyContact Create(string name, string relationship, string phoneNumber)
    {
        return new EmergencyContact(name, relationship, phoneNumber);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Relationship;
        yield return PhoneNumber;
    }

    public override string ToString() => $"{Name} ({Relationship}): {PhoneNumber}";
}

