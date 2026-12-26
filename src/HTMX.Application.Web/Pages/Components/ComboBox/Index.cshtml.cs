namespace HTMX.Application.Web.Pages.Components.ComboBox;

using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Combo box page, at /components/combo-box: a text input that suggests matches as the user types, drawn by
/// <see cref="ComboBoxTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// The server searches and draws the suggestions; the application's script only opens them, moves through them and
/// fills the input. The form is a GET form whose text decides, so it works as a plain text input without script. The
/// venue chosen is in the address, and nothing is booked.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view a combo box's suggestions are.
    /// </summary>
    public const string SuggestionsPartial = "_Suggestions";

    /// <summary>
    /// The partial view the form is.
    /// </summary>
    public const string VenueExample = "_VenueExample";

    private const string PageName = "/Components/ComboBox/Index";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the sample form, as it was sent.
    /// </summary>
    public VenueChoice Venue { get; private set; } = new VenueChoice();

    /// <summary>
    /// Shows the page, or answers HTMX with the form, the venue chosen in it.
    /// </summary>
    /// <param name="venue">What was typed, or <see langword="null"/> when the form was not sent.</param>
    /// <param name="venueId">The id of the suggestion chosen, or <see langword="null"/>.</param>
    /// <param name="pick">The id of the venue pressed among those the text could mean, or <see langword="null"/>.</param>
    /// <returns>The page or the form.</returns>
    public IActionResult OnGet(string? venue, long? venueId, long? pick)
    {
        HtmxHeaders.VaryByRequestType(this.Response);
        bool isPartial = HtmxHeaders.IsPartialRequest(this.Request);
        this.HeadingFocused = !isPartial && HtmxHeaders.IsHtmxRequest(this.Request);
        if (this.Request.Query.ContainsKey(nameof(venue)))
        {
            this.Venue = Choose(venue, venueId, pick, !this.HeadingFocused);
        }

        if (!isPartial)
        {
            return this.Page();
        }

        HtmxHeaders.ReplaceAddress(this.Response, this.AddressOf(this.Venue));
        return this.Partial(VenueExample, this.Venue);
    }

    /// <summary>
    /// Suggests venues for what is typed.
    /// </summary>
    /// <param name="venue">What is typed.</param>
    /// <param name="venueId">The id of the venue chosen, or <see langword="null"/>.</param>
    /// <returns>The suggestions, for HTMX to put under the input.</returns>
    public IActionResult OnGetSuggest(string? venue, long? venueId)
    {
        return this.Partial(SuggestionsPartial, ComboSearch.Suggest(Venues.List, venue, venueId));
    }

    /// <summary>
    /// Chooses the venue pressed, or else the one the text names.
    /// </summary>
    /// <param name="text">What was typed.</param>
    /// <param name="id">The id of the suggestion chosen, or <see langword="null"/>.</param>
    /// <param name="pick">The id of the venue pressed, or <see langword="null"/>.</param>
    /// <param name="isFocused">Whether the input takes the keyboard.</param>
    /// <returns>The form as it now is.</returns>
    private static VenueChoice Choose(string? text, long? id, long? pick, bool isFocused)
    {
        ComboOption? picked = Venues.List.All.FirstOrDefault(option => option.Id == pick);
        ComboMatch match = picked is null
            ? ComboSearch.Match(Venues.List, text, id)
            : new ComboMatch { Chosen = picked };
        if (match is { Chosen: null, Refusal: null })
        {
            match = new ComboMatch { Refusal = "Choose a venue." };
        }

        return new VenueChoice { Text = match.Chosen?.Name ?? text, Match = match, IsFocused = isFocused };
    }

    /// <summary>
    /// Writes the address that shows a choice.
    /// </summary>
    /// <param name="choice">The choice.</param>
    /// <returns>The address.</returns>
    private string AddressOf(VenueChoice choice)
    {
        Dictionary<string, string?> values = new Dictionary<string, string?>
        {
            ["venue"] = choice.Text,
            ["venueId"] = choice.Match.Chosen is ComboOption chosen ? ListQuery.Number(chosen.Id) : null,
        };
        return this.Url.Page(PageName, values) ?? string.Empty;
    }
}
