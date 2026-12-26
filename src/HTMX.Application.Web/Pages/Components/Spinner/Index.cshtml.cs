namespace HTMX.Application.Web.Pages.Components.Spinner;

using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Spinner page, at /components/spinner: each size of the spinner as an example with its code, drawn by
/// <see cref="SpinnerTagHelper"/>, which sits beside this page, so that the component is one folder. One example waits
/// for a real answer, which the server holds back for <see cref="AnswerDelay"/>, on purpose, so that the spinner shows.
/// </summary>
/// <remarks>
/// Check the server answers with the whole page, HTMX or not: HTMX takes the one line it needs out of it
/// (<c>hx-select</c>), so the handler has one answer.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// How long the server holds back its answer to Check the server.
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
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the time the server answered a check, such as 17:42:05, or <see langword="null"/> when none was asked for.
    /// </summary>
    public string? CheckedAt { get; private set; }

    /// <summary>
    /// Shows the page.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Shows the page with the time the server answered, after <see cref="AnswerDelay"/>. A request given up while it
    /// waits stops waiting.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser gave the request up.</param>
    /// <returns>A task that completes when the page's model is ready.</returns>
    public async Task OnGetCheckAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(AnswerDelay, this._clock, cancellationToken).ConfigureAwait(false);
        this.CheckedAt = this._clock.GetUtcNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
