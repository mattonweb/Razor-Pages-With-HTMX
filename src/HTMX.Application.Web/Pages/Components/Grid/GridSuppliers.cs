namespace HTMX.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.SidePanel;

/// <summary>
/// The Grid page's suppliers, the Side panel page's: the columns they can show, which of them an address asks for, and
/// what a column holds.
/// </summary>
public static class GridSuppliers
{
    /// <summary>
    /// What a column shows for a value a supplier does not have.
    /// </summary>
    public const string NotSet = "Not set";

    /// <summary>
    /// Gets every column, in the order the grid shows them.
    /// </summary>
    public static IReadOnlyList<GridSupplierColumn> Columns { get; } = Enum.GetValues<GridSupplierColumn>();

    /// <summary>
    /// Gets the columns the grid shows until the user chooses.
    /// </summary>
    public static IReadOnlyList<GridSupplierColumn> DefaultColumns { get; } =
        [GridSupplierColumn.Status, GridSupplierColumn.Site, GridSupplierColumn.Lead];

    /// <summary>
    /// Reads which columns an address asks for, in the grid's order whatever the address's. A name no column has is
    /// left out.
    /// </summary>
    /// <param name="names">The columns' names, as sent, or none when the user has chosen nothing. The form sends an
    /// empty name too, so that a form whose boxes are all clear is still a choice.</param>
    /// <returns>The columns.</returns>
    public static IReadOnlyList<GridSupplierColumn> Choose(IReadOnlyCollection<string?>? names)
    {
        return names is null || names.Count == 0
            ? DefaultColumns
            : [.. Columns.Where(column => names.Contains(ListQuery.Name(column), StringComparer.OrdinalIgnoreCase))];
    }

    /// <summary>
    /// Reads what a column holds for a supplier.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="column">The column.</param>
    /// <returns>The value, or "Not set".</returns>
    public static string Read(SidePanelSample supplier, GridSupplierColumn column)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return column switch
        {
            GridSupplierColumn.Status =>
                supplier.Status,
            GridSupplierColumn.Site =>
                supplier.Site,
            GridSupplierColumn.Lead =>
                supplier.Lead,
            GridSupplierColumn.Email =>
                supplier.Email,
            GridSupplierColumn.Phone =>
                supplier.Phone ?? NotSet,
            _ =>
                throw new ArgumentOutOfRangeException(nameof(column), column, "The grid has no such column."),
        };
    }
}
