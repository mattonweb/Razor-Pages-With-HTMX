namespace HTMX.Application.Web.Pages.Components.FieldRows;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Rows page, at /components/field-rows: a form of an invented person's telephone numbers, a row for each, which
/// the user adds to and takes from, and which Save checks and keeps nothing of, drawn by
/// <see cref="FieldRowsTagHelper"/>, which sits beside this page, so that the component is one folder. It works with
/// HTMX and without it.
/// </summary>
/// <remarks>
/// Every row's field has the same name, so the rows post as one list, in order, with no index numbers. Add and Remove
/// post the whole form to handlers of their own, which keep nothing and draw the rows again: alone for HTMX, as the
/// whole page without it. They clear the messages model binding left first, since nothing is checked until Save.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample form's card, alone in answer to a refused Save or within the page.
    /// </summary>
    public const string FormPartial = "_SampleForm";

    /// <summary>
    /// The partial view that draws the rows' field, within the form or alone in answer to Add and Remove.
    /// </summary>
    public const string RowsPartial = "_SampleRows";

    /// <summary>
    /// The partial view that answers HTMX when Save passes: the form drawn again as kept, and the toast.
    /// </summary>
    public const string AnswerPartial = "_SampleAnswer";

    // The page, as Url.Page names it, and the handlers of Add and Remove.
    private const string ThisPage = "/Components/FieldRows/Index";
    private const string AddHandler = "AddPhoneNumber";
    private const string RemoveHandler = "RemovePhoneNumber";

    // The form's name for the rows, as ModelState keys it.
    private const string PhoneNumbersKey = nameof(Input) + "." + nameof(FieldRowsSampleInput.PhoneNumbers);

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#sample-form";

    /// <summary>
    /// Gets or sets the form's values, as the browser posted them, or the numbers as kept when the page is shown.
    /// </summary>
    [BindProperty]
    public FieldRowsSampleInput Input { get; set; } = new FieldRowsSampleInput();

    /// <summary>
    /// Gets the address the form posts to when Save is pressed.
    /// </summary>
    public string? SaveAddress => this.Url.Page(ThisPage);

    /// <summary>
    /// Gets the address Add posts the form to, which answers with one more row.
    /// </summary>
    public string? AddAddress => this.Url.Page(ThisPage, AddHandler);

    /// <summary>
    /// Gets the address each row's Remove posts the form to, with the row's position, which answers without that row.
    /// </summary>
    public string? RemoveAddress => this.Url.Page(ThisPage, RemoveHandler);

    /// <summary>
    /// Gets the rows' values, in order: the numbers the form holds, or one empty row when it holds none.
    /// </summary>
    public IReadOnlyList<string?> Rows => this.Input.PhoneNumbers.Length == 0 ? [null] : this.Input.PhoneNumbers;

    /// <summary>
    /// Gets a value indicating whether there is room for another row; there is not once the form holds the most
    /// numbers a person can have.
    /// </summary>
    public bool CanAdd => this.Rows.Count < TelephoneNumbersAttribute.Most;

    /// <summary>
    /// Gets why Save was refused for the numbers, or <see langword="null"/>. It belongs to the whole field, since the
    /// rows share one name; the rows whose number is wrong are marked too.
    /// </summary>
    public string? Error =>
        this.ModelState.TryGetValue(PhoneNumbersKey, out ModelStateEntry? entry) && entry.Errors.Count > 0
            ? entry.Errors[0].ErrorMessage
            : null;

    /// <summary>
    /// Gets the position of the row that takes the keyboard: the row Add made, or the row now in the place of the one
    /// Remove took away. None otherwise; after a refused Save the first wrong row takes it.
    /// </summary>
    public int? FocusedRow { get; private set; }

    /// <summary>
    /// Gets a value indicating whether Save takes the focus: after HTMX sent a Save that passed, whichever pressed it.
    /// Enter in a row presses it too, and that row has no id for HTMX to find again, and may not be in the form as
    /// kept.
    /// </summary>
    public bool SaveFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what Save would have kept, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Says whether a row's number is one that Save refused: only after a refused Save, and only a number that is not
    /// a telephone number, by the rule that refused it.
    /// </summary>
    /// <param name="number">The row's value.</param>
    /// <returns><see langword="true"/> when the row should be marked invalid.</returns>
    public bool IsWrong(string? number)
    {
        return this.Error is not null && !TelephoneNumbersAttribute.IsWellFormed(number);
    }

    /// <summary>
    /// Shows the form with the numbers as kept, and the toast a Save without HTMX left before its redirect.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
        this.Input = Kept();
    }

    /// <summary>
    /// Checks the numbers, and keeps nothing. A form that fails is answered with 422 and the form, the field's message
    /// drawn and each wrong row marked. A form that passes is answered with the form as kept, the keyboard on Save, and
    /// a toast with HTMX, and with a redirect back to the page, which shows the toast, without it.
    /// </summary>
    /// <returns>The form, the page, or the redirect.</returns>
    public IActionResult OnPost()
    {
        if (!this.ModelState.IsValid)
        {
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return HtmxAnswers.PartOrPage(this, FormPartial);
        }

        Toast toast = new Toast { Message = SavedMessage(this.Input.PhoneNumbers) };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        this.ModelState.Clear();
        this.Input = Kept();
        this.Toast = toast;
        this.SaveFocused = true;
        return this.Partial(AnswerPartial, this);
    }

    /// <summary>
    /// Gives the form one more empty row, which takes the keyboard, unless it already holds the most numbers a person
    /// can have, and keeps nothing.
    /// </summary>
    /// <returns>The rows for HTMX, or the whole page.</returns>
    public IActionResult OnPostAddPhoneNumber()
    {
        this.ModelState.Clear();
        List<string?> rows = [.. this.Rows];
        if (rows.Count < TelephoneNumbersAttribute.Most)
        {
            rows.Add(null);
        }

        this.Input.PhoneNumbers = [.. rows];
        this.FocusedRow = rows.Count - 1;
        return this.Redraw();
    }

    /// <summary>
    /// Takes a row away, unless it is the only one, and gives the keyboard to the row now in its place, or to the new
    /// last row when it was last. It keeps nothing.
    /// </summary>
    /// <param name="removePhoneNumber">The row's position, from 0, which its Remove button posts.</param>
    /// <returns>The rows for HTMX, or the whole page.</returns>
    public IActionResult OnPostRemovePhoneNumber(int removePhoneNumber)
    {
        this.ModelState.Clear();
        List<string?> rows = [.. this.Rows];
        if (rows.Count > 1 && removePhoneNumber >= 0 && removePhoneNumber < rows.Count)
        {
            rows.RemoveAt(removePhoneNumber);
        }

        this.Input.PhoneNumbers = [.. rows];
        this.FocusedRow = Math.Clamp(removePhoneNumber, 0, rows.Count - 1);
        return this.Redraw();
    }

    /// <summary>
    /// Makes the form's values as kept: the sample person's numbers, which nothing on the page changes.
    /// </summary>
    /// <returns>The values.</returns>
    private static FieldRowsSampleInput Kept()
    {
        return new FieldRowsSampleInput { PhoneNumbers = [.. FieldRowsSamples.PhoneNumbers] };
    }

    /// <summary>
    /// Says what Save would have kept: how many numbers, since a row left empty is left out.
    /// </summary>
    /// <param name="numbers">The rows' values, as posted.</param>
    /// <returns>The toast's words.</returns>
    private static string SavedMessage(string?[] numbers)
    {
        int written = numbers.Count(static number => !string.IsNullOrWhiteSpace(number));
        string count = written switch
        {
            0 =>
                "no phone numbers",
            1 =>
                "1 phone number",
            _ =>
                $"{written} phone numbers",
        };
        return $"Save would keep {count} for Pat Example. Nothing was saved.";
    }

    /// <summary>
    /// Draws the form again after Add or Remove: the rows alone for HTMX, the whole page otherwise.
    /// </summary>
    /// <returns>The rows or the page.</returns>
    private IActionResult Redraw()
    {
        return HtmxHeaders.IsPartialRequest(this.Request) ? this.Partial(RowsPartial, this) : this.Page();
    }
}
