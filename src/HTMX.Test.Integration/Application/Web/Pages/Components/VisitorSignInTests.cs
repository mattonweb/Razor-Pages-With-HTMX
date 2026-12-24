namespace HTMX.Test.Integration.Application.Web.Pages.Components;

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the visitor's sign-in page, at /components/visitor-sign-in, run through the whole
/// application: a sign-in goes back only to a page of this site.
/// </summary>
[TestClass]
public sealed class VisitorSignInTests : IDisposable
{
    #region Private Fields

    // The sign-in page, and where a sign-in goes when it may not go where it was told.
    private const string Address = "/components/visitor-sign-in";
    private const string DefaultPage = "/components/app-shell";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that a sign-in told to go back to another site, or to an address the browser would
    /// read as another site's, goes to the App shell page instead, with HTMX and without it.
    /// </summary>
    /// <param name="returnUrl">The address the sign-in is told to go back to.</param>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow("https://elsewhere.example/", nameof(HtmxRequest.None), DisplayName = "Another site, without HTMX")]
    [DataRow("//elsewhere.example/", nameof(HtmxRequest.None), DisplayName = "A protocol-relative address")]
    [DataRow("https://elsewhere.example/", nameof(HtmxRequest.Boosted), DisplayName = "Another site, with HTMX")]
    public async Task Post_SignInToAnotherSite_GoesToTheAppShellPageInstead(string returnUrl, string kind)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(
            token,
            [new KeyValuePair<string, string>("ReturnUrl", returnUrl)]);

        // Act (When)
        HtmxRequest sender = Enum.Parse<HtmxRequest>(kind);
        Answer answer = await Requests.PostAsync(browser, Address, sender, form).ConfigureAwait(false);
        string header = sender == HtmxRequest.None ? "Location" : "HX-Location";

        // Assert (Then)
        Assert.AreEqual(
            DefaultPage,
            answer.Headers[header],
            "The sign-in should go to the App shell page, not to another site.");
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
