namespace HTMX.Application.Web.Pages.Components.ComboBox;

using System.Collections.Generic;

/// <summary>
/// The suggestions a combo box shows for what is typed in it.
/// </summary>
public sealed record ComboSuggestions
{
    /// <summary>
    /// Gets the records the combo box chooses from.
    /// </summary>
    required public ComboList From { get; init; }

    /// <summary>
    /// Gets the suggestions that show, at most <see cref="ComboSearch.Most"/>.
    /// </summary>
    required public IReadOnlyList<ComboOption> Options { get; init; }

    /// <summary>
    /// Gets how many records match, those that do not show included.
    /// </summary>
    required public int Matching { get; init; }

    /// <summary>
    /// Gets what was typed, with no space around it.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets the id of the record already chosen, or <see langword="null"/>.
    /// </summary>
    public long? ChosenId { get; init; }

    /// <summary>
    /// Gets how many match, in words, which a screen reader reads as it changes.
    /// </summary>
    public string Count => this.Matching switch
    {
        0 =>
            $"No {this.From.One} matches.",
        1 =>
            $"1 {this.From.One}.",
        _ =>
            $"{this.Matching} {this.From.Several}.",
    };
}
