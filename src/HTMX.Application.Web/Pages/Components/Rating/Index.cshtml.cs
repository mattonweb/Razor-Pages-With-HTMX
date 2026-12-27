namespace HTMX.Application.Web.Pages.Components.Rating;

using System;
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
/// says what was recorded. Clear rating sends the same form and takes the score back. Without HTMX the form's Apply
/// button sends it, and the post redirects back here.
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
    /// Gets or sets a value indicating whether the form was sent by its Clear rating button, which takes the score
    /// back.
    /// </summary>
    [BindProperty]
    public bool Clear { get; set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the first star takes the keyboard: when the form was sent with no star chosen,
    /// or the score was cleared, which takes away the button that had it.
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
    /// Says how one star of a score shown is drawn. The score may be an average, so it is rounded to the nearest half.
    /// </summary>
    /// <param name="score">The score, such as 4.4.</param>
    /// <param name="star">The star, from one.</param>
    /// <returns>The star's part in the rating: <c>on</c>, <c>half</c> or <c>off</c>.</returns>
    public static string PartOf(double score, int star)
    {
        int halves = (int)Math.Round(score * 2, MidpointRounding.AwayFromZero);
        if (halves >= star * 2)
        {
            return "on";
        }

        return halves == (star * 2) - 1 ? "half" : "off";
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
    /// Records a score, or takes it back: refuses one that is missing or out of range with 422, and otherwise answers
    /// HTMX with the form and a toast, or redirects back here without HTMX.
    /// </summary>
    /// <returns>The form, the form and a toast, or a redirect.</returns>
    public IActionResult OnPost()
    {
        if (this.Clear)
        {
            return this.Cleared();
        }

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

    /// <summary>
    /// Answers a score taken back: the form with no star chosen, the keyboard on the first, and a toast.
    /// </summary>
    /// <returns>The form and a toast, or a redirect.</returns>
    private IActionResult Cleared()
    {
        Toast toast = new Toast { Message = "Rating cleared. Nothing was saved." };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        // The star that was chosen came with the form, so it is forgotten, and anything said about it.
        this.ModelState.Clear();
        this.Input = new RatingSampleInput();
        this.ScoreFocused = true;
        this.Toast = toast;
        return this.Partial(ReceivedPartial, this);
    }
}
