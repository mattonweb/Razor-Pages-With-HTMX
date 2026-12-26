namespace HTMX.Application.Web.Pages.Components.SidePanel;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// The form in the Side panel page's modal panel as it posts: a supplier someone asks to have added. It is checked and
/// never kept.
/// </summary>
public sealed class SupplierRequestInput
{
    /// <summary>
    /// Gets or sets the supplier's name.
    /// </summary>
    [Display(Name = "Name")]
    [Required(ErrorMessage = "Enter the supplier's name.")]
    [StringLength(100, ErrorMessage = "Keep the name to 100 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address orders would go to.
    /// </summary>
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Enter an email address.")]
    [EmailAddress(ErrorMessage = "Enter an email address, such as orders@example.com.")]
    [StringLength(254, ErrorMessage = "Keep the address to 254 characters or fewer.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets why the supplier is needed, if the user says.
    /// </summary>
    [Display(Name = "Reason")]
    [StringLength(500, ErrorMessage = "Keep the reason to 500 characters or fewer.")]
    public string? Reason { get; set; }
}
