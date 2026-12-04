namespace HTMX.Application.Web.Pages.Components.Tabs;

using System;

/// <summary>
/// One entry in a section of the Tabs page's sample record: a version in its history or a note about it, each
/// written on a day by an invented person.
/// </summary>
public sealed record TabsSampleEntry
{
    /// <summary>
    /// Gets what the entry says: what a version changed, or a note's text.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets the day the entry was written.
    /// </summary>
    required public DateOnly WrittenOn { get; init; }

    /// <summary>
    /// Gets the invented person who wrote it, such as Sam Sample.
    /// </summary>
    required public string WrittenBy { get; init; }
}
