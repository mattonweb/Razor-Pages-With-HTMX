namespace HTMX.Application.Web.Pages.Components.Grid;

using System.Collections.Generic;

/// <summary>
/// An invented depot in the Grid page's report: how many boxes it sent in each of six months.
/// </summary>
public sealed record GridDepot
{
    /// <summary>
    /// Gets the depot's name, such as Depot A.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets how many boxes the depot sent in each month, in the order of <see cref="GridDepots.Months"/>.
    /// </summary>
    required public IReadOnlyList<int> Boxes { get; init; }
}
