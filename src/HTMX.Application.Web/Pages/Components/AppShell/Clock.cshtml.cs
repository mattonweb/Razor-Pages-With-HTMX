namespace HTMX.Application.Web.Pages.Components.AppShell;

using System;
using System.Globalization;
using System.Security.Claims;
using HTMX.Application.Web.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The visitor's clock, at /components/app-shell/clock: the server's time, which only a signed-in visitor may see. The
/// App shell page asks for it with HTMX and draws it in its HTMX section; without HTMX it is a page of its own.
/// </summary>
/// <remarks>
/// The visitor's sign-in is a cookie scheme of its own (<see cref="VisitorSignIn"/>), which lasts thirty seconds. With
/// none, or once it has expired, a request meets the sign-in's challenge before the handler runs: the browser on its
/// own is redirected to the sign-in page, and HTMX is asked to load it with a reload (<see cref="HtmxCookieEvents"/>),
/// rather than getting it, shell and all, as the clock's answer.
/// </remarks>
[Authorize(AuthenticationSchemes = VisitorSignIn.SchemeName)]
public sealed class ClockModel : PageModel
{
    // The clock, which the pages draw and HTMX gets alone.
    private const string ClockPartial = "_Clock";

    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClockModel"/> class.
    /// </summary>
    /// <param name="clock">The server's clock.</param>
    public ClockModel(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
    }

    /// <summary>
    /// Gets the server's time and when the visitor's sign-in ends.
    /// </summary>
    public ClockReading Reading { get; private set; } = new ClockReading();

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the whole page, as after a
    /// sign-in, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the clock: alone when HTMX asks for part of the page, and on its own page otherwise.
    /// </summary>
    /// <returns>The clock or the page.</returns>
    public IActionResult OnGet()
    {
        this.Reading = new ClockReading { Now = this._clock.GetLocalNow(), Ends = this.SignInEnds() };

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(ClockPartial, this.Reading);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Reads when the visitor's sign-in ends from the claim the sign-in wrote.
    /// </summary>
    /// <returns>The time, in the server's time zone, or <see langword="null"/>.</returns>
    private DateTimeOffset? SignInEnds()
    {
        string? claim = this.User.FindFirstValue(VisitorSignIn.EndsClaim);
        CultureInfo invariant = CultureInfo.InvariantCulture;
        if (!DateTimeOffset.TryParse(claim, invariant, DateTimeStyles.RoundtripKind, out DateTimeOffset ends))
        {
            return null;
        }

        return TimeZoneInfo.ConvertTime(ends, this._clock.LocalTimeZone);
    }
}
