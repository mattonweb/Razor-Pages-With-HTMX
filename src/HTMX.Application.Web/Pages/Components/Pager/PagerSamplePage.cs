namespace HTMX.Application.Web.Pages.Components.Pager;

using System.Collections.Generic;

/// <summary>
/// One page of the Pager page's sample orders, in order of number, with the cursors for the pages either side.
/// </summary>
public sealed record PagerSamplePage
{
    /// <summary>
    /// Gets the page's orders, in order of number.
    /// </summary>
    required public IReadOnlyList<PagerSample> Items { get; init; }

    /// <summary>
    /// Gets where Previous goes, before the page's first order, or <see langword="null"/> on the first page.
    /// </summary>
    public PagerSampleCursor? Previous { get; init; }

    /// <summary>
    /// Gets where Next goes, after the page's last order, or <see langword="null"/> on the last page.
    /// </summary>
    public PagerSampleCursor? Next { get; init; }
}
