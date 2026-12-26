namespace HTMX.Application.Web.Pages.Components.Pager;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Pager page, at /components/pager: a pager, drawn by <see cref="PagerTagHelper"/>, which sits beside this page,
/// so that the component is one folder, at the foot of a list of invented orders. Where the page lies and how many rows
/// it holds are in the query string under the record lists' keys, and the list is paged by key as theirs are. Its HTMX
/// section ends with the same orders in a list that grows instead, ten rows at each Load more.
/// </summary>
/// <remarks>
/// The address holds both samples, so that each keeps its place while the other changes: the paged list's cursor and
/// size, and how many rows the growing list shows, <c>?shown=20</c>, which loads the page with that many on its own.
/// Without HTMX, Load more is a link to the next such address. With HTMX it asks for the ten after the last row's
/// order, <c>?shown=20&amp;last=10010</c>, by key; the answer adds them to the table, draws again the pager under it,
/// and names the new address in <c>HX-Replace-Url</c>, so that Back steps over the loads rather than through each one.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// How many rows the growing list shows first, and how many each Load more adds.
    /// </summary>
    public const int Step = 10;

    /// <summary>
    /// The most rows the growing list shows: as many as the largest page, past which the paged list is the way on.
    /// </summary>
    public const int MostShown = 100;

    /// <summary>
    /// The query string value that says how many rows the growing list shows.
    /// </summary>
    public const string ShownKey = "shown";

    /// <summary>
    /// The query string value in which Load more, with HTMX, names the last row's order.
    /// </summary>
    public const string LastKey = "last";

    /// <summary>
    /// The query string value that says which page of the numbered orders shows.
    /// </summary>
    /// <remarks>It is not named page, which Razor Pages keeps for the page's own name.</remarks>
    public const string NumberKey = "at";

    /// <summary>
    /// The partial view that draws the numbered orders' card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string NumbersPartial = "_NumbersExample";

    // The page's name, for the addresses its links and answers name.
    private const string PageName = "/Components/Pager/Index";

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
    /// Gets the growing list's rows this answer draws: every row it shows, or for Load more with HTMX only the ones
    /// the load adds.
    /// </summary>
    public IReadOnlyList<PagerSample> Rows { get; private set; } = [];

    /// <summary>
    /// Gets the position, counting from 1, of the first row this answer draws in the growing list.
    /// </summary>
    public int FirstPosition { get; private set; } = 1;

    /// <summary>
    /// Gets how many rows the growing list shows once this answer is drawn.
    /// </summary>
    public int Shown { get; private set; } = Step;

    /// <summary>
    /// Gets a value indicating whether there are orders after the growing list's last row.
    /// </summary>
    public bool HasMore { get; private set; }

    /// <summary>
    /// Gets the number of the growing list's last order, which the next Load more asks for the rows after.
    /// </summary>
    public long Last { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the first row this answer draws takes the keyboard: the first row a Load more
    /// added, with HTMX.
    /// </summary>
    public bool FirstRowFocused { get; private set; }

    /// <summary>
    /// Gets the page of the numbered orders, which a pager with page numbers goes through.
    /// </summary>
    public PagerSampleNumberedPage Numbered { get; private set; } = new PagerSampleNumberedPage(null);

    /// <summary>
    /// Gets a value indicating whether the current page's number takes the keyboard: when Previous or Next was
    /// pressed with HTMX and, on the page it led to, is no longer a link.
    /// </summary>
    public bool NumberFocused { get; private set; }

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
    /// Shows the page of orders the query string names, at the size it names, and the growing list with as many rows
    /// as it names; or, for a Load more HTMX sends, the next ten after the order it names, with the pager under them
    /// and the page's new address. A cursor that names no order, or a size the select does not offer, falls back to
    /// the first page, or to 10 rows; the growing list shows never fewer than ten rows nor more than a hundred.
    /// </summary>
    /// <param name="after">The number of the order the page starts after, as Next sends it.</param>
    /// <param name="before">The number of the order the page ends before, as Previous sends it.</param>
    /// <param name="size">How many orders a page holds, as Rows per page sends it.</param>
    /// <param name="shown">How many rows the growing list shows, as Load more sends it.</param>
    /// <param name="last">The growing list's last order, which a Load more HTMX sends names; ignored without
    /// HTMX.</param>
    /// <param name="at">Which page of the numbered orders shows, as their pager sends it; HTMX gets their card
    /// alone.</param>
    /// <returns>The rows and the pager under them for a Load more HTMX sends, the numbered orders' card for a page of
    /// theirs, or the whole page.</returns>
    public IActionResult OnGet(
        [FromQuery(Name = ListQuery.AfterKey)] long? after,
        [FromQuery(Name = ListQuery.BeforeKey)] long? before,
        [FromQuery(Name = ListQuery.PageSizeKey)] int? size,
        [FromQuery(Name = ShownKey)] int? shown,
        [FromQuery(Name = LastKey)] long? last,
        [FromQuery(Name = NumberKey)] int? at)
    {
        // One URL answers with different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        this.Numbered = new PagerSampleNumberedPage(at);
        this.Cursor = CreateCursor(after, before);
        this.PageSize = ListQuery.ChoosePageSize(size).Value;
        int asked = Math.Clamp(shown ?? Step, Step, MostShown);
        if (last is long lastNumber && HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.LoadMore(asked - Step, lastNumber);
        }

        if (at is not null && HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.NumberFocused = this.LostItsLink();
            return this.Partial(NumbersPartial, this);
        }

        this.Orders = PagerSamples.Read(this.Cursor, this.PageSize);
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Grow(null, asked, firstPosition: 1);
        return this.Page();
    }

    /// <summary>
    /// Writes the query string of Previous's or Next's link: where its page lies, and the page size and the growing
    /// list's rows, each left out when it is the default, so that the page as it first loads has one address.
    /// </summary>
    /// <param name="cursor">Where the link's page lies.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> RouteValues(PagerSampleCursor cursor)
    {
        return this.Values(cursor, this.Shown);
    }

    /// <summary>
    /// Writes the address of a page of the numbered orders.
    /// </summary>
    /// <param name="number">The page's number.</param>
    /// <returns>The address, such as <c>/components/pager?at=5</c>.</returns>
    public string? NumberedAddress(int number)
    {
        return this.Url.Page(PageName, new Dictionary<string, string> { [NumberKey] = ListQuery.Number(number) });
    }

    /// <summary>
    /// Writes the query string of Load more's link without HTMX: the page as it is, with ten rows more in the growing
    /// list.
    /// </summary>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> NextShownValues()
    {
        return this.Values(this.Cursor, this.Shown + Step);
    }

    /// <summary>
    /// Writes the query string Load more sends with HTMX: the page as it will be, and the last row's order, after which
    /// the ten new rows start.
    /// </summary>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> LoadMoreValues()
    {
        Dictionary<string, string> values = this.NextShownValues();
        values[LastKey] = ListQuery.Number(this.Last);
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

    /// <summary>
    /// Says whether the request came from a Previous or a Next that the answer draws as no link, so that the keyboard
    /// would be left nowhere.
    /// </summary>
    /// <returns><see langword="true"/> when the control pressed is gone.</returns>
    private bool LostItsLink()
    {
        return (this.Numbered.Number == 1 && HtmxHeaders.IsSentBy(this.Request, "page-previous"))
            || (this.Numbered.Number == this.Numbered.Last && HtmxHeaders.IsSentBy(this.Request, "page-next"));
    }

    /// <summary>
    /// Answers a Load more HTMX sends: the ten rows after the last one shown, the first of which takes the keyboard,
    /// the pager under them drawn again, the paged list's pager too, whose links carry the new count, and the page's
    /// new address.
    /// </summary>
    /// <param name="before">How many rows the growing list showed before this answer.</param>
    /// <param name="last">The number of its last row's order.</param>
    /// <returns>The rows and the pager under them.</returns>
    private PartialViewResult LoadMore(int before, long last)
    {
        this.Grow(new PagerSampleCursor(last, CursorPosition.After), Step, before + 1);
        this.Orders = PagerSamples.Read(this.Cursor, this.PageSize);
        this.FirstRowFocused = true;
        string address = this.Url.Page(PageName, this.Values(this.Cursor, this.Shown))
            ?? throw new InvalidOperationException($"The page {PageName} has no address.");
        HtmxHeaders.ReplaceAddress(this.Response, address);
        return this.Partial("_MoreAnswer", this);
    }

    /// <summary>
    /// Reads the growing list's rows: a number of orders from the start, or after one.
    /// </summary>
    /// <param name="cursor">The order the rows start after, or <see langword="null"/> for the start.</param>
    /// <param name="count">How many rows to read.</param>
    /// <param name="firstPosition">The position, counting from 1, of the first row read.</param>
    private void Grow(PagerSampleCursor? cursor, int count, int firstPosition)
    {
        PagerSamplePage read = PagerSamples.Read(cursor, count);
        this.Rows = read.Items;
        this.FirstPosition = firstPosition;
        this.Shown = firstPosition - 1 + read.Items.Count;
        this.HasMore = read.Next is not null;
        this.Last = read.Items[read.Items.Count - 1].Number;
    }

    /// <summary>
    /// Writes the page's query string: where the paged list lies, and its size and the growing list's rows, each left
    /// out when it is the default.
    /// </summary>
    /// <param name="cursor">Where the paged list lies, or <see langword="null"/> for its first page.</param>
    /// <param name="shown">How many rows the growing list shows.</param>
    /// <returns>The query string's values.</returns>
    private Dictionary<string, string> Values(PagerSampleCursor? cursor, int shown)
    {
        Dictionary<string, string> values = [];
        if (cursor is PagerSampleCursor named)
        {
            values[CursorKey(named)] = ListQuery.Number(named.Number);
        }

        ListQuery.AddUnlessDefault(
            values,
            ListQuery.PageSizeKey,
            ListQuery.Number(this.PageSize),
            ListQuery.Number(ListQuery.DefaultPageSize));
        ListQuery.AddUnlessDefault(values, ShownKey, ListQuery.Number(shown), ListQuery.Number(Step));
        return values;
    }
}
