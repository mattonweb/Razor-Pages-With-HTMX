namespace HTMX.Application.Web.Pages.Components.ThemeController;

/// <summary>
/// What the theme controller in the header is drawn with: the choice, and the page a press without HTMX goes back to.
/// </summary>
public sealed record ThemeControl
{
    /// <summary>
    /// The partial view that draws the control, in the layout's header or alone in answer to HTMX.
    /// </summary>
    public const string Partial = "/Pages/Components/ThemeController/_ThemeControl.cshtml";

    /// <summary>
    /// Gets the mode the user chose, whose button is pressed.
    /// </summary>
    required public ThemeChoice Choice { get; init; }

    /// <summary>
    /// Gets the address of the page the control is on, such as <c>/organizations?page=2</c>, which a press without
    /// HTMX loads again.
    /// </summary>
    required public string ReturnUrl { get; init; }
}
