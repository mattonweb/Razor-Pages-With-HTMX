namespace HTMX.Application.Web.Pages.Components.ChatBubble;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// The Chat bubble page's form as it posts: one message's text.
/// </summary>
public sealed class ChatInput
{
    /// <summary>
    /// Gets or sets the message's text.
    /// </summary>
    [Display(Name = "Message")]
    [Required(ErrorMessage = "Write a message.")]
    [StringLength(300, ErrorMessage = "Keep the message to 300 characters or fewer.")]
    public string Text { get; set; } = string.Empty;
}
