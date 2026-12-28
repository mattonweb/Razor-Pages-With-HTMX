namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Application.Web.Pages.Organizations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The calendar, at /calendar: a month of appointments, narrowed by kind, owner and organization. The month, the
/// filters and what the side panel shows are all in the query string, so every view has its own address and the page
/// works without HTMX. The query string's names, and how a view is written to it, are <see cref="CalendarQuery"/>'s.
/// </summary>
/// <remarks>
/// The side panel shows one appointment, or the whole list of a day with more than the month has lines for. An
/// appointment's line is a link to its own page, which works without script; HTMX asks instead for the calendar with
/// that appointment in the panel. The card and what it shows are <see cref="CalendarCard"/>'s, which an organization's
/// Calendar tab holds too.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// What HTMX gets for another view: the calendar's card, and the page's actions, whose links keep the view.
    /// </summary>
    public const string ChangedPartial = "_CalendarChanged";

    /// <summary>
    /// The calendar's card, as HTMX targets it.
    /// </summary>
    public const string CalendarTarget = "#calendar";

    /// <summary>
    /// The combo box's suggestions, which are its component's.
    /// </summary>
    public const string SuggestionsPartial = "~/Pages/Components/ComboBox/_Suggestions.cshtml";

    private readonly IAppointmentService _appointments;
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads the appointments.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    public IndexModel(IAppointmentService appointments, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(clock);
        this._appointments = appointments;
        this._clock = clock;
    }

    /// <summary>
    /// Gets or sets the calendar's query string, as the browser sent it. Model binding writes it; the page only reads
    /// it.
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public CalendarInput Input { get; set; } = new CalendarInput();

    /// <summary>
    /// Gets the calendar's card, or <see langword="null"/> until it is read.
    /// </summary>
    public CalendarCard? Card { get; private set; }

    /// <summary>
    /// Gets the toast a saved appointment left, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, since HTMX moves
    /// the keyboard nowhere itself, and not when it asked for the calendar alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows a month of appointments, with the side panel open when the address names an appointment or a day.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The calendar's card when HTMX asked for it, to swap into the page it already shows; the whole page
    /// otherwise.</returns>
    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        AppointmentChoicesResponse choices = await this._appointments
            .ListChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        CalendarCardRequest request = new CalendarCardRequest
        {
            Input = this.Input,
            Choices = choices,
            OrganizationMatch = ComboSearch.Match(OrganizationList(choices), this.Input.Organization, chosenId: null),
            Today = DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime),
            FilterFocused = HtmxHeaders.IsPartialRequest(this.Request)
                && HtmxHeaders.IsSentBy(this.Request, CalendarCard.ClearFiltersId),
        };
        this.Card = await CalendarCardReader
            .ReadAsync(this._appointments, request, cancellationToken)
            .ConfigureAwait(false);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(ChangedPartial, this.Card);
        }

        this.Toast = TempDataToasts.Take(this.TempData, CalendarTarget);
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Suggests organizations for what is typed in the filter: those that appointments are with, by name or industry.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The suggestions, for the panel under the input.</returns>
    public async Task<IActionResult> OnGetSuggestAsync(CancellationToken cancellationToken)
    {
        AppointmentChoicesResponse choices = await this._appointments
            .ListChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        ComboSuggestions suggestions =
            ComboSearch.Suggest(OrganizationList(choices), this.Input.Organization, chosenId: null);
        return this.Partial(SuggestionsPartial, suggestions);
    }

    /// <summary>
    /// Makes the list the organization filter searches: those that appointments are with, each with its industry.
    /// </summary>
    /// <param name="choices">What the calendar can be narrowed to.</param>
    /// <returns>The list.</returns>
    private static ComboList OrganizationList(AppointmentChoicesResponse choices)
    {
        return new ComboList
        {
            Field = CalendarQuery.OrganizationKey,
            One = "organization",
            Several = "organizations",
            All =
            [
                .. choices.Organizations.Select(static choice => new ComboOption
                {
                    Id = choice.Organization.Id.Value,
                    Name = choice.Organization.Name.Value,
                    Detail = IndustryNames.Of(choice.Industry),
                }),
            ],
        };
    }
}
