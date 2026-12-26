namespace HTMX.Application.Web.Pages.Components.PasswordField;

/// <summary>
/// What a check says of a password: how strong it is, and each rule with whether it is met. It never holds the
/// password.
/// </summary>
public sealed record PasswordStrength
{
    /// <summary>
    /// Gets how strong the password is.
    /// </summary>
    required public PasswordLevel Level { get; init; }

    /// <summary>
    /// Gets the rules, the ones a password must meet first.
    /// </summary>
    required public PasswordRule[] Rules { get; init; }
}
