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
}
