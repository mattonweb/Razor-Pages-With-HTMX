namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Says which page shows a view of the calendar: the calendar's own, or an organization's Calendar tab. The forms and
/// the actions opened from either go back to the one they came from, which the view they keep in their address names.
/// </summary>
/// <remarks>
/// Each page is named from the root, since the views and page models that use these names are not all in one folder.
/// </remarks>
public static class CalendarPlaces
{
    /// <summary>
    /// The calendar's own page.
    /// </summary>
    public const string CalendarPage = "/Calendar/Index";

    /// <summary>
    /// An organization's Calendar tab.
    /// </summary>
    public const string OrganizationPage = "/Organizations/Calendar";

    private const string IdKey = "id";

    /// <summary>
    /// Gives the page that shows a view, with the values that bring the view back.
    /// </summary>
    /// <param name="tab">The organization whose tab shows it, or <see langword="null"/> for the calendar's own
    /// page.</param>
    /// <param name="view">The view's values, as <see cref="CalendarQuery"/> writes them.</param>
    /// <returns>The address. A tab's names its organization in the route, and so not in the query string.</returns>
    public static PageAddress At(OrganizationId? tab, Dictionary<string, string> view)
    {
        ArgumentNullException.ThrowIfNull(view);
        Dictionary<string, string> values = new Dictionary<string, string>(view);
        values.Remove(CalendarQuery.OrganizationTabKey);
        if (tab is not OrganizationId organization)
        {
            return new PageAddress { Page = CalendarPage, Values = values };
        }

        values.Remove(CalendarQuery.OrganizationKey);
        values[IdKey] = ListQuery.Number(organization.Value);
        return new PageAddress { Page = OrganizationPage, Values = values };
    }

    /// <summary>
    /// Gives the view a form was opened from, as it was.
    /// </summary>
    /// <param name="sent">The view, as the form's address keeps it.</param>
    /// <returns>The address.</returns>
    public static PageAddress Back(CalendarInput sent)
    {
        return At(TabOf(sent), CalendarQuery.Keep(sent));
    }

    /// <summary>
    /// Gives the view an action was sent from, with nothing open in the side panel.
    /// </summary>
    /// <param name="sent">The view, as the action's address keeps it.</param>
    /// <returns>The address.</returns>
    public static PageAddress BackClosed(CalendarInput sent)
    {
        return At(TabOf(sent), CalendarQuery.KeepClosed(sent));
    }

    /// <summary>
    /// Gives the view with an appointment open in the side panel, in its own month: on the tab the form or the action
    /// was opened from while the appointment is still with that organization, and otherwise on the calendar.
    /// </summary>
    /// <param name="sent">The view, as the form's or the action's address keeps it.</param>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="period">When it is.</param>
    /// <param name="organization">The organization it is with.</param>
    /// <returns>The address.</returns>
    public static PageAddress Showing(
        CalendarInput sent,
        AppointmentId id,
        OfficePeriod period,
        OrganizationId organization)
    {
        OrganizationId? tab = TabOf(sent);
        return At(tab == organization ? tab : null, CalendarQuery.Opening(id, period));
    }

    /// <summary>
    /// Reads whose tab a view was on.
    /// </summary>
    /// <param name="sent">The view.</param>
    /// <returns>The organization, or <see langword="null"/> for the calendar's own page, or for a number that cannot be
    /// an identifier.</returns>
    private static OrganizationId? TabOf(CalendarInput sent)
    {
        ArgumentNullException.ThrowIfNull(sent);
        return sent.OrganizationTab is long number and > 0 ? new OrganizationId(number) : null;
    }
}
