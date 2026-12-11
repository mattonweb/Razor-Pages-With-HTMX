namespace HTMX.Application.Web.Pages.Components.RangeSlider;

using System.Collections.Generic;

/// <summary>
/// The invented projects the Range slider page's list shows, in order of name.
/// </summary>
public static class RangeSamples
{
    /// <summary>
    /// Gets every sample, in order of name, with teams of 2 to 20 people.
    /// </summary>
    public static IReadOnlyList<RangeSample> All { get; } =
    [
        new RangeSample { Name = "Atlas", TeamSize = 3 },
        new RangeSample { Name = "Beacon", TeamSize = 5 },
        new RangeSample { Name = "Compass", TeamSize = 8 },
        new RangeSample { Name = "Harbor", TeamSize = 12 },
        new RangeSample { Name = "Lantern", TeamSize = 2 },
        new RangeSample { Name = "Meadow", TeamSize = 15 },
        new RangeSample { Name = "Orchard", TeamSize = 6 },
        new RangeSample { Name = "Summit", TeamSize = 20 },
    ];
}
