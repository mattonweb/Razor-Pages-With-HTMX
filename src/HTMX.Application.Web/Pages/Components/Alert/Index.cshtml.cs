namespace HTMX.Application.Web.Pages.Components.Alert;

using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Alert page, at /components/alert: the alert in each of its tones, each drawn by <see cref="AlertTagHelper"/>,
/// which sits beside this page, so that the component is one folder. Its HTMX section ends with an alert that says how
/// many notices are new, over the notices, each of which marks itself seen as it scrolls into view.
/// </summary>
/// <remarks>
/// A notice that comes into view is a request nobody sent with a form: HTMX sends it, by the <c>revealed</c> trigger,
/// from an element with no form around it, so no form brings the antiforgery token. The list sends it in a header
/// instead, through an inherited <c>hx-headers</c>. Without HTMX nothing marks itself seen, and the alert's Mark all as
/// seen, a form, does it.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The id of the notices' section, which the alert's buttons replace, and where the redirect after one pressed
    /// without HTMX lands, since the section ends a long page.
    /// </summary>
    public const string NoticesFragment = "notices";

    // The notices' section, which the page draws and the alert's buttons get alone.
    private const string NoticesPartial = "_NoticesSample";

    private readonly NoticeBoard _board;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="board">The notices, which the sample shows and marks.</param>
    public IndexModel(NoticeBoard board)
    {
        ArgumentNullException.ThrowIfNull(board);
        this._board = board;
    }

    /// <summary>
    /// Gets the notices the sample shows, in order.
    /// </summary>
    public Notice[] Notices { get; private set; } = [];

    /// <summary>
    /// Gets how many of the notices shown are new, which the alert says.
    /// </summary>
    public int NewNotices => Array.FindAll(this.Notices, static notice => !notice.Seen).Length;

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the page.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Notices = this._board.All();
    }

    /// <summary>
    /// Marks one notice seen, as HTMX asks when the notice comes into view. The answer has nothing to draw: the notice
    /// keeps its New chip, and the alert its count, until they are drawn again, so that nothing changes while it is
    /// being read.
    /// </summary>
    /// <param name="notice">The notice's number, which its request names in its address.</param>
    /// <returns>204 No Content, or 404 for a notice the board does not have.</returns>
    public IActionResult OnPostSeen(long notice)
    {
        return this._board.MarkSeen(notice) ? this.StatusCode(StatusCodes.Status204NoContent) : this.NotFound();
    }

    /// <summary>
    /// Marks every notice seen.
    /// </summary>
    /// <returns>The notices' section for HTMX, or the redirect back to the page.</returns>
    public IActionResult OnPostAllSeen()
    {
        this._board.MarkAll(seen: true);
        return this.Redraw();
    }

    /// <summary>
    /// Marks every notice new again, so the sample can be tried once more.
    /// </summary>
    /// <returns>The notices' section for HTMX, or the redirect back to the page.</returns>
    public IActionResult OnPostAllNew()
    {
        this._board.MarkAll(seen: false);
        return this.Redraw();
    }

    /// <summary>
    /// Draws the notices again after a button: their section alone for HTMX, and, without it, a redirect back to the
    /// page, at that section, so that a refresh does not post again.
    /// </summary>
    /// <returns>The section or the redirect.</returns>
    private IActionResult Redraw()
    {
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.RedirectToPage(
                pageName: null,
                pageHandler: null,
                routeValues: null,
                fragment: NoticesFragment);
        }

        this.Notices = this._board.All();
        return this.Partial(NoticesPartial, this);
    }
}
