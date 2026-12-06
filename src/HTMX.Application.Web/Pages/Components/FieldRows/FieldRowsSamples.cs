namespace HTMX.Application.Web.Pages.Components.FieldRows;

using System.Collections.Generic;

/// <summary>
/// The invented person whose telephone numbers the Rows page's sample form edits.
/// </summary>
public static class FieldRowsSamples
{
    /// <summary>
    /// Gets Pat Example's telephone numbers as kept, which the form starts with, and comes back to after Save, since it
    /// keeps nothing. There are two, so that each row has its Remove button, and both are between 555-0100 and
    /// 555-0199, which North America keeps for invented numbers.
    /// </summary>
    public static IReadOnlyList<string> PhoneNumbers { get; } = ["555-0142", "555-0143"];
}
