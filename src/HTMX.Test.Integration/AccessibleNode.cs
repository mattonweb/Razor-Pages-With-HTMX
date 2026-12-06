namespace HTMX.Test.Integration;

/// <summary>
/// What Edge gives a screen reader of one element, as its accessibility tree holds it.
/// </summary>
internal sealed record AccessibleNode
{
    /// <summary>
    /// Gets the element's role, such as textbox or combobox, or an empty string when Edge gave it none.
    /// </summary>
    required public string Role { get; init; }

    /// <summary>
    /// Gets the element's accessible name, which a screen reader announces it by.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets a value indicating whether the element is required, which a screen reader announces with its name.
    /// </summary>
    required public bool Required { get; init; }
}
