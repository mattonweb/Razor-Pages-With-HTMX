namespace HTMX.Application.Web.Pages.Components.Steps;

using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Steps page, at /components/steps: a form split into three steps, a name, a region and a review, with the steps
/// drawn by <see cref="StepsTagHelper"/>, which sits beside this page, so that the component is one folder, above it.
/// Each step posts the form to the page, which checks the steps so far and answers with the next step, or the step to
/// fix; the last step passes the whole form, and the sample keeps nothing.
/// </summary>
/// <remarks>
/// HTMX replaces the form's card with each answer, so the steps above the form move on with it, and the address stays
/// the page's. Without HTMX each step is a page the post answers with, and the last redirects back here.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The first step, where the workspace is named.
    /// </summary>
    public const int NameStep = 1;

    /// <summary>
    /// The second step, where its region is chosen.
    /// </summary>
    public const int RegionStep = 2;

    /// <summary>
    /// The last step, where both are shown before the form is sent.
    /// </summary>
    public const int ReviewStep = 3;

    /// <summary>
    /// The value the Back button posts as <see cref="Move"/>; Next and the hidden default button post none.
    /// </summary>
    public const string BackMove = "back";

    /// <summary>
    /// The partial view that draws the form's card, at its step, alone in answer to HTMX or within the page.
    /// </summary>
    public const string FormPartial = "_SampleForm";

    /// <summary>
    /// The partial view a form that passed answers HTMX with: the card at its first step again, and a toast.
    /// </summary>
    public const string ReceivedPartial = "_SampleReceived";

    // The form's names for its fields, as ModelState keys them.
    private const string NameKey = nameof(Input) + "." + nameof(StepsSampleInput.Name);
    private const string RegionKey = nameof(Input) + "." + nameof(StepsSampleInput.Region);

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#sample-form";

    /// <summary>
    /// Gets or sets the values the form has been given so far, and the step it was on.
    /// </summary>
    [BindProperty]
    public StepsSampleInput Input { get; set; } = new StepsSampleInput();

    /// <summary>
    /// Gets or sets which way the form moves: <see cref="BackMove"/> for Back, and nothing for Next.
    /// </summary>
    [BindProperty]
    public string? Move { get; set; }

    /// <summary>
    /// Gets or sets the finished step to go back to, which that step's own button posts; the other buttons post none.
    /// </summary>
    [BindProperty]
    public int? ReturnTo { get; set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the step's heading takes the focus: when the form has moved to another step, so
    /// that the keyboard starts at the top of the step and a screen reader says which step it is.
    /// </summary>
    public bool StepFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says the form passed, if it just did.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Names a step's state, as the steps draw it, from where the form is.
    /// </summary>
    /// <param name="number">The step, counted from 1.</param>
    /// <returns><c>done</c> for a step before the form's, <c>current</c> for its own, and <c>next</c> otherwise.</returns>
    public string StateOf(int number)
    {
        if (number < this.Input.Step)
        {
            return "done";
        }

        return number == this.Input.Step ? "current" : "next";
    }

    /// <summary>
    /// Shows the form at its first step, and the toast a form that passed without HTMX left.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
    }

    /// <summary>
    /// Moves the form back a step or to a finished one, or checks the steps so far and moves it on: to the next step,
    /// back to the step to fix with 422, or, from the last step, to the start again with a toast that says it passed.
    /// </summary>
    /// <returns>The form's card for HTMX; the whole page, or a redirect once it passed, otherwise.</returns>
    public IActionResult OnPost()
    {
        int step = Math.Clamp(this.Input.Step, NameStep, ReviewStep);
        if (this.Move == BackMove)
        {
            return this.ShowStep(Math.Max(step - 1, NameStep));
        }

        // Only a step already done has such a button, so a step to come is never reached by one.
        if (this.ReturnTo is int finished)
        {
            return this.ShowStep(Math.Clamp(finished, NameStep, step));
        }

        // A step to come has not been asked for yet, so it is not checked.
        if (step < RegionStep)
        {
            this.ModelState.Remove(RegionKey);
        }

        int refused = this.FirstRefusedStep();
        if (refused != 0)
        {
            this.Input.Step = refused;
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return HtmxAnswers.PartOrPage(this, FormPartial);
        }

        if (step < ReviewStep)
        {
            return this.ShowStep(step + 1);
        }

        return this.Finish();
    }

    /// <summary>
    /// Answers with the form at another step, its heading taking the keyboard.
    /// </summary>
    /// <param name="step">The step to show.</param>
    /// <returns>The form's card for HTMX; the whole page otherwise.</returns>
    private IActionResult ShowStep(int step)
    {
        // What was posted is shown from the model again, and a step left behind keeps no message.
        this.ModelState.Clear();
        this.Input.Step = step;
        this.StepFocused = true;
        return HtmxAnswers.PartOrPage(this, FormPartial);
    }

    /// <summary>
    /// Finds the first step whose value is refused.
    /// </summary>
    /// <returns>The step, or 0 when every step checked so far passed.</returns>
    private int FirstRefusedStep()
    {
        if (this.ModelState.GetFieldValidationState(NameKey) == ModelValidationState.Invalid)
        {
            return NameStep;
        }

        if (this.ModelState.GetFieldValidationState(RegionKey) == ModelValidationState.Invalid)
        {
            return RegionStep;
        }

        return 0;
    }

    /// <summary>
    /// Ends a form that passed every step: without HTMX by a redirect back to the page, so that refreshing it does
    /// not post again, and with HTMX by the form at its first step again, with a toast either way.
    /// </summary>
    /// <returns>The redirect, or the card and the toast.</returns>
    private IActionResult Finish()
    {
        Toast toast = new Toast
        {
            Message = $"{this.Input.Name.Trim()} in {this.Input.Region} passed every step. Nothing was saved.",
        };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        this.ModelState.Clear();
        this.Input = new StepsSampleInput();
        this.Toast = toast;
        this.StepFocused = true;
        return this.Partial(ReceivedPartial, this);
    }
}
