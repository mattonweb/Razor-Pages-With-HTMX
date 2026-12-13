namespace HTMX.Test.Integration.Application.Web.Pages.Components.PhoneFrame;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Phone frame page, at /components/phone-frame, run through the whole
/// application: the first organizations on a phone's screen, in a frame drawn by the phone frame's tag helper, which
/// sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/phone-frame";

    // An element that still carries the phone-frame attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+phone-frame[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The frame: a figure, then the caption that names it.
    private static readonly Regex Caption = new Regex(
        "<figure[^>]*>.*<figcaption[^>]*>\\s*(?<caption>[^<]*?)\\s*</figcaption>\\s*</figure>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // An organization's row on the screen: a link to its page.
    private static readonly Regex Organization = new Regex(
        "<a href=\"/organizations/[0-9]+\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The speaker, hidden from assistive technology, right before the screen.
    private static readonly Regex Speaker = new Regex(
        "<span(?=[^>]*\\saria-hidden=\"true\")[^>]*></span>\\s*<div",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, the frame named by its caption,
    /// its speaker hidden, and the screen showing five organizations, each a link to its page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsFiveOrganizationsOnThePhone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string caption = Caption.Match(page.Body).Groups["caption"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("The first 5 organizations, on a phone", 1, 5),
            (caption, Speaker.Count(page.Body), Organization.Count(page.Body)),
            "The frame should be named by its caption, its speaker hidden, with five organizations on its screen.");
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
