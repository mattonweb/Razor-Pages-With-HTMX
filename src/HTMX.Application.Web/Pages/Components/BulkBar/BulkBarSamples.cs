namespace HTMX.Application.Web.Pages.Components.BulkBar;

using System.Collections.Generic;

/// <summary>
/// The Bulk bar page's invented tasks, in the order the grid shows them.
/// </summary>
public static class BulkBarSamples
{
    /// <summary>
    /// Gets every task, in the order the grid shows them.
    /// </summary>
    public static IReadOnlyList<BulkBarTask> Tasks { get; } =
    [
        Task(10001, "Order spare pallets", "Pat Example"),
        Task(10002, "Book the crane for Tuesday", "Sam Sample"),
        Task(10003, "Check the north quay's lights", "Alex Placeholder"),
        Task(10004, "Send the March invoices", "Pat Example"),
        Task(10005, "Paint the loading bay lines", "Casey Mockup"),
        Task(10006, "Renew the forklift licences", "Sam Sample"),
    ];

    /// <summary>
    /// Makes one task.
    /// </summary>
    /// <param name="id">Its id.</param>
    /// <param name="title">What it is.</param>
    /// <param name="lead">Who leads it.</param>
    /// <returns>The task.</returns>
    private static BulkBarTask Task(int id, string title, string lead)
    {
        return new BulkBarTask { Id = id, Title = title, Lead = lead };
    }
}
