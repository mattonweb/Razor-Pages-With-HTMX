namespace HTMX.Adapter.Customers.Providers;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data;
using HTMX.Adapter.Customers.Entities;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// The queries for whom a new appointment can name: active organizations, their active contacts, and active users.
/// </summary>
internal sealed class AppointmentPartyProvider
{
    private readonly CustomersDatabaseContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentPartyProvider"/> class.
    /// </summary>
    /// <param name="context">The context of the request the queries run for.</param>
    public AppointmentPartyProvider(CustomersDatabaseContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this._context = context;
    }

    /// <summary>
    /// Reads every active organization, by name.
    /// </summary>
    /// <param name="cancellationToken">Signals that the caller no longer needs the organizations.</param>
    /// <returns>The organizations, each with its industry.</returns>
    public Task<AppointmentOrganization[]> ListOrganizationsAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Organization> organizations = this._context.Set<Organization>();
        return organizations
            .Where(static organization => organization.ArchivedOn == null)
            .OrderBy(static organization => organization.Name)
            .ThenBy(static organization => organization.Id)
            .Select(static organization => new AppointmentOrganization
            {
                Organization = new OrganizationReference
                {
                    Id = organization.Id,
                    Name = organization.Name,
                },
                Industry = organization.Industry,
            })
            .ToArrayAsync(cancellationToken);
    }

    /// <summary>
    /// Reads an organization's active contacts, by name.
    /// </summary>
    /// <param name="organization">The organization's identifier.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the contacts.</param>
    /// <returns>The contacts; none when no organization has the identifier.</returns>
    public Task<ContactReference[]> ListContactsAsync(
        OrganizationId organization,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Contact> contacts = this._context.Set<Contact>();
        return contacts
            .Where(contact => contact.OrganizationId == organization && contact.ArchivedOn == null)
            .OrderBy(static contact => contact.Name)
            .ThenBy(static contact => contact.Id)
            .Select(static contact => new ContactReference
            {
                Id = contact.Id,
                Name = contact.Name,
            })
            .ToArrayAsync(cancellationToken);
    }

    /// <summary>
    /// Reads every active user, by name.
    /// </summary>
    /// <param name="cancellationToken">Signals that the caller no longer needs the users.</param>
    /// <returns>The users.</returns>
    public Task<UserReference[]> ListOwnersAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<User> users = this._context.Set<User>();
        return users
            .Where(static user => user.ArchivedOn == null)
            .OrderBy(static user => user.DisplayName)
            .ThenBy(static user => user.Id)
            .Select(static user => new UserReference
            {
                Id = user.Id,
                Name = user.DisplayName,
            })
            .ToArrayAsync(cancellationToken);
    }
}
