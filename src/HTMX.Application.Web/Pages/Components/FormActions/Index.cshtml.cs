namespace HTMX.Application.Web.Pages.Components.FormActions;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Form action bar page, at /components/form-actions: a long form that edits an invented project and ends with the
/// bar drawn by <see cref="FormActionsTagHelper"/>, which sits beside this page, so that the component is one folder.
/// Each of the bar's buttons that sends something, Duplicate and Archive at its left and Save changes at its right
/// end, posts to a handler of its own, with HTMX and without it, and each keeps nothing and says so in a toast.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample form, within the page or within an answer to HTMX.
    /// </summary>
    public const string FormPartial = "_SampleForm";

    /// <summary>
    /// The partial view that answers HTMX: the sample form drawn again as it was, since nothing was kept, and the
    /// toast.
    /// </summary>
    public const string AnswerPartial = "_SampleAnswer";

    /// <summary>
    /// What Save changes says it did.
    /// </summary>
    public const string SavedMessage = "Save changes would save Atlas. Nothing was saved.";

    /// <summary>
    /// What Duplicate says it did.
    /// </summary>
    public const string DuplicatedMessage = "Duplicate would copy Atlas into a new project. Nothing was copied.";

    /// <summary>
    /// What Archive says it did.
    /// </summary>
    public const string ArchivedMessage = "Archive would archive Atlas. Nothing was archived.";

    // The page, as Url.Page names it.
    private const string ThisPage = "/Components/FormActions/Index";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#sample-form";

    /// <summary>
    /// Gets the project the form edits, whose values it always shows, since it keeps nothing.
    /// </summary>
    public FormActionsSample Project { get; } = FormActionsSamples.Atlas;

    /// <summary>
    /// Gets the address Save changes posts the form to.
    /// </summary>
    public string? SaveAddress => this.Url.Page(ThisPage);

    /// <summary>
    /// Gets the address Duplicate posts to.
    /// </summary>
    public string? DuplicateAddress => this.Url.Page(ThisPage, "Duplicate");

    /// <summary>
    /// Gets the address Archive posts to.
    /// </summary>
    public string? ArchiveAddress => this.Url.Page(ThisPage, "Archive");

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what the button that was pressed would have done, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the form, and the toast a button pressed without HTMX left before its redirect.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
    }

    /// <summary>
    /// Answers Save changes, which keeps nothing.
    /// </summary>
    /// <returns>The form and the toast, or the redirect.</returns>
    public IActionResult OnPost()
    {
        return this.Answer(SavedMessage);
    }

    /// <summary>
    /// Answers Duplicate, which copies nothing.
    /// </summary>
    /// <returns>The form and the toast, or the redirect.</returns>
    public IActionResult OnPostDuplicate()
    {
        return this.Answer(DuplicatedMessage);
    }

    /// <summary>
    /// Answers Archive, which archives nothing.
    /// </summary>
    /// <returns>The form and the toast, or the redirect.</returns>
    public IActionResult OnPostArchive()
    {
        return this.Answer(ArchivedMessage);
    }

    /// <summary>
    /// Answers a button with a toast: with HTMX, the form drawn again as it was and the toast; without it, a redirect
    /// back to the page, which shows the toast, so that refreshing the page does not post again.
    /// </summary>
    /// <param name="message">What the toast says.</param>
    /// <returns>The form and the toast, or the redirect.</returns>
    private IActionResult Answer(string message)
    {
        Toast toast = new Toast { Message = message };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        this.Toast = toast;
        return this.Partial(AnswerPartial, this);
    }
}
