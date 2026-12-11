namespace HTMX.Application.Web.Pages.Components.RadialProgress;

/// <summary>
/// An invented task on the Radial progress page's checklist.
/// </summary>
public sealed record RadialTask
{
    /// <summary>
    /// Gets the task's number, which the address names when the task is done.
    /// </summary>
    required public int Id { get; init; }

    /// <summary>
    /// Gets what the task is, such as "Book the room".
    /// </summary>
    required public string Title { get; init; }
}
