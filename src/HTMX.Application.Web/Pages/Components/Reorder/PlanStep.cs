namespace HTMX.Application.Web.Pages.Components.Reorder;

/// <summary>
/// One step of the invented day the Reorder list page's sample puts in order.
/// </summary>
public sealed record PlanStep
{
    /// <summary>
    /// Gets the id.
    /// </summary>
    required public long Id { get; init; }

    /// <summary>
    /// Gets what is done.
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets a line about it.
    /// </summary>
    required public string About { get; init; }
}
