namespace HTMX.Application.Web.Pages.Components.Field;

using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Field page, at /components/field: a form that starts an invented project, checks it, and keeps nothing, drawn
/// by <see cref="FieldTagHelper"/>, with each invalid control tied to its message by
/// <see cref="InvalidControlTagHelper"/> and <see cref="ValidationMessageIdTagHelper"/>, which sit beside this page, so
/// that the component is one folder. It shows each of the field's states, with HTMX and without it, and the name
/// checked as it is typed.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample form's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string FormPartial = "_SampleForm";

    /// <summary>
    /// The partial view that draws the Name field, within the form or alone in answer to the name check.
    /// </summary>
    public const string NameFieldPartial = "_SampleNameField";

    /// <summary>
    /// The partial view that answers HTMX when the form passes: the form, empty again, and the toast.
    /// </summary>
    public const string ReceivedPartial = "_SampleReceived";

    /// <summary>
    /// The message the summary shows when the project ends before it starts, which neither day alone is wrong for.
    /// </summary>
    public const string EndsBeforeStartsMessage = "The project ends before it starts. Change either day.";

    /// <summary>
    /// The message the Name field shows when another project has the name. Names match however they are capitalized,
    /// so the message does not repeat the one typed.
    /// </summary>
    public const string NameTakenMessage = "Another project already has this name.";

    // The form's name for the Name field, as ModelState keys it.
    private const string NameKey = nameof(Input) + "." + nameof(FieldSampleInput.Name);

    // The handler that checks the name as it is typed.
    private const string CheckNameHandler = "CheckName";

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#sample-form";

    /// <summary>
    /// Gets or sets the form's values, as the browser posted them.
    /// </summary>
    [BindProperty]
    public FieldSampleInput Input { get; set; } = new FieldSampleInput();

    /// <summary>
    /// Gets the address the Name field posts to as the name is typed.
    /// </summary>
    public string? CheckNameAddress => this.Url.Page("/Components/Field/Index", CheckNameHandler);

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the Name field takes the focus: after HTMX sent a form that passed, so that the
    /// next project can be started at once.
    /// </summary>
    public bool NameFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the summary takes the focus: after a refused form whose only errors are the
    /// summary's, since no invalid control takes it then.
    /// </summary>
    public bool SummaryFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says the form passed, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the empty form, and the toast a form that passed without HTMX left before its redirect.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
    }

    /// <summary>
    /// Checks the form, and keeps nothing. A form that fails is answered with 422 and the form, its messages drawn. A
    /// form that passes is answered with the empty form and a toast with HTMX, and with a redirect back to the page,
    /// which shows the toast, without it.
    /// </summary>
    /// <returns>The form, the page, or the redirect.</returns>
    public IActionResult OnPost()
    {
        this.CheckName();
        this.CheckDays();
        if (!this.ModelState.IsValid)
        {
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            this.SummaryFocused = this.OnlyTheSummaryRefuses();
            return HtmxAnswers.PartOrPage(this, FormPartial);
        }

        Toast toast = new Toast { Message = $"{this.Input.Name.Trim()} passed every check. Nothing was saved." };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        this.ModelState.Clear();
        this.Input = new FieldSampleInput();
        this.Toast = toast;
        this.NameFocused = true;
        return this.Partial(ReceivedPartial, this);
    }

    /// <summary>
    /// Checks the name alone, as it is typed, and answers with the Name field, which HTMX morphs into the form. It
    /// keeps nothing, so it answers 200 whatever it finds, and it moves no focus. Only HTMX sends it; without HTMX the
    /// form's own post checks the name.
    /// </summary>
    /// <returns>The Name field, with its message.</returns>
    public IActionResult OnPostCheckName()
    {
        this.CheckName();
        InvalidControlTagHelper.LeaveFocusAlone(this.HttpContext);
        return this.Partial(NameFieldPartial, this);
    }

    /// <summary>
    /// Marks the Name field when another project has the name. A name that failed the field's own rules keeps their
    /// message, and is not looked up.
    /// </summary>
    private void CheckName()
    {
        if (this.ModelState.GetFieldValidationState(NameKey) != ModelValidationState.Valid)
        {
            return;
        }

        if (FieldSamples.IsNameTaken(this.Input.Name.Trim()))
        {
            this.ModelState.AddModelError(NameKey, NameTakenMessage);
        }
    }

    /// <summary>
    /// Puts a message in the summary when the project ends before it starts. Neither day is wrong alone, and either
    /// may be the one to change, so the message belongs to no single field.
    /// </summary>
    private void CheckDays()
    {
        if (this.Input.Starts is not DateOnly starts || this.Input.Ends is not DateOnly ends || ends >= starts)
        {
            return;
        }

        this.ModelState.AddModelError(string.Empty, EndsBeforeStartsMessage);
    }

    /// <summary>
    /// Says whether every error is the summary's, so that no invalid control will take the keyboard.
    /// </summary>
    /// <returns><see langword="true"/> when the summary holds every error.</returns>
    private bool OnlyTheSummaryRefuses()
    {
        ModelStateEntry? summary = this.ModelState[string.Empty];
        int summaryErrors = summary?.Errors.Count ?? 0;
        return summaryErrors == this.ModelState.ErrorCount;
    }
}
