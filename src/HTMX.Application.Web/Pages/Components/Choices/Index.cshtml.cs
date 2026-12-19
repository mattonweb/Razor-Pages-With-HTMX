namespace HTMX.Application.Web.Pages.Components.Choices;

using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Choices page, at /components/choices: invented meeting rooms narrowed by what each has, chosen as choices
/// drawn by <see cref="ChoicesTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
/// <remarks>
/// The choices are in the query string, one <c>has</c> value each, so each set of choices has its own address. HTMX
/// sends the form as a choice changes and asks for the sample's card alone; without HTMX the form's Apply button sends
/// it and the page loads.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleRoomsPartial = "_SampleRooms";

    /// <summary>
    /// The query string's key, which holds one value for each choice made.
    /// </summary>
    public const string HasKey = "has";

    /// <summary>
    /// The id of the empty list's Clear choices link, by which the page knows that the link sent a request.
    /// </summary>
    public const string ClearChoicesId = "sample-clear-choices";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when HTMX asked for the sample's card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the first choice takes the focus, as it does when HTMX sent the empty list's
    /// Clear choices: the link is not in the card its answer draws, and the choices are where the user goes on from.
    /// </summary>
    public bool ChoicesFocused { get; private set; }

    /// <summary>
    /// Gets the choices made, in the order they are shown.
    /// </summary>
    public IReadOnlyList<ChoicesFeature> Chosen { get; private set; } = [];

    /// <summary>
    /// Gets the sample list's rows: the rooms that have everything chosen, in order of name.
    /// </summary>
    public IReadOnlyList<ChoicesSample> Rows { get; private set; } = ChoicesSamples.Rooms;

    /// <summary>
    /// Shows the page, or the sample's card alone when HTMX asked for it, with the rooms that have everything the query
    /// string chose. A value that names nothing a room may have is left out.
    /// </summary>
    /// <param name="has">The choices made, as sent.</param>
    /// <returns>The sample's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = HasKey)] string[]? has)
    {
        string[] sent = has ?? [];
        this.Chosen = [.. ChoicesSamples.Features.Where(feature => sent.Contains(feature.Key))];
        this.Rows = [.. ChoicesSamples.Rooms.Where(room => this.Chosen.All(room.Features.Contains))];

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.ChoicesFocused = HtmxHeaders.IsSentBy(this.Request, ClearChoicesId);
            return this.Partial(SampleRoomsPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Says whether a choice is made, for its checkbox.
    /// </summary>
    /// <param name="feature">The choice.</param>
    /// <returns><see langword="true"/> when it is chosen.</returns>
    public bool IsChosen(ChoicesFeature feature)
    {
        return this.Chosen.Contains(feature);
    }
}
