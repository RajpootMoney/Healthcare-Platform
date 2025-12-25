namespace Healthcare.Domain.LabContext.ValueObjects;

/// <summary>
/// Lab order status enumeration.
/// 
/// DDD Pattern: Value Object (enum-based)
/// </summary>
public enum LabOrderStatus
{
    Pending,
    Submitted,
    InProgress,
    Completed,
    Cancelled
}

