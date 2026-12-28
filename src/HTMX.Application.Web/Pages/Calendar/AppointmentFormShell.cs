namespace HTMX.Application.Web.Pages.Calendar;

/// <summary>
/// What surrounds the fields of an appointment's form, in a dialog or on a page of its own: its heading, its buttons,
/// where it posts to, and the partial view that draws the fields.
/// </summary>
public sealed record AppointmentFormShell
{
    /// <summary>
    /// Gets what the dialog is headed with.
    /// </summary>
    required public string Heading { get; init; }

    /// <summary>
    /// Gets what the card around the fields is headed with, on the form's own page.
    /// </summary>
    public string CardHeading { get; init; } = "Details";

    /// <summary>
    /// Gets the address the form posts to.
    /// </summary>
    required public string FormAction { get; init; }

    /// <summary>
    /// Gets what the button that saves says.
    /// </summary>
    required public string SaveLabel { get; init; }

    /// <summary>
    /// Gets where Cancel leads on the form's own page.
    /// </summary>
    required public string CancelAction { get; init; }

    /// <summary>
    /// Gets the partial view that draws the fields, in an element with the id <c>appointment-fields</c>.
    /// </summary>
    required public string FieldsPartial { get; init; }

    /// <summary>
    /// Gets that partial view's model.
    /// </summary>
    required public object Fields { get; init; }
}
