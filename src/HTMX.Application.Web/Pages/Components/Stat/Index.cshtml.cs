namespace HTMX.Application.Web.Pages.Components.Stat;

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Stat page, at /components/stat: four figures for this week, month or year, each drawn by
/// <see cref="StatTagHelper"/>, which sits beside this page, so that the component is one folder, with a segmented
/// control that chooses the period. The period is in the query string, so each is a view with its own address.
/// </summary>
/// <remarks>
/// A segment's link asks for the page in its period. HTMX asks for the figures' card alone, replaces it and pushes the
/// address; without HTMX the link loads the whole page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the period.
    /// </summary>
    public const string PeriodKey = "period";

    /// <summary>
    /// The partial view that draws the figures' card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string FiguresPartial = "_Figures";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the period the figures sum up.
    /// </summary>
    public StatPeriod Period { get; private set; } = StatPeriod.Month;

    /// <summary>
    /// Gets the figures for the period.
    /// </summary>
    public IReadOnlyList<StatSample> Figures { get; private set; } = StatSamples.For(StatPeriod.Month);

    /// <summary>
    /// Builds the query string of a period's view, leaving the month out, so the page's own address stays plain.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> PeriodRouteValues(StatPeriod period)
    {
        Dictionary<string, string> values = [];
        ListQuery.AddUnlessDefault(values, PeriodKey, ListQuery.Name(period), ListQuery.Name(StatPeriod.Month));
        return values;
    }

    /// <summary>
    /// Says in words how a figure changed from the period before, such as "Up 3 on last month".
    /// </summary>
    /// <param name="sample">The figure.</param>
    /// <param name="period">The period it sums up.</param>
    /// <returns>The change, in words.</returns>
    public static string ChangeOf(StatSample sample, StatPeriod period)
    {
        ArgumentNullException.ThrowIfNull(sample);
        string before = "last " + ListQuery.Name(period);
        int change = sample.Figure - sample.Before;
        if (change == 0)
        {
            return "Same as " + before;
        }

        string amount = Math.Abs(change).ToString("N0", CultureInfo.CurrentCulture);
        return (change > 0 ? "Up " : "Down ") + amount + " on " + before;
    }

    /// <summary>
    /// Names the arrow that goes before a figure's change, or none when it did not change.
    /// </summary>
    /// <param name="sample">The figure.</param>
    /// <returns><c>arrow-up</c>, <c>arrow-down</c> or <see langword="null"/>.</returns>
    public static string? ArrowOf(StatSample sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        if (sample.Figure == sample.Before)
        {
            return null;
        }

        return sample.Figure > sample.Before ? "arrow-up" : "arrow-down";
    }

    /// <summary>
    /// Shows the figures for the period the query string names, or for this month: the card alone when HTMX asked for
    /// it, and the whole page otherwise.
    /// </summary>
    /// <param name="period">The period, as the query string names it.</param>
    /// <returns>The card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = PeriodKey)] string? period)
    {
        this.Period = ListQuery.ParseOrDefault(period, StatPeriod.Month);
        this.Figures = StatSamples.For(this.Period);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(FiguresPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Marks the segment of the period shown as the current page.
    /// </summary>
    /// <param name="period">The segment's period.</param>
    /// <returns><c>page</c> for the period shown, and <see langword="null"/> otherwise.</returns>
    public string? AriaCurrent(StatPeriod period)
    {
        return period == this.Period ? "page" : null;
    }
}
