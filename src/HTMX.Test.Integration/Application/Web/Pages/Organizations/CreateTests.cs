namespace HTMX.Test.Integration.Application.Web.Pages.Organizations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the form that creates an organization, at /organizations/create, run through the
/// whole application: what a save answers with HTMX and without it, and what a refused save answers.
/// </summary>
[TestClass]
public sealed class CreateTests : IDisposable
{
    #region Private Fields

    // The form's address, which it also posts to.
    private const string CreateAddress = "/organizations/create";

    private const string Sorted = "/organizations?sort=updated&dir=descending";

    // The second page of the sorted list, whichever record it starts after.
    private static readonly Regex SecondPage = new Regex(
        "after=\\d+$",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that a save HTMX sends passes the antiforgery check and answers 204 with HX-Location
    /// naming the list, in the view the form's address carries.
    /// </summary>
    [TestMethod]
    public async Task Post_ByHtmx_Answers204AndLoadsTheList()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, CreateAddress).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, Fields("Integration Industries"));

        // Act (When)
        Answer answer = await Requests
            .PostAsync(browser, CreateAddress + "?filter=co&sort=industry", HtmxRequest.Partial, form)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NoContent, "/organizations?filter=co&sort=industry"),
            (answer.Status, answer.Headers["HX-Location"]),
            "HTMX should get nothing to swap and the list to load.");
    }

    /// <summary>
    /// Integration test to verify that the same save sent by the browser on its own is redirected to the list, so
    /// that refreshing it does not post again, and that the list shows the toast, which links to the new organization, at
    /// the first identifier after the seed's.
    /// </summary>
    [TestMethod]
    public async Task Post_WithoutHtmx_RedirectsToTheList()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, CreateAddress).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, Fields("Integration Industries"));

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, CreateAddress, HtmxRequest.None, form)
            .ConfigureAwait(false);
        Answer list = await Requests.GetAsync(browser, "/organizations", HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, "/organizations"),
            (answer.Status, answer.Headers["Location"]),
            "The browser should be redirected to the list.");
        Assert.Contains(
            "id=\"toast-link\" href=\"/organizations/11001\"",
            list.Body,
            "The list should show a toast that links to the new organization.");
    }

    /// <summary>
    /// Integration test to verify that a save HTMX sends without a name is refused with 422 and the fields alone,
    /// with the message, so that the dialog around them stays open.
    /// </summary>
    [TestMethod]
    public async Task Post_NameMissingByHtmx_Answers422WithTheFieldsAlone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, CreateAddress).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, Fields(string.Empty));

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, CreateAddress, HtmxRequest.Partial, form)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, false),
            (answer.Status, Html.IsWholePage(answer.Body)),
            "A refused save should get 422 and the form, not a page.");
        Assert.Contains(
            "Enter a name.",
            answer.Body,
            "The form should say what to correct.");
        Assert.DoesNotContain(
            "<form",
            answer.Body,
            "The form around the fields should stay as it is.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that New organization opens a dialog over the list sorted and paged since the page
    /// loaded, that Escape gives the keyboard back to the button, that a refused save leaves the dialog open, and that a
    /// save comes back to the same view with a toast that links to the new organization.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Add_WithHtmx_StaysOnTheListAsItWas()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            ILocator modal = page.Locator("dialog:modal");
            ILocator save = modal.Locator("button[type=submit]");
            await page.GotoAsync("/organizations").ConfigureAwait(false);
            await page.ClickAsync("#organization-sort-updated").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Sorted).ConfigureAwait(false);
            await page.ClickAsync("#organization-list a[rel=next]").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, SecondPage).ConfigureAwait(false);
            string view = new Uri(page.Url).PathAndQuery;

            // Act (When)
            await page.ClickAsync("#organization-new").ConfigureAwait(false);
            string first = await PageWaits.ForFocusAsync(page, "Input_Name").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            string back = await PageWaits.ForFocusAsync(page, "organization-new").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, "Input_Name").ConfigureAwait(false);
            await page.FillAsync("#Input_Name", "Zebra Sample").ConfigureAwait(false);
            await save.ClickAsync().ConfigureAwait(false);
            await modal.Locator("[aria-invalid=true]").First.WaitForAsync().ConfigureAwait(false);
            await page.SelectOptionAsync("#Input_Industry", new SelectOptionValue { Label = "Manufacturing" }).ConfigureAwait(false);
            await save.ClickAsync().ConfigureAwait(false);
            await page.Locator("#toast-link").WaitForAsync().ConfigureAwait(false);
            string returned = new Uri(page.Url).PathAndQuery;
            int open = await modal.CountAsync().ConfigureAwait(false);
            await page.ClickAsync("#toast-link").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, "/organizations/11001").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Input_Name", "organization-new", view, 0),
                (first, back, returned, open),
                "The list should come back as it was, with the dialog gone.");
            string[] errors = [.. edge.ConsoleErrors.Where(static error => !error.Contains("422", StringComparison.Ordinal))];
            Assert.IsEmpty(
                errors,
                "The console should report nothing but the refused save: " + string.Join(" | ", errors));
        }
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
    /// Builds the form's fields: a name, and an industry, which the form also requires.
    /// </summary>
    /// <param name="name">The organization's name, or empty for none.</param>
    /// <returns>The fields, by name.</returns>
    private static Dictionary<string, string> Fields(string name)
    {
        return new Dictionary<string, string>
        {
            ["Input.Name"] = name,
            ["Input.Industry"] = "Manufacturing",
        };
    }

    #endregion Private Methods
}
