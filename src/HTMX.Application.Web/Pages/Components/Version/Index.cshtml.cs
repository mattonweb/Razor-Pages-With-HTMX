namespace HTMX.Application.Web.Pages.Components.Version;

using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Version badge page, at /components/version: a version number in the brand violet, drawn by
/// <see cref="VersionTagHelper"/>, which sits beside this page, so that the component is one folder, with the versions
/// of an invented record and some longer numbers.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The version the invented record is at now, whose badge is filled.
    /// </summary>
    public const int CurrentVersion = 5;

    // The value of a badge's attribute for the current version, which fills it.
    private const string CurrentLook = "current";

    /// <summary>
    /// Gets every version of the invented record, newest first, as a record's history lists them: the current one
    /// down to the first.
    /// </summary>
    public static IReadOnlyList<int> Versions { get; } = [.. Enumerable.Range(1, CurrentVersion).OrderDescending()];

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Chooses a version's look as the page is drawn, as a record's history does: <c>current</c> for the current
    /// version, and an empty value for any other, since a null one would leave the attribute out and the badge
    /// undrawn.
    /// </summary>
    /// <param name="version">The version's number.</param>
    /// <returns>The value of the badge's <c>version</c> attribute.</returns>
    public static string LookOf(int version)
    {
        return version == CurrentVersion ? CurrentLook : string.Empty;
    }

    /// <summary>
    /// Shows the page.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
