namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.EventCalendar;

/// <summary>
/// Reads the calendar's card, a month of appointments and what its side panel shows, for the pages that hold it: the
/// calendar's own, and the Calendar tabs of an organization and of a contact.
/// </summary>
public static class CalendarCardReader
{
    /// <summary>
    /// Reads the card.
    /// </summary>
    /// <param name="appointments">Reads the appointments.</param>
    /// <param name="request">What the card is to show.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The card, ready to draw.</returns>
    public static async Task<CalendarCard> ReadAsync(
        IAppointmentService appointments,
        CalendarCardRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(request);
        CalendarView view = ReadView(request);
        AppointmentDay[] days = await ReadDaysAsync(appointments, view, request, cancellationToken)
            .ConfigureAwait(false);
        AppointmentSingleResponse? opened = await ReadOpenedAsync(appointments, request, cancellationToken)
            .ConfigureAwait(false);

        // An appointment the address names comes first, even one that has gone, so the day's list stays closed.
        CalendarInput input = request.Input;
        DateOnly? openedDay = input.Appointment is null ? EventCalendarAddress.ReadDay(input.Day) : null;
        return new CalendarCard
        {
            Tab = request.Tab,
            Shown = view,
            ThisMonth = EventCalendarMonth.FirstOf(request.Today),
            Days = days,
            Owners = request.Choices.Owners,
            OrganizationMatch = request.OrganizationMatch,
            OrganizationTyped = view.Organization?.Name.Value ?? input.Organization ?? string.Empty,
            Opened = opened,
            OpenedDay = Array.Find(days, day => day.Date == openedDay),
            FilterFocused = request.FilterFocused,
        };
    }

    /// <summary>
    /// Turns the query string into a view. A value the calendar does not recognize narrows nothing, and without a month
    /// it shows the one of the day whose list is open, or this one.
    /// </summary>
    /// <param name="request">What the card is to show.</param>
    /// <returns>The view.</returns>
    private static CalendarView ReadView(CalendarCardRequest request)
    {
        CalendarInput input = request.Input;
        AppointmentChoicesResponse choices = request.Choices;
        DateOnly day = EventCalendarAddress.ReadDay(input.Day) ?? request.Today;
        bool isKind = Enum.TryParse(input.Kind, ignoreCase: true, out AppointmentKind kind) && Enum.IsDefined(kind);
        long? chosen = request.OrganizationMatch.Chosen?.Id;
        return new CalendarView
        {
            Month = EventCalendarAddress.ReadMonth(input.Month) ?? EventCalendarMonth.FirstOf(day),
            Kind = isKind ? kind : null,
            Owner = Array.Find(choices.Owners, owner => owner.Id.Value == input.Owner),
            Organization = request.Tab is CalendarTab tab
                ? tab.OnlyOrganization
                : choices.Organizations
                    .Select(static choice => choice.Organization)
                    .FirstOrDefault(organization => organization.Id.Value == chosen),
        };
    }

    /// <summary>
    /// Reads the appointments of every day the month shows, those of the months beside it included, in one query, and
    /// puts each on its day.
    /// </summary>
    /// <param name="appointments">Reads the appointments.</param>
    /// <param name="view">The month, and what it is narrowed to.</param>
    /// <param name="shown">What the card is to show: today, and the contact whose tab holds it, if one does.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The days, whole weeks of them.</returns>
    private static async Task<AppointmentDay[]> ReadDaysAsync(
        IAppointmentService appointments,
        CalendarView view,
        CalendarCardRequest shown,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<DateOnly> days = EventCalendarMonth.Days(view.Month, CalendarCard.FirstWeekday());
        AppointmentCollectionRequest request = new AppointmentCollectionRequest
        {
            Period = new OfficePeriod(StartOf(days[0]), StartOf(days[days.Count - 1].AddDays(1))),
            Kind = view.Kind,
            Organization = view.Organization?.Id,
            Contact = shown.Tab?.Contact?.Id,
            Owner = view.Owner?.Id,
        };
        AppointmentSummary[] found = await appointments.ListAsync(request, cancellationToken).ConfigureAwait(false);

        // An appointment starts and ends on one day, so the day it starts is the only one it is on.
        ILookup<DateOnly, AppointmentSummary> byDay =
            found.ToLookup(static appointment => AppointmentTimes.DayOf(appointment.Period));
        return
        [
            .. days.Select(day => new AppointmentDay
            {
                Date = day,
                IsToday = day == shown.Today,
                IsInMonth = day.Month == view.Month.Month,
                Appointments = [.. byDay[day]],
            }),
        ];
    }

    /// <summary>
    /// Reads the appointment the address names, if any, whatever the filters keep. A tab opens only its record's
    /// own, so that one an edit has given to another organization or contact leaves the tab.
    /// </summary>
    /// <param name="appointments">Reads the appointment.</param>
    /// <param name="request">What the card is to show.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The appointment, or <see langword="null"/> for none.</returns>
    private static async Task<AppointmentSingleResponse?> ReadOpenedAsync(
        IAppointmentService appointments,
        CalendarCardRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Input.Appointment is not long id)
        {
            return null;
        }

        AppointmentSingleResponse? named = await appointments
            .FindAsync(new AppointmentId(id), cancellationToken)
            .ConfigureAwait(false);
        return named is not null && IsOn(request.Tab, named) ? named : null;
    }

    /// <summary>
    /// Says whether an appointment is one of those a calendar shows.
    /// </summary>
    /// <param name="tab">The tab, or <see langword="null"/> for the calendar's own page, which shows every one.</param>
    /// <param name="appointment">The appointment.</param>
    /// <returns><see langword="true"/> when it is with the tab's organization or contact.</returns>
    private static bool IsOn(CalendarTab? tab, AppointmentSingleResponse appointment)
    {
        if (tab is null)
        {
            return true;
        }

        return tab.Contact is ContactReference contact
            ? appointment.Contact?.Id == contact.Id
            : appointment.Organization.Id == tab.Organization.Id;
    }

    /// <summary>
    /// Gives the moment a day starts, by the office's clock.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>Its midnight.</returns>
    private static OfficeTime StartOf(DateOnly day)
    {
        return new OfficeTime(day.ToDateTime(TimeOnly.MinValue));
    }
}
