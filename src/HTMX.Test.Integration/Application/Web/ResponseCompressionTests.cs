namespace HTMX.Test.Integration.Application.Web;

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using HTMX.Application.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the compression of the pages' HTML, run through the whole application: a page and a
/// partial are compressed for a browser that takes it, though not in Development, and the antiforgery token, a
/// secret the HTML holds, is written differently in each answer, which is what makes compressing it over HTTPS safe.
/// </summary>
[TestClass]
public sealed class ResponseCompressionTests : IDisposable
{
    #region Private Fields

    private const string Address = "/organizations";

    // What a browser says it takes, over HTTPS.
    private static readonly Dictionary<string, string> TakesBrotli = new Dictionary<string, string>
    {
        ["Accept-Encoding"] = "gzip, deflate, br",
    };

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that, outside Development, the HTML is compressed over HTTPS, a whole page and the
    /// partial HTMX asks for alike, and says that it varies by what the browser takes.
    /// </summary>
    /// <param name="kindName">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), DisplayName = "A whole page")]
    [DataRow(nameof(HtmxRequest.Partial), DisplayName = "A partial")]
    public async Task Get_InProduction_CompressesTheHtml(string kindName)
    {
        // Arrange (Given)
        HtmxRequest kind = Enum.Parse<HtmxRequest>(kindName);
        using (WebApplicationFactory<Program> production = this._application.WithWebHostBuilder(
            static builder => builder.UseEnvironment(Environments.Production)))
        using (HttpClient browser = production.CreateClient(SecureClient()))
        {
            // Act (When)
            Answer answer = await Requests.GetAsync(browser, Address, kind, TakesBrotli).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "br",
                answer.Headers.GetValueOrDefault("Content-Encoding"),
                "The HTML should be compressed.");
            Assert.Contains(
                "Accept-Encoding",
                answer.Headers.GetValueOrDefault("Vary", string.Empty),
                "A cache should keep the compressed answer apart from the plain one.");
        }
    }

    /// <summary>
    /// Integration test to verify that the HTML is not compressed in Development, where hot reload adds its script to
    /// it on its way out.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_InDevelopment_LeavesTheHtmlPlain()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateClient(SecureClient());

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, Address, HtmxRequest.None, TakesBrotli).ConfigureAwait(false);

        // Assert (Then)
        Assert.IsFalse(answer.Headers.ContainsKey("Content-Encoding"), "Hot reload needs the HTML as plain text.");
    }

    /// <summary>
    /// Integration test to verify that the same browser is given a differently written antiforgery token by each
    /// answer, so that the sizes of compressed answers give nothing of it away.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ThePageTwice_WritesTheTokenDifferently()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        string first = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        string second = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreNotEqual(first, second, "A token that stayed the same could be guessed from compressed answers.");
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
    /// Makes the options of a client that asks over HTTPS, where ASP.NET Core compresses only when told to.
    /// </summary>
    /// <returns>The options.</returns>
    private static WebApplicationFactoryClientOptions SecureClient()
    {
        return new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"),
        };
    }

    #endregion Private Methods
}
