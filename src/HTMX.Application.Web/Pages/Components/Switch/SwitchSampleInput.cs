namespace HTMX.Application.Web.Pages.Components.Switch;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// What the Switch page's sample form posts: three invented notification settings, each on or off.
/// </summary>
public sealed class SwitchSampleInput
{
    /// <summary>
    /// Gets or sets a value indicating whether a change to a followed record sends an email.
    /// </summary>
    [Display(Name = "Email me when a record I follow changes")]
    public bool Email { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether a summary is sent every week.
    /// </summary>
    [Display(Name = "Send me a summary every Monday")]
    public bool Weekly { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a mention sends a notice.
    /// </summary>
    [Display(Name = "Tell me when someone mentions me")]
    public bool Mentions { get; set; } = true;
}
