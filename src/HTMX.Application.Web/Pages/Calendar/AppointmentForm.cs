namespace HTMX.Application.Web.Pages.Calendar;

using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ComboBox;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// What the <c>_AppointmentFormFields</c> partial shows: an appointment's fields, the same in the dialog as on a page.
/// </summary>
public sealed record AppointmentForm
{
    /// <summary>
    /// Gets the form's values. The partial names its fields <c>Input.Title</c> and so on, as the page binds them.
    /// </summary>
    required public AppointmentInput Input { get; init; }

    /// <summary>
    /// Gets the day's field, with its calendar.
    /// </summary>
    required public AppointmentDayField Day { get; init; }

    /// <summary>
    /// Gets what the organization's text came to: the organization it names, or why it names none.
    /// </summary>
    required public ComboMatch Organization { get; init; }

    /// <summary>
    /// Gets the contact's field.
    /// </summary>
    required public AppointmentContactField Contact { get; init; }

    /// <summary>
    /// Gets the users the appointment can belong to.
    /// </summary>
    required public IReadOnlyList<SelectListItem> Owners { get; init; }

    /// <summary>
    /// Gets the appointment as another save left it, or <see langword="null"/> when no save overtook this one.
    /// </summary>
    public AppointmentSingleResponse? Saved { get; init; }

    /// <summary>
    /// Gets the field that takes the keyboard when the form is drawn, by its name in <see cref="AppointmentInput"/>, or
    /// <see langword="null"/> for none. An invalid field takes it whatever this says.
    /// </summary>
    public string? Focused { get; init; }

    /// <summary>
    /// Gets the address HTMX asks for organizations to suggest.
    /// </summary>
    required public string SuggestAction { get; init; }

    /// <summary>
    /// Gets the address HTMX asks for the contact's field once another organization is chosen.
    /// </summary>
    required public string ContactsAction { get; init; }
}
