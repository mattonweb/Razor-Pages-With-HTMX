namespace HTMX.Application.Web.Pages.Components.Fab;

using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Floating action button page, at /components/fab: an invented project, Atlas, with a floating action button
/// whose speed dial adds a note, logs time or asks for a review, drawn by <see cref="FabTagHelper"/>, which sits beside
/// this page, so that the component is one folder. Each action keeps nothing and says so in a toast.
/// </summary>
/// <remarks>
/// The dial is a popover, which the button opens and Escape or a click outside closes, with no script. An action
/// posts the dial's form, the action's name and value with it. HTMX gets the button drawn again, closed and holding
/// the keyboard, and the toast; without HTMX the browser is redirected back to the page, which shows the toast with the
/// keyboard on the button.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the button and its dial.
    /// </summary>
    public const string FabPartial = "_Fab";

    /// <summary>
    /// The partial view that answers HTMX: the button drawn again, and the toast.
    /// </summary>
    public const string AnswerPartial = "_FabAnswer";

    /// <summary>
    /// The form's name for the action pressed.
    /// </summary>
    public const string ActionKey = "quick";

    // The page, as Url.Page names it.
    private const string ThisPage = "/Components/Fab/Index";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FabTarget = "#fab";

    /// <summary>
    /// Gets the address the dial's actions post to.
    /// </summary>
    public string? ActAddress => this.Url.Page(ThisPage, "Act");

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the button takes the focus: after an action, so that the keyboard is back where
    /// it was before the dial opened.
    /// </summary>
    public bool FabFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what an action would have done, or <see langword="null"/> when there is none.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Says what an action would do, and that nothing was kept.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <returns>The toast's message.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The action is not one the dial has.</exception>
    public static string MessageFor(QuickAction action)
    {
        return action switch
        {
            QuickAction.Note =>
                "Add a note would add a note to Atlas. Nothing was added.",
            QuickAction.Time =>
                "Log time would log time against Atlas. Nothing was logged.",
            QuickAction.Review =>
                "Ask for a review would ask for a review of Atlas. Nothing was asked.",
            _ =>
                throw new ArgumentOutOfRangeException(nameof(action), action, "The dial has no such action."),
        };
    }

    /// <summary>
    /// Shows the page, with the toast an action left when it was pressed without HTMX, and the keyboard on the button
    /// then.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FabTarget);
        this.FabFocused = this.Toast is not null;
    }

    /// <summary>
    /// Answers an action from the dial, which keeps nothing: HTMX gets the button drawn again with the toast, and a
    /// browser without HTMX is redirected back to the page, which shows it.
    /// </summary>
    /// <param name="quick">The action pressed, or <see langword="null"/> when the form named none it knows.</param>
    /// <returns>
    /// The button and the toast for HTMX; a redirect to the page otherwise; 400 for no action the dial has.
    /// </returns>
    public IActionResult OnPostAct([FromForm(Name = ActionKey)] QuickAction? quick)
    {
        // A number binds to the enum too, so one it does not name is refused as well.
        if (quick is not QuickAction action || !Enum.IsDefined(action))
        {
            return this.BadRequest();
        }

        Toast toast = new Toast { Message = MessageFor(action) };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        this.Toast = toast;
        this.FabFocused = true;
        return this.Partial(AnswerPartial, this);
    }
}
