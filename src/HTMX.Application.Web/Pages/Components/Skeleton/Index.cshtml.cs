namespace HTMX.Application.Web.Pages.Components.Skeleton;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Skeleton page, at /components/skeleton: a card whose figures the server draws slowly, so the page shows a
/// skeleton, drawn by <see cref="SkeletonTagHelper"/>, which sits beside this page, so that the component is one
/// folder, until HTMX brings them. The server holds the figures back for <see cref="FiguresDelay"/>, on purpose, so
/// that the skeleton has time to show.
/// </summary>
/// <remarks>
/// The skeleton asks the page's Figures handler, <c>?handler=Figures</c>, as soon as HTMX processes it, and the answer
/// takes its place; the address stays the page's, since the figures are part of the page rather than a view of their
/// own. Without HTMX nothing would ask, so the skeleton holds a link to the same handler, which loads the whole page
/// with the figures drawn.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the figures, alone in answer to HTMX or within the page.
    /// </summary>
    public const string FiguresPartial = "_Figures";

    /// <summary>
    /// How long the server holds the figures back: long enough to see the skeleton fade once or twice.
    /// </summary>
    public static readonly TimeSpan FiguresDelay = TimeSpan.FromSeconds(1.5);

    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="clock">The clock the figures wait by.</param>
    public IndexModel(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the figures alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page draws the figures themselves rather than their skeleton: only when it
    /// answers the Figures handler.
    /// </summary>
    public bool FiguresDrawn { get; private set; }

    /// <summary>
    /// Shows the page at once, with the figures' skeleton in their place.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Answers the figures, after <see cref="FiguresDelay"/>: alone when HTMX asked for them, and within the whole page
    /// otherwise. A request given up while it waits, as when the user leaves the page, stops waiting.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser gave the request up.</param>
    /// <returns>The figures for HTMX; the whole page with the figures drawn otherwise.</returns>
    public async Task<IActionResult> OnGetFiguresAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(FiguresDelay, this._clock, cancellationToken).ConfigureAwait(false);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(FiguresPartial);
        }

        this.FiguresDrawn = true;
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }
}
