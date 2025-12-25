using Healthcare.Domain.Common;
using Healthcare.Domain.LabContext.ValueObjects;

namespace Healthcare.Domain.LabContext.Entities;

/// <summary>
/// Lab test entity.
/// 
/// DDD Pattern: Entity (part of LabOrder aggregate)
/// </summary>
public class LabTest : Entity
{
    public Guid LabOrderId { get; private set; }
    public LabOrder LabOrder { get; private set; } = null!;

    public string TestName { get; private set; } = string.Empty;
    public string TestCode { get; private set; } = string.Empty;
    public LabTestStatus Status { get; private set; }
    public DateTime? CollectedDate { get; private set; }
    public DateTime? CompletedDate { get; private set; }
    public Guid? PerformedBy { get; private set; } // Lab technician ID

    /// <summary>
    /// Test result.
    /// </summary>
    public LabResult? Result { get; private set; }

    private LabTest() : base() { }

    public LabTest(
        LabOrder labOrder,
        string testName,
        string testCode) : base()
    {
        LabOrder = labOrder;
        LabOrderId = labOrder.Id;
        TestName = testName;
        TestCode = testCode;
        Status = LabTestStatus.Pending;
    }

    /// <summary>
    /// Marks the test as collected.
    /// </summary>
    public void MarkCollected(Guid performedBy)
    {
        Status = LabTestStatus.Collected;
        CollectedDate = DateTime.UtcNow;
        PerformedBy = performedBy;
        MarkAsUpdated();
    }

    /// <summary>
    /// Records the test result.
    /// </summary>
    public void RecordResult(LabResult result)
    {
        if (result == null)
            throw new ArgumentNullException(nameof(result));

        if (Status != LabTestStatus.Collected && Status != LabTestStatus.InProgress)
            throw new InvalidOperationException("Test must be collected or in progress to record results");

        Result = result;
        Status = LabTestStatus.Completed;
        CompletedDate = DateTime.UtcNow;
        MarkAsUpdated();
    }

    /// <summary>
    /// Marks the test as in progress.
    /// </summary>
    public void MarkInProgress()
    {
        if (Status != LabTestStatus.Collected)
            throw new InvalidOperationException("Test must be collected before marking in progress");

        Status = LabTestStatus.InProgress;
        MarkAsUpdated();
    }
}

