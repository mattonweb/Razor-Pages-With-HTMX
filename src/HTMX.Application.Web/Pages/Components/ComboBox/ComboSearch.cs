namespace HTMX.Application.Web.Pages.Components.ComboBox;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Searches the records a combo box chooses from: what to suggest while the user types, and which record the text
/// names once it is sent.
/// </summary>
/// <remarks>
/// The text is what counts, never the id beside it, which the application's script fills in with a suggestion. So the
/// field means what the user can see in it, whether or not script ran. The id only tells apart records of one name.
/// </remarks>
public static class ComboSearch
{
    /// <summary>
    /// The most suggestions that show at once.
    /// </summary>
    public const int Most = 8;

    /// <summary>
    /// Finds what to suggest: the records whose name or detail holds the text, those whose name starts with it first,
    /// or every record when there is no text, or when it is the name of the one chosen, so that the others are a press
    /// away.
    /// </summary>
    /// <param name="list">The records to choose from.</param>
    /// <param name="text">What is typed.</param>
    /// <param name="chosenId">The id of the record chosen, or <see langword="null"/>.</param>
    /// <returns>The suggestions.</returns>
    public static ComboSuggestions Suggest(ComboList list, string? text, long? chosenId)
    {
        ArgumentNullException.ThrowIfNull(list);
        string typed = Trimmed(text);
        ComboOption? chosen = Named(list, typed, chosenId);
        List<ComboOption> found = Find(list, chosen is null ? typed : string.Empty);
        return new ComboSuggestions
        {
            From = list,
            Options = [.. found.Take(Most)],
            Matching = found.Count,
            Text = typed,
            ChosenId = chosen?.Id,
        };
    }

    /// <summary>
    /// Finds the record the text names: the one with the id when the text is its name, the only one of that name, or
    /// the only one that holds the text.
    /// </summary>
    /// <param name="list">The records to choose from.</param>
    /// <param name="text">The text sent.</param>
    /// <param name="chosenId">The id sent with it, or <see langword="null"/>.</param>
    /// <returns>The record, or the ones it could be.</returns>
    public static ComboMatch Match(ComboList list, string? text, long? chosenId)
    {
        ArgumentNullException.ThrowIfNull(list);
        string typed = Trimmed(text);
        if (typed.Length == 0)
        {
            return new ComboMatch();
        }

        ComboOption? named = Named(list, typed, chosenId);
        if (named is not null)
        {
            return new ComboMatch { Chosen = named };
        }

        List<ComboOption> found = Find(list, typed);
        List<ComboOption> exact = found.FindAll(option => IsNamed(option, typed));
        return Decide(list, typed, exact.Count > 0 ? exact : found);
    }

    /// <summary>
    /// Chooses the only record found, or says why none was chosen.
    /// </summary>
    /// <param name="list">The records to choose from.</param>
    /// <param name="typed">The text sent.</param>
    /// <param name="found">The records it could mean.</param>
    /// <returns>The record, or the ones it could be.</returns>
    private static ComboMatch Decide(ComboList list, string typed, List<ComboOption> found)
    {
        return found.Count switch
        {
            0 =>
                new ComboMatch { Refusal = $"No {list.One} matches \u201c{typed}\u201d." },
            1 =>
                new ComboMatch { Chosen = found[0] },
            _ =>
                new ComboMatch
                {
                    Candidates = [.. found.Take(Most)],
                    Refusal = $"{found.Count} {list.Several} match \u201c{typed}\u201d. Choose one.",
                },
        };
    }

    /// <summary>
    /// Finds the records whose name or detail holds the text, those whose name starts with it first.
    /// </summary>
    /// <param name="list">The records to choose from.</param>
    /// <param name="typed">The text, or an empty one for every record.</param>
    /// <returns>The records.</returns>
    private static List<ComboOption> Find(ComboList list, string typed)
    {
        return
        [
            .. list.All
                .Where(option => Holds(option.Name, typed) || Holds(option.Detail, typed))
                .OrderByDescending(option => option.Name.StartsWith(typed, StringComparison.CurrentCultureIgnoreCase))
                .ThenBy(static option => option.Name, StringComparer.CurrentCultureIgnoreCase),
        ];
    }

    /// <summary>
    /// Finds the record with an id, when the text is its name.
    /// </summary>
    /// <param name="list">The records to choose from.</param>
    /// <param name="typed">The text.</param>
    /// <param name="id">The id, or <see langword="null"/>.</param>
    /// <returns>The record, or <see langword="null"/>.</returns>
    private static ComboOption? Named(ComboList list, string typed, long? id)
    {
        return list.All.FirstOrDefault(option => option.Id == id && IsNamed(option, typed));
    }

    private static bool IsNamed(ComboOption option, string typed)
    {
        return string.Equals(option.Name, typed, StringComparison.CurrentCultureIgnoreCase);
    }

    private static bool Holds(string words, string typed)
    {
        return words.Contains(typed, StringComparison.CurrentCultureIgnoreCase);
    }

    private static string Trimmed(string? text)
    {
        return text?.Trim() ?? string.Empty;
    }
}
