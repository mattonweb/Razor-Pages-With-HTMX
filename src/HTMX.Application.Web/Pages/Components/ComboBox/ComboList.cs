namespace HTMX.Application.Web.Pages.Components.ComboBox;

using System.Collections.Generic;

/// <summary>
/// The records one combo box chooses from, and what the page calls them.
/// </summary>
public sealed record ComboList
{
    /// <summary>
    /// Gets the field's id, such as <c>venue</c>, from which the ids of its parts are made.
    /// </summary>
    required public string Field { get; init; }

    /// <summary>
    /// Gets the word for one of the records, such as "venue".
    /// </summary>
    required public string One { get; init; }

    /// <summary>
    /// Gets the word for several of them, such as "venues".
    /// </summary>
    required public string Several { get; init; }

    /// <summary>
    /// Gets every record.
    /// </summary>
    required public IReadOnlyList<ComboOption> All { get; init; }
}
