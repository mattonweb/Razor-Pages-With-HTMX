namespace HTMX.Application.Web.Pages.Components.PasswordField;

/// <summary>
/// One thing that makes a password hard to guess, and whether the one typed does it.
/// </summary>
public sealed record PasswordRule
{
    /// <summary>
    /// Gets the rule in words, such as "At least 12 characters".
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets a value indicating whether the password meets the rule.
    /// </summary>
    required public bool IsMet { get; init; }
}
