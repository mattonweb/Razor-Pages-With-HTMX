namespace HTMX.Application.Web.Pages.Components.AppShell;

using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The App shell page, at /components/app-shell: the frame around every page, this one included, which is its sample,
/// drawn in the layout by <see cref="AppShellTagHelper"/>, which sits beside this page, so that the component is one
/// folder. Its HTMX section ends with a clock only a signed-in visitor may read, which <see cref="ClockModel"/>
/// answers, and a room only a visitor with a pass may enter, which <see cref="RoomModel"/> answers.
/// </summary>
/// <remarks>
/// What a header may hold beside the application's own is shown in three examples: a search, the notices, which are the
/// Alert page's, and a user menu, whose Sign out signs nobody out, since the demo has no sign-in.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The id of the header with the notices, which marking them replaces, and where the redirect after that without
    /// HTMX lands.
    /// </summary>
    public const string NoticesFragment = "header-notices-example";

    // The examples the buttons in them get alone, and the user menu's with its toast.
    private const string NoticesPartial = "_NoticesExample";
    private const string SignedOutPartial = "_SignedOut";

    // How many notices the popover lists.
    private const int NoticesListed = 4;

    // The element a toast's Undo would replace; the sample's toast has none.
    private const string UserTarget = "#header-user-example";

    private readonly NoticeBoard _board;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="board">The notices, which the sample header shows and marks.</param>
    public IndexModel(NoticeBoard board)
    {
        ArgumentNullException.ThrowIfNull(board);
        this._board = board;
    }

    /// <summary>
    /// Gets the first few notices, which the sample header's popover lists.
    /// </summary>
    public Notice[] Notices { get; private set; } = [];

    /// <summary>
    /// Gets how many notices are new, listed or not, which the sample header's button counts.
    /// </summary>
    public int NewNotices { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the user menu's button takes the focus: when Sign out has just put a new one in
    /// its place.
    /// </summary>
    public bool UserFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says the sample signs nobody out, if it was just asked to.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the page, and the toast a Sign out without HTMX left.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, UserTarget);
        this.ReadNotices();
    }

    /// <summary>
    /// Marks every notice seen, or new again so that the sample can be tried once more.
    /// </summary>
    /// <param name="seen">Whether they are seen.</param>
    /// <returns>The header with the notices for HTMX, or the redirect back to it.</returns>
    public IActionResult OnPostNotices(bool seen)
    {
        this._board.MarkAll(seen);
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.RedirectToPage(
                pageName: null,
                pageHandler: null,
                routeValues: null,
                fragment: NoticesFragment);
        }

        this.ReadNotices();
        return this.Partial(NoticesPartial, this);
    }

    /// <summary>
    /// Answers the sample's Sign out, which signs nobody out: the demo signs every request in as Demo User.
    /// </summary>
    /// <returns>The header with the user menu and a toast for HTMX, or the redirect back to the page.</returns>
    public IActionResult OnPostSignOut()
    {
        Toast toast = new Toast { Message = "The demo has no sign-in, so Demo User stays signed in." };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        this.UserFocused = true;
        this.Toast = toast;
        return this.Partial(SignedOutPartial, this);
    }

    /// <summary>
    /// Reads the notices the sample header shows.
    /// </summary>
    private void ReadNotices()
    {
        Notice[] all = this._board.All();
        this.Notices = [.. all.Take(NoticesListed)];
        this.NewNotices = all.Count(static notice => !notice.Seen);
    }
}
