namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// How the form that adds an appointment and the form that edits one save: the rules over the values together, and what
/// a save answers. The fields themselves are <see cref="AppointmentFieldsModel"/>'s.
/// </summary>
/// <remarks>
/// A save that succeeds goes on to the next page, by a redirect or by asking HTMX to load it, which closes the dialog
/// with the page it was on. The form's address keeps the calendar's view, so the calendar comes back as it was. A save
/// that is refused answers HTMX with the fields alone, so the dialog and its buttons stay as they are.
/// </remarks>
public abstract class AppointmentFormModel : AppointmentFieldsModel
{
    private const string DetailsPage = "./Details";

    // The form's names for its fields, as ModelState keys them.
    private const string OwnerKey = InputName + "." + nameof(AppointmentInput.OwnerId);
    private const string DayKey = InputName + "." + nameof(AppointmentInput.Day);
    private const string EndsKey = InputName + "." + nameof(AppointmentInput.EndsAt);
    private const string VersionKey = InputName + "." + nameof(AppointmentInput.Version);

    private const string EndRefused = "Choose an end after the start, on the same day.";

    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentFormModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads whom an appointment can name, and saves it.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    protected AppointmentFormModel(IAppointmentService appointments, TimeProvider clock)
        : base(appointments, clock)
    {
    }

    /// <summary>
    /// Gets what the button that saves says.
    /// </summary>
    public abstract string SaveLabel { get; }

    /// <summary>
    /// Saves the values the form sent, once they have passed the page's own rules.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>What became of the save and, when it was made, the appointment's identifier.</returns>
    protected abstract Task<AppointmentCreateResponse> SaveAsync(
        AppointmentValues values,
        CancellationToken cancellationToken);

    /// <summary>
    /// Answers a post: a press that only changes the form draws it again, and anything else is a save.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>Where to go next, or the form again.</returns>
    protected async Task<IActionResult> AnswerAsync(CancellationToken cancellationToken)
    {
        if (this.When.Pick is not null || this.When.Month is not null)
        {
            return await this.TurnCalendarAsync(cancellationToken).ConfigureAwait(false);
        }

        AppointmentPartyChoicesResponse choices = await this.Appointments
            .ListPartyChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        ComboList list = AppointmentChoices.Organizations(choices.Organizations, this.Current);
        ComboOption? picked = list.All.FirstOrDefault(option => option.Id == this.PickOrganization);
        if (picked is not null)
        {
            this.Input.Organization = picked.Name;
            this.Input.OrganizationId = picked.Id;
            return await this.RedrawAsync(choices, nameof(AppointmentInput.Organization), cancellationToken)
                .ConfigureAwait(false);
        }

        if (this.ShowContacts)
        {
            return await this.RedrawAsync(choices, nameof(AppointmentInput.ContactId), cancellationToken)
                .ConfigureAwait(false);
        }

        AppointmentValues? values = this.ReadValues(this.MatchOrganization(choices));
        if (values is null)
        {
            return await this.RefuseAsync(choices, StatusCodes.Status422UnprocessableEntity, false, cancellationToken)
                .ConfigureAwait(false);
        }

        AppointmentCreateResponse response = await this.SaveAsync(values, cancellationToken).ConfigureAwait(false);
        return await this.AnswerSaveAsync(choices, values, response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Goes to the page that says an appointment is not there, after it was deleted while the form was open.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <returns>A redirect, or 204 with the request to load the page.</returns>
    protected IActionResult ShowGone(long id)
    {
        return HtmxAnswers.NextPage(this, DetailsPage, new { id });
    }

    /// <summary>
    /// Puts a day and a time of day together, by the office's clock.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <param name="time">The time.</param>
    /// <returns>The moment.</returns>
    private static OfficeTime At(DateOnly day, TimeOnly time)
    {
        return new OfficeTime(day.ToDateTime(time));
    }

    /// <summary>
    /// Turns the form into an appointment's values, or marks what is wrong with it: an organization the text does not
    /// name, an end that is not after the start, or a day the calendar never shows.
    /// </summary>
    /// <param name="organization">What the organization's text came to.</param>
    /// <returns>The values, or <see langword="null"/> when the form has something to correct.</returns>
    private AppointmentValues? ReadValues(ComboMatch organization)
    {
        AppointmentInput input = this.Input;
        if (organization.Refusal is string refusal)
        {
            this.ModelState.AddModelError(OrganizationKey, refusal);
        }

        if (input.EndsAt <= input.StartsAt)
        {
            this.ModelState.AddModelError(EndsKey, EndRefused);
        }

        if (input.Day is DateOnly typed && EventCalendarAddress.ReadDay(EventCalendarAddress.DayValue(typed)) is null)
        {
            this.ModelState.AddModelError(DayKey, "Choose a day from 2000 to 2099.");
        }

        bool isComplete = this.ModelState.IsValid;
        if (!isComplete
            || organization.Chosen is not ComboOption chosen
            || input.Day is not DateOnly day
            || input.StartsAt is not TimeOnly start
            || input.EndsAt is not TimeOnly end
            || input.OwnerId is not long owner)
        {
            return null;
        }

        return new AppointmentValues
        {
            Title = new AppointmentTitle(input.Title.Trim()),
            Kind = input.Kind,
            Period = new OfficePeriod(At(day, start), At(day, end)),
            Organization = new OrganizationId(chosen.Id),
            Contact = input.ContactId is long contact ? new ContactId(contact) : null,
            Owner = new UserId(owner),
        };
    }

    /// <summary>
    /// Answers a save by what became of it.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <param name="values">The values sent.</param>
    /// <param name="response">What became of the save.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The next page, or the form with the reason.</returns>
    private async Task<IActionResult> AnswerSaveAsync(
        AppointmentPartyChoicesResponse choices,
        AppointmentValues values,
        AppointmentCreateResponse response,
        CancellationToken cancellationToken)
    {
        switch (response.Outcome)
        {
            case AppointmentOutcome.Saved:
                await this.LeaveToastAsync(choices, values, response.Id, cancellationToken).ConfigureAwait(false);
                return HtmxAnswers.NextPage(this, this.NextPageName, this.NextPageValues);
            case AppointmentOutcome.Unchanged:
                return HtmxAnswers.NextPage(this, this.NextPageName, this.NextPageValues);
            case AppointmentOutcome.NotFound:
                return this.ShowGone(this.Current?.Id.Value ?? 0);
            case AppointmentOutcome.Overtaken:
                return await this.RefuseOvertakenAsync(choices, cancellationToken).ConfigureAwait(false);
            default:
                this.MarkUnavailable(response.Outcome);
                return await this
                    .RefuseAsync(choices, StatusCodes.Status422UnprocessableEntity, false, cancellationToken)
                    .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Marks the field that names a record archived, moved or deleted since the form was shown.
    /// </summary>
    /// <param name="outcome">Why the save was refused.</param>
    private void MarkUnavailable(AppointmentOutcome outcome)
    {
        (string key, string message) = outcome switch
        {
            AppointmentOutcome.OrganizationUnavailable =>
                (OrganizationKey, "That organization is archived or no longer exists. Choose an active one."),
            AppointmentOutcome.ContactUnavailable =>
                (ContactKey, "That contact is archived, or is not with this organization. Choose another, or no one."),
            AppointmentOutcome.OwnerUnavailable =>
                (OwnerKey, "That user is archived or no longer exists. Choose an active one."),
            _ =>
                (EndsKey, EndRefused),
        };
        this.ModelState.AddModelError(key, message);
    }

    /// <summary>
    /// Leaves a toast for the next page that says the appointment was saved and when it is, with a warning when its owner
    /// has another at that time, and, on the calendar, a link to it, since the calendar may be showing another month or
    /// leave it out.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <param name="values">The values saved.</param>
    /// <param name="saved">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>A task that completes when the toast waits.</returns>
    private async Task LeaveToastAsync(
        AppointmentPartyChoicesResponse choices,
        AppointmentValues values,
        AppointmentId? saved,
        CancellationToken cancellationToken)
    {
        AppointmentId id = saved ?? throw new InvalidOperationException("A saved appointment has an identifier.");
        AppointmentCollectionRequest sameTime = new AppointmentCollectionRequest
        {
            Period = values.Period,
            Owner = values.Owner,
        };
        AppointmentSummary[] found = await this.Appointments
            .ListAsync(sameTime, cancellationToken)
            .ConfigureAwait(false);
        AppointmentSummary[] others = Array.FindAll(found, other => other.Id != id);
        UserReference? owner = Array.Find(choices.Owners, user => user.Id == values.Owner) ?? this.Current?.Owner;
        string message = AppointmentMessages.Saved(this.Current is null, values);
        string? overlap = others.Length > 0 && owner is not null
            ? AppointmentMessages.Overlap(owner.Name.Value, others)
            : null;
        bool onCalendar = this.NextPageName == CalendarPage;
        Toast toast = new Toast
        {
            Message = overlap is null ? message : $"{message} {overlap}",
            Tone = overlap is null ? ToastTone.Neutral : ToastTone.Warning,
            LinkText = onCalendar ? "Show it" : null,
            LinkAddress = onCalendar
                ? this.AddressOf(CalendarPage, CalendarQuery.Opening(id, values.Period))
                : null,
        };
        TempDataToasts.Leave(this.TempData, toast);
    }

    /// <summary>
    /// Says that another save reached the appointment first, and answers with the form, which keeps the values being
    /// edited, shows the saved ones beside them, and now starts from the saved version, so that saving again replaces it
    /// on purpose.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The form, with the status 409.</returns>
    private async Task<IActionResult> RefuseOvertakenAsync(
        AppointmentPartyChoicesResponse choices,
        CancellationToken cancellationToken)
    {
        long id = this.Current?.Id.Value ?? 0;
        await this.ReadCurrentAsync(id, cancellationToken).ConfigureAwait(false);
        if (this.Current is not AppointmentSingleResponse saved)
        {
            return this.ShowGone(id);
        }

        this.ModelState.AddModelError(string.Empty, AppointmentMessages.Overtaken(saved.LastModified.By));

        // A tag helper writes the value that was posted ahead of the model's, so the posted version is forgotten first.
        this.ModelState.Remove(VersionKey);
        this.Input.Version = saved.Version.Value;
        return await this.RefuseAsync(choices, StatusCodes.Status409Conflict, true, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Answers a refused save with the fields when HTMX sent it, and with the whole page otherwise.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <param name="statusCode">The status that says why the save was refused.</param>
    /// <param name="overtaken">Whether another save overtook this one.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The fields or the page.</returns>
    private async Task<IActionResult> RefuseAsync(
        AppointmentPartyChoicesResponse choices,
        int statusCode,
        bool overtaken,
        CancellationToken cancellationToken)
    {
        this.Response.StatusCode = statusCode;
        AppointmentForm form = await this
            .DrawAsync(choices, focused: null, overtaken, cancellationToken)
            .ConfigureAwait(false);
        return this.FieldsOrPage(form);
    }
}
