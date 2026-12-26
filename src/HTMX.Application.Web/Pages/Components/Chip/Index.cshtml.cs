namespace HTMX.Application.Web.Pages.Components.Chip;

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Chip page, at /components/chip: each design and option of the chip as an example with its code, drawn by
/// <see cref="ChipTagHelper"/>, which sits beside this page, so that the component is one folder. One example is a row
/// of filters, each a chip whose Remove lifts it, with the filters lifted kept in the address.
/// </summary>
public sealed class IndexModel : PageModel
{
    // What the address gives a filter that was lifted, as in ?lead=any.
    private const string Any = "any";

    // The filters, which the page draws as an example and a Remove gets alone.
    private const string FiltersPartial = "_RemoveExample";

    // Every filter there is, in the order they are drawn.
    private static readonly ChipFilter[] All =
    [
        new ChipFilter { Key = "status", Name = "Status", Value = "Active" },
        new ChipFilter { Key = "lead", Name = "Lead", Value = "Pat Example" },
        new ChipFilter { Key = "updated", Name = "Updated", Value = "This year" },
    ];

    // The filter whose Remove takes the focus, or null.
    private ChipFilter? _focused;

    /// <summary>
    /// Gets the filters still on, in order.
    /// </summary>
    public IReadOnlyList<ChipFilter> Filters { get; private set; } = All;

    /// <summary>
    /// Gets a value indicating whether a filter was lifted, so that the row offers to put them back.
    /// </summary>
    public bool AnyRemoved => this.Filters.Count < All.Length;

    /// <summary>
    /// Gets a value indicating whether the link that puts the filters back takes the focus: when HTMX has just lifted
    /// the last of them, whose Remove had it.
    /// </summary>
    public bool RestoreFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gives the id of a filter's Remove, by which the page knows which one was pressed.
    /// </summary>
    /// <param name="filter">The filter.</param>
    /// <returns>The id.</returns>
    public static string IdOf(ChipFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return "remove-" + filter.Key;
    }

    /// <summary>
    /// Shows the page with the filters its address leaves on, or, when HTMX asks for them alone, those.
    /// </summary>
    /// <returns>The page or the filters.</returns>
    public IActionResult OnGet()
    {
        this.Filters = [.. All.Where(filter => this.Request.Query[filter.Key] != Any)];

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this._focused = this.NextToFocus();
            this.RestoreFocused = this._focused is null;
            return this.Partial(FiltersPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Gives the address's values with one more filter lifted.
    /// </summary>
    /// <param name="filter">The filter to lift.</param>
    /// <returns>The values: each filter lifted, that one included.</returns>
    public IDictionary<string, string> RouteValuesWithout(ChipFilter filter)
    {
        return All
            .Where(other => other == filter || !this.Filters.Contains(other))
            .ToDictionary(static other => other.Key, static _ => Any, StringComparer.Ordinal);
    }

    /// <summary>
    /// Says whether a filter's Remove takes the focus: the one after the Remove that HTMX has just answered.
    /// </summary>
    /// <param name="filter">The filter.</param>
    /// <returns>Whether it does.</returns>
    public bool IsFocused(ChipFilter filter)
    {
        return filter == this._focused;
    }

    /// <summary>
    /// Finds the filter whose Remove takes the focus once HTMX has the answer, since the one pressed is gone: the next
    /// filter still on, or, after the last, the one before it. When the filters were put back it is the first.
    /// </summary>
    /// <returns>The filter, or <see langword="null"/> when none is on.</returns>
    private ChipFilter? NextToFocus()
    {
        int pressed = Array.FindIndex(All, filter => HtmxHeaders.IsSentBy(this.Request, IdOf(filter)));
        return All.Skip(pressed + 1).FirstOrDefault(this.Filters.Contains) ?? this.Filters.LastOrDefault();
    }
}
