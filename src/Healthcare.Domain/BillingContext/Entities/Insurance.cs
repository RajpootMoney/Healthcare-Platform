using Healthcare.Domain.Common;

namespace Healthcare.Domain.BillingContext.ValueObjects;

/// <summary>
/// Insurance value object.
/// 
/// DDD Pattern: Value Object
/// </summary>
public class Insurance : ValueObject
{
    // Properties are settable for EF Core owned entity support
    // Immutability is maintained through the factory method
    public string ProviderName { get; private set; } = string.Empty;
    public string PolicyNumber { get; private set; } = string.Empty;
    public string? GroupNumber { get; private set; }
    public decimal CoveragePercentage { get; private set; }

    // Parameterless constructor for EF Core
    private Insurance()
    {
        ProviderName = string.Empty;
        PolicyNumber = string.Empty;
    }

    private Insurance(string providerName, string policyNumber, string? groupNumber, decimal coveragePercentage)
    {
        if (string.IsNullOrWhiteSpace(providerName))
            throw new ArgumentException("Provider name cannot be empty", nameof(providerName));
        if (string.IsNullOrWhiteSpace(policyNumber))
            throw new ArgumentException("Policy number cannot be empty", nameof(policyNumber));
        if (coveragePercentage < 0 || coveragePercentage > 100)
            throw new ArgumentException("Coverage percentage must be between 0 and 100", nameof(coveragePercentage));

        ProviderName = providerName;
        PolicyNumber = policyNumber;
        GroupNumber = groupNumber;
        CoveragePercentage = coveragePercentage;
    }

    public static Insurance Create(string providerName, string policyNumber, string? groupNumber = null, decimal coveragePercentage = 80)
    {
        return new Insurance(providerName, policyNumber, groupNumber, coveragePercentage);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return ProviderName;
        yield return PolicyNumber;
        yield return GroupNumber ?? string.Empty;
        yield return CoveragePercentage;
    }
}

