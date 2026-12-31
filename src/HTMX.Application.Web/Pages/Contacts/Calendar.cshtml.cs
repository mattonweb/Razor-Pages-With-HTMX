namespace HTMX.Application.Web.Pages.Contacts;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// The Calendar tab of a contact's page, at /contacts/{id}/calendar: the appointments with them, a month at a time,
/// narrowed by kind and owner. The card is the calendar's own (<see cref="CalendarCard"/>), with its side panel and its
/// dialogs, and the forms opened from it come back here.
/// </summary>
/// <remarks>
/// It works as an organization's Calendar tab does: another month and another filter answer with the tab's whole
/// content, and the keyboard stays on the control that was used. An archived contact, or one of an archived
/// organization, keeps their appointments, which can still be changed, but takes no new ones.
/// </remarks>
public sealed class CalendarModel : ContactPageModel
{
    private readonly IAppointmentService _appointments;
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalendarModel"/> class.
    /// </summary>
    /// <param name="contacts">Reads, archives and restores the contact.</param>
    /// <param name="appointments">Reads the appointments with them.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    public CalendarModel(IContactService contacts, IAppointmentService appointments, TimeProvider clock)
        : base(contacts)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(clock);
        this._appointments = appointments;
        this._clock = clock;
    }

    /// <inheritdoc/>
    public override string PageName => "./Calendar";

    /// <inheritdoc/>
    public override string ContentPartial => "_ContactCalendar";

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
    protected override async Task ReadMoreAsync(ContactId id, CancellationToken cancellationToken)
    {
        ContactSingleResponse contact = this.Contact
            ?? throw new InvalidOperationException("The contact is read before their calendar.");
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
                Organization = contact.Organization,
                Contact = new ContactReference
                {
                    Id = contact.Id,
                    Name = contact.Name,
                    ArchivedOn = contact.Archived?.On,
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
