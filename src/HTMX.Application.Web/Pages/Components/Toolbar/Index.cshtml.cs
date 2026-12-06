namespace HTMX.Application.Web.Pages.Components.Toolbar;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Toolbar page, at /components/toolbar: the row at the top of a list's card, drawn by
/// <see cref="ToolbarTagHelper"/>, which sits beside this page, so that the component is one folder, over a list of
/// invented projects. The row holds a filter box and a status filter, as a record list's does, each keeping the other's
/// choice: both are in the query string under the record lists' keys, and HTMX asks for the list's card alone.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample list's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleListPartial = "_SampleList";

    /// <summary>
    /// The id of the empty list's Clear filter link, by which the page knows that the link sent a request.
    /// </summary>
    public const string ClearFilterId = "sample-clear-filter";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the sample list alone, as the filter box and the segments do.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the filter box takes the focus, as it does when HTMX sent the empty list's Clear
    /// filter: the link is not in the list its answer draws, and the box, empty again, is where the user goes on from.
    /// </summary>
    public bool FilterFocused { get; private set; }

    /// <summary>
    /// Gets the text the list is narrowed by, or <see langword="null"/> when it shows every project in its view.
    /// </summary>
    public FilterText? Filter { get; private set; }

    /// <summary>
    /// Gets the view the sample list shows: the active projects, the archived ones, or all of them.
    /// </summary>
    public RecordStatus Status { get; private set; } = RecordStatus.Active;

    /// <summary>
    /// Gets the sample list's rows: the projects in its view whose name or lead contains the filter, in order of name.
    /// </summary>
    public IReadOnlyList<ToolbarSample> Rows { get; private set; } = Picked(null, RecordStatus.Active);

    /// <summary>
    /// Shows the page, or the sample list's card alone when HTMX asked for it, narrowed by the filter and the view the
    /// query string holds. A filter of nothing but white space shows every project in the view, and a view the list
    /// does not know falls back to the default, the active projects.
    /// </summary>
    /// <param name="filter">The filter, as typed.</param>
    /// <param name="status">The view, as sent.</param>
    /// <returns>The sample list's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet(
        [FromQuery(Name = ListQuery.FilterKey)] string? filter,
        [FromQuery(Name = ListQuery.StatusKey)] string? status)
    {
        this.Filter = string.IsNullOrWhiteSpace(filter) ? null : new FilterText(filter);
        this.Status = ListQuery.ParseOrDefault(status, RecordStatus.Active);
        this.Rows = Picked(this.Filter, this.Status);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.FilterFocused = HtmxHeaders.IsSentBy(this.Request, ClearFilterId);
            return this.Partial(SampleListPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Counts the projects in a view that the filter matches, for its segment's count, so that the count says how many
    /// rows the segment would show.
    /// </summary>
    /// <param name="view">The segment's view.</param>
    /// <returns>How many projects it would show.</returns>
    public int CountIn(RecordStatus view)
    {
        return Picked(this.Filter, view).Count;
    }

    /// <summary>
    /// Says whether a segment is the current view, for its <c>aria-current</c> attribute.
    /// </summary>
    /// <param name="view">The segment's view.</param>
    /// <returns><c>page</c> for the current view, and <see langword="null"/> for the others, which leaves the
    /// attribute out.</returns>
    public string? AriaCurrent(RecordStatus view)
    {
        return view == this.Status ? "page" : null;
    }

    /// <summary>
    /// Writes the query string of a segment's link: its view, and the filter kept, so that changing the view does not
    /// lose what was typed.
    /// </summary>
    /// <param name="view">The segment's view.</param>
    /// <returns>The query string's values, leaving out every value that is the default.</returns>
    public Dictionary<string, string> SegmentRouteValues(RecordStatus view)
    {
        return RouteValues(this.Filter, view);
    }

    /// <summary>
    /// Writes the query string of the Clear filter link: the current view, with no filter, so that clearing the filter
    /// does not lose the view.
    /// </summary>
    /// <returns>The query string's values, leaving out every value that is the default.</returns>
    public Dictionary<string, string> ClearFilterRouteValues()
    {
        return RouteValues(null, this.Status);
    }

    /// <summary>
    /// Writes a query string for the sample list, leaving out every value that is the default, so that each list has
    /// one address.
    /// </summary>
    /// <param name="filter">The filter, or <see langword="null"/> for none.</param>
    /// <param name="view">The view.</param>
    /// <returns>The query string's values.</returns>
    private static Dictionary<string, string> RouteValues(FilterText? filter, RecordStatus view)
    {
        Dictionary<string, string> values = [];
        ListQuery.AddUnlessDefault(values, ListQuery.FilterKey, filter?.Value, null);
        ListQuery.AddUnlessDefault(
            values,
            ListQuery.StatusKey,
            ListQuery.Name(view),
            ListQuery.Name(RecordStatus.Active));
        return values;
    }

    /// <summary>
    /// Picks the projects in a view whose name or lead contains the filter, however either is capitalized.
    /// </summary>
    /// <param name="filter">The filter, or <see langword="null"/> for none.</param>
    /// <param name="view">The view.</param>
    /// <returns>The projects picked, in order of name.</returns>
    private static IReadOnlyList<ToolbarSample> Picked(FilterText? filter, RecordStatus view)
    {
        return [.. ToolbarSamples.All.Where(sample => InView(sample, view) && Matches(sample, filter))];
    }

    /// <summary>
    /// Says whether a project belongs in a view.
    /// </summary>
    /// <param name="sample">The project.</param>
    /// <param name="view">The view.</param>
    /// <returns><see langword="true"/> when the view shows the project.</returns>
    private static bool InView(ToolbarSample sample, RecordStatus view)
    {
        return view switch
        {
            RecordStatus.All =>
                true,
            RecordStatus.Archived =>
                sample.Archived,
            _ =>
                !sample.Archived,
        };
    }

    /// <summary>
    /// Says whether a project's name or lead contains the filter, however either is capitalized.
    /// </summary>
    /// <param name="sample">The project.</param>
    /// <param name="filter">The filter, or <see langword="null"/> for none, which every project matches.</param>
    /// <returns><see langword="true"/> when the filter matches the project.</returns>
    private static bool Matches(ToolbarSample sample, FilterText? filter)
    {
        if (filter is not FilterText text)
        {
            return true;
        }

        return sample.Name.Contains(text.Value, StringComparison.OrdinalIgnoreCase)
            || sample.Lead.Contains(text.Value, StringComparison.OrdinalIgnoreCase);
    }
}
