using Healthcare.Domain.Common;
using Healthcare.Domain.LabContext.ValueObjects;

namespace Healthcare.Domain.LabContext.Entities;

/// <summary>
/// Lab order aggregate root in LabContext.
/// 
/// DDD Pattern: Aggregate Root
/// </summary>
public class LabOrder : AggregateRoot
{
    public Guid PatientId { get; private set; }
    public Guid? DoctorId { get; private set; }
    public Guid? AppointmentId { get; private set; }

    /// <summary>
    /// Order number (unique business identifier).
    /// </summary>
    public string OrderNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Order date.
    /// </summary>
    public DateTime OrderDate { get; private set; }

    /// <summary>
    /// Order status.
    /// </summary>
    public LabOrderStatus Status { get; private set; }

    /// <summary>
    /// Clinical notes or reason for the order.
    /// </summary>
    public string? ClinicalNotes { get; private set; }

    /// <summary>
    /// Lab tests in this order.
    /// </summary>
    public ICollection<LabTest> Tests { get; private set; } = new List<LabTest>();

    private LabOrder() : base() { }

    public static LabOrder Create(
        Guid patientId,
        Guid? doctorId,
        Guid? appointmentId,
        string orderNumber,
        string? clinicalNotes = null)
    {
        return new LabOrder
        {
            PatientId = patientId,
            DoctorId = doctorId,
            AppointmentId = appointmentId,
            OrderNumber = orderNumber,
            OrderDate = DateTime.UtcNow,
            Status = LabOrderStatus.Pending,
            ClinicalNotes = clinicalNotes
        };
    }

    /// <summary>
    /// Adds a test to the order.
    /// </summary>
    public void AddTest(LabTest test)
    {
        if (test == null)
            throw new ArgumentNullException(nameof(test));

        Tests.Add(test);
        MarkAsUpdated();
    }

    /// <summary>
    /// Submits the order for processing.
    /// </summary>
    public void Submit()
    {
        if (Status != LabOrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be submitted");

        Status = LabOrderStatus.Submitted;
        MarkAsUpdated();
    }

    /// <summary>
    /// Marks the order as in progress.
    /// </summary>
    public void MarkInProgress()
    {
        if (Status != LabOrderStatus.Submitted)
            throw new InvalidOperationException("Only submitted orders can be marked in progress");

        Status = LabOrderStatus.InProgress;
        MarkAsUpdated();
    }

    /// <summary>
    /// Completes the order.
    /// </summary>
    public void Complete()
    {
        if (Status != LabOrderStatus.InProgress)
            throw new InvalidOperationException("Only in-progress orders can be completed");

        if (Tests.Any(t => t.Status != LabTestStatus.Completed))
            throw new InvalidOperationException("All tests must be completed before completing the order");

        Status = LabOrderStatus.Completed;
        MarkAsUpdated();
    }
}

