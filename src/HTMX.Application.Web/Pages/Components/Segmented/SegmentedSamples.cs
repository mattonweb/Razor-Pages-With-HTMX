namespace HTMX.Application.Web.Pages.Components.Segmented;

using System.Collections.Generic;

/// <summary>
/// The invented projects the Segmented control page's sample list shows, in order of name.
/// </summary>
public static class SegmentedSamples
{
    /// <summary>
    /// Gets every sample, in order of name: four active and two archived, so that each view holds a different number.
    /// </summary>
    public static IReadOnlyList<SegmentedSample> All { get; } =
    [
        new SegmentedSample { Name = "Atlas", Lead = "Pat Example", Archived = false },
        new SegmentedSample { Name = "Beacon", Lead = "Sam Sample", Archived = true },
        new SegmentedSample { Name = "Compass", Lead = "Alex Placeholder", Archived = false },
        new SegmentedSample { Name = "Harbor", Lead = "Casey Mockup", Archived = false },
        new SegmentedSample { Name = "Lantern", Lead = "Drew Stub", Archived = true },
        new SegmentedSample { Name = "Meadow", Lead = "Jordan Demo", Archived = false },
    ];
}
