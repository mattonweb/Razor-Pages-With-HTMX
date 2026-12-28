namespace HTMX.Application.Web.Pages.Calendar;

using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// What the <c>_AppointmentContactField</c> partial shows: whom at the organization an appointment is with.
/// </summary>
public sealed record AppointmentContactField
{
    /// <summary>
    /// Gets the form's values. The partial names its select <c>Input.ContactId</c>, as the page binds it.
    /// </summary>
    required public AppointmentInput Input { get; init; }

    /// <summary>
    /// Gets the name of the organization whose contacts these are, or <see langword="null"/> before one is chosen.
    /// </summary>
    public string? Organization { get; init; }

    /// <summary>
    /// Gets the organization's contacts; none before one is chosen.
    /// </summary>
    required public IReadOnlyList<SelectListItem> Contacts { get; init; }

    /// <summary>
    /// Gets a value indicating whether the select takes the keyboard.
    /// </summary>
    public bool IsFocused { get; init; }

    /// <summary>
    /// Gets the contact another save left, or <see langword="null"/> when there is nothing to compare.
    /// </summary>
    public string? Saved { get; init; }
}
