namespace HTMX.Application.Web.Pages.Components.PasswordField;

/// <summary>
/// How hard a password is to guess, from what it is checked for.
/// </summary>
public enum PasswordLevel
{
    /// <summary>
    /// Nothing is typed yet.
    /// </summary>
    None = 0,

    /// <summary>
    /// It misses a rule it must meet, so a form refuses it.
    /// </summary>
    Weak = 1,

    /// <summary>
    /// It meets every rule it must.
    /// </summary>
    Fair = 2,

    /// <summary>
    /// It meets every rule, and is longer than it must be.
    /// </summary>
    Strong = 3,
}
