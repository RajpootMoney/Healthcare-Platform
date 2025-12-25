namespace Healthcare.Domain.BillingContext.ValueObjects;

/// <summary>
/// Invoice status enumeration.
/// 
/// DDD Pattern: Value Object (enum-based)
/// </summary>
public enum InvoiceStatus
{
    Pending,
    PartiallyPaid,
    Paid,
    Overdue,
    Cancelled
}

