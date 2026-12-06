namespace HTMX.Application.Web.Pages.Components.FieldRows;

using System.ComponentModel.DataAnnotations;
using HTMX.Application.Web.Validation;

/// <summary>
/// The Rows page's sample form as it posts: an invented person's telephone numbers, a row for each, checked by the same
/// rule as a contact's.
/// </summary>
public sealed class FieldRowsSampleInput
{
    /// <summary>
    /// Gets or sets the telephone numbers as the form's rows post them, in order, a row left empty as
    /// <see langword="null"/>. Every row's field has the same name, <c>Input.PhoneNumbers</c>, so the rows bind to this
    /// array with no index numbers.
    /// </summary>
    [Display(Name = "Phone numbers")]
    [TelephoneNumbers]
    public string?[] PhoneNumbers { get; set; } = [];
}
