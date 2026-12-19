namespace HTMX.Application.Web.Pages.Components.BulkBar;

/// <summary>
/// What the Bulk bar page's sample can do to the tasks checked, each the Undo of another.
/// </summary>
public enum BulkBarAction
{
    /// <summary>
    /// Marks open tasks done; Reopen undoes it.
    /// </summary>
    Done,

    /// <summary>
    /// Opens done tasks again; Done undoes it.
    /// </summary>
    Reopen,

    /// <summary>
    /// Takes tasks out of the list; Restore undoes it.
    /// </summary>
    Archive,

    /// <summary>
    /// Puts archived tasks back in the list; Archive undoes it. Only a toast's Undo sends it.
    /// </summary>
    Restore,
}
