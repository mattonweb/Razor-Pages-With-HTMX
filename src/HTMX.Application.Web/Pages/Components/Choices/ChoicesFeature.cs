namespace HTMX.Application.Web.Pages.Components.Choices;

/// <summary>
/// Something an invented meeting room on the Choices page may have, one of the sample's choices.
/// </summary>
public sealed record ChoicesFeature
{
    /// <summary>
    /// Gets the value the address holds for it, such as <c>screen</c>, and the end of its checkbox's id.
    /// </summary>
    required public string Key { get; init; }

    /// <summary>
    /// Gets its name, the choice's text, such as Screen.
    /// </summary>
    required public string Name { get; init; }
}
