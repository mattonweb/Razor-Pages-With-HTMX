namespace HTMX.Application.Web.Pages.Components.Dialog;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Dialog page, at /components/dialog: a dialog, a confirm dialog in each of its tones and a preview dialog, each
/// drawn by <see cref="DialogTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets what the preview dialog shows: the fields of an invented contact, Pat Example, that rolling back from
    /// version 3 to version 2 would change, and only those.
    /// </summary>
    public Diff RollBack { get; } = new Diff
    {
        Caption = "What rolling back to version 2 changes",
        BeforeHeading = "Now (v3)",
        AfterHeading = "After the roll-back",
        Changes =
        [
            new FieldChange { Field = "Email", Before = "pat.example@example.org", After = "pat@example.com" },
            new FieldChange { Field = "Phone", Before = "555-0142", After = null },
        ],
    };

    /// <summary>
    /// Shows the page.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
