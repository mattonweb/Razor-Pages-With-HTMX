namespace HTMX.Application.Web.Pages.Components.Megamenu;

/// <summary>
/// A link in a megamenu's panel: a component page, by its name, its page and a line about it.
/// </summary>
public sealed record MegamenuLink
{
    /// <summary>
    /// Gets the component's name, such as "Card".
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the page the link leads to, such as "/Components/Card/Index".
    /// </summary>
    required public string Page { get; init; }

    /// <summary>
    /// Gets the line under the name, about the component, such as "The surface every list and form sits on".
    /// </summary>
    required public string About { get; init; }

    /// <summary>
    /// Gets the name of the component's drawing in <c>wwwroot/illustrations.svg</c>, which is its folder's, such as
    /// "TiltCard". Its card on the Components page shows it.
    /// </summary>
    required public string Illustration { get; init; }
}
