namespace HTMX.Application.Web.Pages.Components.MultiSelect;

using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components.ComboBox;

/// <summary>
/// The Multi-select page's sample form, after what it was sent.
/// </summary>
public sealed record PeopleChoice
{
    /// <summary>
    /// Gets the people chosen, in the order they were.
    /// </summary>
    public IReadOnlyList<ComboOption> Chosen { get; init; } = [];

    /// <summary>
    /// Gets what the input holds: nothing once it has added someone, or what was typed.
    /// </summary>
    public string? Text { get; init; }

    /// <summary>
    /// Gets why the text added nobody, or <see langword="null"/>.
    /// </summary>
    public string? Refusal { get; init; }

    /// <summary>
    /// Gets the people the text could mean when it names several.
    /// </summary>
    public IReadOnlyList<ComboOption> Candidates { get; init; } = [];

    /// <summary>
    /// Gets what the press did, such as "Pat Example added.", or <see langword="null"/>.
    /// </summary>
    public string? Said { get; init; }

    /// <summary>
    /// Gets the id of the element that takes the keyboard, or <see langword="null"/> for none.
    /// </summary>
    public string? FocusedId { get; init; }

    /// <summary>
    /// Gets a value indicating whether HTMX asked for the form, so that the line under it, a status line that stays on
    /// the page for a screen reader to hear change, is filled in rather than drawn again.
    /// </summary>
    public bool IsAnswer { get; init; }

    /// <summary>
    /// Gets how many are chosen, in words.
    /// </summary>
    public string Count => this.Chosen.Count switch
    {
        0 =>
            "Nobody is chosen.",
        1 =>
            "1 person is chosen.",
        _ =>
            $"{this.Chosen.Count} people are chosen.",
    };
}
