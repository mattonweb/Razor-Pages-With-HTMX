namespace HTMX.Test.Integration;

/// <summary>
/// How many of a table's parts Edge gives assistive technology: the table itself, its rows, its column headers and its
/// cells, as its accessibility tree holds them.
/// </summary>
internal sealed record TableRoles
{
    /// <summary>
    /// Gets how many tables have the name asked for: one when the table keeps its role.
    /// </summary>
    required public int Tables { get; init; }

    /// <summary>
    /// Gets how many rows the table holds, its header row included.
    /// </summary>
    required public int Rows { get; init; }

    /// <summary>
    /// Gets how many column headers the table holds.
    /// </summary>
    required public int ColumnHeaders { get; init; }

    /// <summary>
    /// Gets how many cells the table's body holds.
    /// </summary>
    required public int Cells { get; init; }
}
