using Healthcare.Domain.Common;

namespace Healthcare.Domain.PatientContext.ValueObjects;

/// <summary>
/// Phone number value object.
/// 
/// DDD Pattern: Value Object
/// - Immutable
/// - Defined by its value
/// </summary>
public class PhoneNumber : ValueObject
{
    public string Value { get; }

    private PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone number cannot be empty", nameof(value));

        // Basic validation - can be enhanced
        var cleaned = new string(value.Where(char.IsDigit).ToArray());
        if (cleaned.Length < 10)
            throw new ArgumentException("Invalid phone number format", nameof(value));

        Value = cleaned;
    }

    public static PhoneNumber Create(string phoneNumber)
    {
        return new PhoneNumber(phoneNumber);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

