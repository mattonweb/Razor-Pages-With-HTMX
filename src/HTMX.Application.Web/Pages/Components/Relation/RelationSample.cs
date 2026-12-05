namespace HTMX.Application.Web.Pages.Components.Relation;

/// <summary>
/// An invented person whom the Relation field page's sample can name as a project's lead. A sample has no record page,
/// so the person's link leads to the projects they lead, in the Filter box sample.
/// </summary>
public sealed record RelationSample
{
    /// <summary>
    /// Gets the person's identifier, which the picker's radio sends as the field's value.
    /// </summary>
    required public long Id { get; init; }

    /// <summary>
    /// Gets the person's name, such as Pat Example, the words of their link.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the group the person works in, which the picker shows beside their name.
    /// </summary>
    required public string Group { get; init; }

    /// <summary>
    /// Gets a value indicating whether the person is archived: still named by a field that chose them before, muted
    /// and followed by the Archived chip, but no longer listed in the picker.
    /// </summary>
    public bool Archived { get; init; }
}
