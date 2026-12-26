namespace HTMX.Application.Web.Pages.Components.Chip;

/// <summary>
/// A filter in the Chip page's removable example, such as Lead: Pat Example, which its chip's Remove lifts.
/// </summary>
public sealed record ChipFilter
{
    /// <summary>
    /// Gets the filter's key in the page's address, such as <c>lead</c>.
    /// </summary>
    required public string Key { get; init; }

    /// <summary>
    /// Gets the name of what is filtered, such as Lead.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the value it is filtered to, such as Pat Example.
    /// </summary>
    required public string Value { get; init; }
}
