namespace HTMX.Application.Web.Pages.Components.Rating;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Rating page, at /components/rating: a form that rates an invented workshop, drawn by
/// <see cref="RatingTagHelper"/>, which sits beside this page, so that the component is one folder, and the score it
/// has so far, shown. The form posts as its score changes, and the sample keeps nothing.
/// </summary>
/// <remarks>
/// HTMX sends the form as a star is chosen and swaps the form in again, keeping the stars as chosen, with a toast that
/// says what was recorded. Without HTMX the form's Apply button sends it, and the post redirects back here.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The most stars a score can have.
    /// </summary>
    public const int MostStars = 5;

    /// <summary>
    /// The partial view that draws the form, alone in answer to HTMX or within the page.
    /// </summary>
    public const string FormPartial = "_SampleForm";

    /// <summary>
    /// The partial view a form that passed answers HTMX with: the form and a toast.
    /// </summary>
    public const string ReceivedPartial = "_SampleReceived";

    // The form's name for the score, as ModelState keys it.
    private const string ScoreKey = nameof(Input) + "." + nameof(RatingSampleInput.Score);

    // Where a score sent without HTMX waits for the page the post redirects to.
    private const string ScoreTempDataKey = "RatingScore";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#rating-form";

    /// <summary>
    /// Gets or sets the score chosen.
    /// </summary>
    [BindProperty]
    public RatingSampleInput Input { get; set; } = new RatingSampleInput();

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the first star takes the keyboard: when the form was sent with no star chosen.
    /// </summary>
    public bool ScoreFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what was recorded, if a score just was.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Says a score in words, as a star's radio is named.
    /// </summary>
    /// <param name="score">The score.</param>
    /// <returns>The score out of five, such as "4 out of 5".</returns>
    public static string Words(int score)
    {
        return $"{score} out of {MostStars}";
    }

    /// <summary>
    /// Shows the form, with the score and the toast a form sent without HTMX left.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
        if (this.TempData[ScoreTempDataKey] is int score)
        {
            this.Input.Score = score;
        }
    }

    /// <summary>
    /// Records a score: refuses one that is missing or out of range with 422, and otherwise answers HTMX with the
    /// form and a toast, or redirects back here without HTMX.
    /// </summary>
    /// <returns>The form, the form and a toast, or a redirect.</returns>
    public IActionResult OnPost()
    {
        // A form with no star chosen sends no score at all, so binding has nothing to check and says nothing.
        bool refused = this.ModelState.GetFieldValidationState(ScoreKey) == ModelValidationState.Invalid;
        if (this.Input.Score is null && !refused)
        {
            this.ModelState.AddModelError(ScoreKey, RatingSampleInput.NoScoreMessage);
        }

        if (!this.ModelState.IsValid || this.Input.Score is not int score)
        {
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            this.ScoreFocused = true;
            return HtmxAnswers.PartOrPage(this, FormPartial);
        }

        Toast toast = new Toast { Message = $"Recorded {Words(score)}. Nothing was saved." };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            this.TempData[ScoreTempDataKey] = score;
            return this.RedirectToPage();
        }

        this.Toast = toast;
        return this.Partial(ReceivedPartial, this);
    }
}
