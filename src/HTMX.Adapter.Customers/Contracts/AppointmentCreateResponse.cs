namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What became of a request to create an appointment and, when it was created, the identifier it was given.
/// </summary>
public sealed record AppointmentCreateResponse
{
    /// <summary>
    /// Gets whether the appointment was created and, if not, why.
    /// </summary>
    required public AppointmentOutcome Outcome { get; init; }

    /// <summary>
    /// Gets the new appointment's identifier, or <see langword="null"/> when nothing was created.
    /// </summary>
    public AppointmentId? Id { get; init; }
}
