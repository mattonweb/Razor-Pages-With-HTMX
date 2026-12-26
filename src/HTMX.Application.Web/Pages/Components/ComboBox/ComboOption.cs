namespace HTMX.Application.Web.Pages.Components.ComboBox;

/// <summary>
/// One record a combo box can choose.
/// </summary>
public sealed record ComboOption
{
    /// <summary>
    /// Gets the record's id, which tells two of the same name apart.
    /// </summary>
    required public long Id { get; init; }

    /// <summary>
    /// Gets the record's name, which fills the input once it is chosen.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets a line about the record, such as the town a venue is in, which is searched too.
    /// </summary>
    required public string Detail { get; init; }

    /// <summary>
    /// Gets the address of a small picture of it, or <see langword="null"/>.
    /// </summary>
    public string? Picture { get; init; }
}
