namespace HTMX.Application.Web.Pages.Components.Stat;

/// <summary>
/// The periods the Stat page's figures can sum up, each a view of its own with its own address.
/// </summary>
public enum StatPeriod
{
    /// <summary>
    /// This week, compared with last week.
    /// </summary>
    Week = 1,

    /// <summary>
    /// This month, compared with last month: the view the page opens with.
    /// </summary>
    Month = 2,

    /// <summary>
    /// This year, compared with last year.
    /// </summary>
    Year = 3,
}
