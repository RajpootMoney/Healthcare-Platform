using Healthcare.Domain.Common;

namespace Healthcare.Domain.AppointmentsContext.ValueObjects;

/// <summary>
/// Time slot value object for appointments.
/// 
/// DDD Pattern: Value Object
/// - Immutable
/// - Defined by start and end time
/// </summary>
public class TimeSlot : ValueObject
{
    public DateTime StartTime { get; }
    public DateTime EndTime { get; }

    private TimeSlot(DateTime startTime, DateTime endTime)
    {
        if (endTime <= startTime)
            throw new ArgumentException("End time must be after start time", nameof(endTime));

        StartTime = startTime;
        EndTime = endTime;
    }

    public static TimeSlot Create(DateTime startTime, DateTime endTime)
    {
        return new TimeSlot(startTime, endTime);
    }

    public static TimeSlot Create(DateTime startTime, int durationMinutes)
    {
        return new TimeSlot(startTime, startTime.AddMinutes(durationMinutes));
    }

    public int GetDurationMinutes()
    {
        return (int)(EndTime - StartTime).TotalMinutes;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StartTime;
        yield return EndTime;
    }
}

