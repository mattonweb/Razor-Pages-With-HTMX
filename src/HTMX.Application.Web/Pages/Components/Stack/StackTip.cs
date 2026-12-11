namespace HTMX.Application.Web.Pages.Components.Stack;

/// <summary>
/// A tip on the Stack page, about this application.
/// </summary>
public sealed record StackTip
{
    /// <summary>
    /// Gets the tip's title, such as "Every view has an address".
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets what the tip says.
    /// </summary>
    required public string Text { get; init; }
}
