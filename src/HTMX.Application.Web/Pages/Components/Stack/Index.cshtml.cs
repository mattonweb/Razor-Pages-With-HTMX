namespace HTMX.Application.Web.Pages.Components.Stack;

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Stack page, at /components/stack: tips about this application read one at a time, the tip shown on top of a
/// stack drawn by <see cref="StackTagHelper"/>, which sits beside this page, so that the component is one folder,
/// with the edges of the tips still to come under it. The tip shown is in the query string, so each is a view with its
/// own address.
/// </summary>
/// <remarks>
/// Previous and Next ask for the page at another tip. HTMX asks for the stack alone, replaces it and pushes the
/// address; the keyboard stays on the link pressed, which keeps its id, unless the link has gone. Without HTMX the
/// links load the whole page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the tip shown, counted from 1.
    /// </summary>
    public const string TipKey = "tip";

    /// <summary>
    /// The partial view that draws the stack, alone in answer to HTMX or within the page.
    /// </summary>
    public const string TipsPartial = "_Tips";

    /// <summary>
    /// The id of the link to the next tip.
    /// </summary>
    public const string NextId = "tip-next";

    /// <summary>
    /// The id of the link back to the first tip, on the last.
    /// </summary>
    public const string AgainId = "tip-again";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the stack alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the number of the tip shown, from 1 to the number of tips.
    /// </summary>
    public int Number { get; private set; } = 1;

    /// <summary>
    /// Gets the tip shown.
    /// </summary>
    public StackTip Tip => StackTips.All[this.Number - 1];

    /// <summary>
    /// Gets how many tips come after the one shown.
    /// </summary>
    public int Waiting => StackTips.All.Count - this.Number;

    /// <summary>
    /// Gets where the user is, such as "Tip 2 of 5".
    /// </summary>
    public string Place => string.Format(
        CultureInfo.CurrentCulture, "Tip {0} of {1}", this.Number, StackTips.All.Count);

    /// <summary>
    /// Gets the id of the link that takes the keyboard when HTMX swaps the stack in, or <see langword="null"/> when
    /// the link pressed is still there: on the first tip, reached by Previous or Start again, which have gone, Next;
    /// on the last, reached by Next, which has gone, Start again.
    /// </summary>
    public string? FocusedId { get; private set; }

    /// <summary>
    /// Builds the query string of the view at a tip.
    /// </summary>
    /// <param name="number">The tip's number.</param>
    /// <returns>The query string's values: none for the first tip.</returns>
    public static Dictionary<string, string> TipRouteValues(int number)
    {
        if (number <= 1)
        {
            return [];
        }

        return new Dictionary<string, string> { [TipKey] = number.ToString(CultureInfo.InvariantCulture) };
    }

    /// <summary>
    /// Shows a tip on top of the stack: the stack alone when HTMX asked for it, and the whole page otherwise.
    /// </summary>
    /// <param name="tip">The tip's number, counted from 1; one out of range is the nearest there is.</param>
    /// <returns>The stack for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = TipKey)] int? tip)
    {
        this.Number = Math.Clamp(tip ?? 1, 1, StackTips.All.Count);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.FocusedId = this.NextFocus();
            return this.Partial(TipsPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Picks the link that takes the keyboard once the stack is swapped in, when the one pressed has gone.
    /// </summary>
    /// <returns>The link's id, or <see langword="null"/> when the one pressed is still there.</returns>
    private string? NextFocus()
    {
        if (this.Number == 1)
        {
            return NextId;
        }

        return this.Waiting == 0 ? AgainId : null;
    }
}
