namespace Healthcare.Domain.BillingContext.ValueObjects;

/// <summary>
/// Payment method enumeration.
/// 
/// DDD Pattern: Value Object (enum-based)
/// </summary>
public enum PaymentMethod
{
    Cash,
    CreditCard,
    DebitCard,
    Check,
    Insurance,
    BankTransfer
}

