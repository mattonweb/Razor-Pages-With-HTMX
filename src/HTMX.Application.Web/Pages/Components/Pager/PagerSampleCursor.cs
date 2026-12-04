namespace HTMX.Application.Web.Pages.Components.Pager;

using System;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Where a page of the Pager page's sample orders lies: just after, or just before, one order, named by its number.
/// </summary>
/// <remarks>
/// This is key-based paging, as the record lists page. Next asks for the orders after the last one shown, and Previous
/// for those before the first, rather than for a page number, which an offset turns into reading and throwing away
/// every row before the page.
/// </remarks>
public readonly record struct PagerSampleCursor
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PagerSampleCursor"/> class.
    /// </summary>
    /// <param name="number">The number of the order the page lies next to.</param>
    /// <param name="position">Which side of that order the page lies on.</param>
    public PagerSampleCursor(long number, CursorPosition position)
    {
        if (!Enum.IsDefined(position))
        {
            throw new ArgumentOutOfRangeException(nameof(position), position, "The position must be After or Before.");
        }

        this.Number = number;
        this.Position = position;
    }

    /// <summary>
    /// Gets the number of the order the page lies next to.
    /// </summary>
    public long Number { get; }

    /// <summary>
    /// Gets which side of that order the page lies on.
    /// </summary>
    public CursorPosition Position { get; }
}
