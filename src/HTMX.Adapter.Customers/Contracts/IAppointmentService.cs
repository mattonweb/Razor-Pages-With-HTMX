namespace HTMX.Adapter.Customers.Contracts;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Reads and changes the customer database's appointments.
/// </summary>
public interface IAppointmentService
{
    /// <summary>
    /// Reads every appointment that overlaps a period, earliest first, narrowed by kind, organization, contact and
    /// owner.
    /// </summary>
    /// <param name="request">The period, and what to keep.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the appointments.</param>
    /// <returns>The appointments, by when they start, then when they end; none when the period is free.</returns>
    Task<AppointmentSummary[]> ListAsync(
        AppointmentCollectionRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads one appointment: every value it holds, and who created and last changed it.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the appointment.</param>
    /// <returns>The appointment, or <see langword="null"/> when none has the identifier or it has been
    /// deleted.</returns>
    Task<AppointmentSingleResponse?> FindAsync(AppointmentId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads what the calendar can be narrowed to: the organizations and the owners its appointments name.
    /// </summary>
    /// <param name="cancellationToken">Signals that the caller no longer needs the choices.</param>
    /// <returns>The organizations and the owners, each by name, archived ones included.</returns>
    Task<AppointmentChoicesResponse> ListChoicesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads what a new appointment can name: every active organization and every active user.
    /// </summary>
    /// <param name="cancellationToken">Signals that the caller no longer needs the choices.</param>
    /// <returns>The organizations and the users, each by name.</returns>
    Task<AppointmentPartyChoicesResponse> ListPartyChoicesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the contacts an appointment with an organization can name: its active ones.
    /// </summary>
    /// <param name="organization">The organization's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the contacts.</param>
    /// <returns>The contacts, by name; none when no organization has the identifier.</returns>
    Task<ContactReference[]> ListContactChoicesAsync(
        OrganizationId organization,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an appointment that starts and ends on one day, with an active organization, a contact who is active and
    /// belongs to it, if one is named, and an active owner.
    /// </summary>
    /// <param name="request">The new appointment's values, and who is creating it.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>Saved, with the new identifier; otherwise SpansDays, OrganizationUnavailable, ContactUnavailable or
    /// OwnerUnavailable, the first that applies, in that order.</returns>
    Task<AppointmentCreateResponse> CreateAsync(
        AppointmentCreateRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a change to one appointment, under the rules a new one keeps, except that it may keep an organization, a
    /// contact or an owner archived since it was made.
    /// </summary>
    /// <param name="request">The values to save, the version they started from, and who is saving them.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>Saved when it was; otherwise NotFound, Overtaken or Unchanged, or a reason <see cref="CreateAsync"/>
    /// gives, the first that applies, in that order.</returns>
    Task<AppointmentOutcome> UpdateAsync(
        AppointmentUpdateRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Takes an appointment off the calendar. <see cref="RestoreAsync"/> brings the same one back.
    /// </summary>
    /// <param name="request">Which appointment, the version the page showed, and who is deleting it.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>Saved when it was deleted; otherwise NotFound or Overtaken.</returns>
    Task<AppointmentOutcome> DeleteAsync(
        AppointmentDeleteRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Brings a deleted appointment back as it was, with its identifier, whoever has been archived since.
    /// </summary>
    /// <param name="request">Which appointment, and who is bringing it back.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>Saved when it is back; Unchanged when it was never gone; Overtaken when another save got there first;
    /// NotFound when no appointment has the identifier, or a record it named has been deleted, and it with
    /// it.</returns>
    Task<AppointmentOutcome> RestoreAsync(
        AppointmentRestoreRequest request,
        CancellationToken cancellationToken = default);
}
