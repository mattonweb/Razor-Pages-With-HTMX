namespace HTMX.Application.Web.Pages.Components.PasswordField;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// The Password field page's form as it posts: a new password.
/// </summary>
public sealed class PasswordFieldInput
{
    /// <summary>
    /// Gets or sets the new password. It is checked and never kept, and the page never writes it back.
    /// </summary>
    [Display(Name = "New password")]
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Enter a password.")]
    [StringLength(128, ErrorMessage = "Keep the password to 128 characters or fewer.")]
    public string Password { get; set; } = string.Empty;
}
