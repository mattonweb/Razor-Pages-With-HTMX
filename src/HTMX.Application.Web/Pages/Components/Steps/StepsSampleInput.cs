namespace HTMX.Application.Web.Pages.Components.Steps;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// What the Steps page's sample form posts: the step it was on, and every value the form has been given so far, the
/// earlier steps' in hidden fields.
/// </summary>
public sealed class StepsSampleInput
{
    /// <summary>
    /// Gets or sets the step the form was on when it was sent, counted from 1.
    /// </summary>
    public int Step { get; set; } = IndexModel.NameStep;

    /// <summary>
    /// Gets or sets the workspace's name, given in the first step.
    /// </summary>
    [Display(Name = "Workspace name")]
    [Required(ErrorMessage = "Enter a name for the workspace.")]
    [StringLength(40, ErrorMessage = "Keep the name to 40 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets where the workspace keeps its records, chosen in the second step.
    /// </summary>
    [Display(Name = "Region")]
    [Required(ErrorMessage = "Choose a region.")]
    public StepsSampleRegion? Region { get; set; }
}
