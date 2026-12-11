namespace HTMX.Application.Web.Pages.Components.RangeSlider;

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Range slider page, at /components/range-slider: a list of projects limited by a slider, drawn by
/// <see cref="RangeTagHelper"/>, which sits beside this page, so that the component is one folder, to those whose team
/// is no larger than the slider's value. The value is in the query string, so each limit is a view with its own
/// address.
/// </summary>
/// <remarks>
/// HTMX asks for the list a moment after the thumb stops, swaps the list alone, so that the slider is never replaced
/// under the pointer, and pushes the address; the count, outside the list, is a polite live region the answer updates
/// as well. Without HTMX the slider's form is sent by its Apply button.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the largest team shown.
    /// </summary>
    public const string SizeKey = "size";

    /// <summary>
    /// The smallest team the slider can choose.
    /// </summary>
    public const int SmallestTeam = 2;

    /// <summary>
    /// The largest team the slider can choose, and the one it starts at, which shows every project.
    /// </summary>
    public const int LargestTeam = 20;

    /// <summary>
    /// The partial view HTMX gets: the list, and the count for its live region.
    /// </summary>
    public const string ProjectsAnswerPartial = "_ProjectsAnswer";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the list alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the largest team shown.
    /// </summary>
    public int Size { get; private set; } = LargestTeam;

    /// <summary>
    /// Gets the projects whose team is no larger than <see cref="Size"/>, in order of name.
    /// </summary>
    public IReadOnlyList<RangeSample> Projects { get; private set; } = RangeSamples.All;

    /// <summary>
    /// Gets the count the live region says, such as "Showing 5 of 8 projects".
    /// </summary>
    public string Count => $"Showing {this.Projects.Count} of {RangeSamples.All.Count} projects";

    /// <summary>
    /// Shows the projects whose team is no larger than the size the query string names, kept within the slider's
    /// scale, or every project: the list and its count alone when HTMX asked for them, and the whole page otherwise.
    /// </summary>
    /// <param name="size">The largest team, as the query string names it.</param>
    /// <returns>The list and its count for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = SizeKey)] int? size)
    {
        this.Size = Math.Clamp(size ?? LargestTeam, SmallestTeam, LargestTeam);
        this.Projects = [.. RangeSamples.All.Where(project => project.TeamSize <= this.Size)];

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(ProjectsAnswerPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }
}
