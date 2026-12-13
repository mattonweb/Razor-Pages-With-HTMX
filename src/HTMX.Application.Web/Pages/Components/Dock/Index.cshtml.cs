namespace HTMX.Application.Web.Pages.Components.Dock;

using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Dock page, at /components/dock: this application's places in a dock along the bottom of a phone's screen,
/// drawn by <see cref="DockTagHelper"/>, which sits beside this page, so that the component is one folder. The place
/// shown is in the query string, so each is a view with its own address.
/// </summary>
/// <remarks>
/// The dock's links ask for the page at another place. HTMX asks for the phone's screen alone and morphs it into the
/// one on the page, so that the link pressed keeps the keyboard and the screen's live region reads the new place out.
/// Without HTMX the links load the whole page.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the place shown.
    /// </summary>
    public const string PlaceKey = "place";

    /// <summary>
    /// The partial view that draws the phone's screen, alone in answer to HTMX or within the page.
    /// </summary>
    public const string ScreenPartial = "_DockScreen";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the screen alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the place shown.
    /// </summary>
    public DockPlace Current { get; private set; } = DockPlaces.All[0];

    /// <summary>
    /// Builds the query string of the view at a place.
    /// </summary>
    /// <param name="place">The place.</param>
    /// <returns>The query string's values: none for the first place.</returns>
    public static Dictionary<string, string> PlaceRouteValues(DockPlace place)
    {
        if (place == DockPlaces.All[0])
        {
            return [];
        }

        return new Dictionary<string, string> { [PlaceKey] = place.Key };
    }

    /// <summary>
    /// Gives a place's link in the dock its id, which it keeps when the screen is drawn again.
    /// </summary>
    /// <param name="place">The place.</param>
    /// <returns>The id, such as <c>dock-users</c>.</returns>
    public static string LinkId(DockPlace place)
    {
        return "dock-" + place.Key;
    }

    /// <summary>
    /// Shows a place: the phone's screen alone when HTMX asked for it, and the whole page otherwise.
    /// </summary>
    /// <param name="place">The place's name; one that names none is the first.</param>
    /// <returns>The screen for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = PlaceKey)] string? place)
    {
        this.Current = DockPlaces.Find(place);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(ScreenPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }
}
