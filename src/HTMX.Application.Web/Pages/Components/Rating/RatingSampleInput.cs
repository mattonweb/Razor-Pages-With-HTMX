namespace HTMX.Application.Web.Pages.Components.Rating;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// What the Rating page's sample form posts: the score chosen.
/// </summary>
public sealed class RatingSampleInput
{
    /// <summary>
    /// What the form says when no star was chosen.
    /// </summary>
    public const string NoScoreMessage = "Choose a rating.";

    /// <summary>
    /// Gets or sets the score, from one to five stars.
    /// </summary>
    [Display(Name = "Score")]
    [Required(ErrorMessage = NoScoreMessage)]
    [Range(1, IndexModel.MostStars, ErrorMessage = "Choose from one to five stars.")]
    public int? Score { get; set; }
}
