namespace HTMX.Adapter.Customers.Contracts;

using System;

/// <summary>
/// A date and time as the clock on the office's wall shows it: 9:00 means nine in the morning at the office.
/// </summary>
/// <remarks>
/// Appointments are planned by that clock, so they are stored and shown as written, with no time zone. Every other date
/// in the database is a moment in UTC, and this type keeps the two apart: the compiler refuses one where the other
/// belongs.
/// </remarks>
public readonly record struct OfficeTime
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OfficeTime"/> class.
    /// </summary>
    /// <param name="value">The date and time. Its kind must be unspecified: a UTC or a system-local time is a moment
    /// that has yet to be turned into the office's time.</param>
    public OfficeTime(DateTime value)
    {
        if (value.Kind != DateTimeKind.Unspecified)
        {
            throw new ArgumentException("An office time has no time zone; its kind must be unspecified.", nameof(value));
        }

        this.Value = value;
    }

    /// <summary>
    /// Gets the date and time, of unspecified kind.
    /// </summary>
    public DateTime Value { get; }
}
