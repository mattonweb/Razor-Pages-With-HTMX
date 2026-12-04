namespace HTMX.Application.Web.Pages.Components.Toolbar;

using System.Collections.Generic;

/// <summary>
/// The invented projects the Toolbar page's sample list shows, in order of name.
/// </summary>
public static class ToolbarSamples
{
    /// <summary>
    /// Gets every sample, in order of name: five active and three archived. Three invented people lead one of each, so
    /// that a filter by one of their names finds a project in each view and the segments' counts follow the filter.
    /// </summary>
    public static IReadOnlyList<ToolbarSample> All { get; } =
    [
        new ToolbarSample { Name = "Atlas", Lead = "Pat Example", Archived = false },
        new ToolbarSample { Name = "Beacon", Lead = "Sam Sample", Archived = true },
        new ToolbarSample { Name = "Compass", Lead = "Alex Placeholder", Archived = false },
        new ToolbarSample { Name = "Delta", Lead = "Casey Mockup", Archived = false },
        new ToolbarSample { Name = "Ember", Lead = "Pat Example", Archived = true },
        new ToolbarSample { Name = "Falcon", Lead = "Sam Sample", Archived = false },
        new ToolbarSample { Name = "Granite", Lead = "Alex Placeholder", Archived = true },
        new ToolbarSample { Name = "Harbor", Lead = "Casey Mockup", Archived = false },
    ];
}
