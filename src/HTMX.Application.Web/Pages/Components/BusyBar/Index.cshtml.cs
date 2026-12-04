namespace HTMX.Application.Web.Pages.Components.BusyBar;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Busy bar page, at /components/busy-bar: a card whose busy bar, drawn by <see cref="BusyBarTagHelper"/>, which
/// sits beside this page, so that the component is one folder, runs while the card waits for an answer. The server
/// holds each answer back for <see cref="AnswerDelay"/>, on purpose, so that the bar has time to show.
/// </summary>
/// <remarks>
/// The card's Ask again link asks the page's Answer handler, <c>?handler=answer</c>, and HTMX asks for the card alone
/// and leaves the address as it is, since an answer is not a view of its own. Without HTMX the link loads the page,
/// once its answer is ready.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleAnswerPartial = "_SampleAnswer";

    /// <summary>
    /// How long the server holds an answer to Ask again back: long enough for the bar's segment to cross the card
    /// about twice.
    /// </summary>
    public static readonly TimeSpan AnswerDelay = TimeSpan.FromSeconds(2);

    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="clock">The clock the answer waits by and that says when it was given.</param>
    public IndexModel(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the sample card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets when the server answered: when it drew the page, or when it ended its wait for Ask again.
    /// </summary>
    public DateTimeOffset AnsweredAt { get; private set; }

    /// <summary>
    /// Shows the page, answered at once.
    /// </summary>
    public void OnGet()
    {
        this.AnsweredAt = this._clock.GetUtcNow();
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Answers Ask again, after <see cref="AnswerDelay"/>: with the sample card alone when HTMX asked for it, and with
    /// the whole page otherwise. A request given up while it waits, as when Ask again is pressed again, stops waiting.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser gave the request up.</param>
    /// <returns>The sample card for HTMX; the whole page otherwise.</returns>
    public async Task<IActionResult> OnGetAnswerAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(AnswerDelay, this._clock, cancellationToken).ConfigureAwait(false);
        this.AnsweredAt = this._clock.GetUtcNow();

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(SampleAnswerPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }
}
