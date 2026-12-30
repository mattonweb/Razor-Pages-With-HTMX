namespace HTMX.Adapter.Customers.Providers;

using System;
using System.Linq;
using System.Linq.Expressions;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Entities;
using HTMX.Adapter.Customers.Extensions;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// The orders an organization's list of contacts can be read in, and the conditions that start a page just past a
/// cursor in each: the seek of key-based paging. <see cref="ContactProvider"/> reads every page through it.
/// </summary>
/// <remarks>
/// Name is the list's own order, and an index holds it, so it has a seek of its own on the bare columns. The other
/// columns sort through a <see cref="ContactPlace"/>, whose two values stand for any of them, with the names A to Z
/// where contacts tie. No index holds those orders, so the database reads all of the organization's contacts for them,
/// of which there are few.
/// </remarks>
internal static class ContactOrder
{
    // SQLite's collation that ignores the case of A to Z, as the Name column's does.
    private const string IgnoringCase = "NOCASE";

    /// <summary>
    /// Sorts contacts as a request asks, starting just past the cursor's contact. A page before its cursor is read
    /// backwards from it, nearest first.
    /// </summary>
    /// <param name="contacts">The organization's contacts.</param>
    /// <param name="request">The sort, and which side of the cursor the page lies.</param>
    /// <param name="key">How the list sorts the cursor's contact, or <see langword="null"/> to start at the
    /// beginning.</param>
    /// <returns>The contacts, in the order to read them.</returns>
    internal static IQueryable<Contact> Read(
        IQueryable<Contact> contacts,
        ContactCollectionRequest request,
        ContactSortKey? key)
    {
        bool backwards = request.Cursor?.Position == CursorPosition.Before;
        bool descending = (request.Direction == SortDirection.Descending) != backwards;
        if (request.Sort == ContactSortColumn.Name)
        {
            return ByName(contacts, key, descending);
        }

        // Archived contacts go first when the statuses are turned round, but contacts with nothing in the column stay
        // last, whichever way it goes.
        bool groupsDescending = request.Sort == ContactSortColumn.Status ? descending : backwards;
        IQueryable<ContactPlace> places = Place(contacts, request.Sort);
        if (key is not null)
        {
            places = places.Where(Beyond(key, groupsDescending, descending, backwards));
        }

        IOrderedQueryable<ContactPlace> grouped = groupsDescending
            ? places.OrderByDescending(static place => place.IsLater)
            : places.OrderBy(static place => place.IsLater);
        IOrderedQueryable<ContactPlace> sorted = descending
            ? grouped.ThenByDescending(static place => place.Text)
            : grouped.ThenBy(static place => place.Text);
        IOrderedQueryable<ContactPlace> settled = backwards
            ? sorted.ThenByDescending(static place => place.Contact.Name)
                .ThenByDescending(static place => place.Contact.Id)
            : sorted.ThenBy(static place => place.Contact.Name)
                .ThenBy(static place => place.Contact.Id);
        return settled.Select(static place => place.Contact);
    }

    /// <summary>
    /// Puts each contact beside where a column sorts them.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="column">What to sort by.</param>
    /// <returns>The contacts and their places.</returns>
    internal static IQueryable<ContactPlace> Place(IQueryable<Contact> contacts, ContactSortColumn column)
    {
        return column switch
        {
            ContactSortColumn.Email =>
                contacts.Select(static contact => new ContactPlace
                {
                    Contact = contact,
                    IsLater = contact.Email == null,
                    Text = EF.Functions.Collate((string?)(object?)contact.Email ?? string.Empty, IgnoringCase),
                }),
            ContactSortColumn.Phone =>
                contacts.Select(static contact => new ContactPlace
                {
                    Contact = contact,
                    IsLater = contact.PhoneNumbers.FirstNumber() == null,
                    Text = contact.PhoneNumbers.FirstNumber() ?? string.Empty,
                }),
            ContactSortColumn.Status =>
                contacts.Select(static contact => new ContactPlace
                {
                    Contact = contact,
                    IsLater = contact.ArchivedOn != null,
                    Text = string.Empty,
                }),
            _ =>
                contacts.Select(static contact => new ContactPlace
                {
                    Contact = contact,
                    IsLater = false,
                    Text = string.Empty,
                }),
        };
    }

    /// <summary>
    /// Sorts contacts by name, then by identifier, both one way, starting just past the cursor's contact.
    /// </summary>
    /// <remarks>
    /// As in <see cref="OrganizationSeek"/>, the condition says "at least the key's name, and then past the key", so
    /// that its first half is a range the index can seek to, and the names and identifiers are compared with the
    /// adapter's own extension methods, <see cref="DisplayNameExtensions"/> and <see cref="ContactIdExtensions"/>,
    /// which Entity Framework turns into SQL on the bare columns.
    /// </remarks>
    /// <param name="contacts">The organization's contacts.</param>
    /// <param name="key">How the list sorts the cursor's contact, or <see langword="null"/> without one.</param>
    /// <param name="descending">Whether to read them Z to A.</param>
    /// <returns>The contacts, in the order to read them.</returns>
    private static IQueryable<Contact> ByName(IQueryable<Contact> contacts, ContactSortKey? key, bool descending)
    {
        IQueryable<Contact> beyond = contacts;
        if (key is not null)
        {
            ContactId id = key.Id;
            DisplayName name = key.Name;
            beyond = descending
                ? contacts.Where(contact => contact.Name.IsLessThanOrEqualTo(name)
                    && (contact.Name.IsLessThan(name) || contact.Id.IsLessThan(id)))
                : contacts.Where(contact => contact.Name.IsGreaterThanOrEqualTo(name)
                    && (contact.Name.IsGreaterThan(name) || contact.Id.IsGreaterThan(id)));
        }

        return descending
            ? beyond.OrderByDescending(static contact => contact.Name).ThenByDescending(static contact => contact.Id)
            : beyond.OrderBy(static contact => contact.Name).ThenBy(static contact => contact.Id);
    }

    /// <summary>
    /// Keeps the places that come after the key's in the order the page is read: a later group, or the same group and a
    /// later text, or the same text and a later name or, for the same name, a later identifier.
    /// </summary>
    /// <param name="key">How the list sorts the cursor's contact.</param>
    /// <param name="groupsDescending">Whether the later group is read first.</param>
    /// <param name="descending">Whether the texts are read largest first.</param>
    /// <param name="namesDescending">Whether the names are read Z to A.</param>
    /// <returns>The condition.</returns>
    private static Expression<Func<ContactPlace, bool>> Beyond(
        ContactSortKey key,
        bool groupsDescending,
        bool descending,
        bool namesDescending)
    {
        ContactId id = key.Id;
        DisplayName name = key.Name;
        string text = key.Text;
        bool isLater = key.IsLater;
        return place => (place.IsLater != isLater && place.IsLater != groupsDescending)
            || (place.IsLater == isLater
                && ((!descending && string.Compare(place.Text, text) > 0)
                    || (descending && string.Compare(place.Text, text) < 0)
                    || (string.Compare(place.Text, text) == 0
                        && ((!namesDescending && (place.Contact.Name.IsGreaterThan(name)
                                || (place.Contact.Name == name && place.Contact.Id.IsGreaterThan(id))))
                            || (namesDescending && (place.Contact.Name.IsLessThan(name)
                                || (place.Contact.Name == name && place.Contact.Id.IsLessThan(id))))))));
    }
}
