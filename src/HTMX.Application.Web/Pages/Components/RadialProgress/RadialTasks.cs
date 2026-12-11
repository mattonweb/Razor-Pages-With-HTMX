namespace HTMX.Application.Web.Pages.Components.RadialProgress;

using System.Collections.Generic;

/// <summary>
/// The invented tasks on the Radial progress page's checklist, before an invented workshop, in the order they are done.
/// </summary>
public static class RadialTasks
{
    /// <summary>
    /// Gets every task, in order.
    /// </summary>
    public static IReadOnlyList<RadialTask> All { get; } =
    [
        new RadialTask { Id = 10001, Title = "Book the room" },
        new RadialTask { Id = 10002, Title = "Send the invitations" },
        new RadialTask { Id = 10003, Title = "Print the name badges" },
        new RadialTask { Id = 10004, Title = "Order the coffee" },
        new RadialTask { Id = 10005, Title = "Test the projector" },
    ];
}
