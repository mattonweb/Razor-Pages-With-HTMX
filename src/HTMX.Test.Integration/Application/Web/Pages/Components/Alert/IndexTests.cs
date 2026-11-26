namespace HTMX.Test.Integration.Application.Web.Pages.Components.Alert;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Alert page, at /components/alert, run through the whole application: the alert
/// in each of its tones, drawn by the alert's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/alert";

    // An element that still carries the alert attribute, which the alert's tag helper takes away when it draws one.
    // The role="alert" attribute does not count, since its name is role.
    private static readonly Regex UndrawnAlert = new Regex(
        "<[a-z]+\\b[^>]*\\salert[=\\s>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An alert the tag helper drew, by the line every tone has, and its tone, by the fill that follows the line.
    private static readonly Regex DrawnAlert = new Regex(
        "class=\"[^\"]*\\bborder-[a-z]+-line\\b[^\"]*\\bbg-(?<tone>neutral|info|success|warning|danger)-subtle\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the alert's tag helper, found by the application in its new folder, draws one alert in
    /// each tone, in the brand's order, leaving no element with the attribute that names an alert or one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsAnAlertInEachTone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnAlert.Count(page.Body);
        IEnumerable<string> tones = DrawnAlert.Matches(page.Body).Select(static match => match.Groups["tone"].Value);
        string drawn = string.Join(" ", tones);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, "neutral info warning success danger"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with an alert in each tone drawn by the tag helper.");
    }

    /// <summary>
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods
}
