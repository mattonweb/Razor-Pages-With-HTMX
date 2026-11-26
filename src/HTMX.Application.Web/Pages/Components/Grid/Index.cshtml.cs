namespace HTMX.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Grid page, at /components/grid: a sample grid that sorts, a grid with a selection column and a read-only grid,
/// each drawn by <see cref="GridTagHelper"/>, which sits beside this page, so that the component is one folder. The
/// sample grid's sort is in the query string, as a record list's is, and HTMX asks for the grid's card alone.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample grid's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleGridPartial = "_SampleGrid";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the sample grid alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the column the sample grid is sorted by.
    /// </summary>
    public GridSampleColumn SortedBy { get; private set; } = GridSampleColumn.Name;

    /// <summary>
    /// Gets which way the sample grid is sorted.
    /// </summary>
    public SortDirection Direction { get; private set; } = SortDirection.Ascending;

    /// <summary>
    /// Gets the sample grid's rows, in its order.
    /// </summary>
    public IReadOnlyList<GridSample> Rows { get; private set; } = GridSamples.All;

    /// <summary>
    /// Gets the samples that are active, in order of name, which the grids with a selection column and read-only show.
    /// </summary>
    public IReadOnlyList<GridSample> ActiveSamples { get; } =
        [.. GridSamples.All.Where(static sample => sample.Status == GridSampleStatus.Active)];

    /// <summary>
    /// Shows the page, or the sample grid's card alone when HTMX asked for it, sorted as the query string says, under
    /// the names the record lists use. A column or a direction it does not know falls back to the default: by name,
    /// the column's natural way.
    /// </summary>
    /// <param name="sort">The column to sort by, as sent.</param>
    /// <param name="direction">Which way to sort, as sent.</param>
    /// <returns>The sample grid's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet(
        [FromQuery(Name = ListQuery.SortKey)] string? sort,
        [FromQuery(Name = ListQuery.DirectionKey)] string? direction)
    {
        this.SortedBy = ListQuery.ParseOrDefault(sort, GridSampleColumn.Name);
        this.Direction = ListQuery.ParseOrDefault(direction, NaturalDirection(this.SortedBy));
        this.Rows = Order(this.SortedBy, this.Direction);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(SampleGridPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Writes the query string of a sort header's link: the sorted column's turns the order round, and another
    /// column's sorts by it its natural way.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> SortRouteValues(GridSampleColumn column)
    {
        SortDirection direction = ListQuery.NextDirection(
            column,
            this.SortedBy,
            this.Direction,
            NaturalDirection(column));
        return new Dictionary<string, string>
        {
            [ListQuery.SortKey] = ListQuery.Name(column),
            [ListQuery.DirectionKey] = ListQuery.Name(direction),
        };
    }

    /// <summary>
    /// Says how a column's header is sorted, for its <c>aria-sort</c> attribute.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <returns><c>ascending</c> or <c>descending</c> for the sorted column, and <see langword="null"/> for the
    /// others, which leaves the attribute out.</returns>
    public string? AriaSort(GridSampleColumn column)
    {
        return ListQuery.AriaSort(column, this.SortedBy, this.Direction);
    }

    /// <summary>
    /// Says which way a column sorts when it is first chosen: the newest and the most first, and names A to Z.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <returns>Its natural direction.</returns>
    private static SortDirection NaturalDirection(GridSampleColumn column)
    {
        return column is GridSampleColumn.Updated or GridSampleColumn.Items
            ? SortDirection.Descending
            : SortDirection.Ascending;
    }

    /// <summary>
    /// Puts the samples in order by a column, then by name, so that the order is the same on every request.
    /// </summary>
    /// <param name="column">The column to sort by.</param>
    /// <param name="direction">Which way to sort.</param>
    /// <returns>The samples, in order.</returns>
    private static GridSample[] Order(GridSampleColumn column, SortDirection direction)
    {
        IOrderedEnumerable<GridSample> ordered = (column, direction) switch
        {
            (GridSampleColumn.Updated, SortDirection.Ascending) =>
                GridSamples.All.OrderBy(static sample => sample.Updated),
            (GridSampleColumn.Updated, _) =>
                GridSamples.All.OrderByDescending(static sample => sample.Updated),
            (GridSampleColumn.Items, SortDirection.Ascending) =>
                GridSamples.All.OrderBy(static sample => sample.Items),
            (GridSampleColumn.Items, _) =>
                GridSamples.All.OrderByDescending(static sample => sample.Items),
            (_, SortDirection.Descending) =>
                GridSamples.All.OrderByDescending(static sample => sample.Name, StringComparer.Ordinal),
            _ =>
                GridSamples.All.OrderBy(static sample => sample.Name, StringComparer.Ordinal),
        };
        return [.. ordered.ThenBy(static sample => sample.Name, StringComparer.Ordinal)];
    }
}
