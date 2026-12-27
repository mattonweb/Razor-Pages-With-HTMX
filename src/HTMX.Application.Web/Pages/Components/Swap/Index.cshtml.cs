namespace HTMX.Application.Web.Pages.Components.Swap;

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Swap page, at /components/swap: invented sessions at an invented workshop, each with a star button drawn by
/// <see cref="SwapTagHelper"/>, which sits beside this page, so that the component is one folder. The stars are kept
/// in <see cref="SwapSessions"/>, one list for everyone who opens the page.
/// </summary>
/// <remarks>
/// A star button posts the state it turns the session to. HTMX gets the button's form back in that state and morphs
/// it into the page, so the button is kept, with the keyboard on it, and its icons turn; without HTMX the post
/// redirects to the page, at the session.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws a session's star button in its form, within the page or alone in answer to HTMX.
    /// </summary>
    public const string StarPartial = "_Star";

    /// <summary>
    /// The example that follows the workshop, within the page or alone in answer to HTMX.
    /// </summary>
    public const string WordsExample = "_WordsExample";

    /// <summary>
    /// The handler the example's button posts to.
    /// </summary>
    public const string FollowHandler = "Follow";

    // The id of the example's button, which a post without HTMX comes back to.
    private const string FollowId = "follow-workshop";

    // The board the stars are kept on.
    private readonly SwapSessions _sessions;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="sessions">The board the stars are kept on.</param>
    public IndexModel(SwapSessions sessions)
    {
        ArgumentNullException.ThrowIfNull(sessions);
        this._sessions = sessions;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the sessions, in order.
    /// </summary>
    public IReadOnlyList<SwapSession> Sessions { get; private set; } = [];

    /// <summary>
    /// Gets a value indicating whether the workshop is followed.
    /// </summary>
    public bool Following => this._sessions.Following;

    /// <summary>
    /// Names a session's star button, which keeps its id in every answer, so that a morph keeps it.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <returns>The button's id, such as <c>star-10001</c>.</returns>
    public static string StarId(SwapSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return "star-" + session.Id.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Shows every session with its star.
    /// </summary>
    public void OnGet()
    {
        this.Sessions = this._sessions.All();
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Stars a session, or takes its star away: HTMX gets the button's form in its new state, and the browser on its
    /// own is sent back to the page, at the session.
    /// </summary>
    /// <param name="session">The session's number.</param>
    /// <param name="starred">Whether the session is to be starred.</param>
    /// <returns>The form for HTMX; a redirect otherwise; not found for a session there is not.</returns>
    public IActionResult OnPost(int session, bool starred)
    {
        SwapSession? starredSession = this._sessions.Star(session, starred);
        if (starredSession is null)
        {
            return this.NotFound();
        }

        if (!HtmxHeaders.IsHtmxRequest(this.Request))
        {
            return this.RedirectToPage(null, null, null, StarId(starredSession));
        }

        return this.Partial(StarPartial, starredSession);
    }

    /// <summary>
    /// Follows the workshop, or stops: HTMX gets the button's form in its new state, and the browser on its own is sent
    /// back to the page, at the button.
    /// </summary>
    /// <param name="following">Whether the workshop is to be followed.</param>
    /// <returns>The form for HTMX; a redirect otherwise.</returns>
    public IActionResult OnPostFollow(bool following)
    {
        this._sessions.Follow(following);
        if (!HtmxHeaders.IsHtmxRequest(this.Request))
        {
            return this.RedirectToPage(null, null, null, FollowId);
        }

        return this.Partial(WordsExample, this);
    }
}
