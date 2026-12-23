namespace HTMX.Application.Web.Pages.Components.AppShell;

using System;
using HTMX.Application.Web.Authentication;
using HTMX.Application.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Visitors' room, at /components/app-shell/room: the server's time, for a visitor with a pass alone. The App shell
/// page asks for it with HTMX and draws it in its HTMX section; without HTMX it is a page of its own.
/// </summary>
/// <remarks>
/// The page asks for <see cref="VisitorPassPolicy"/>, which names the visitor's sign-in, so a refusal comes before the
/// handler runs. A visitor with no pass meets the sign-in's forbid: the browser on its own is redirected to the
/// access-denied page, and HTMX is asked to load it with a reload (<see cref="HtmxCookieEvents"/>), rather than getting
/// it, shell and all, as the room's answer. With no visitor at all, the same goes for the sign-in page.
/// </remarks>
[Authorize(Policy = VisitorPassPolicy.Name)]
public sealed class RoomModel : PageModel
{
    // The room, which the pages draw and HTMX gets alone.
    private const string RoomPartial = "_Room";

    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="RoomModel"/> class.
    /// </summary>
    /// <param name="clock">The server's clock.</param>
    public RoomModel(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
    }

    /// <summary>
    /// Gets the server's time, in its own time zone.
    /// </summary>
    public DateTimeOffset Now { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the whole page, as after a
    /// sign-in, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the room: alone when HTMX asks for part of the page, and on its own page otherwise.
    /// </summary>
    /// <returns>The room or the page.</returns>
    public IActionResult OnGet()
    {
        this.Now = this._clock.GetLocalNow();

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(RoomPartial, this.Now);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }
}
