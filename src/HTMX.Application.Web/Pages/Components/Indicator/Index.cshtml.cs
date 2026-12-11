namespace HTMX.Application.Web.Pages.Components.Indicator;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Indicator page, at /components/indicator: an inbox of invented notices whose icon carries a badge counting the
/// notices shown, drawn by <see cref="IndicatorTagHelper"/>, which sits beside this page, so that the component is one
/// folder, with a link on each notice that hides it. The notices hidden are in the query string, so each is a view
/// with its own address, and the count is redrawn with the card.
/// </summary>
/// <remarks>
/// A Hide link asks for the page with its notice added to those hidden. HTMX asks for the card alone, replaces it and
/// pushes the address, and the keyboard goes on to the next notice's Hide link; without HTMX the link loads the whole
/// page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the notices hidden, by their numbers, in the order they were hidden.
    /// </summary>
    public const string HiddenKey = "hidden";

    /// <summary>
    /// The partial view that draws the inbox's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string NoticesPartial = "_Notices";

    /// <summary>
    /// The id of the link that shows every notice again.
    /// </summary>
    public const string ShowAllId = "show-all";

    // The most a badge counts before it says 99+.
    private const int MostCounted = 99;

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the numbers of the notices hidden, in the order they were hidden.
    /// </summary>
    public IReadOnlyList<int> Hidden { get; private set; } = [];

    /// <summary>
    /// Gets the notices shown, newest first.
    /// </summary>
    public IReadOnlyList<IndicatorNotice> Shown { get; private set; } = IndicatorNotices.All;

    /// <summary>
    /// Gets the id of the link that takes the keyboard when HTMX swaps the card in, or <see langword="null"/> when
    /// nothing should: the link pressed has gone, so the keyboard goes on to the next notice's Hide link, the one
    /// before when it hid the last, and Show all when none is left; after Show all, to the first Hide link.
    /// </summary>
    public string? FocusedId { get; private set; }

    /// <summary>
    /// Gets what the badge says to a screen reader, such as "3 notices".
    /// </summary>
    public string CountText => this.Shown.Count switch
    {
        0 => "no notices",
        1 => "1 notice",
        _ => $"{this.Shown.Count.ToString(CultureInfo.CurrentCulture)} notices",
    };

    /// <summary>
    /// Writes a count as a badge shows it: the number, or 99+ above 99.
    /// </summary>
    /// <param name="count">The count.</param>
    /// <returns>The badge's figures.</returns>
    public static string BadgeOf(int count)
    {
        return count > MostCounted
            ? MostCounted.ToString(CultureInfo.CurrentCulture) + "+"
            : count.ToString(CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Names the Hide link of a notice.
    /// </summary>
    /// <param name="notice">The notice.</param>
    /// <returns>The link's id, such as <c>hide-10001</c>.</returns>
    public static string HideId(IndicatorNotice notice)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return "hide-" + notice.Id.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Builds the query string of the view with one more notice hidden, after those already hidden.
    /// </summary>
    /// <param name="notice">The notice to hide.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> HideRouteValues(IndicatorNotice notice)
    {
        ArgumentNullException.ThrowIfNull(notice);
        IEnumerable<int> hidden = this.Hidden.Append(notice.Id);
        return new Dictionary<string, string>
        {
            [HiddenKey] = string.Join(",", hidden.Select(static id => id.ToString(CultureInfo.InvariantCulture))),
        };
    }

    /// <summary>
    /// Shows the inbox without the notices the query string hides: the card alone when HTMX asked for it, and the
    /// whole page otherwise.
    /// </summary>
    /// <param name="hidden">The numbers of the notices hidden, separated by commas.</param>
    /// <returns>The card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = HiddenKey)] string? hidden)
    {
        this.Hidden = KnownIds(hidden);
        this.Shown = [.. IndicatorNotices.All.Where(notice => !this.Hidden.Contains(notice.Id))];

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.FocusedId = this.NextFocus();
            return this.Partial(NoticesPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Reads the numbers of the notices hidden, keeping only those of notices there are, each once, in their order.
    /// </summary>
    /// <param name="hidden">The numbers, separated by commas, or <see langword="null"/>.</param>
    /// <returns>The numbers.</returns>
    private static IReadOnlyList<int> KnownIds(string? hidden)
    {
        IEnumerable<string> words = (hidden ?? string.Empty).Split(',', StringSplitOptions.TrimEntries);
        HashSet<int> known = [.. IndicatorNotices.All.Select(static notice => notice.Id)];
        return [.. words
            .Select(static word => int.TryParse(word, CultureInfo.InvariantCulture, out int id) ? id : 0)
            .Where(known.Contains)
            .Distinct()];
    }

    /// <summary>
    /// Picks the link that takes the keyboard once the card is swapped in.
    /// </summary>
    /// <returns>The link's id.</returns>
    private string NextFocus()
    {
        if (this.Shown.Count == 0)
        {
            return ShowAllId;
        }

        if (this.Hidden.Count == 0)
        {
            return HideId(this.Shown[0]);
        }

        int last = this.Hidden[^1];
        IndicatorNotice? next = this.Shown.FirstOrDefault(notice => notice.Id > last)
            ?? this.Shown.LastOrDefault(notice => notice.Id < last);
        return HideId(next ?? this.Shown[0]);
    }
}
