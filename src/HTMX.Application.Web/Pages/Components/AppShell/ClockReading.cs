namespace HTMX.Application.Web.Pages.Components.AppShell;

using System;

/// <summary>
/// What the visitor's clock shows: the server's time when a signed-in visitor asked for it, and when their sign-in
/// ends. The App shell page draws the clock with neither, before anyone has asked.
/// </summary>
public sealed record ClockReading
{
    /// <summary>
    /// Gets the server's time, in its own time zone, or <see langword="null"/> when nobody has asked for it yet.
    /// </summary>
    public DateTimeOffset? Now { get; init; }

    /// <summary>
    /// Gets when the visitor's sign-in ends, in the server's time zone, or <see langword="null"/> when nobody has asked
    /// or the sign-in does not say.
    /// </summary>
    public DateTimeOffset? Ends { get; init; }
}
