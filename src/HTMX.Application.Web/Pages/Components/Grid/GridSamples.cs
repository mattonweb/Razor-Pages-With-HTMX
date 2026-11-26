namespace HTMX.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;

/// <summary>
/// The invented people the Grid page's sample grids show, those of the brand's reference image, in order of name.
/// </summary>
public static class GridSamples
{
    /// <summary>
    /// Gets every sample, in order of name: one archived and one pending among active ones, so that the grid shows an
    /// archived row and each chip, and a number in the thousands, so that the column of numbers shows its separator.
    /// </summary>
    public static IReadOnlyList<GridSample> All { get; } =
    [
        new GridSample
        {
            Id = 10001,
            Name = "Alex Placeholder",
            Email = "alex@example.org",
            Group = "Group A",
            Status = GridSampleStatus.Active,
            Updated = new DateOnly(2026, 11, 23),
            Items = 14,
        },
        new GridSample
        {
            Id = 10002,
            Name = "Casey Mockup",
            Email = "casey@example.org",
            Group = "Group B",
            Status = GridSampleStatus.Archived,
            Updated = new DateOnly(2026, 11, 4),
            Items = 3,
        },
        new GridSample
        {
            Id = 10003,
            Name = "Drew Stub",
            Email = "drew@example.org",
            Group = "Group A",
            Status = GridSampleStatus.Active,
            Updated = new DateOnly(2026, 11, 22),
            Items = 1250,
        },
        new GridSample
        {
            Id = 10004,
            Name = "Jordan Demo",
            Email = "jordan@example.net",
            Group = "Group C",
            Status = GridSampleStatus.Pending,
            Updated = new DateOnly(2026, 11, 20),
            Items = 0,
        },
        new GridSample
        {
            Id = 10005,
            Name = "Pat Example",
            Email = "pat@example.com",
            Group = "Group B",
            Status = GridSampleStatus.Active,
            Updated = new DateOnly(2026, 11, 25),
            Items = 27,
        },
    ];
}
