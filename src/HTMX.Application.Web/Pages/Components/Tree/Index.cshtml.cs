namespace HTMX.Application.Web.Pages.Components.Tree;

using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Tree view page, at /components/tree: things inside things, each branch opened where it stands, drawn by
/// <see cref="TreeTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// A branch is a <c>&lt;details&gt;</c>, so the browser opens it. The second sample's folders ask for what is in them
/// the first time they open; without HTMX a link in each loads the page with that folder open, whose ids are in the
/// address. The third shares nothing: it says what was checked.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws one level of the folders.
    /// </summary>
    public const string LevelPartial = "_LoadExample";

    /// <summary>
    /// The partial view that says what was checked.
    /// </summary>
    public const string SharedPartial = "_Shared";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the first level of the folders that load as they open.
    /// </summary>
    public TreeLevel Folders { get; private set; } = new TreeLevel { Nodes = TreeFiles.All };

    /// <summary>
    /// Gets the ids of the files checked.
    /// </summary>
    public IReadOnlyList<long> Shared { get; private set; } = [10004];

    /// <summary>
    /// Gets a value indicating whether the files checked were sent, so that the page says how many there are.
    /// </summary>
    public bool IsShared { get; private set; }

    /// <summary>
    /// Shows the page, with the folders open that the address names.
    /// </summary>
    /// <param name="open">The ids of the folders to draw open.</param>
    public void OnGet(long[]? open)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Folders = new TreeLevel
        {
            Nodes = TreeFiles.All,
            Label = "Files that load as folders open",
            Open = open ?? [],
        };
    }

    /// <summary>
    /// Answers a folder that opened for the first time with what is in it.
    /// </summary>
    /// <param name="id">The folder's id.</param>
    /// <returns>The level inside it, or 404 when no folder has the id.</returns>
    public IActionResult OnGetFolder(long id)
    {
        return TreeFiles.FindFolder(id) is TreeNode folder
            ? this.Partial(LevelPartial, new TreeLevel { Nodes = folder.Children })
            : this.NotFound();
    }

    /// <summary>
    /// Says which files were checked, and shares nothing.
    /// </summary>
    /// <param name="file">The ids of the files checked. One no file has is left out.</param>
    /// <returns>The line that says it, for HTMX, or the page.</returns>
    public IActionResult OnGetShare(long[]? file)
    {
        HtmxHeaders.VaryByRequestType(this.Response);
        this.IsShared = true;
        this.Shared =
        [
            .. TreeFiles.Every
                .Where(static node => node.Children.Count == 0)
                .Select(static node => node.Id)
                .Intersect(file ?? []),
        ];
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(SharedPartial, this);
        }

        this.OnGet(null);
        return this.Page();
    }
}
