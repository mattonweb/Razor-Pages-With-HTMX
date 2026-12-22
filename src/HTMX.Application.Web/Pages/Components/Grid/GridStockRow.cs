namespace HTMX.Application.Web.Pages.Components.Grid;

using System.Collections.Generic;

/// <summary>
/// One row of the Grid page's stock grid: its item, what its field shows, the message a refused save left on it, and
/// the address its form posts to.
/// </summary>
public sealed record GridStockRow
{
    /// <summary>
    /// Gets the row's item.
    /// </summary>
    required public StockItem Item { get; init; }

    /// <summary>
    /// Gets the query string of the address the row's form posts to: the item's number, and the sample grid's sort,
    /// so that an answer that is the whole page keeps it.
    /// </summary>
    required public IReadOnlyDictionary<string, string> SaveRoute { get; init; }

    /// <summary>
    /// Gets what the row's field shows: the count on hand, or what a refused save posted.
    /// </summary>
    public string? Value { get; init; }

    /// <summary>
    /// Gets what a refused save says is wrong with the row's field, or <see langword="null"/>.
    /// </summary>
    public string? Message { get; init; }
}
