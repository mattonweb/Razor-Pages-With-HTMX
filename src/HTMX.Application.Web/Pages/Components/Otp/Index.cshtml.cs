namespace HTMX.Application.Web.Pages.Components.Otp;

using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The OTP page, at /components/otp: a code that verifies an invented email address, typed into a field drawn by
/// <see cref="OtpTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// The form posts the code. A code refused answers 422 with the card, the field empty and the keyboard in it; the
/// right code answers with the card verified. HTMX swaps either into the page; without HTMX the browser shows the page
/// with the card so drawn. Checking a code changes nothing on the server, so a verified answer needs no redirect:
/// posting the same code again only checks it again.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The sample's code, which the page shows, since it sends no email.
    /// </summary>
    public const string SampleCode = "246810";

    /// <summary>
    /// The invented email address the code verifies.
    /// </summary>
    public const string SampleAddress = "pat@example.com";

    /// <summary>
    /// How many digits the code has, and so how many boxes the field draws.
    /// </summary>
    public const int CodeLength = 6;

    // The card, which the page draws and HTMX gets alone.
    private const string CardPartial = "_Card";

    // The code's key in the form, and the message a wrong code is refused with.
    private const string CodeKey = "Input.Code";
    private const string WrongCode = "That code is not right. Check it and enter it again.";

    /// <summary>
    /// Gets or sets the form's values, as the browser posted them.
    /// </summary>
    [BindProperty]
    public OtpInput Input { get; set; } = new OtpInput();

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the code was right, so that the card says the address is verified.
    /// </summary>
    public bool Verified { get; private set; }

    /// <summary>
    /// Shows the page, with the form for the code.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Checks a code: the card verified when it is right, and 422 with the form, the field empty, when it is not.
    /// </summary>
    /// <returns>The card for HTMX, or the page.</returns>
    public IActionResult OnPost()
    {
        if (this.ModelState.IsValid && !IsSampleCode(this.Input.Code))
        {
            this.ModelState.AddModelError(CodeKey, WrongCode);
        }

        if (!this.ModelState.IsValid)
        {
            return this.Refused();
        }

        this.Verified = true;
        return HtmxAnswers.PartOrPage(this, CardPartial);
    }

    /// <summary>
    /// Compares a code with the sample's in a time that does not depend on how many digits match, as a real check must,
    /// so that how long the answer takes tells nothing about the code.
    /// </summary>
    /// <param name="code">The code typed.</param>
    /// <returns><see langword="true"/> when it is the sample's code.</returns>
    private static bool IsSampleCode(string code)
    {
        byte[] typed = Encoding.ASCII.GetBytes(code);
        byte[] sample = Encoding.ASCII.GetBytes(SampleCode);
        return CryptographicOperations.FixedTimeEquals(typed, sample);
    }

    /// <summary>
    /// Answers a code refused with 422 and the form, the field emptied so that the code can be typed again, its
    /// message kept.
    /// </summary>
    /// <returns>The card for HTMX, or the page.</returns>
    private IActionResult Refused()
    {
        this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        this.ModelState.SetModelValue(CodeKey, string.Empty, string.Empty);
        return HtmxAnswers.PartOrPage(this, CardPartial);
    }
}
