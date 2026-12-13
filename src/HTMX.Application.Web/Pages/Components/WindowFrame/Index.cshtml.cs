namespace HTMX.Application.Web.Pages.Components.WindowFrame;

using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Window frame page, at /components/window-frame: this application seen from outside a browser, as the console
/// that runs it and as a program's About box, each in a frame drawn by <see cref="WindowFrameTagHelper"/>, which sits
/// beside this page, so that the component is one folder, under a title bar that names it. It needs no HTMX.
/// </summary>
/// <remarks>
/// The console shows the address the application listens on as the scheme and host this page was asked for, and the
/// About box the runtime the application runs on, so that each says what is true wherever the application runs.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The console window's title.
    /// </summary>
    public const string ConsoleTitle = "Terminal: dotnet run";

    /// <summary>
    /// The About box's title.
    /// </summary>
    public const string AboutTitle = "About HTMLX Pages";

    /// <summary>
    /// Gets the runtime the application runs on, such as <c>.NET 10.0.1</c>.
    /// </summary>
    public static string Runtime => RuntimeInformation.FrameworkDescription;

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the address the console says the application listens on: the scheme and host this page was asked for,
    /// such as <c>http://localhost:5049</c>.
    /// </summary>
    public string ListeningOn => this.Request.Scheme + "://" + this.Request.Host.Value;

    /// <summary>
    /// Shows the page, its heading focused when HTMX loaded it.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
