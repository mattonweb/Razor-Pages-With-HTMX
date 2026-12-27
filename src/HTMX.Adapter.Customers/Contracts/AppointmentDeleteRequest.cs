namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// A request to delete an appointment, which <see cref="AppointmentRestoreRequest"/> undoes.
/// </summary>
public sealed record AppointmentDeleteRequest
{
    /// <summary>
    /// Gets the identifier of the appointment to delete.
    /// </summary>
    required public AppointmentId Id { get; init; }

    /// <summary>
    /// Gets the version the page showed. The appointment is deleted only while it is still at it, so nobody deletes an
    /// appointment that has moved since they looked.
    /// </summary>
    required public VersionNumber Version { get; init; }

    /// <summary>
    /// Gets who is deleting the appointment: the signed-in user.
    /// </summary>
    required public UserId DeletedBy { get; init; }
}
