namespace HTMX.Application.Web.Pages.Components.DateField;

using System;

/// <summary>
/// What one of the Date field page's forms sends: the days in its inputs, and which of its buttons was pressed.
/// </summary>
public sealed class DateFieldInput
{
    /// <summary>
    /// Gets or sets the day, or a range's first day.
    /// </summary>
    public DateOnly? From { get; set; }

    /// <summary>
    /// Gets or sets a range's last day.
    /// </summary>
    public DateOnly? To { get; set; }

    /// <summary>
    /// Gets or sets the day pressed in the calendar, or <see langword="null"/> when none was.
    /// </summary>
    public DateOnly? Pick { get; set; }

    /// <summary>
    /// Gets or sets the first day of the month asked for by Previous month or Next month, or <see langword="null"/>.
    /// </summary>
    public DateOnly? Month { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the form was sent by its own button, and so is to be checked.
    /// </summary>
    public bool Check { get; set; }
}
