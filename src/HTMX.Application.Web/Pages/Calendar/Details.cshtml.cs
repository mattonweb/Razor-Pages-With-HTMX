namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// One appointment's own page, at /calendar/10001: where its line on the calendar leads without script, and where the
/// side panel's Open full record goes. It shows the same fields as the panel.
/// </summary>
public sealed class DetailsModel : PageModel
{
    private readonly IAppointmentService _appointments;

    /// <summary>
    /// Initializes a new instance of the <see cref="DetailsModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads the appointment.</param>
    public DetailsModel(IAppointmentService appointments)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        this._appointments = appointments;
    }

    /// <summary>
    /// Gets the identifier from the route, and whether the heading takes the focus, for the page that says no
    /// appointment has it.
    /// </summary>
    public MissingRecord Missing { get; private set; } = new MissingRecord { Id = 0, HeadingFocused = false };

    /// <summary>
    /// Gets the appointment, or <see langword="null"/> when none has the identifier or it has been deleted.
    /// </summary>
    public AppointmentSingleResponse? Appointment { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, since HTMX moves
    /// the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Builds the query string of the calendar with an appointment open in its side panel, in its own month.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> CalendarRouteValues(AppointmentSingleResponse appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        return new Dictionary<string, string>
        {
            [EventCalendarAddress.MonthKey] =
                EventCalendarAddress.MonthValue(AppointmentTimes.DayOf(appointment.Period)),
            [CalendarQuery.AppointmentKey] = ListQuery.Number(appointment.Id.Value),
        };
    }

    /// <summary>
    /// Shows the appointment the route names.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The page, with 404 Not Found when there is no such appointment.</returns>
    public async Task<IActionResult> OnGetAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Missing = new MissingRecord { Id = id, HeadingFocused = this.HeadingFocused };
        this.Appointment = await this._appointments
            .FindAsync(new AppointmentId(id), cancellationToken)
            .ConfigureAwait(false);
        if (this.Appointment is null)
        {
            this.Response.StatusCode = StatusCodes.Status404NotFound;
        }

        return this.Page();
    }
}
