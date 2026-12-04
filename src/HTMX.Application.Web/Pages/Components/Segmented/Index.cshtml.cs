namespace HTMX.Application.Web.Pages.Components.Segmented;

using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Segmented control page, at /components/segmented: a status filter, drawn by <see cref="SegmentedTagHelper"/>,
/// which sits beside this page, so that the component is one folder, over a list of invented projects. The view is in
/// the query string under the record lists' key, and HTMX asks for the list's card alone.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample list's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleListPartial = "_SampleList";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the sample list alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the view the sample list shows: the active projects, the archived ones, or all of them.
    /// </summary>
    public RecordStatus Status { get; private set; } = RecordStatus.Active;

    /// <summary>
    /// Gets the sample list's rows, those in its view, in order of name.
    /// </summary>
    public IReadOnlyList<SegmentedSample> Rows { get; private set; } = InView(RecordStatus.Active);

    /// <summary>
    /// Writes the query string of a segment's link, which names its view, and leaves the default view's out, so that
    /// the page has one address for it.
    /// </summary>
    /// <param name="view">The segment's view.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> StatusRouteValues(RecordStatus view)
    {
        Dictionary<string, string> values = [];
        ListQuery.AddUnlessDefault(
            values,
            ListQuery.StatusKey,
            ListQuery.Name(view),
            ListQuery.Name(RecordStatus.Active));
        return values;
    }

    /// <summary>
    /// Counts the projects in a view, for its segment's count.
    /// </summary>
    /// <param name="view">The view.</param>
    /// <returns>How many projects it holds.</returns>
    public static int CountIn(RecordStatus view)
    {
        return InView(view).Count;
    }

    /// <summary>
    /// Shows the page, or the sample list's card alone when HTMX asked for it, in the view the query string names. A
    /// view it does not know falls back to the default, the active projects.
    /// </summary>
    /// <param name="status">The view, as sent.</param>
    /// <returns>The sample list's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = ListQuery.StatusKey)] string? status)
    {
        this.Status = ListQuery.ParseOrDefault(status, RecordStatus.Active);
        this.Rows = InView(this.Status);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(SampleListPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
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
    /// Picks the projects in a view, in order of name.
    /// </summary>
    /// <param name="view">The view.</param>
    /// <returns>The projects it holds.</returns>
    private static IReadOnlyList<SegmentedSample> InView(RecordStatus view)
    {
        return view switch
        {
            RecordStatus.All =>
                SegmentedSamples.All,
            RecordStatus.Archived =>
                [.. SegmentedSamples.All.Where(static sample => sample.Archived)],
            _ =>
                [.. SegmentedSamples.All.Where(static sample => !sample.Archived)],
        };
    }
}
