using Healthcare.Domain.Common;
using Healthcare.Domain.BillingContext.Entities;
using Healthcare.Domain.BillingContext.ValueObjects;

namespace Healthcare.Domain.BillingContext.Entities;

/// <summary>
/// Invoice aggregate root in BillingContext.
/// 
/// DDD Pattern: Aggregate Root
/// - Invoice manages billing consistency
/// </summary>
public class Invoice : AggregateRoot
{
    public Guid PatientId { get; private set; }
    public Guid? AppointmentId { get; private set; }

    /// <summary>
    /// Invoice number (unique business identifier).
    /// </summary>
    public string InvoiceNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Invoice date.
    /// </summary>
    public DateTime InvoiceDate { get; private set; }

    /// <summary>
    /// Due date for payment.
    /// </summary>
    public DateTime DueDate { get; private set; }

    /// <summary>
    /// Invoice status.
    /// </summary>
    public InvoiceStatus Status { get; private set; }

    /// <summary>
    /// Subtotal amount.
    /// </summary>
    public decimal Subtotal { get; private set; }

    /// <summary>
    /// Tax amount.
    /// </summary>
    public decimal Tax { get; private set; }

    /// <summary>
    /// Total amount.
    /// </summary>
    public decimal Total { get; private set; }

    /// <summary>
    /// Insurance information.
    /// </summary>
    public Insurance? Insurance { get; private set; }

    /// <summary>
    /// Line items for this invoice.
    /// </summary>
    public ICollection<InvoiceLineItem> LineItems { get; private set; } = new List<InvoiceLineItem>();

    /// <summary>
    /// Payments applied to this invoice.
    /// </summary>
    public ICollection<Payment> Payments { get; private set; } = new List<Payment>();

    private Invoice() : base() { }

    public static Invoice Create(
        Guid patientId,
        Guid? appointmentId,
        string invoiceNumber,
        DateTime invoiceDate,
        DateTime dueDate,
        Insurance? insurance = null)
    {
        return new Invoice
        {
            PatientId = patientId,
            AppointmentId = appointmentId,
            InvoiceNumber = invoiceNumber,
            InvoiceDate = invoiceDate,
            DueDate = dueDate,
            Status = InvoiceStatus.Pending,
            Insurance = insurance
        };
    }

    /// <summary>
    /// Adds a line item to the invoice.
    /// </summary>
    public void AddLineItem(InvoiceLineItem lineItem)
    {
        if (lineItem == null)
            throw new ArgumentNullException(nameof(lineItem));

        LineItems.Add(lineItem);
        RecalculateTotals();
        MarkAsUpdated();
    }

    /// <summary>
    /// Applies a payment to this invoice.
    /// </summary>
    public void ApplyPayment(Payment payment)
    {
        if (payment == null)
            throw new ArgumentNullException(nameof(payment));

        Payments.Add(payment);
        
        var totalPaid = Payments.Sum(p => p.Amount);
        if (totalPaid >= Total)
        {
            Status = InvoiceStatus.Paid;
        }
        else if (totalPaid > 0)
        {
            Status = InvoiceStatus.PartiallyPaid;
        }

        MarkAsUpdated();
    }

    /// <summary>
    /// Recalculates invoice totals.
    /// </summary>
    private void RecalculateTotals()
    {
        Subtotal = LineItems.Sum(item => item.Amount);
        Tax = Subtotal * 0.08m; // 8% tax (configurable)
        Total = Subtotal + Tax;
    }

    /// <summary>
    /// Marks invoice as paid.
    /// </summary>
    public void MarkAsPaid()
    {
        Status = InvoiceStatus.Paid;
        MarkAsUpdated();
    }

    /// <summary>
    /// Marks invoice as overdue.
    /// </summary>
    public void MarkAsOverdue()
    {
        if (Status != InvoiceStatus.Paid && DueDate < DateTime.UtcNow)
        {
            Status = InvoiceStatus.Overdue;
            MarkAsUpdated();
        }
    }
}

