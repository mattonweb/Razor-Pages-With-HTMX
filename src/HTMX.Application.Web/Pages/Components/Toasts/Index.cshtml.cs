namespace HTMX.Application.Web.Pages.Components.Toasts;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Toast page, at /components/toast: an invented reminder, sent and withdrawn, each answered with a toast drawn by
/// <see cref="ToastTagHelper"/>, which sits beside this page, so that the component is one folder, and a button for a
/// toast in each tone. The reminder's state is in the address, so the sample keeps nothing.
/// </summary>
/// <remarks>
/// HTMX sends Send and the toast's Undo, and swaps in the reminder's card with a toast for the layout's toast region.
/// Without HTMX each posts, and redirects back here, where the toast it left shows.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the reminder's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string ReminderPartial = "_ReminderExample";

    /// <summary>
    /// The partial view a send or a withdrawal answers HTMX with: the card and a toast.
    /// </summary>
    public const string AnswerPartial = "_ReminderAnswer";

    /// <summary>
    /// The message of the toast a sent reminder answers with.
    /// </summary>
    public const string SentMessage = "Reminder sent to the workshop's 12 guests.";

    /// <summary>
    /// The message of the toast a withdrawn reminder answers with.
    /// </summary>
    public const string WithdrawnMessage = "Reminder withdrawn.";

    // What an example's button answers HTMX with: the toast alone, for the layout's region.
    private const string ToastPartial = "_ToastUpdate";

    // The heading of the examples' buttons, where the redirect after one pressed without HTMX lands.
    private const string TonesFragment = "tones-heading";

    // The element the toast's Undo replaces.
    private const string ReminderTarget = "#reminder";

    /// <summary>
    /// Gets a value indicating whether the reminder has been sent.
    /// </summary>
    public bool Sent { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the card's button takes the keyboard: after a send or a withdrawal, when the
    /// button pressed has gone, as the toast's Undo goes once it is pressed and a post without HTMX loads a new page.
    /// </summary>
    public bool SendFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what was done, if something just was.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the reminder, sent or not as the address says, with the toast a post without HTMX left.
    /// </summary>
    /// <param name="sent">Whether the reminder has been sent.</param>
    public void OnGet(bool sent)
    {
        this.Sent = sent;
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, ReminderTarget);
        this.SendFocused = this.Toast?.Message is SentMessage or WithdrawnMessage;
    }

    /// <summary>
    /// Sends the reminder, and answers HTMX with the card and a toast whose Undo withdraws it, or redirects back here
    /// without HTMX.
    /// </summary>
    /// <returns>The card and a toast, or a redirect.</returns>
    public IActionResult OnPostSend()
    {
        Toast toast = new Toast
        {
            Message = SentMessage,
            UndoAction = this.Url.Page("./Index", "Withdraw"),
            UndoTarget = ReminderTarget,
        };
        return this.Answer(sent: true, toast, sendFocused: false);
    }

    /// <summary>
    /// Withdraws the reminder, and answers HTMX with the card and a toast, or redirects back here without HTMX.
    /// </summary>
    /// <returns>The card and a toast, or a redirect.</returns>
    public IActionResult OnPostWithdraw()
    {
        Toast toast = new Toast { Message = WithdrawnMessage };
        return this.Answer(sent: false, toast, sendFocused: true);
    }

    /// <summary>
    /// Shows a toast in the tone an example's button names, with a message such a toast would carry: the toast alone
    /// for HTMX, which leaves the rest of the page as it is, or, without it, on the page after a redirect.
    /// </summary>
    /// <param name="tone">The tone.</param>
    /// <returns>The toast, or a redirect.</returns>
    public IActionResult OnPostShow(ToastTone tone)
    {
        Toast toast = new Toast { Message = MessageFor(tone), Tone = tone };
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(ToastPartial, toast);
        }

        TempDataToasts.Leave(this.TempData, toast);
        return this.RedirectToPage(pageName: null, pageHandler: null, routeValues: null, fragment: TonesFragment);
    }

    /// <summary>
    /// Gives the message of an example's toast.
    /// </summary>
    /// <param name="tone">The toast's tone.</param>
    /// <returns>The message.</returns>
    private static string MessageFor(ToastTone tone)
    {
        return tone switch
        {
            ToastTone.Success =>
                "The report is ready.",
            ToastTone.Warning =>
                "38 of 40 contacts imported. Two had no name.",
            ToastTone.Danger =>
                "The file could not be read. Nothing was imported.",
            _ =>
                "Atlas archived.",
        };
    }

    /// <summary>
    /// Answers a post: with the card and a toast for HTMX, or by leaving the toast and redirecting without it.
    /// </summary>
    /// <param name="sent">Whether the reminder is now sent.</param>
    /// <param name="toast">The toast that says so.</param>
    /// <param name="sendFocused">Whether the card's button takes the keyboard, because the button pressed is
    /// gone.</param>
    /// <returns>The card and a toast, or a redirect.</returns>
    private IActionResult Answer(bool sent, Toast toast, bool sendFocused)
    {
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);

            // The address says true in lower case, as a link would, rather than the True a bool would be written as.
            return this.RedirectToPage(new { sent = sent ? "true" : null });
        }

        this.Sent = sent;
        this.Toast = toast;
        this.SendFocused = sendFocused;
        return this.Partial(AnswerPartial, this);
    }
}
