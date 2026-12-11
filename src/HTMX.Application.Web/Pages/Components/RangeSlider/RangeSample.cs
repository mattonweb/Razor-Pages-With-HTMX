namespace HTMX.Application.Web.Pages.Components.RangeSlider;

/// <summary>
/// An invented project in the Range slider page's list, with the number of people on its team.
/// </summary>
public sealed record RangeSample
{
    /// <summary>
    /// Gets the project's name, such as Atlas.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets how many people are on the project's team, which the slider limits.
    /// </summary>
    required public int TeamSize { get; init; }
}
