namespace HTMX.Application.Web.Pages.Components.Stat;

/// <summary>
/// An invented figure on the Stat page, for one period, with the figure for the period before it.
/// </summary>
public sealed record StatSample
{
    /// <summary>
    /// Gets what the figure counts, the tile's label, such as New organizations.
    /// </summary>
    required public string Label { get; init; }

    /// <summary>
    /// Gets the figure for the period.
    /// </summary>
    required public int Figure { get; init; }

    /// <summary>
    /// Gets the figure for the period before it, which the change is measured from.
    /// </summary>
    required public int Before { get; init; }
}
