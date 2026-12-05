namespace HTMX.Application.Web.Pages.Components.Field;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.FilterBox;

/// <summary>
/// The rule the Field page's sample form needs the server for: a name no other project has. The other projects are
/// the Filter box sample's, so a name such as Atlas is taken.
/// </summary>
public static class FieldSamples
{
    /// <summary>
    /// Says whether another project already has a name, however it is capitalized.
    /// </summary>
    /// <param name="name">The name, trimmed.</param>
    /// <returns><see langword="true"/> when another project has it.</returns>
    public static bool IsNameTaken(string name)
    {
        return FilterBoxSamples.All
            .Any(project => string.Equals(project.Name, name, StringComparison.OrdinalIgnoreCase));
    }
}
