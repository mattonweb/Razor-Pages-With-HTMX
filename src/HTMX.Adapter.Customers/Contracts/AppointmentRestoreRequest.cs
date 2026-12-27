namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// A request to bring a deleted appointment back, as the toast's Undo sends it.
/// </summary>
public sealed record AppointmentRestoreRequest
{
    /// <summary>
    /// Gets the identifier of the appointment to bring back.
    /// </summary>
    required public AppointmentId Id { get; init; }

    /// <summary>
    /// Gets who is bringing the appointment back: the signed-in user.
    /// </summary>
    required public UserId RestoredBy { get; init; }
}
