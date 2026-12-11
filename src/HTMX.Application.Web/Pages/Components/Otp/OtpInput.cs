namespace HTMX.Application.Web.Pages.Components.Otp;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// The OTP page's form as it posts: the code the user was sent.
/// </summary>
public sealed class OtpInput
{
    /// <summary>
    /// Gets or sets the code, six digits.
    /// </summary>
    [Display(Name = "Verification code")]
    [Required(ErrorMessage = "Enter the code.")]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "Enter the 6 digits of the code.")]
    public string Code { get; set; } = string.Empty;
}
