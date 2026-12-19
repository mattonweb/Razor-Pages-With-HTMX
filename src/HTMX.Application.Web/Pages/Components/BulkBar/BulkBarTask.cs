namespace HTMX.Application.Web.Pages.Components.BulkBar;

/// <summary>
/// One of the Bulk bar page's invented tasks.
/// </summary>
public sealed record BulkBarTask
{
    /// <summary>
    /// Gets the task's id, which its box sends.
    /// </summary>
    required public int Id { get; init; }

    /// <summary>
    /// Gets what the task is.
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets who leads it.
    /// </summary>
    required public string Lead { get; init; }
}
