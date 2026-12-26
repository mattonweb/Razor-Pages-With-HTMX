namespace HTMX.Application.Web.Pages.Components.Timelines;

using System;

/// <summary>
/// One event in the Timeline page's activity log: who did what to the invented project, and when.
/// </summary>
public sealed record ActivityEvent
{
    /// <summary>
    /// Gets the event's place in the log, 1 for the newest, which its element's id carries.
    /// </summary>
    required public int Number { get; init; }

    /// <summary>
    /// Gets the icon that says what kind of event it is, by its name in the sprite.
    /// </summary>
    required public string Icon { get; init; }

    /// <summary>
    /// Gets the name of who did it, such as "Pat Example".
    /// </summary>
    required public string Who { get; init; }

    /// <summary>
    /// Gets what they did, after their name, such as "moved the launch to the spring".
    /// </summary>
    required public string What { get; init; }

    /// <summary>
    /// Gets when they did it, in UTC, which is the time the log shows.
    /// </summary>
    required public DateTime On { get; init; }
}
