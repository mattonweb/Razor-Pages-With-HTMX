namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Identifies one appointment.
/// </summary>
/// <remarks>
/// As for <see cref="ContactId"/>, an identifier is not checked when it is made, because Entity Framework builds a
/// negative placeholder through this constructor until the database assigns the real one.
/// </remarks>
public readonly record struct AppointmentId
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentId"/> class.
    /// </summary>
    /// <param name="value">The identifier the database gave the appointment.</param>
    public AppointmentId(long value)
    {
        this.Value = value;
    }

    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public long Value { get; }
}
