using Healthcare.Domain.Common;

namespace Healthcare.Domain.PatientContext.ValueObjects;

/// <summary>
/// Address value object.
/// 
/// DDD Pattern: Value Object
/// - Immutable
/// - Defined by its components
/// </summary>
public class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }
    public string? Country { get; }

    private Address(string street, string city, string state, string zipCode, string? country = null)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty", nameof(street));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty", nameof(city));
        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("State cannot be empty", nameof(state));
        if (string.IsNullOrWhiteSpace(zipCode))
            throw new ArgumentException("Zip code cannot be empty", nameof(zipCode));

        Street = street;
        City = city;
        State = state;
        ZipCode = zipCode;
        Country = country ?? "USA";
    }

    public static Address Create(string street, string city, string state, string zipCode, string? country = null)
    {
        return new Address(street, city, state, zipCode, country);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return State;
        yield return ZipCode;
        yield return Country ?? string.Empty;
    }

    public override string ToString() => $"{Street}, {City}, {State} {ZipCode}";
}

