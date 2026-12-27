namespace HTMX.Adapter.Customers.Providers;

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data;
using HTMX.Adapter.Customers.Entities;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// The queries that ask which appointments name another record, before that record is deleted.
/// </summary>
/// <remarks>
/// An appointment on the calendar keeps the organization, the contact and the users it names from being deleted. One
/// that has been deleted does not: its row is kept only for Undo, so it is removed for good just before a record it
/// names is, and the foreign keys have nothing left to refuse.
/// </remarks>
internal sealed class AppointmentReferenceProvider
{
    private readonly CustomersDatabaseContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentReferenceProvider"/> class.
    /// </summary>
    /// <param name="context">The context of the request the queries run for.</param>
    public AppointmentReferenceProvider(CustomersDatabaseContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this._context = context;
    }

    /// <summary>
    /// Says whether an appointment on the calendar is with an organization.
    /// </summary>
    /// <param name="id">The organization's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when one is.</returns>
    public Task<bool> IsNamedAsync(OrganizationId id, CancellationToken cancellationToken = default)
    {
        return this.IsAnyOnCalendarAsync(Naming(id), cancellationToken);
    }

    /// <summary>
    /// Says whether an appointment on the calendar is with a contact.
    /// </summary>
    /// <param name="id">The contact's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when one is.</returns>
    public Task<bool> IsNamedAsync(ContactId id, CancellationToken cancellationToken = default)
    {
        return this.IsAnyOnCalendarAsync(Naming(id), cancellationToken);
    }

    /// <summary>
    /// Says whether an appointment on the calendar names a user as its owner, or as who created or changed it.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when one does.</returns>
    public Task<bool> IsNamedAsync(UserId id, CancellationToken cancellationToken = default)
    {
        return this.IsAnyOnCalendarAsync(Naming(id), cancellationToken);
    }

    /// <summary>
    /// Removes the deleted appointments that were with an organization, for good.
    /// </summary>
    /// <param name="id">The organization's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>A task that completes when they are gone.</returns>
    public Task PurgeDeletedAsync(OrganizationId id, CancellationToken cancellationToken = default)
    {
        return this.PurgeAsync(Naming(id), cancellationToken);
    }

    /// <summary>
    /// Removes the deleted appointments that were with a contact, for good.
    /// </summary>
    /// <param name="id">The contact's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>A task that completes when they are gone.</returns>
    public Task PurgeDeletedAsync(ContactId id, CancellationToken cancellationToken = default)
    {
        return this.PurgeAsync(Naming(id), cancellationToken);
    }

    /// <summary>
    /// Removes the deleted appointments that name a user, for good.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>A task that completes when they are gone.</returns>
    public Task PurgeDeletedAsync(UserId id, CancellationToken cancellationToken = default)
    {
        return this.PurgeAsync(Naming(id), cancellationToken);
    }

    /// <summary>
    /// Keeps the appointments with an organization.
    /// </summary>
    /// <param name="id">The organization's identifier.</param>
    /// <returns>The condition.</returns>
    private static Expression<Func<Appointment, bool>> Naming(OrganizationId id)
    {
        return appointment => appointment.OrganizationId == id;
    }

    /// <summary>
    /// Keeps the appointments with a contact.
    /// </summary>
    /// <param name="id">The contact's identifier.</param>
    /// <returns>The condition.</returns>
    private static Expression<Func<Appointment, bool>> Naming(ContactId id)
    {
        return appointment => appointment.ContactId == id;
    }

    /// <summary>
    /// Keeps the appointments that name a user, in any of the four columns that can.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <returns>The condition.</returns>
    private static Expression<Func<Appointment, bool>> Naming(UserId id)
    {
        return appointment => appointment.OwnerId == id
            || appointment.CreatedBy == id
            || appointment.LastModifiedBy == id
            || appointment.DeletedBy == id;
    }

    /// <summary>
    /// Says whether any appointment on the calendar meets a condition.
    /// </summary>
    /// <param name="condition">Which appointments to look for.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when one does.</returns>
    private Task<bool> IsAnyOnCalendarAsync(
        Expression<Func<Appointment, bool>> condition,
        CancellationToken cancellationToken)
    {
        IQueryable<Appointment> appointments = this._context.Set<Appointment>();
        return appointments
            .Where(static appointment => appointment.DeletedOn == null)
            .AnyAsync(condition, cancellationToken);
    }

    /// <summary>
    /// Removes the rows of the deleted appointments that meet a condition, in one DELETE.
    /// </summary>
    /// <param name="condition">Which appointments to look for.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>A task that completes when they are gone.</returns>
    private Task PurgeAsync(Expression<Func<Appointment, bool>> condition, CancellationToken cancellationToken)
    {
        IQueryable<Appointment> appointments = this._context.Set<Appointment>();
        return appointments
            .Where(static appointment => appointment.DeletedOn != null)
            .Where(condition)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
