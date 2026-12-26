namespace HTMX.Application.Web.Pages.Components.DateField;

using System;

/// <summary>
/// One of the Date field page's forms, as it is drawn.
/// </summary>
public sealed record DateFieldForm
{
    /// <summary>
    /// Gets the day, or a range's first day.
    /// </summary>
    public DateOnly? From { get; init; }

    /// <summary>
    /// Gets a range's last day.
    /// </summary>
    public DateOnly? To { get; init; }

    /// <summary>
    /// Gets why the days cannot be used, or <see langword="null"/>.
    /// </summary>
    public string? Refusal { get; init; }

    /// <summary>
    /// Gets what the days come to, in words, or <see langword="null"/> when they were not asked about.
    /// </summary>
    public string? Answer { get; init; }

    /// <summary>
    /// Gets a value indicating whether a day pressed in the calendar was the last it needed, so that it closes.
    /// </summary>
    public bool IsDone { get; init; }

    /// <summary>
    /// Gets a value indicating whether the button that opens the calendar takes the keyboard.
    /// </summary>
    public bool OpenFocused { get; init; }

    /// <summary>
    /// Gets the calendar.
    /// </summary>
    required public DateFieldMonth Calendar { get; init; }
}
