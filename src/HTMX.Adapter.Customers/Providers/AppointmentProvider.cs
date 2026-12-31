namespace HTMX.Adapter.Customers.Providers;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data;
using HTMX.Adapter.Customers.Entities;
using HTMX.Adapter.Customers.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

/// <summary>
/// The Entity Framework queries over appointments: each method is one query, and what it sends is the SQL the console
/// shows.
/// </summary>
internal sealed class AppointmentProvider
{
    private readonly CustomersDatabaseContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentProvider"/> class.
    /// </summary>
    /// <param name="context">The context of the request the queries run for.</param>
    public AppointmentProvider(CustomersDatabaseContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this._context = context;
    }

    /// <summary>
    /// Reads the appointments that overlap a period, earliest first, each with the records it names.
    /// </summary>
    /// <remarks>
    /// Two periods overlap when each starts before the other ends. Asking for the appointments that start in the period
    /// would miss one that began before it and is still going.
    /// </remarks>
    /// <param name="request">The period, and what to keep.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the appointments.</param>
    /// <returns>The appointments, by when they start, then when they end.</returns>
    public Task<AppointmentSummary[]> ListAsync(
        AppointmentCollectionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        OfficeTime from = request.Period.Start;
        OfficeTime until = request.Period.End;
        IQueryable<Appointment> matching = this.Match(request)
            .Where(appointment => appointment.StartsAt.IsLessThan(until) && appointment.EndsAt.IsGreaterThan(from));
        return this.JoinParties(matching)
            .OrderBy(static parties => parties.Appointment.StartsAt)
            .ThenBy(static parties => parties.Appointment.EndsAt)
            .ThenBy(static parties => parties.Appointment.Id)
            .Select(static parties => new AppointmentSummary
            {
                Id = parties.Appointment.Id,
                Title = parties.Appointment.Title,
                Kind = parties.Appointment.Kind,
                Period = new OfficePeriod(parties.Appointment.StartsAt, parties.Appointment.EndsAt),
                Organization = new OrganizationReference
                {
                    Id = parties.Organization.Id,
                    Name = parties.Organization.Name,
                    ArchivedOn = parties.Organization.ArchivedOn,
                },
                Contact = parties.Contact == null
                    ? null
                    : new ContactReference
                    {
                        Id = parties.Contact.Id,
                        Name = parties.Contact.Name,
                        ArchivedOn = parties.Contact.ArchivedOn,
                    },
                Owner = new UserReference
                {
                    Id = parties.Owner.Id,
                    Name = parties.Owner.DisplayName,
                    ArchivedOn = parties.Owner.ArchivedOn,
                },
                Version = parties.Appointment.Version,
            })
            .ToArrayAsync(cancellationToken);
    }

    /// <summary>
    /// Reads one appointment on the calendar with every value it holds, the records it names, and the users who created
    /// and last changed it, all in one query.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the appointment.</param>
    /// <returns>The appointment, or <see langword="null"/> when none on the calendar has the identifier.</returns>
    public Task<AppointmentSingleResponse?> FindAsync(AppointmentId id, CancellationToken cancellationToken = default)
    {
        IQueryable<User> users = this._context.Set<User>();
        IQueryable<Appointment> found = this.OnCalendar().Where(appointment => appointment.Id == id);
        return this.JoinParties(found)
            .Join(
                users,
                static parties => parties.Appointment.CreatedBy,
                static user => user.Id,
                static (parties, creator) => new { Parties = parties, Creator = creator })
            .Join(
                users,
                static row => row.Parties.Appointment.LastModifiedBy,
                static user => user.Id,
                static (row, editor) => new { row.Parties, row.Creator, Editor = editor })
            .Select(static row => new AppointmentSingleResponse
            {
                Id = row.Parties.Appointment.Id,
                Title = row.Parties.Appointment.Title,
                Kind = row.Parties.Appointment.Kind,
                Period = new OfficePeriod(row.Parties.Appointment.StartsAt, row.Parties.Appointment.EndsAt),
                Organization = new OrganizationReference
                {
                    Id = row.Parties.Organization.Id,
                    Name = row.Parties.Organization.Name,
                    ArchivedOn = row.Parties.Organization.ArchivedOn,
                },
                Contact = row.Parties.Contact == null
                    ? null
                    : new ContactReference
                    {
                        Id = row.Parties.Contact.Id,
                        Name = row.Parties.Contact.Name,
                        ArchivedOn = row.Parties.Contact.ArchivedOn,
                    },
                Owner = new UserReference
                {
                    Id = row.Parties.Owner.Id,
                    Name = row.Parties.Owner.DisplayName,
                    ArchivedOn = row.Parties.Owner.ArchivedOn,
                },
                Version = row.Parties.Appointment.Version,
                Created = new RecordChange
                {
                    On = row.Parties.Appointment.CreatedOn,
                    By = new UserReference
                    {
                        Id = row.Creator.Id,
                        Name = row.Creator.DisplayName,
                        ArchivedOn = row.Creator.ArchivedOn,
                    },
                },
                LastModified = new RecordChange
                {
                    On = row.Parties.Appointment.LastModifiedOn,
                    By = new UserReference
                    {
                        Id = row.Editor.Id,
                        Name = row.Editor.DisplayName,
                        ArchivedOn = row.Editor.ArchivedOn,
                    },
                },
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Reads the organizations that appointments on the calendar are with, by name.
    /// </summary>
    /// <param name="cancellationToken">Signals that the caller no longer needs the organizations.</param>
    /// <returns>The organizations, archived ones included.</returns>
    public Task<AppointmentOrganization[]> ListOrganizationsAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Appointment> appointments = this.OnCalendar();
        IQueryable<Organization> organizations = this._context.Set<Organization>();
        return organizations
            .Where(organization => appointments.Any(appointment => appointment.OrganizationId == organization.Id))
            .OrderBy(static organization => organization.Name)
            .ThenBy(static organization => organization.Id)
            .Select(static organization => new AppointmentOrganization
            {
                Organization = new OrganizationReference
                {
                    Id = organization.Id,
                    Name = organization.Name,
                    ArchivedOn = organization.ArchivedOn,
                },
                Industry = organization.Industry,
            })
            .ToArrayAsync(cancellationToken);
    }

    /// <summary>
    /// Reads the users who own appointments on the calendar, by name.
    /// </summary>
    /// <param name="cancellationToken">Signals that the caller no longer needs the owners.</param>
    /// <returns>The owners, archived ones included.</returns>
    public Task<UserReference[]> ListOwnersAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Appointment> appointments = this.OnCalendar();
        IQueryable<User> users = this._context.Set<User>();
        return users
            .Where(user => appointments.Any(appointment => appointment.OwnerId == user.Id))
            .OrderBy(static user => user.DisplayName)
            .ThenBy(static user => user.Id)
            .Select(static user => new UserReference
            {
                Id = user.Id,
                Name = user.DisplayName,
                ArchivedOn = user.ArchivedOn,
            })
            .ToArrayAsync(cancellationToken);
    }

    /// <summary>
    /// Reads one appointment's row to change it, deleted or not, since a restore changes a deleted one. The context
    /// keeps track of the row, so a later <see cref="SaveChangeAsync"/> in the same request writes only what changed.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the row.</param>
    /// <returns>The row, or <see langword="null"/> when no appointment has the identifier.</returns>
    public Task<Appointment?> FindForChangeAsync(AppointmentId id, CancellationToken cancellationToken = default)
    {
        IQueryable<Appointment> appointments = this._context.Set<Appointment>();
        return appointments.FirstOrDefaultAsync(appointment => appointment.Id == id, cancellationToken);
    }

    /// <summary>
    /// Says whether an organization exists and is active.
    /// </summary>
    /// <param name="id">The organization's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when an appointment can choose it.</returns>
    public Task<bool> IsOrganizationActiveAsync(OrganizationId id, CancellationToken cancellationToken = default)
    {
        IQueryable<Organization> organizations = this._context.Set<Organization>();
        return organizations.AnyAsync(
            organization => organization.Id == id && organization.ArchivedOn == null,
            cancellationToken);
    }

    /// <summary>
    /// Says whether a contact exists, is active, and belongs to an organization.
    /// </summary>
    /// <param name="id">The contact's identifier.</param>
    /// <param name="organization">The organization the appointment is with.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when an appointment with the organization can choose them.</returns>
    public Task<bool> IsContactActiveAsync(
        ContactId id,
        OrganizationId organization,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Contact> contacts = this._context.Set<Contact>();
        return contacts.AnyAsync(
            contact => contact.Id == id && contact.OrganizationId == organization && contact.ArchivedOn == null,
            cancellationToken);
    }

    /// <summary>
    /// Says whether a user exists and is active.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when an appointment can be theirs.</returns>
    public Task<bool> IsUserActiveAsync(UserId id, CancellationToken cancellationToken = default)
    {
        IQueryable<User> users = this._context.Set<User>();
        return users.AnyAsync(user => user.Id == id && user.ArchivedOn == null, cancellationToken);
    }

    /// <summary>
    /// Saves a new appointment.
    /// </summary>
    /// <param name="appointment">The new row, without an identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>The identifier the database gave the appointment.</returns>
    public async Task<AppointmentId> AddAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        this._context.Add(appointment);
        await this._context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return appointment.Id;
    }

    /// <summary>
    /// Saves a change to an appointment's row, a delete and a restore among them, unless another request saved it since
    /// it was read: its version number is a concurrency token, so the UPDATE names the version that was read, and
    /// matches no row once that has moved on.
    /// </summary>
    /// <param name="current">The row as <see cref="FindForChangeAsync"/> read it.</param>
    /// <param name="changed">The row's new values.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns><see langword="true"/> when the change was saved; <see langword="false"/> when another save overtook
    /// it.</returns>
    public async Task<bool> SaveChangeAsync(
        Appointment current,
        Appointment changed,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(changed);
        EntityEntry<Appointment> entry = this._context.Entry(current);
        PropertyValues values = entry.CurrentValues;
        values.SetValues(changed);
        try
        {
            await this._context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // An expected outcome, not a failure: the caller tells the user, who decides whether to try again.
            return false;
        }
    }

    /// <summary>
    /// Leaves out the deleted appointments, whose rows are kept only for Undo.
    /// </summary>
    /// <returns>The query for the appointments on the calendar.</returns>
    private IQueryable<Appointment> OnCalendar()
    {
        IQueryable<Appointment> appointments = this._context.Set<Appointment>();
        return appointments.Where(static appointment => appointment.DeletedOn == null);
    }

    /// <summary>
    /// Narrows the appointments on the calendar to the kind, the organization, the contact and the owner a request
    /// names.
    /// </summary>
    /// <param name="request">What to keep.</param>
    /// <returns>The query for the matching appointments, whenever they are.</returns>
    private IQueryable<Appointment> Match(AppointmentCollectionRequest request)
    {
        IQueryable<Appointment> matching = this.OnCalendar();
        if (request.Kind is AppointmentKind kind)
        {
            matching = matching.Where(appointment => appointment.Kind == kind);
        }

        if (request.Organization is OrganizationId organization)
        {
            matching = matching.Where(appointment => appointment.OrganizationId == organization);
        }

        if (request.Contact is ContactId contact)
        {
            matching = matching.Where(appointment => appointment.ContactId == contact);
        }

        if (request.Owner is UserId owner)
        {
            matching = matching.Where(appointment => appointment.OwnerId == owner);
        }

        return matching;
    }

    /// <summary>
    /// Joins each appointment to the records it names: its organization and its owner, which every appointment has, and
    /// its contact, by an outer join, since it may have none.
    /// </summary>
    /// <param name="appointments">The appointments.</param>
    /// <returns>The query for the appointments with the rows they name.</returns>
    private IQueryable<AppointmentParties> JoinParties(IQueryable<Appointment> appointments)
    {
        IQueryable<Organization> organizations = this._context.Set<Organization>();
        IQueryable<User> users = this._context.Set<User>();
        IQueryable<Contact> contacts = this._context.Set<Contact>();
        return appointments
            .Join(
                organizations,
                static appointment => appointment.OrganizationId,
                static organization => organization.Id,
                static (appointment, organization) => new { Appointment = appointment, Organization = organization })
            .Join(
                users,
                static row => row.Appointment.OwnerId,
                static user => user.Id,
                static (row, owner) => new { row.Appointment, row.Organization, Owner = owner })
            .LeftJoin(
                contacts,
                static row => row.Appointment.ContactId,
                static contact => (ContactId?)contact.Id,
                static (row, contact) => new AppointmentParties
                {
                    Appointment = row.Appointment,
                    Organization = row.Organization,
                    Owner = row.Owner,
                    Contact = contact,
                });
    }
}
