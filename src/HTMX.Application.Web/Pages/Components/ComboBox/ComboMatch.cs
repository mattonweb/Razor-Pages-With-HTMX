namespace HTMX.Application.Web.Pages.Components.ComboBox;

using System.Collections.Generic;

/// <summary>
/// What the text sent from a combo box names: one record, or none and why.
/// </summary>
public sealed record ComboMatch
{
    /// <summary>
    /// Gets the record the text names, or <see langword="null"/>.
    /// </summary>
    public ComboOption? Chosen { get; init; }

    /// <summary>
    /// Gets the records the text could mean when it names several, at most <see cref="ComboSearch.Most"/>.
    /// </summary>
    public IReadOnlyList<ComboOption> Candidates { get; init; } = [];

    /// <summary>
    /// Gets why the text chooses nothing, or <see langword="null"/> when it does or when there is no text.
    /// </summary>
    public string? Refusal { get; init; }
}
