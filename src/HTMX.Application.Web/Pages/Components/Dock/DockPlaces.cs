namespace HTMX.Application.Web.Pages.Components.Dock;

using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The places in the dock on the Dock page, this application's own, in order; the first is the one shown when the
/// address names none.
/// </summary>
public static class DockPlaces
{
    /// <summary>
    /// Gets every place, in order.
    /// </summary>
    public static IReadOnlyList<DockPlace> All { get; } =
    [
        new DockPlace
        {
            Key = "home",
            Label = "Home",
            Icon = "home",
            Text = "Razor Pages made as interactive as a single-page application by HTMX.",
            Page = "/Index",
            LinkText = "Open the home page",
        },
        new DockPlace
        {
            Key = "organizations",
            Label = "Organizations",
            Icon = "building",
            Text = "Every invented organization, filtered, sorted and paged, each view with an address of its own.",
            Page = "/Organizations/Index",
            LinkText = "Open organizations",
        },
        new DockPlace
        {
            Key = "users",
            Label = "Users",
            Icon = "users",
            Text = "The people who look after the records, and which organizations each one manages.",
            Page = "/Users/Index",
            LinkText = "Open users",
        },
    ];

    /// <summary>
    /// Finds the place a key names.
    /// </summary>
    /// <param name="key">The place's name in the query string, or <see langword="null"/> for none.</param>
    /// <returns>The place, or the first when the key names none.</returns>
    public static DockPlace Find(string? key)
    {
        return All.FirstOrDefault(place => place.Key == key) ?? All[0];
    }
}
