namespace HTMX.Application.Web.Pages.Components.FilterBox;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Filter box page, at /components/filter-box: a filter box, drawn by <see cref="FilterBoxTagHelper"/>, which sits
/// beside this page, so that the component is one folder, over a list of invented projects. The filter is in the query
/// string under the record lists' key, and HTMX asks for the list's card alone as you type.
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
    /// asked for the sample list alone, as the filter does while the keyboard is in its box.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the filter box takes the focus, as it does when HTMX sent the empty list's Clear
    /// filter: the link is not in the list its answer draws, and the box, empty again, is where the user goes on from.
    /// </summary>
    public bool FilterFocused { get; private set; }

    /// <summary>
    /// Gets the text the list is narrowed by, or <see langword="null"/> when it shows every project.
    /// </summary>
    public FilterText? Filter { get; private set; }

    /// <summary>
    /// Gets the sample list's rows: the projects whose name or lead contains the filter, in order of name.
    /// </summary>
    public IReadOnlyList<FilterBoxSample> Rows { get; private set; } = FilterBoxSamples.All;

    /// <summary>
    /// Shows the page, or the sample list's card alone when HTMX asked for it, narrowed by the filter the query string
    /// holds. A filter of nothing but white space shows every project.
    /// </summary>
    /// <param name="filter">The filter, as typed.</param>
    /// <returns>The sample list's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = ListQuery.FilterKey)] string? filter)
    {
        this.Filter = string.IsNullOrWhiteSpace(filter) ? null : new FilterText(filter);
        this.Rows = Matching(this.Filter);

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
    /// Picks the projects whose name or lead contains the filter, however either is capitalized.
    /// </summary>
    /// <param name="filter">The filter, or <see langword="null"/> for none.</param>
    /// <returns>The projects it matches, in order of name: every project when there is no filter.</returns>
    private static IReadOnlyList<FilterBoxSample> Matching(FilterText? filter)
    {
        if (filter is not FilterText text)
        {
            return FilterBoxSamples.All;
        }

        return
        [
            .. FilterBoxSamples.All.Where(sample =>
                sample.Name.Contains(text.Value, StringComparison.OrdinalIgnoreCase)
                || sample.Lead.Contains(text.Value, StringComparison.OrdinalIgnoreCase)),
        ];
    }
}
