using Healthcare.Domain.Common;

namespace Healthcare.Domain.LabContext.Entities;

/// <summary>
/// Lab result value object.
/// 
/// DDD Pattern: Value Object
/// </summary>
public class LabResult : ValueObject
{
    // Properties are settable for EF Core owned entity support
    public string Value { get; private set; } = string.Empty;
    public string Unit { get; private set; } = string.Empty;
    public string? ReferenceRange { get; private set; }
    public string? Notes { get; private set; }
    public bool IsAbnormal { get; private set; }

    // Parameterless constructor for EF Core
    private LabResult()
    {
    }

    private LabResult(string value, string unit, string? referenceRange = null, string? notes = null, bool isAbnormal = false)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Result value cannot be empty", nameof(value));
        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Unit cannot be empty", nameof(unit));

        Value = value;
        Unit = unit;
        ReferenceRange = referenceRange;
        Notes = notes;
        IsAbnormal = isAbnormal;
    }

    public static LabResult Create(string value, string unit, string? referenceRange = null, string? notes = null, bool isAbnormal = false)
    {
        return new LabResult(value, unit, referenceRange, notes, isAbnormal);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
        yield return Unit;
        yield return ReferenceRange ?? string.Empty;
        yield return Notes ?? string.Empty;
        yield return IsAbnormal;
    }

    public override string ToString() => $"{Value} {Unit}";
}

