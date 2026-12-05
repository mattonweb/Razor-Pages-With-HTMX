namespace HTMX.Application.Web.Pages.Components.Field;

using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// The Field page's sample form as it posts: an invented project's name, code, kind and days. Each rule a single field
/// can check alone is an attribute here; the two that need more, a name no other project has and an end no earlier
/// than the start, are the page's.
/// </summary>
public sealed class FieldSampleInput
{
    /// <summary>
    /// Gets or sets the project's name, which no other project may have.
    /// </summary>
    [Display(Name = "Name")]
    [Required(ErrorMessage = "Enter a name.")]
    [StringLength(60, ErrorMessage = "Keep the name to 60 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the project's code, or <see langword="null"/> when the field is left empty.
    /// </summary>
    [Display(Name = "Code")]
    [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Enter three capital letters, such as ABC.")]
    public string? Code { get; set; }

    /// <summary>
    /// Gets or sets the kind of project, or <see langword="null"/> before one is chosen.
    /// </summary>
    [Display(Name = "Kind")]
    [Required(ErrorMessage = "Choose a kind.")]
    public FieldSampleKind? Kind { get; set; }

    /// <summary>
    /// Gets or sets the day the project starts, or <see langword="null"/> before one is given.
    /// </summary>
    [Display(Name = "Starts")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Enter the day it starts.")]
    public DateOnly? Starts { get; set; }

    /// <summary>
    /// Gets or sets the day the project ends, or <see langword="null"/> while the end is not known.
    /// </summary>
    [Display(Name = "Ends")]
    [DataType(DataType.Date)]
    public DateOnly? Ends { get; set; }
}
