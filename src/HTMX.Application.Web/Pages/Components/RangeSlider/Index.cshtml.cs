namespace HTMX.Application.Web.Pages.Components.RangeSlider;

using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// The query string name of the smallest team the from-and-to example shows.
    /// </summary>
    public const string FromKey = "from";

    /// <summary>
    /// The query string name of the largest team the from-and-to example shows.
    /// </summary>
    public const string ToKey = "to";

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
    /// Gets the smallest team the from-and-to example shows.
    /// </summary>
    public int From { get; private set; } = 5;

    /// <summary>
    /// Gets the largest team the from-and-to example shows.
    /// </summary>
    public int To { get; private set; } = 12;

    /// <summary>
    /// Gets a value indicating whether the example's lower thumb lies on top, as it does past the middle of the scale,
    /// so that the two can be parted where both are at the highest value.
    /// </summary>
    public bool FromRaised => this.From * 2 > SmallestTeam + LargestTeam;

    /// <summary>
    /// Gets what the from-and-to example's live region says: how many projects are in the range, and which.
    /// </summary>
    public string Between
    {
        get
        {
            string[] names =
            [
                .. RangeSamples.All
                    .Where(project => project.TeamSize >= this.From && project.TeamSize <= this.To)
                    .Select(static project => project.Name),
            ];
            string count = $"{names.Length} of {RangeSamples.All.Count} projects";
            return names.Length == 0 ? count : count + ": " + string.Join(", ", names);
        }
    }

    /// <summary>
    /// Says how far along the scale a size is, for the ends of the line between two thumbs.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <returns>The place, such as <c>50%</c>, with a point for its decimals in every language.</returns>
    public static string PlaceOf(int size)
    {
        double share = (size - SmallestTeam) * 100.0 / (LargestTeam - SmallestTeam);
        return share.ToString("0.##", CultureInfo.InvariantCulture) + "%";
    }

    /// <summary>
    /// Shows the projects whose team is no larger than the size the query string names, kept within the slider's
    /// scale, or every project: the list and its count alone when HTMX asked for them, and the whole page otherwise.
    /// </summary>
    /// <param name="size">The largest team, as the query string names it.</param>
    /// <param name="from">The smallest team the from-and-to example shows, as the query string names it.</param>
    /// <param name="to">The largest team the from-and-to example shows, as the query string names it.</param>
    /// <returns>The list and its count for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet(
        [FromQuery(Name = SizeKey)] int? size,
        [FromQuery(Name = FromKey)] int? from = null,
        [FromQuery(Name = ToKey)] int? to = null)
    {
        this.Size = Math.Clamp(size ?? LargestTeam, SmallestTeam, LargestTeam);
        this.ReadRange(from, to);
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

    /// <summary>
    /// Keeps the from-and-to example's range within the scale. Without script nothing stops one thumb from passing the
    /// other, so two sizes in the wrong order change places.
    /// </summary>
    /// <param name="from">The smallest team, as sent.</param>
    /// <param name="to">The largest team, as sent.</param>
    private void ReadRange(int? from, int? to)
    {
        int one = Math.Clamp(from ?? this.From, SmallestTeam, LargestTeam);
        int other = Math.Clamp(to ?? this.To, SmallestTeam, LargestTeam);
        this.From = Math.Min(one, other);
        this.To = Math.Max(one, other);
    }
}
