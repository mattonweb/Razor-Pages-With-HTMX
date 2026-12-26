namespace HTMX.Application.Web.Pages.Components.DateField;

using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Date field page, at /components/date-field: a day and a range of days, typed or chosen from a calendar, drawn by
/// <see cref="DateFieldTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// Each example is one GET form, and every button in its calendar is a submit button of that form, so whatever is typed
/// goes with each press, with HTMX and without it. HTMX takes the form out of the page this answers with, and morphs it
/// into the one on the page, which leaves the calendar open. Once the last day is chosen the answer asks for the form
/// to be replaced instead, which closes it. Nothing is kept.
/// </remarks>
public sealed class IndexModel : PageModel
{
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="clock">The server's clock, which says what today is.</param>
    public IndexModel(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the form that chooses the day of an invented visit.
    /// </summary>
    public DateFieldForm? Visit { get; private set; }

    /// <summary>
    /// Gets the form that chooses the first and last day of invented time off.
    /// </summary>
    public DateFieldForm? TimeOff { get; private set; }

    /// <summary>
    /// Shows the page, each form as its own fields in the address say.
    /// </summary>
    /// <param name="visit">What the visit form sent.</param>
    /// <param name="leave">What the time off form sent.</param>
    public void OnGet(
        [FromQuery(Name = DateFieldForms.Visit)] DateFieldInput? visit,
        [FromQuery(Name = DateFieldForms.TimeOff)] DateFieldInput? leave)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        DateOnly today = DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime);
        DateFieldInput visitSent = visit ?? new DateFieldInput();
        DateFieldInput leaveSent = leave ?? new DateFieldInput();
        bool closed = !this.HeadingFocused;
        this.Visit = DateFieldForms.WithFocus(DateFieldForms.ForVisit(visitSent, today), visitSent, closed);
        this.TimeOff = DateFieldForms.WithFocus(DateFieldForms.ForTimeOff(leaveSent, today), leaveSent, closed);
        if (this.Visit.IsDone || this.TimeOff.IsDone)
        {
            HtmxHeaders.SwapAs(this.Response, "outerHTML");
        }
    }
}
