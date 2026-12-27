namespace HTMX.Application.Web.Pages.Components.EventCalendar;

using System;

/// <summary>
/// An invented event at a village hall that does not exist, for the Event calendar page's samples.
/// </summary>
public sealed record EventCalendarSample
{
    /// <summary>
    /// Gets what the event is.
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets what kind of event it is, in words, such as "class".
    /// </summary>
    required public string Kind { get; init; }

    /// <summary>
    /// Gets the tone that shows the kind.
    /// </summary>
    required public string Tone { get; init; }

    /// <summary>
    /// Gets the icon that shows the kind without the tone.
    /// </summary>
    required public string Icon { get; init; }

    /// <summary>
    /// Gets when it starts.
    /// </summary>
    required public TimeOnly StartsAt { get; init; }

    /// <summary>
    /// Gets when it ends.
    /// </summary>
    required public TimeOnly EndsAt { get; init; }
}
