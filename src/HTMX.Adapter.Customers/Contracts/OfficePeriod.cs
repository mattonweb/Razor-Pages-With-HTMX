namespace HTMX.Adapter.Customers.Contracts;

using System;

/// <summary>
/// A stretch of time by the office's clock: when an appointment is, or the days a calendar shows.
/// </summary>
/// <remarks>
/// The end is exclusive: it is the first moment after the period. An appointment from 9:00 to 10:00 leaves 10:00 free
/// for the next, and a day runs from its midnight to the next one.
/// </remarks>
public readonly record struct OfficePeriod
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OfficePeriod"/> class.
    /// </summary>
    /// <param name="start">When the period starts.</param>
    /// <param name="end">When it ends, which must be after it starts.</param>
    public OfficePeriod(OfficeTime start, OfficeTime end)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(end.Value, start.Value);
        this.Start = start;
        this.End = end;
    }

    /// <summary>
    /// Gets when the period starts.
    /// </summary>
    public OfficeTime Start { get; }

    /// <summary>
    /// Gets when the period ends: the first moment after it.
    /// </summary>
    public OfficeTime End { get; }
}
