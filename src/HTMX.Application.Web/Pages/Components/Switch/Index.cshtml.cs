namespace HTMX.Application.Web.Pages.Components.Switch;

using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Switch page, at /components/switch: three invented notification settings, each a switch drawn by
/// <see cref="SwitchTagHelper"/>, which sits beside this page, so that the component is one folder. The form saves as
/// a switch changes, and the sample keeps nothing.
/// </summary>
/// <remarks>
/// HTMX sends the form as a switch changes and swaps the form in again, the switches as set, with a toast that says
/// how many are on. Without HTMX the form's Apply button sends it, and the post redirects back here, the settings and
/// the toast waiting in TempData for one page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the form, alone in answer to HTMX or within the page.
    /// </summary>
    public const string FormPartial = "_Settings";

    /// <summary>
    /// The partial view a saved form answers HTMX with: the form and a toast.
    /// </summary>
    public const string SavedPartial = "_SettingsSaved";

    // Where the settings sent without HTMX wait for the page the post redirects to, one key each.
    private const string EmailTempDataKey = "SwitchEmail";
    private const string WeeklyTempDataKey = "SwitchWeekly";
    private const string MentionsTempDataKey = "SwitchMentions";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#settings-form";

    /// <summary>
    /// Gets or sets the settings.
    /// </summary>
    [BindProperty]
    public SwitchSampleInput Input { get; set; } = new SwitchSampleInput();

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what was saved, if the settings just were.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Says what was saved, as the toast does.
    /// </summary>
    /// <param name="input">The settings saved.</param>
    /// <returns>The message, such as "Saved: 2 of 3 notifications on. Nothing was kept.".</returns>
    public static string SavedMessage(SwitchSampleInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        int on = (input.Email ? 1 : 0) + (input.Weekly ? 1 : 0) + (input.Mentions ? 1 : 0);
        return $"Saved: {on} of 3 notifications on. Nothing was kept.";
    }

    /// <summary>
    /// Shows the form, with the settings and the toast a form sent without HTMX left.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
        if (this.TempData[EmailTempDataKey] is bool email)
        {
            this.Input.Email = email;
        }

        if (this.TempData[WeeklyTempDataKey] is bool weekly)
        {
            this.Input.Weekly = weekly;
        }

        if (this.TempData[MentionsTempDataKey] is bool mentions)
        {
            this.Input.Mentions = mentions;
        }
    }

    /// <summary>
    /// Saves the settings: answers HTMX with the form and a toast, or redirects back here without HTMX.
    /// </summary>
    /// <returns>The form and a toast, or a redirect.</returns>
    public IActionResult OnPost()
    {
        Toast toast = new Toast { Message = SavedMessage(this.Input) };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            this.TempData[EmailTempDataKey] = this.Input.Email;
            this.TempData[WeeklyTempDataKey] = this.Input.Weekly;
            this.TempData[MentionsTempDataKey] = this.Input.Mentions;
            return this.RedirectToPage();
        }

        this.Toast = toast;
        return this.Partial(SavedPartial, this);
    }
}
