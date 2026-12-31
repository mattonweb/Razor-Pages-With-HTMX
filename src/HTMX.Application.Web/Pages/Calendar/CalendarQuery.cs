namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.EventCalendar;

/// <summary>
/// The query string the calendar keeps its view in: the names of its values, and how a view is written to it. As on the
/// lists, a value that is the default is left out, so this month with no filter is at <c>/calendar</c> alone.
/// </summary>
/// <remarks>
/// An organization is named by its name, which no two share, rather than by its identifier. The filter is a text input,
/// so the address reads the same whether HTMX or a form without script wrote it.
/// </remarks>
public static class CalendarQuery
{
    /// <summary>
    /// The query string name of the kind to keep.
    /// </summary>
    public const string KindKey = "kind";

    /// <summary>
    /// The query string name of the owner to keep.
    /// </summary>
    public const string OwnerKey = "owner";

    /// <summary>
    /// The query string name of the organization to keep.
    /// </summary>
    public const string OrganizationKey = "organization";

    /// <summary>
    /// The query string name of the appointment whose side panel is open.
    /// </summary>
    public const string AppointmentKey = "appointment";

    /// <summary>
    /// The query string name of the organization whose Calendar tab a form or an action was opened from.
    /// </summary>
    public const string OrganizationTabKey = "organizationTab";

    /// <summary>
    /// The query string name of the contact whose Calendar tab a form or an action was opened from.
    /// </summary>
    public const string ContactTabKey = "contactTab";

    /// <summary>
    /// Writes a view.
    /// </summary>
    /// <param name="view">The view.</param>
    /// <param name="thisMonth">The month that is left out, since the calendar shows it without being asked.</param>
    /// <returns>The query string's values, leaving out every one that is the default.</returns>
    public static Dictionary<string, string> Write(CalendarView view, DateOnly thisMonth)
    {
        ArgumentNullException.ThrowIfNull(view);
        Dictionary<string, string> values = [];
        ListQuery.AddUnlessDefault(
            values,
            EventCalendarAddress.MonthKey,
            EventCalendarAddress.MonthValue(view.Month),
            EventCalendarAddress.MonthValue(thisMonth));
        ListQuery.AddUnlessDefault(
            values,
            KindKey,
            view.Kind is AppointmentKind kind ? ListQuery.Name(kind) : null,
            null);
        ListQuery.AddUnlessDefault(
            values,
            OwnerKey,
            view.Owner is UserReference owner ? ListQuery.Number(owner.Id.Value) : null,
            null);
        ListQuery.AddUnlessDefault(values, OrganizationKey, view.Organization?.Name.Value, null);
        return values;
    }

    /// <summary>
    /// Writes a view again as the query string had it, for a form opened from the calendar to keep in its address. A
    /// value the calendar would not recognize is kept too, and does no harm: the calendar reads the view again.
    /// </summary>
    /// <param name="sent">The query string's values, as sent.</param>
    /// <returns>The values, leaving out the empty ones, and the day whose list was open, which a new appointment's form
    /// is given to start from.</returns>
    public static Dictionary<string, string> Keep(CalendarInput sent)
    {
        ArgumentNullException.ThrowIfNull(sent);
        Dictionary<string, string> values = [];
        ListQuery.AddUnlessDefault(values, EventCalendarAddress.MonthKey, sent.Month, null);
        ListQuery.AddUnlessDefault(values, KindKey, sent.Kind, null);
        ListQuery.AddUnlessDefault(values, OwnerKey, NumberOrNone(sent.Owner), null);
        ListQuery.AddUnlessDefault(values, OrganizationKey, sent.Organization, null);
        ListQuery.AddUnlessDefault(values, AppointmentKey, NumberOrNone(sent.Appointment), null);
        ListQuery.AddUnlessDefault(values, OrganizationTabKey, NumberOrNone(sent.OrganizationTab), null);
        ListQuery.AddUnlessDefault(values, ContactTabKey, NumberOrNone(sent.ContactTab), null);
        return values;
    }

    /// <summary>
    /// Writes a view again as <see cref="Keep"/> does, with nothing open in the side panel, for after the appointment
    /// that was open there is deleted.
    /// </summary>
    /// <param name="sent">The query string's values, as sent.</param>
    /// <returns>The values.</returns>
    public static Dictionary<string, string> KeepClosed(CalendarInput sent)
    {
        Dictionary<string, string> values = Keep(sent);
        values.Remove(AppointmentKey);
        return values;
    }

    /// <summary>
    /// Writes the view of the month a period starts in, narrowed to nothing.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> InMonthOf(OfficePeriod period)
    {
        return new Dictionary<string, string>
        {
            [EventCalendarAddress.MonthKey] = EventCalendarAddress.MonthValue(AppointmentTimes.DayOf(period)),
        };
    }

    /// <summary>
    /// Writes the view with an appointment open in the side panel, in its own month, whatever the calendar was narrowed
    /// to.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="period">When it is.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> Opening(AppointmentId id, OfficePeriod period)
    {
        return new Dictionary<string, string>
        {
            [EventCalendarAddress.MonthKey] = EventCalendarAddress.MonthValue(AppointmentTimes.DayOf(period)),
            [AppointmentKey] = ListQuery.Number(id.Value),
        };
    }

    /// <summary>
    /// Writes the view that shows an appointment another page names: its month, with its organization's appointments
    /// alone. The month is always written, so that the link leads to the same place next month.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> Showing(AppointmentReference appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        DateOnly day = DateOnly.FromDateTime(appointment.StartsAt.Value);
        return new Dictionary<string, string>
        {
            [EventCalendarAddress.MonthKey] = EventCalendarAddress.MonthValue(day),
            [OrganizationKey] = appointment.Organization.Value,
        };
    }

    /// <summary>
    /// Writes an identifier, when there is one.
    /// </summary>
    /// <param name="number">The identifier, or <see langword="null"/>.</param>
    /// <returns>The identifier as text, or <see langword="null"/>.</returns>
    private static string? NumberOrNone(long? number)
    {
        return number is long given ? ListQuery.Number(given) : null;
    }
}
