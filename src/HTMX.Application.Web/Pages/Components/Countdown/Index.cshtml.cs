namespace HTMX.Application.Web.Pages.Components.Countdown;

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Countdown page, at /components/countdown: a hold on two seats at an invented workshop, which ends a minute
/// after it starts, with the time left drawn by <see cref="CountdownTagHelper"/>, which sits beside this page, so that
/// the component is one folder. The moment the hold ends is in the query string, so the server decides, from its own
/// clock, whether it has passed.
/// </summary>
/// <remarks>
/// Hold seats posts, and the server sets the hold's end. With HTMX the answer is the card, its address pushed; without
/// it the post redirects to the page with the end in its address. The countdown raises <c>countdown-ended</c> at
/// zero, and the card asks the server for itself again, which answers with the hold ended and a toast that says so,
/// or, should the page's clock have run fast, with the time really left.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the moment the hold ends.
    /// </summary>
    public const string UntilKey = "until";

    /// <summary>
    /// The id of the card, which asks for itself again when its countdown ends.
    /// </summary>
    public const string CardId = "hold";

    /// <summary>
    /// The partial view that draws the hold's card, within the page.
    /// </summary>
    public const string CardPartial = "_Hold";

    /// <summary>
    /// The partial view HTMX gets: the card, and the toast when the hold has just ended.
    /// </summary>
    public const string AnswerPartial = "_HoldAnswer";

    /// <summary>
    /// How long a hold lasts.
    /// </summary>
    public static readonly TimeSpan HoldLength = TimeSpan.FromMinutes(1);

    // How the moment the hold ends is written in the address: universal time, to the second.
    private const string UntilFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";

    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="clock">The server's clock, which decides whether the hold has ended.</param>
    public IndexModel(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the card's action takes the focus: when the card is swapped in because the user
    /// pressed something in it, which the swap takes away, and not when the countdown ran out while they were
    /// elsewhere on the page.
    /// </summary>
    public bool ActionFocused { get; private set; }

    /// <summary>
    /// Gets the moment the hold ends, or <see langword="null"/> when no seats are held.
    /// </summary>
    public DateTimeOffset? Until { get; private set; }

    /// <summary>
    /// Gets where the hold stands, by the server's clock.
    /// </summary>
    public CountdownHold Hold { get; private set; }

    /// <summary>
    /// Gets the whole seconds left on the hold, rounded up, so that a running hold has at least one.
    /// </summary>
    public int SecondsLeft { get; private set; }

    /// <summary>
    /// Gets the moment the hold ends in the server's time of day, such as 10:42:00, or an empty string with none.
    /// </summary>
    public string EndsAt => this.Until is DateTimeOffset until
        ? TimeZoneInfo.ConvertTime(until, this._clock.LocalTimeZone).ToString("T", CultureInfo.CurrentCulture)
        : string.Empty;

    /// <summary>
    /// Gets the toast that says the hold has ended, when the card's own request found it so, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Builds the query string of a hold that ends at a moment.
    /// </summary>
    /// <param name="until">The moment.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> UntilRouteValues(DateTimeOffset until)
    {
        return new Dictionary<string, string>
        {
            [UntilKey] = until.UtcDateTime.ToString(UntilFormat, CultureInfo.InvariantCulture),
        };
    }

    /// <summary>
    /// Shows the hold that ends at the moment the query string names, or none: the card alone when HTMX asked for it,
    /// with a toast when the hold has ended, and the whole page otherwise.
    /// </summary>
    /// <param name="until">The moment the hold ends, as the query string names it.</param>
    /// <returns>The card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = UntilKey)] DateTimeOffset? until)
    {
        this.Read(until);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            bool ranOut = HtmxHeaders.IsSentBy(this.Request, CardId);
            this.ActionFocused = !ranOut;
            if (ranOut && this.Hold == CountdownHold.Ended)
            {
                this.Toast = new Toast
                {
                    Message = "The hold on your seats has ended. Nothing was booked.",
                    Tone = ToastTone.Warning,
                };
            }

            return this.Partial(AnswerPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Starts a hold that ends <see cref="HoldLength"/> from now: the card for HTMX, its address pushed, and a redirect
    /// to the page with the hold's end in its address otherwise, so that refreshing the page does not start another.
    /// </summary>
    /// <returns>The card for HTMX; a redirect otherwise.</returns>
    public IActionResult OnPost()
    {
        DateTimeOffset now = this._clock.GetUtcNow();
        DateTimeOffset until = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond)) + HoldLength;
        Dictionary<string, string> values = UntilRouteValues(until);
        if (!HtmxHeaders.IsHtmxRequest(this.Request))
        {
            return this.RedirectToPage(values);
        }

        this.Read(until);
        this.ActionFocused = true;
        string? address = this.Url.Page("/Components/Countdown/Index", values);
        HtmxHeaders.PushAddress(this.Response, address ?? string.Empty);
        return this.Partial(AnswerPartial, this);
    }

    /// <summary>
    /// Sets where the hold stands, by the server's clock.
    /// </summary>
    /// <param name="until">The moment the hold ends, or <see langword="null"/> for none.</param>
    private void Read(DateTimeOffset? until)
    {
        this.Until = until;
        if (until is not DateTimeOffset end)
        {
            this.Hold = CountdownHold.None;
            return;
        }

        TimeSpan left = end - this._clock.GetUtcNow();
        this.SecondsLeft = Math.Max(0, (int)Math.Ceiling(left.TotalSeconds));
        this.Hold = this.SecondsLeft > 0 ? CountdownHold.Running : CountdownHold.Ended;
    }
}
