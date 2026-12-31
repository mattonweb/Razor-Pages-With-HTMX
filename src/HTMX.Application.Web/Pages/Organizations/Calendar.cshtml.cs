namespace HTMX.Application.Web.Pages.Organizations;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// The Calendar tab of an organization's page, at /organizations/{id}/calendar: the appointments with it, a month at a
/// time, narrowed by kind and owner. The card is the calendar's own (<see cref="CalendarCard"/>), with its side panel
/// and its dialogs, and the forms opened from it come back here.
/// </summary>
/// <remarks>
/// Another month and another filter change the URL, which the header's Archive and Restore post to, so with HTMX they
/// answer with the tab's whole content, as the Contacts tab's pages do. The keyboard stays on the control that was
/// used. An archived organization keeps its appointments, which can still be changed, but takes no new ones.
/// </remarks>
public sealed class CalendarModel : OrganizationPageModel
{
    private readonly IAppointmentService _appointments;
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalendarModel"/> class.
    /// </summary>
    /// <param name="organizations">Reads, archives and restores the organization.</param>
    /// <param name="appointments">Reads the appointments with it.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    public CalendarModel(IOrganizationService organizations, IAppointmentService appointments, TimeProvider clock)
        : base(organizations)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(clock);
        this._appointments = appointments;
        this._clock = clock;
    }

    /// <inheritdoc/>
    public override string PageName => "./Calendar";

    /// <inheritdoc/>
    public override string ContentPartial => "_OrganizationCalendar";

    /// <summary>
    /// Gets or sets the calendar's view, from the query string, as the browser sent it. Model binding writes it, for the
    /// header's actions as for the GET; the page only reads it.
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public CalendarInput View { get; set; } = new CalendarInput();

    /// <summary>
    /// Gets the calendar's card, or <see langword="null"/> until it is read.
    /// </summary>
    public CalendarCard? Card { get; private set; }

    /// <inheritdoc/>
    protected override bool KeepsKeyboard => true;

    /// <inheritdoc/>
    /// <remarks>They close the side panel, whose close link would take the keyboard from the header's button.</remarks>
    public override Dictionary<string, string> TabValues()
    {
        return this.Card?.RouteValues() ?? base.TabValues();
    }

    /// <inheritdoc/>
    protected override async Task ReadMoreAsync(OrganizationId id, CancellationToken cancellationToken)
    {
        OrganizationSingleResponse organization = this.Organization
            ?? throw new InvalidOperationException("The organization is read before its calendar.");
        AppointmentChoicesResponse choices = await this._appointments
            .ListChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        CalendarCardRequest request = new CalendarCardRequest
        {
            Input = this.View,
            Choices = choices,
            Today = DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime),
            Tab = new CalendarTab
            {
                Organization = new OrganizationReference
                {
                    Id = organization.Id,
                    Name = organization.Name,
                    ArchivedOn = organization.Archived?.On,
                },
            },
            FilterFocused = HtmxHeaders.IsPartialRequest(this.Request)
                && HtmxHeaders.IsSentBy(this.Request, CalendarCard.ClearFiltersId),
        };
        this.Card = await CalendarCardReader
            .ReadAsync(this._appointments, request, cancellationToken)
            .ConfigureAwait(false);
    }
}
