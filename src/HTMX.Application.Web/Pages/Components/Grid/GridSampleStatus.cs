namespace HTMX.Application.Web.Pages.Components.Grid;

/// <summary>
/// A sample's status on the Grid page, which its chip shows.
/// </summary>
public enum GridSampleStatus
{
    /// <summary>
    /// In use, shown in a success chip.
    /// </summary>
    Active,

    /// <summary>
    /// Waiting for something, shown in a warning chip.
    /// </summary>
    Pending,

    /// <summary>
    /// Archived, shown in a neutral chip, its row muted among rows that are not.
    /// </summary>
    Archived,
}
