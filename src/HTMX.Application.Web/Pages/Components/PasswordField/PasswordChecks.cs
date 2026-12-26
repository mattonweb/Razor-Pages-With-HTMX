namespace HTMX.Application.Web.Pages.Components.PasswordField;

using System;
using System.Linq;

/// <summary>
/// Checks how hard a password is to guess: by its length, and by whether it holds what people guess first, never by a
/// set mix of capitals, figures and signs, which makes a password harder to remember and little harder to guess.
/// </summary>
public static class PasswordChecks
{
    /// <summary>
    /// The fewest characters a password may have.
    /// </summary>
    public const int ShortestLength = 12;

    // The length from which a password that meets every rule is strong.
    private const int StrongLength = 16;

    // The fewest different characters, so that one key held down is no password.
    private const int FewestDifferent = 6;

    // A few of the words and runs tried first. An application checks a list of passwords known from leaks instead.
    private static readonly string[] Common = ["password", "qwerty", "letmein", "welcome", "admin", "1234", "abcd"];

    /// <summary>
    /// Checks a password.
    /// </summary>
    /// <param name="password">The password, or <see langword="null"/> or an empty string when none is typed yet.</param>
    /// <returns>How strong it is, and which rules it meets. Nothing typed meets none.</returns>
    public static PasswordStrength Check(string? password)
    {
        string typed = password ?? string.Empty;
        bool any = typed.Length > 0;
        PasswordRule[] required =
        [
            new PasswordRule
            {
                Text = $"At least {ShortestLength} characters",
                IsMet = typed.Length >= ShortestLength,
            },
            new PasswordRule
            {
                Text = $"At least {FewestDifferent} different characters",
                IsMet = typed.Distinct().Count() >= FewestDifferent,
            },
            new PasswordRule
            {
                Text = "No common word or run, such as password or 1234",
                IsMet = any && !Common.Any(word => typed.Contains(word, StringComparison.OrdinalIgnoreCase)),
            },
        ];
        PasswordRule longer = new PasswordRule
        {
            Text = $"Stronger still: {StrongLength} characters or more, such as four words",
            IsMet = typed.Length >= StrongLength,
        };
        PasswordLevel met = longer.IsMet ? PasswordLevel.Strong : PasswordLevel.Fair;
        PasswordLevel level = Array.TrueForAll(required, static rule => rule.IsMet) ? met : PasswordLevel.Weak;
        return new PasswordStrength
        {
            Level = any ? level : PasswordLevel.None,
            Rules = [.. required, longer],
        };
    }
}
