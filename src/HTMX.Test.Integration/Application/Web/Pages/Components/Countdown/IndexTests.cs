namespace HTMX.Test.Integration.Application.Web.Pages.Components.Countdown;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Countdown page, at /components/countdown, run through the whole application: a
/// hold on two seats whose time left is drawn by the countdown's tag helper, which sits in the page's own folder, with
/// the hold's end in the query string and the server's clock deciding whether it has passed.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which the form posts to.
    private const string Address = "/components/countdown";

    // An element that still carries the countdown attribute, which the tag helper takes away when it draws one.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+countdown[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The countdown, drawn as a timer, with the seconds it counts down from and what it shows.
    private static readonly Regex Countdown = new Regex(
        "<span(?=[^>]*\\srole=\"timer\")(?=[^>]*\\sclass=\"[^\"]*\\btext-2xl\\b)"
        + "[^>]*\\sdata-countdown-seconds=\"(?<seconds>\\d+)\"[^>]*>\\s*(?<shown>\\d\\d:\\d\\d)\\s*</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The card, asking for itself again when its countdown ends.
    private static readonly Regex AsksAtZero = new Regex(
        "<section(?=[^>]*\\sid=\"hold\")(?=[^>]*\\shx-trigger=\"countdown-ended\")(?=[^>]*\\shx-get=\"[^\"]*until=)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page with a hold ending ten minutes from now arrives whole, with every part
    /// drawn, the countdown a timer counting down from the seconds left, and the card asking for itself at zero.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_RunningHold_DrawsTheCountdown()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string address = AddressUntil(DateTimeOffset.UtcNow.AddMinutes(10));

        // Act (When)
        Answer page = await Requests.GetAsync(browser, address, HtmxRequest.None).ConfigureAwait(false);
        Match countdown = Countdown.Match(page.Body);
        int seconds = int.Parse(countdown.Groups["seconds"].Value, CultureInfo.InvariantCulture);
        int undrawn = UndrawnPart.Count(page.Body);
        bool counting = seconds is > 590 and <= 600;
        bool asks = AsksAtZero.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, counting, asks),
            "The page should arrive whole, every part drawn, counting down ten minutes, and ask again at zero.");
        Assert.AreEqual(
            countdown.Groups["shown"].Value,
            $"{seconds / 60:00}:{seconds % 60:00}",
            "The countdown should show the seconds it counts down from, as minutes and seconds.");
    }

    /// <summary>
    /// Integration test to verify that the card's own request, sent when its countdown ran out after the hold ended,
    /// gets the card ended, with Hold again, and, for the toast region, the toast that says so.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_CountdownRanOutAfterTheHold_AnswersTheCardEndedWithAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string address = AddressUntil(DateTimeOffset.UtcNow.AddMinutes(-1));
        Dictionary<string, string> source = new Dictionary<string, string> { ["HX-Source"] = "section#hold" };

        // Act (When)
        Answer card = await Requests.GetAsync(browser, address, HtmxRequest.Partial, source).ConfigureAwait(false);
        bool ended = card.Body.Contains("Your hold ended at", StringComparison.Ordinal)
            && card.Body.Contains(">Hold again</button>", StringComparison.Ordinal);
        bool toast = card.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && card.Body.Contains("The hold on your seats has ended.", StringComparison.Ordinal);
        bool counting = Countdown.IsMatch(card.Body);
        bool focused = Html.Focused(card.Body, "hold-start");

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true, false, false),
            (card.Status, Html.IsWholePage(card.Body), ended, toast, counting, focused),
            "HTMX should get the card ended, with no countdown, and the toast, the keyboard left where it was.");
    }

    /// <summary>
    /// Integration test to verify that Hold seats sent without HTMX is redirected back to the page with the hold's
    /// end, about a minute from now, in its address, which then counts it down.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_WithoutHtmx_RedirectsToTheHold()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, []);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        string location = answer.Headers["Location"];
        Answer page = await Requests.GetAsync(browser, location, HtmxRequest.None).ConfigureAwait(false);
        int seconds = int.Parse(Countdown.Match(page.Body).Groups["seconds"].Value, CultureInfo.InvariantCulture);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, true, true),
            (answer.Status, location.StartsWith(Address + "?until=", StringComparison.Ordinal), seconds is > 50),
            "The form should redirect to the hold's address, which counts down about a minute.");
    }

    /// <summary>
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Writes the page's address with a hold that ends at a moment, as the page writes it.
    /// </summary>
    /// <param name="until">The moment the hold ends.</param>
    /// <returns>The address.</returns>
    private static string AddressUntil(DateTimeOffset until)
    {
        string moment = until.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
        return $"{Address}?until={Uri.EscapeDataString(moment)}";
    }

    #endregion Private Methods
}
