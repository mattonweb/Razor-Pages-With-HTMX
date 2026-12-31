namespace HTMX.Application.Web.Pages.Calendar;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Names the Calendar tab of one record: the page the tab is on, the record's identifier, and the query string name
/// that a form or an action opened from the tab carries the identifier under.
/// </summary>
public sealed record CalendarTabId
{
    /// <summary>
    /// Gets the tab's page, such as <c>/Contacts/Calendar</c>.
    /// </summary>
    required public string Page { get; init; }

    /// <summary>
    /// Gets the query string name of the record whose tab a form or an action was opened from.
    /// </summary>
    required public string Key { get; init; }

    /// <summary>
    /// Gets the record's identifier, as the tab's route has it.
    /// </summary>
    required public long Record { get; init; }

    /// <summary>
    /// Names an organization's tab.
    /// </summary>
    /// <param name="organization">The organization's identifier.</param>
    /// <returns>The tab.</returns>
    public static CalendarTabId Of(OrganizationId organization)
    {
        return new CalendarTabId
        {
            Page = CalendarPlaces.OrganizationPage,
            Key = CalendarQuery.OrganizationTabKey,
            Record = organization.Value,
        };
    }

    /// <summary>
    /// Names a contact's tab.
    /// </summary>
    /// <param name="contact">The contact's identifier.</param>
    /// <returns>The tab.</returns>
    public static CalendarTabId Of(ContactId contact)
    {
        return new CalendarTabId
        {
            Page = CalendarPlaces.ContactPage,
            Key = CalendarQuery.ContactTabKey,
            Record = contact.Value,
        };
    }
}
