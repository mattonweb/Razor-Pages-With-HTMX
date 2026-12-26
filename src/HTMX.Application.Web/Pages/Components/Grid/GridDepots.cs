namespace HTMX.Application.Web.Pages.Components.Grid;

using System.Collections.Generic;

/// <summary>
/// The invented depots in the Grid page's report, twelve of them, enough for the report to scroll in its frame.
/// </summary>
public static class GridDepots
{
    /// <summary>
    /// Gets the months the report covers, in order.
    /// </summary>
    public static IReadOnlyList<string> Months { get; } = ["January", "February", "March", "April", "May", "June"];

    /// <summary>
    /// Gets every depot, in order of name.
    /// </summary>
    public static IReadOnlyList<GridDepot> All { get; } =
    [
        Depot("Depot A", 1355, 603, 814, 1415, 1165, 139),
        Depot("Depot B", 1033, 590, 1409, 186, 401, 311),
        Depot("Depot C", 841, 1040, 584, 859, 1193, 288),
        Depot("Depot D", 1255, 590, 106, 523, 915, 652),
        Depot("Depot E", 452, 877, 406, 227, 364, 1345),
        Depot("Depot F", 1344, 991, 339, 350, 83, 90),
        Depot("Depot G", 508, 521, 419, 420, 672, 722),
        Depot("Depot H", 487, 1184, 1361, 499, 452, 483),
        Depot("Depot J", 864, 691, 124, 819, 929, 419),
        Depot("Depot K", 378, 620, 213, 759, 697, 1315),
        Depot("Depot L", 1280, 86, 1300, 772, 215, 714),
        Depot("Depot M", 807, 706, 1064, 726, 458, 1065),
    ];

    /// <summary>
    /// Invents one depot.
    /// </summary>
    /// <param name="name">Its name.</param>
    /// <param name="boxes">How many boxes it sent in each month.</param>
    /// <returns>The depot.</returns>
    private static GridDepot Depot(string name, params int[] boxes)
    {
        return new GridDepot { Name = name, Boxes = boxes };
    }
}
