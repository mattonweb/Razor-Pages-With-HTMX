namespace HTMX.Application.Web.Pages.Components.PasswordField;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Password field page, at /components/password-field: a password shown and hidden, and a new one whose strength
/// the server says as it is typed, drawn by <see cref="PasswordFieldTagHelper"/>, which sits beside this page, so that
/// the component is one folder.
/// </summary>
/// <remarks>
/// A password is only ever posted, so that it is in no address, and nothing here keeps it or writes it to a log. The
/// page never writes one back either: a refused form that HTMX sent keeps what is typed because the answer is morphed
/// into the page, and one the browser sent comes back empty.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the new password's form, alone in answer to HTMX or within the page's example.
    /// </summary>
    public const string FormPartial = "_NewExample";

    /// <summary>
    /// The partial view that draws the strength, within the form or alone in answer to the check.
    /// </summary>
    public const string StrengthPartial = "_Strength";

    /// <summary>
    /// The partial view that answers HTMX when the password passes: the form, empty again, and the toast.
    /// </summary>
    public const string ReceivedPartial = "_Received";

    // The form's name for the password, as ModelState keys it.
    private const string PasswordKey = nameof(Input) + "." + nameof(PasswordFieldInput.Password);

    // The handler that checks the password as it is typed.
    private const string StrengthHandler = "Strength";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#password-form";

    /// <summary>
    /// Gets or sets the form's values, as the browser posted them.
    /// </summary>
    [BindProperty]
    public PasswordFieldInput Input { get; set; } = new PasswordFieldInput();

    /// <summary>
    /// Gets the address the password posts to as it is typed.
    /// </summary>
    public string? StrengthAddress => this.Url.Page("/Components/PasswordField/Index", StrengthHandler);

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the password takes the focus: after HTMX sent one that passed.
    /// </summary>
    public bool PasswordFocused { get; private set; }

    /// <summary>
    /// Gets how strong the password typed is.
    /// </summary>
    public PasswordStrength Strength { get; private set; } = PasswordChecks.Check(null);

    /// <summary>
    /// Gets the toast that says the password passed, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the empty form, and the toast a password that passed without HTMX left before its redirect.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
    }

    /// <summary>
    /// Checks the password, and keeps nothing. A weak one is answered with 422 and the form. One that passes is
    /// answered with the empty form and a toast with HTMX, and with a redirect back to the page without it.
    /// </summary>
    /// <returns>The form, the page, or the redirect.</returns>
    public IActionResult OnPost()
    {
        // With HTMX the refused form still holds the password, so its strength is drawn; without it the form is empty.
        bool partial = HtmxHeaders.IsPartialRequest(this.Request);
        PasswordStrength strength = PasswordChecks.Check(this.Input.Password);
        this.RefuseAWeakPassword(strength.Level);
        if (!this.ModelState.IsValid)
        {
            this.Strength = partial ? strength : this.Strength;
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return HtmxAnswers.PartOrPage(this, FormPartial);
        }

        Toast toast = new Toast { Message = "The password passed every check. Nothing was saved." };
        if (!partial)
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        // The form morphs, which would keep the password typed, so this answer replaces it instead.
        HtmxHeaders.SwapAs(this.Response, "outerHTML");
        this.ModelState.Clear();
        this.Input = new PasswordFieldInput();
        this.Toast = toast;
        this.PasswordFocused = true;
        return this.Partial(ReceivedPartial, this);
    }

    /// <summary>
    /// Says how strong the password typed so far is. It keeps nothing and answers 200 whatever it finds. Only HTMX
    /// sends it; without HTMX the form's own post is the only check.
    /// </summary>
    /// <returns>The strength.</returns>
    public IActionResult OnPostStrength()
    {
        this.Strength = PasswordChecks.Check(this.Input.Password);
        return this.Partial(StrengthPartial, this.Strength);
    }

    /// <summary>
    /// Marks the password when it is weak. One that failed the field's own rules keeps their message.
    /// </summary>
    /// <param name="level">How strong the password is.</param>
    private void RefuseAWeakPassword(PasswordLevel level)
    {
        if (this.ModelState.GetFieldValidationState(PasswordKey) == ModelValidationState.Invalid
            || level >= PasswordLevel.Fair)
        {
            return;
        }

        this.ModelState.AddModelError(PasswordKey, "Choose a password that meets the first three rules.");
    }
}
