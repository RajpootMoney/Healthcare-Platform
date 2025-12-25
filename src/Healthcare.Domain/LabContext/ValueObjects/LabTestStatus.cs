namespace Healthcare.Domain.LabContext.ValueObjects;

/// <summary>
/// Lab test status enumeration.
/// 
/// DDD Pattern: Value Object (enum-based)
/// </summary>
public enum LabTestStatus
{
    Pending,
    Collected,
    InProgress,
    Completed,
    Cancelled
}

