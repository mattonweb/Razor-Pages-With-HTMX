namespace HTMX.Application.Web.Pages.Organizations;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Authentication;
using HTMX.Application.Web.Pages.Contacts;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// The Contacts tab of an organization's page, at /organizations/{id}/contacts: the people who belong to it,
/// archived ones among the rest, sorted by any column and ten to a page. Paging is key-based, as for the organizations
/// list, and kept with the sort in the query string. Each row's menu archives or restores its contact at once, says so in a toast whose Undo does the
/// opposite, and draws the list again as it was. An archived contact's menu also deletes them permanently, after a
/// confirm dialog, and draws the list again without them.
/// </summary>
/// <remarks>
/// Previous and Next change the URL, and the header's Archive and Restore post to the URL's values too, so with HTMX
/// they answer with the tab's whole content, header and all. An action on a row posts to the list's own address with
/// the handler and the contact added, so the POST binds where the list is just as the GET does, and reads the same
/// page again. With HTMX it answers with the tab's whole content too, and names the page's address for the address
/// bar: the toast's Undo can be pressed after Next, and its answer draws the page where the action ran, header and
/// all, so the header's forms and the address agree with the list. Without HTMX, the redirect goes back to the same
/// page of the list. A delete reads the page from the same cursor too: the rows after the deleted one move up, and a
/// page left with no row is the service's to answer, with the first page. On a list sorted by status an archive or a
/// restore can take the row to another page, and the keyboard then goes to the row now in its place.
/// </remarks>
public sealed class ContactsModel : OrganizationPageModel
{
    /// <summary>
    /// The query string name of the contact the page starts after: where Next goes.
    /// </summary>
    public const string AfterKey = "after";

    /// <summary>
    /// The query string name of the contact the page ends before: where Previous goes.
    /// </summary>
    public const string BeforeKey = "before";

    private const string ArchiveContactHandler = "ArchiveContact";
    private const string RestoreContactHandler = "RestoreContact";
    private const string DeleteContactHandler = "DeleteContact";

    // The query string name of the contact a row's action is for; the handlers' parameter has the same name.
    private const string ContactKey = "contact";

    private const int ContactsPerPage = 10;

    private readonly IContactService _contacts;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContactsModel"/> class.
    /// </summary>
    /// <param name="organizations">Reads, archives and restores the organization.</param>
    /// <param name="contacts">Reads, archives and restores its contacts.</param>
    public ContactsModel(IOrganizationService organizations, IContactService contacts)
        : base(organizations)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        this._contacts = contacts;
    }

    /// <inheritdoc/>
    public override string PageName => "./Contacts";

    /// <inheritdoc/>
    public override string ContentPartial => "_OrganizationContacts";

    /// <summary>
    /// Gets or sets where the list is, from the query string, as the browser sent it. Model binding writes it, for a
    /// row's action as for the GET; the page only reads it.
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public PagingInputModel Paging { get; set; } = new PagingInputModel();

    /// <summary>
    /// Gets the page of contacts to show, with the request it answers, or <see langword="null"/> until it is read.
    /// </summary>
    public ContactCollectionResponse? Contacts { get; private set; }

    /// <summary>
    /// Gets what the list is sorted by: name, until the query string names another column.
    /// </summary>
    public ContactSortColumn Sort => ListQuery.ParseOrDefault(this.Paging.Sort, ContactSortColumn.Name);

    /// <summary>
    /// Gets which way the list is sorted.
    /// </summary>
    public SortDirection Direction => ListQuery.ParseOrDefault(this.Paging.Direction, SortDirection.Ascending);

    /// <summary>
    /// Gets the contact whose row's menu button takes the focus when the list is drawn again: the row a row's action
    /// was just for or, once a delete has taken that row away, the row now in its place. It is
    /// <see langword="null"/> when no action has run, or when a delete left no row to take the focus.
    /// </summary>
    public ContactId? Focused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the list's heading takes the focus when the list is drawn again, as it does
    /// after a delete that left no row to take it.
    /// </summary>
    public bool ListHeadingFocused { get; private set; }

    /// <inheritdoc/>
    /// <remarks>
    /// A sort header can be pressed again, to turn the order round, so the keyboard stays on it. Previous and Next put
    /// it on the page's heading.
    /// </remarks>
    protected override bool KeepsKeyboard =>
        Enum.GetValues<ContactSortColumn>().Any(column => HtmxHeaders.IsSentBy(this.Request, SortId(column)));

    /// <summary>
    /// Gives the id of a sort header's link, by which HTMX puts the keyboard back on it.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <returns>The id, such as contact-sort-name.</returns>
    public static string SortId(ContactSortColumn column)
    {
        return $"contact-sort-{ListQuery.Name(column)}";
    }

    /// <summary>
    /// Archives one of the organization's contacts, and says so in a toast whose Undo restores them.
    /// </summary>
    /// <param name="contact">The contact's identifier, from the row's address.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The tab's content and the toast for HTMX; a redirect back to the same page of the list otherwise; 400
    /// for an identifier that cannot be one.</returns>
    public Task<IActionResult> OnPostArchiveContactAsync(long contact, CancellationToken cancellationToken)
    {
        return this.ChangeContactAsync(contact, ChangeKind.Archived, cancellationToken);
    }

    /// <summary>
    /// Restores one of the organization's archived contacts, and says so in a toast whose Undo archives them again.
    /// </summary>
    /// <param name="contact">The contact's identifier, from the row's address.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The tab's content and the toast for HTMX; a redirect back to the same page of the list otherwise; 400
    /// for an identifier that cannot be one.</returns>
    public Task<IActionResult> OnPostRestoreContactAsync(long contact, CancellationToken cancellationToken)
    {
        return this.ChangeContactAsync(contact, ChangeKind.Restored, cancellationToken);
    }

    /// <summary>
    /// Deletes one of the organization's archived contacts permanently, from the version their row's confirm dialog
    /// showed, reads the same page of the list again, and answers with it and a toast with no Undo. The deleted row is
    /// gone from the page read again, so the keyboard goes to the row now in its place.
    /// </summary>
    /// <remarks>
    /// A delete also changes how many contacts the organization has, which the Contacts tab's label counts; the tab's
    /// whole content, which HTMX gets, holds the label.
    /// </remarks>
    /// <param name="contact">The contact's identifier, from the row's address.</param>
    /// <param name="version">The version the dialog showed them at, from its form.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The tab's content and the toast for HTMX; a redirect back to the same page of the list otherwise; 400
    /// for an identifier or a version number that cannot be one.</returns>
    public async Task<IActionResult> OnPostDeleteContactAsync(
        long contact,
        int version,
        CancellationToken cancellationToken)
    {
        if (contact < 1 || version < 1)
        {
            return this.BadRequest();
        }

        // Read the page as it was shown first: once the contact is deleted, the page read again holds neither their
        // name, which the toast gives, nor their place, which the focus goes back to.
        OrganizationSingleResponse? shown = await this.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (shown is null)
        {
            return this.ShowGone();
        }

        ContactId id = new ContactId(contact);
        string name = NameOf(this.Find(id));
        int place = this.PlaceOf(id);
        ContactDeleteRequest request = new ContactDeleteRequest
        {
            Id = id,
            Organization = shown.Id,
            Version = new VersionNumber(version),
        };
        DeleteOutcome outcome = await this._contacts.DeleteAsync(request, cancellationToken).ConfigureAwait(false);
        OrganizationSingleResponse? organization = await this.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (organization is null)
        {
            return this.ShowGone();
        }

        // A refused delete leaves the row, and the keyboard goes back to its menu button. A delete takes the row away,
        // so the keyboard goes to the row now in its place, or to the list's heading when no row is left.
        this.Focused = outcome == DeleteOutcome.Deleted ? this.RowAt(place) : id;
        this.ListHeadingFocused = this.Focused is null;
        string message = ContactMessages.Delete(outcome, name, organization.Name);
        return this.Answer(message, undoAction: null);
    }

    /// <inheritdoc/>
    /// <remarks>Where the list is comes from the page the service answered with, which is the first page when the
    /// cursor's contact has gone.</remarks>
    public override Dictionary<string, string> TabValues()
    {
        return this.PageValues(this.Contacts?.Request.Cursor);
    }

    /// <summary>
    /// Builds the route values for a link to one page of the list, for the pager's Previous and Next.
    /// </summary>
    /// <param name="cursor">Where the page lies, or <see langword="null"/> for the first page.</param>
    /// <returns>The organization's identifier, the sort unless it is the default and, for any page but the first, the
    /// cursor.</returns>
    public Dictionary<string, string> PageValues(ContactCursor? cursor)
    {
        Dictionary<string, string> values = base.TabValues();
        ListQuery.AddUnlessDefault(
            values,
            ListQuery.SortKey,
            ListQuery.Name(this.Sort),
            ListQuery.Name(ContactSortColumn.Name));
        ListQuery.AddUnlessDefault(
            values,
            ListQuery.DirectionKey,
            ListQuery.Name(this.Direction),
            ListQuery.Name(SortDirection.Ascending));
        if (cursor is ContactCursor named)
        {
            string key = named.Position == CursorPosition.After ? AfterKey : BeforeKey;
            values[key] = named.Id.Value.ToString(CultureInfo.InvariantCulture);
        }

        return values;
    }

    /// <summary>
    /// Builds the route values for a sort header's link. The sorted column's link turns the order round; another
    /// column's link sorts by it, A to Z or active before archived.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <returns>The values, starting again at the first page.</returns>
    public Dictionary<string, string> SortValues(ContactSortColumn column)
    {
        SortDirection direction =
            ListQuery.NextDirection(column, this.Sort, this.Direction, SortDirection.Ascending);
        Dictionary<string, string> values = this.PageValues(cursor: null);
        values[ListQuery.SortKey] = ListQuery.Name(column);
        values[ListQuery.DirectionKey] = ListQuery.Name(direction);
        return values;
    }

    /// <summary>
    /// Says how a column's header is sorted, for its <c>aria-sort</c> attribute.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <returns><c>ascending</c> or <c>descending</c> for the sorted column, and <see langword="null"/> for the
    /// others, which leaves the attribute out.</returns>
    public string? AriaSort(ContactSortColumn column)
    {
        return ListQuery.AriaSort(column, this.Sort, this.Direction);
    }

    /// <summary>
    /// Writes the address a row's menu posts to: Archive for an active contact, Restore for an archived one, with
    /// where the list is.
    /// </summary>
    /// <param name="contact">The row's contact.</param>
    /// <returns>The address.</returns>
    public string RowAction(ContactSummary contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        string handler = contact.ArchivedOn is null ? ArchiveContactHandler : RestoreContactHandler;
        return this.ContactAddress(handler, contact.Id);
    }

    /// <summary>
    /// Writes the address an archived contact's confirm dialog posts to, to delete them, with where the list is.
    /// </summary>
    /// <param name="contact">The row's contact.</param>
    /// <returns>The address.</returns>
    public string DeleteAction(ContactSummary contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return this.ContactAddress(DeleteContactHandler, contact.Id);
    }

    /// <inheritdoc/>
    protected override async Task ReadMoreAsync(OrganizationId id, CancellationToken cancellationToken)
    {
        ContactCollectionRequest request = new ContactCollectionRequest
        {
            Organization = id,
            Sort = this.Sort,
            Direction = this.Direction,
            Cursor = CreateCursor(this.Paging),
            PageSize = new PageSize(ContactsPerPage),
        };
        this.Contacts = await this._contacts.ListAsync(request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads where the page lies from the query string: after one contact, before one, or, with neither, at the start.
    /// An identifier that names none of the organization's contacts is the service's to deal with; it shows the first
    /// page.
    /// </summary>
    /// <param name="input">The query string, as bound.</param>
    /// <returns>The cursor, or <see langword="null"/> for the first page.</returns>
    private static ContactCursor? CreateCursor(PagingInputModel input)
    {
        if (input.After is long after)
        {
            return new ContactCursor(new ContactId(after), CursorPosition.After);
        }

        if (input.Before is long before)
        {
            return new ContactCursor(new ContactId(before), CursorPosition.Before);
        }

        return null;
    }

    /// <summary>
    /// Gives a contact's name for a toast.
    /// </summary>
    /// <param name="contact">The contact's row, or <see langword="null"/> when the page has none for them.</param>
    /// <returns>The name, or "The contact" without a row.</returns>
    private static string NameOf(ContactSummary? contact)
    {
        return contact?.Name.Value ?? "The contact";
    }

    /// <summary>
    /// Writes the address of one of the row handlers for a contact, with where the list is.
    /// </summary>
    /// <param name="handler">The handler, such as <c>ArchiveContact</c>.</param>
    /// <param name="contact">The contact.</param>
    /// <returns>The address.</returns>
    private string ContactAddress(string handler, ContactId contact)
    {
        Dictionary<string, string> values = this.TabValues();
        values[ContactKey] = contact.Value.ToString(CultureInfo.InvariantCulture);
        return this.HandlerAddress(handler, values);
    }

    /// <summary>
    /// Archives or restores a contact, reads the same page of the list again, and answers with it and a toast that
    /// says what happened. When the organization no longer exists, its page says so.
    /// </summary>
    /// <param name="contact">The contact's identifier, as sent.</param>
    /// <param name="change">Archived or Restored.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The tab's content and the toast for HTMX; a redirect back to the same page of the list
    /// otherwise.</returns>
    private async Task<IActionResult> ChangeContactAsync(
        long contact,
        ChangeKind change,
        CancellationToken cancellationToken)
    {
        if (contact < 1)
        {
            return this.BadRequest();
        }

        // Read the page as it was shown first: sorted by status, the change can take the row to another page, and with it
        // the name, which the toast gives, and the place, which the focus goes back to.
        OrganizationSingleResponse? shown = await this.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (shown is null)
        {
            return this.ShowGone();
        }

        ContactId id = new ContactId(contact);
        ContactSummary? before = this.Find(id);
        int place = this.PlaceOf(id);
        ContactStatusRequest request = new ContactStatusRequest
        {
            Id = id,
            Organization = shown.Id,
            ChangedBy = SignedInUser.Of(this.User),
        };
        UpdateOutcome outcome = change == ChangeKind.Archived
            ? await this._contacts.ArchiveAsync(request, cancellationToken).ConfigureAwait(false)
            : await this._contacts.RestoreAsync(request, cancellationToken).ConfigureAwait(false);
        OrganizationSingleResponse? organization = await this.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (organization is null)
        {
            return this.ShowGone();
        }

        // The list is drawn again with the keyboard on the row's menu button, where it was before the menu opened, or
        // on the row now in its place when the row has gone to another page.
        ContactSummary? after = this.Find(id);
        this.Focused = after is null && before is not null ? this.RowAt(place) : id;

        // Undo is offered only for a change that was made: it posts the opposite change, from the same page.
        string? undo = null;
        if (outcome == UpdateOutcome.Saved)
        {
            string opposite = change == ChangeKind.Archived ? RestoreContactHandler : ArchiveContactHandler;
            undo = this.ContactAddress(opposite, id);
        }

        string name = NameOf(after ?? before);
        string message = ContactMessages.Status(change, outcome, name, organization.Name);
        return this.Answer(message, undo);
    }

    /// <summary>
    /// Finds a contact on the page of the list just read.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <returns>Their row, or <see langword="null"/> when they are not on the page.</returns>
    private ContactSummary? Find(ContactId contact)
    {
        ContactSummary[] shown = this.Contacts?.Items ?? [];
        return shown.FirstOrDefault(summary => summary.Id == contact);
    }

    /// <summary>
    /// Gives where a contact's row is on the page of the list just read.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The row's place, counting from 0, or -1 when they are not on the page.</returns>
    private int PlaceOf(ContactId contact)
    {
        ContactSummary[] shown = this.Contacts?.Items ?? [];
        return Array.FindIndex(shown, summary => summary.Id == contact);
    }

    /// <summary>
    /// Gives the contact in a place on the page of the list just read: the row at that place or, when the page is now
    /// shorter, its last row.
    /// </summary>
    /// <param name="place">The place, counting from 0.</param>
    /// <returns>The contact, or <see langword="null"/> when the page has no rows.</returns>
    private ContactId? RowAt(int place)
    {
        ContactSummary[] shown = this.Contacts?.Items ?? [];
        if (shown.Length == 0)
        {
            return null;
        }

        return shown[Math.Clamp(place, 0, shown.Length - 1)].Id;
    }

    /// <summary>
    /// How the list is sorted and where it is, from the query string, as the browser sent it. Every value is optional;
    /// with none, the list is by name and starts at its first page.
    /// </summary>
    public sealed class PagingInputModel
    {
        /// <summary>
        /// Gets or sets what to sort by: the name of one of the list's columns.
        /// </summary>
        public string? Sort { get; set; }

        /// <summary>
        /// Gets or sets which way to sort: ascending or descending. The query string calls it dir.
        /// </summary>
        [FromQuery(Name = ListQuery.DirectionKey)]
        public string? Direction { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the contact the page starts after, for Next.
        /// </summary>
        public long? After { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the contact the page ends before, for Previous.
        /// </summary>
        public long? Before { get; set; }
    }
}
