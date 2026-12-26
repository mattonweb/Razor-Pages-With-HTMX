namespace HTMX.Application.Web.Pages.Components.ComboBox;

/// <summary>
/// The Combo box page's sample form, as it was sent.
/// </summary>
public sealed record VenueChoice
{
    /// <summary>
    /// Gets what the input holds: the name of the venue chosen, or what was typed.
    /// </summary>
    public string? Text { get; init; }

    /// <summary>
    /// Gets the venue chosen, or <see langword="null"/>, and the ones the text could mean.
    /// </summary>
    public ComboMatch Match { get; init; } = new ComboMatch();

    /// <summary>
    /// Gets a value indicating whether the input takes the keyboard.
    /// </summary>
    public bool IsFocused { get; init; }
}
