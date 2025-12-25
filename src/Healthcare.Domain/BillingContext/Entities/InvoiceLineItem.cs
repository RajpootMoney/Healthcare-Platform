using Healthcare.Domain.Common;

namespace Healthcare.Domain.BillingContext.Entities;

/// <summary>
/// Invoice line item entity.
/// 
/// DDD Pattern: Entity (part of Invoice aggregate)
/// </summary>
public class InvoiceLineItem : Entity
{
    public Guid InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;

    public string Description { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Amount { get; private set; }

    private InvoiceLineItem() : base() { }

    public InvoiceLineItem(
        Invoice invoice,
        string description,
        int quantity,
        decimal unitPrice) : base()
    {
        Invoice = invoice;
        InvoiceId = invoice.Id;
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Amount = quantity * unitPrice;
    }
}

