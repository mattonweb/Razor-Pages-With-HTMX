namespace HTMX.Adapter.Customers.Contracts;

using System;

/// <summary>
/// What an appointment is about, in a few words, such as "Follow up on the placeholder order".
/// </summary>
public readonly record struct AppointmentTitle
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentTitle"/> class.
    /// </summary>
    /// <param name="value">The title; it must contain something other than white space.</param>
    public AppointmentTitle(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        this.Value = value;
    }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Value { get; }
}
