namespace HTMX.Application.Web.Pages.Components.InputGroup;

using System;
using System.Linq;

/// <summary>
/// The invented site addresses the Input group page checks a name against.
/// </summary>
internal static class InputGroupSites
{
    private const int ShortestName = 3;
    private const int LongestName = 30;

    private static readonly string[] Taken = ["atlas", "harbor"];

    /// <summary>
    /// Says why a name cannot be a site's address, or that it can.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>The message, or <see langword="null"/> when the name is free.</returns>
    internal static string? RefusalOf(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (name.Length is < ShortestName or > LongestName || !name.All(IsAllowed))
        {
            return "Use 3 to 30 small letters, figures or hyphens.";
        }

        return Taken.Contains(name, StringComparer.Ordinal) ? "Another site already has this address." : null;
    }

    /// <summary>
    /// Says whether a character may be in a site's address.
    /// </summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> for a small letter, a figure or a hyphen.</returns>
    private static bool IsAllowed(char character)
    {
        return char.IsAsciiLetterLower(character) || char.IsAsciiDigit(character) || character == '-';
    }
}
