namespace HTMX.Application.Web.Pages.Components.Tabs;

using System;
using System.Collections.Generic;

/// <summary>
/// What the Tabs page's sample record, Pat Example, an invented contact, holds in its History and Notes sections. Each
/// tab's count is the number of entries in its section.
/// </summary>
public static class TabsSamples
{
    /// <summary>
    /// Gets the record's versions, the newest first, so that the first is the version the record is now.
    /// </summary>
    public static IReadOnlyList<TabsSampleEntry> History { get; } =
    [
        new TabsSampleEntry
        {
            Text = "Changed the phone number.",
            WrittenOn = new DateOnly(2026, 11, 25),
            WrittenBy = "Sam Sample",
        },
        new TabsSampleEntry
        {
            Text = "Changed the email address.",
            WrittenOn = new DateOnly(2026, 11, 12),
            WrittenBy = "Alex Placeholder",
        },
        new TabsSampleEntry
        {
            Text = "Added Pat Example.",
            WrittenOn = new DateOnly(2026, 11, 2),
            WrittenBy = "Sam Sample",
        },
    ];

    /// <summary>
    /// Gets the notes written about the record, the newest first.
    /// </summary>
    public static IReadOnlyList<TabsSampleEntry> Notes { get; } =
    [
        new TabsSampleEntry
        {
            Text = "Prefers an email to a phone call.",
            WrittenOn = new DateOnly(2026, 11, 24),
            WrittenBy = "Sam Sample",
        },
        new TabsSampleEntry
        {
            Text = "Asked for the November invoice again.",
            WrittenOn = new DateOnly(2026, 11, 18),
            WrittenBy = "Casey Mockup",
        },
        new TabsSampleEntry
        {
            Text = "Back from leave on 16 November.",
            WrittenOn = new DateOnly(2026, 11, 10),
            WrittenBy = "Alex Placeholder",
        },
        new TabsSampleEntry
        {
            Text = "Met at the October workshop.",
            WrittenOn = new DateOnly(2026, 11, 3),
            WrittenBy = "Drew Stub",
        },
    ];
}
