using Healthcare.Domain.Common;

namespace Healthcare.Domain.IdentityContext.ValueObjects;

/// <summary>
/// Email value object.
/// 
/// DDD Pattern: Value Object
/// - Immutable
/// - Defined by its value (email address)
/// - No identity
/// 
/// SOLID Principles:
/// - Single Responsibility: Validates and represents email addresses
/// - Encapsulation: Email validation logic is encapsulated
/// </summary>
public class Email : ValueObject
{
    public string Value { get; }

    private Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty", nameof(value));

        if (!IsValidEmail(value))
            throw new ArgumentException("Invalid email format", nameof(value));

        Value = value.ToLowerInvariant();
    }

    /// <summary>
    /// Factory method to create an Email value object.
    /// 
    /// DDD Pattern: Factory
    /// - Validates email before creation
    /// - Ensures email is always in valid state
    /// </summary>
    public static Email Create(string email)
    {
        return new Email(email);
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;
}

