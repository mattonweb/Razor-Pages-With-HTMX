namespace HTMX.Application.Web.Pages.Components.MultiSelect;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.ComboBox;

/// <summary>
/// Adds people to the Multi-select page's sample and takes them away.
/// </summary>
public static class PeopleChoices
{
    /// <summary>
    /// The id of the input, which takes the keyboard once someone was added.
    /// </summary>
    public const string InputId = "find";

    /// <summary>
    /// Reads the people chosen, in the order given.
    /// </summary>
    /// <param name="ids">Their ids. One nobody has is left out.</param>
    /// <returns>The people.</returns>
    public static IReadOnlyList<ComboOption> Read(IEnumerable<long> ids)
    {
        return
        [
            .. ids.Distinct()
                .Select(static id => Colleagues.List.All.FirstOrDefault(person => person.Id == id))
                .OfType<ComboOption>(),
        ];
    }

    /// <summary>
    /// Gives the people who can still be chosen.
    /// </summary>
    /// <param name="chosen">The people chosen.</param>
    /// <returns>The others.</returns>
    public static ComboList Others(IReadOnlyList<ComboOption> chosen)
    {
        return Colleagues.List with { All = [.. Colleagues.List.All.Except(chosen)] };
    }

    /// <summary>
    /// Takes someone away. The keyboard goes to the next tag's Remove, else the one before, else the input.
    /// </summary>
    /// <param name="chosen">The people chosen.</param>
    /// <param name="id">The id of the one to take away.</param>
    /// <param name="text">What the input holds, which stays.</param>
    /// <returns>The form after it.</returns>
    public static PeopleChoice Remove(IReadOnlyList<ComboOption> chosen, long id, string? text)
    {
        ArgumentNullException.ThrowIfNull(chosen);
        ComboOption? removed = chosen.FirstOrDefault(person => person.Id == id);
        List<ComboOption> left = [.. chosen.Where(person => person.Id != id)];
        int position = chosen.TakeWhile(person => person.Id != id).Count();
        ComboOption? next = left.ElementAtOrDefault(Math.Min(position, left.Count - 1));
        return new PeopleChoice
        {
            Chosen = left,
            Text = text,
            Said = removed is null ? null : $"{removed.Name} removed.",
            FocusedId = next is null ? InputId : RemoveId(next),
        };
    }

    /// <summary>
    /// Adds the person the text names.
    /// </summary>
    /// <param name="chosen">The people chosen.</param>
    /// <param name="text">What was typed.</param>
    /// <param name="id">The id of the suggestion chosen, or <see langword="null"/>.</param>
    /// <returns>The form after it.</returns>
    public static PeopleChoice Add(IReadOnlyList<ComboOption> chosen, string? text, long? id)
    {
        ArgumentNullException.ThrowIfNull(chosen);
        ComboMatch match = ComboSearch.Match(Colleagues.List, text, id);
        PeopleChoice choice = new PeopleChoice { Chosen = chosen, Text = text, FocusedId = InputId };
        if (match.Chosen is not ComboOption person)
        {
            return choice with { Refusal = match.Refusal, Candidates = [.. match.Candidates.Except(chosen)] };
        }

        return chosen.Contains(person)
            ? choice with { Refusal = $"{person.Name} is already chosen." }
            : choice with { Chosen = [.. chosen, person], Text = null, Said = $"{person.Name} added." };
    }

    /// <summary>
    /// Adds the person pressed among those the text could mean.
    /// </summary>
    /// <param name="chosen">The people chosen.</param>
    /// <param name="id">The id of the person pressed.</param>
    /// <returns>The form after it.</returns>
    public static PeopleChoice Pick(IReadOnlyList<ComboOption> chosen, long id)
    {
        ComboOption? person = Colleagues.List.All.FirstOrDefault(other => other.Id == id);
        return Add(chosen, person?.Name, id);
    }

    /// <summary>
    /// Leaves the keyboard alone, as on a page a boosted link loaded, whose heading takes it.
    /// </summary>
    /// <param name="choice">The form.</param>
    /// <returns>The same form, taking no keyboard.</returns>
    public static PeopleChoice WithoutFocus(PeopleChoice choice)
    {
        ArgumentNullException.ThrowIfNull(choice);
        return choice with { FocusedId = null };
    }

    /// <summary>
    /// Marks the form as an answer to HTMX, which fills in the line under it.
    /// </summary>
    /// <param name="choice">The form.</param>
    /// <returns>The same form, as an answer.</returns>
    public static PeopleChoice AsAnswer(PeopleChoice choice)
    {
        ArgumentNullException.ThrowIfNull(choice);
        return choice with { IsAnswer = true };
    }

    /// <summary>
    /// Gives the id of the button that takes someone away.
    /// </summary>
    /// <param name="person">The person.</param>
    /// <returns>The id.</returns>
    public static string RemoveId(ComboOption person)
    {
        ArgumentNullException.ThrowIfNull(person);
        return $"remove-{person.Id}";
    }
}
