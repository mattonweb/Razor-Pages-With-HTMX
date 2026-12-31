namespace HTMX.Application.Web.Pages.Calendar;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The Calendar tab that holds the calendar's card: an organization's, which shows the appointments with it, or a
/// contact's, which shows the appointments with them.
/// </summary>
/// <remarks>
/// A contact keeps their appointments when they move to another organization, so their tab is narrowed by the contact
/// alone, and an appointment on it may be with an organization they have left.
/// </remarks>
public sealed record CalendarTab
{
    /// <summary>
    /// Gets the organization whose tab it is, or the one the contact belongs to, which a new appointment starts with.
    /// </summary>
    required public OrganizationReference Organization { get; init; }

    /// <summary>
    /// Gets the contact whose tab it is, or <see langword="null"/> on an organization's.
    /// </summary>
    public ContactReference? Contact { get; init; }

    /// <summary>
    /// Gets which tab it is, for the addresses that lead to it.
    /// </summary>
    public CalendarTabId Id =>
        this.Contact is null ? CalendarTabId.Of(this.Organization.Id) : CalendarTabId.Of(this.Contact.Id);

    /// <summary>
    /// Gets the element that holds the tab's whole content.
    /// </summary>
    public string Target => this.Contact is null ? "#organization" : "#contact";

    /// <summary>
    /// Gets the organization the tab is narrowed to, or <see langword="null"/> on a contact's.
    /// </summary>
    public OrganizationReference? OnlyOrganization => this.Contact is null ? this.Organization : null;

    /// <summary>
    /// Gets a value indicating whether an appointment can be added. A new one can name neither an archived organization
    /// nor an archived contact.
    /// </summary>
    public bool CanAdd => this.Organization.ArchivedOn is null && this.Contact?.ArchivedOn is null;
}
