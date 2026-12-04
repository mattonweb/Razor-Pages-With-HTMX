namespace HTMX.Application.Web.Pages.Components.FilterBox;

using System.Collections.Generic;

/// <summary>
/// The invented projects the Filter box page's sample list shows, in order of name.
/// </summary>
public static class FilterBoxSamples
{
    /// <summary>
    /// Gets every sample, in order of name: twelve projects, two led by each invented person, so that a filter by a
    /// person's name finds two and one by a project's name finds one.
    /// </summary>
    public static IReadOnlyList<FilterBoxSample> All { get; } =
    [
        new FilterBoxSample { Name = "Atlas", Lead = "Pat Example" },
        new FilterBoxSample { Name = "Beacon", Lead = "Sam Sample" },
        new FilterBoxSample { Name = "Compass", Lead = "Alex Placeholder" },
        new FilterBoxSample { Name = "Delta", Lead = "Casey Mockup" },
        new FilterBoxSample { Name = "Ember", Lead = "Drew Stub" },
        new FilterBoxSample { Name = "Falcon", Lead = "Jordan Demo" },
        new FilterBoxSample { Name = "Granite", Lead = "Pat Example" },
        new FilterBoxSample { Name = "Harbor", Lead = "Sam Sample" },
        new FilterBoxSample { Name = "Iris", Lead = "Alex Placeholder" },
        new FilterBoxSample { Name = "Juniper", Lead = "Casey Mockup" },
        new FilterBoxSample { Name = "Lantern", Lead = "Drew Stub" },
        new FilterBoxSample { Name = "Meadow", Lead = "Jordan Demo" },
    ];
}
