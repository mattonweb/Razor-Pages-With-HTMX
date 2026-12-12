namespace HTMX.Application.Web.Pages.Components.CodeSample;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Code sample page, at /components/code-sample: the command that starts this application and the controls of the
/// Carousel page, each drawn by <see cref="CodeSampleTagHelper"/>, which sits beside this page, so that the component
/// is one folder. It needs no HTMX; its Copy buttons are the application's script.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws one code sample, for any page that shows one.
    /// </summary>
    public const string SamplePartial = "/Pages/Components/CodeSample/_CodeSample.cshtml";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the page, its heading focused when HTMX loaded it.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
