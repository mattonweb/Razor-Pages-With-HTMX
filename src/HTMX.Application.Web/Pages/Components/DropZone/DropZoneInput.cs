namespace HTMX.Application.Web.Pages.Components.DropZone;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

/// <summary>
/// The Drop zone page's form as it posts: the files.
/// </summary>
public sealed class DropZoneInput
{
    /// <summary>
    /// Gets or sets the files, in the order the browser sent them.
    /// </summary>
    [Display(Name = "Files")]
    [Required(ErrorMessage = "Choose at least one file.")]
    public IFormFile[]? Files { get; set; }
}
