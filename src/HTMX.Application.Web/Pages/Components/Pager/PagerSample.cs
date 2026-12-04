namespace HTMX.Application.Web.Pages.Components.Pager;

using System;

/// <summary>
/// An invented order in the Pager page's sample list. A sample has no record page, so its title is plain text rather
/// than a link.
/// </summary>
public sealed record PagerSample
{
    /// <summary>
    /// Gets the order's number, which no other order has: the order the list keeps, and what its cursors name.
    /// </summary>
    required public long Number { get; init; }

    /// <summary>
    /// Gets the invented person who placed the order, which the title's second line shows.
    /// </summary>
    required public string PlacedBy { get; init; }

    /// <summary>
    /// Gets the day the order was placed.
    /// </summary>
    required public DateOnly PlacedOn { get; init; }
}
