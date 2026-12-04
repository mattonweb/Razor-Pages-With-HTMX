namespace HTMX.Application.Web.Pages.Components.Pager;

using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Pager page, at /components/pager: a pager, drawn by <see cref="PagerTagHelper"/>, which sits beside this page,
/// so that the component is one folder, at the foot of a list of invented orders. Where the page lies and how many rows
/// it holds are in the query string under the record lists' keys, and the list is paged by key as theirs are.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as a boosted link
    /// does, and as Previous, Next and Rows per page do, since the control pressed may not be on the new page; and not
    /// when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets where the page lies, as the query string said, or <see langword="null"/> for the first page. The Rows per
    /// page form sends it again, so that a new page size keeps the page where it is.
    /// </summary>
    public PagerSampleCursor? Cursor { get; private set; }

    /// <summary>
    /// Gets how many orders a page holds: one of the sizes the Rows per page select offers.
    /// </summary>
    public int PageSize { get; private set; } = ListQuery.DefaultPageSize;

    /// <summary>
    /// Gets the page of orders shown, with where Previous and Next go.
    /// </summary>
    public PagerSamplePage Orders { get; private set; } = PagerSamples.Read(null, ListQuery.DefaultPageSize);

    /// <summary>
    /// Names the query string value a cursor is sent in: after for Next's, before for Previous's.
    /// </summary>
    /// <param name="cursor">The cursor.</param>
    /// <returns>The value's name.</returns>
    public static string CursorKey(PagerSampleCursor cursor)
    {
        return cursor.Position == CursorPosition.After ? ListQuery.AfterKey : ListQuery.BeforeKey;
    }

    /// <summary>
    /// Shows the page of orders the query string names, at the size it names. A cursor that names no order, or a size
    /// the select does not offer, falls back to the first page, or to 10 rows.
    /// </summary>
    /// <param name="after">The number of the order the page starts after, as Next sends it.</param>
    /// <param name="before">The number of the order the page ends before, as Previous sends it.</param>
    /// <param name="size">How many orders a page holds, as Rows per page sends it.</param>
    public void OnGet(
        [FromQuery(Name = ListQuery.AfterKey)] long? after,
        [FromQuery(Name = ListQuery.BeforeKey)] long? before,
        [FromQuery(Name = ListQuery.PageSizeKey)] int? size)
    {
        this.Cursor = CreateCursor(after, before);
        this.PageSize = ListQuery.ChoosePageSize(size).Value;
        this.Orders = PagerSamples.Read(this.Cursor, this.PageSize);
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Writes the query string of Previous's or Next's link: where its page lies, and the page size, left out when it
    /// is the default, so that the first page at 10 rows has one address.
    /// </summary>
    /// <param name="cursor">Where the link's page lies.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> RouteValues(PagerSampleCursor cursor)
    {
        Dictionary<string, string> values = [];
        values[CursorKey(cursor)] = ListQuery.Number(cursor.Number);
        ListQuery.AddUnlessDefault(
            values,
            ListQuery.PageSizeKey,
            ListQuery.Number(this.PageSize),
            ListQuery.Number(ListQuery.DefaultPageSize));
        return values;
    }

    /// <summary>
    /// Reads where the page lies from the query string: after one order, before one, or, with neither, at the start.
    /// After wins when both are sent, as on the record lists.
    /// </summary>
    /// <param name="after">The number the page starts after, if any.</param>
    /// <param name="before">The number the page ends before, if any.</param>
    /// <returns>The cursor, or <see langword="null"/> for the first page.</returns>
    private static PagerSampleCursor? CreateCursor(long? after, long? before)
    {
        if (after is long afterNumber)
        {
            return new PagerSampleCursor(afterNumber, CursorPosition.After);
        }

        if (before is long beforeNumber)
        {
            return new PagerSampleCursor(beforeNumber, CursorPosition.Before);
        }

        return null;
    }
}
