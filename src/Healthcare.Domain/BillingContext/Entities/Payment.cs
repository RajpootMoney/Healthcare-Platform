using Healthcare.Domain.Common;
using Healthcare.Domain.BillingContext.ValueObjects;

namespace Healthcare.Domain.BillingContext.Entities;

/// <summary>
/// Payment entity.
/// 
/// DDD Pattern: Entity (part of Invoice aggregate)
/// </summary>
public class Payment : Entity
{
    public Guid InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;

    public decimal Amount { get; private set; }
    public DateTime PaymentDate { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public string? TransactionId { get; private set; }
    public string? Notes { get; private set; }

    private Payment() : base() { }

    public Payment(
        Invoice invoice,
        decimal amount,
        PaymentMethod paymentMethod,
        string? transactionId = null,
        string? notes = null) : base()
    {
        Invoice = invoice;
        InvoiceId = invoice.Id;
        Amount = amount;
        PaymentDate = DateTime.UtcNow;
        PaymentMethod = paymentMethod;
        TransactionId = transactionId;
        Notes = notes;
    }
}

