namespace HTMX.Application.Web.Pages.Components.Indicator;

/// <summary>
/// An invented notice in the Indicator page's inbox.
/// </summary>
public sealed record IndicatorNotice
{
    /// <summary>
    /// Gets the notice's number, which the address names when the notice is hidden.
    /// </summary>
    required public int Id { get; init; }

    /// <summary>
    /// Gets the notice's title, such as "Harbor Lane workshop moved".
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets the notice's second line, which says more.
    /// </summary>
    required public string Detail { get; init; }
}
