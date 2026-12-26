namespace HTMX.Application.Web.Pages.Components.MultiSelect;

using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.ComboBox;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;

/// <summary>
/// The Multi-select page, at /components/multi-select: several values from a long list, each a tag, drawn by
/// <see cref="MultiSelectTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// The people chosen travel in the form, one hidden input in each tag, and the server draws the form again after each
/// press, with HTMX and without it. They are in the address too, so the page loads as it was left. Nobody is invited.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view the form is, and the line under it.
    /// </summary>
    public const string PeopleExample = "_PeopleExample";

    /// <summary>
    /// The partial view a combo box's suggestions are, from the Combo box's folder.
    /// </summary>
    public const string SuggestionsPartial = "ComboBox/_Suggestions";

    private const string PageName = "/Components/MultiSelect/Index";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the sample form.
    /// </summary>
    public PeopleChoice People { get; private set; } = new PeopleChoice();

    /// <summary>
    /// Shows the page, or answers HTMX with the form, after what was pressed.
    /// </summary>
    /// <param name="person">The ids of the people chosen, or none at first, when two are.</param>
    /// <param name="find">What was typed, or <see langword="null"/> when the form was not sent.</param>
    /// <param name="findId">The id of the suggestion chosen, or <see langword="null"/>.</param>
    /// <param name="pick">The id of the person pressed among those the text could mean, or
    /// <see langword="null"/>.</param>
    /// <param name="remove">The id of the person to take away, or <see langword="null"/>.</param>
    /// <returns>The page or the form.</returns>
    public IActionResult OnGet(long[]? person, string? find, long? findId, long? pick, long? remove)
    {
        HtmxHeaders.VaryByRequestType(this.Response);
        bool isPartial = HtmxHeaders.IsPartialRequest(this.Request);
        this.HeadingFocused = !isPartial && HtmxHeaders.IsHtmxRequest(this.Request);
        this.People = this.Read(person ?? [], find, findId, remove);
        if (pick is long id)
        {
            this.People = PeopleChoices.Pick(PeopleChoices.Read(person ?? []), id);
        }

        if (this.HeadingFocused)
        {
            this.People = PeopleChoices.WithoutFocus(this.People);
        }

        if (!isPartial)
        {
            return this.Page();
        }

        HtmxHeaders.ReplaceAddress(this.Response, this.AddressOf(this.People));
        return this.Partial(PeopleExample, PeopleChoices.AsAnswer(this.People));
    }

    /// <summary>
    /// Suggests people for what is typed, leaving out those chosen.
    /// </summary>
    /// <param name="person">The ids of the people chosen.</param>
    /// <param name="find">What is typed.</param>
    /// <returns>The suggestions, for HTMX to put under the box.</returns>
    public IActionResult OnGetSuggest(long[]? person, string? find)
    {
        ComboList others = PeopleChoices.Others(PeopleChoices.Read(person ?? []));
        return this.Partial(SuggestionsPartial, ComboSearch.Suggest(others, find, null));
    }

    /// <summary>
    /// Reads the form as it was sent and does what was pressed.
    /// </summary>
    /// <param name="ids">The ids of the people chosen.</param>
    /// <param name="find">What was typed, or <see langword="null"/>.</param>
    /// <param name="findId">The id of the person chosen, or <see langword="null"/>.</param>
    /// <param name="remove">The id of the person to take away, or <see langword="null"/>.</param>
    /// <returns>The form after it.</returns>
    private PeopleChoice Read(long[] ids, string? find, long? findId, long? remove)
    {
        bool isFirst = this.Request.Query.Count == 0;
        IReadOnlyList<ComboOption> chosen = PeopleChoices.Read(isFirst ? [10011, 10013] : ids);
        if (remove is long id)
        {
            return PeopleChoices.Remove(chosen, id, find);
        }

        return this.Request.Query.ContainsKey(nameof(find))
            ? PeopleChoices.Add(chosen, find, findId)
            : new PeopleChoice { Chosen = chosen };
    }

    /// <summary>
    /// Writes the address that shows a choice of people.
    /// </summary>
    /// <param name="choice">The choice.</param>
    /// <returns>The address, which says when nobody is chosen, since an address with no people shows the first
    /// two.</returns>
    private string AddressOf(PeopleChoice choice)
    {
        string[] ids = choice.Chosen.Count == 0
            ? ["0"]
            : [.. choice.Chosen.Select(static person => ListQuery.Number(person.Id))];
        return this.Url.Page(PageName, new RouteValueDictionary { ["person"] = ids }) ?? string.Empty;
    }
}
