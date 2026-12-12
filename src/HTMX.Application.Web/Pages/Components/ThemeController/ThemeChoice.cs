namespace HTMX.Application.Web.Pages.Components.ThemeController;

/// <summary>
/// The mode a user chose for every page in the theme controller.
/// </summary>
public enum ThemeChoice
{
    /// <summary>
    /// The operating system's mode, light or dark, whichever it is set to: the choice until the user makes another.
    /// </summary>
    System,

    /// <summary>
    /// Light, whatever the operating system is set to.
    /// </summary>
    Light,

    /// <summary>
    /// Dark, whatever the operating system is set to.
    /// </summary>
    Dark,
}
