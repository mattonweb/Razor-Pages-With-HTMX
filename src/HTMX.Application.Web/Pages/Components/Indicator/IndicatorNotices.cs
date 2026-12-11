namespace HTMX.Application.Web.Pages.Components.Indicator;

using System.Collections.Generic;

/// <summary>
/// The invented notices the Indicator page's inbox shows, newest first.
/// </summary>
public static class IndicatorNotices
{
    /// <summary>
    /// Gets every notice, newest first.
    /// </summary>
    public static IReadOnlyList<IndicatorNotice> All { get; } =
    [
        new IndicatorNotice
        {
            Id = 10001,
            Title = "Harbor Lane workshop moved",
            Detail = "The sample workshop now starts at ten.",
        },
        new IndicatorNotice
        {
            Id = 10002,
            Title = "New organization added",
            Detail = "Example Orchard Ltd joined the sample data.",
        },
        new IndicatorNotice
        {
            Id = 10003,
            Title = "Report ready",
            Detail = "The invented quarterly figures can be read.",
        },
        new IndicatorNotice
        {
            Id = 10004,
            Title = "Welcome",
            Detail = "Nothing in this inbox is real or saved.",
        },
    ];
}
