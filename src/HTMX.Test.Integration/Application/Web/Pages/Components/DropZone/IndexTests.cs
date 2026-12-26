namespace HTMX.Test.Integration.Application.Web.Pages.Components.DropZone;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Drop zone page, at /components/drop-zone, run through the whole application:
/// every part drawn by its tag helper, which sits in the page's own folder; several files posted together; and, in
/// Edge, files dropped, listed, removed and sent.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/drop-zone";

    // A script that drops two text files on the area, as a browser reports a drop: the input's own files, then change.
    private const string DropTwo =
        "() => { const input = document.getElementById('Input_Files'); const dropped = new DataTransfer(); "
        + "dropped.items.add(new File(['one'], 'notes.txt', { type: 'text/plain' })); "
        + "dropped.items.add(new File(['two'], 'more.txt', { type: 'text/plain' })); input.files = dropped.files; "
        + "input.dispatchEvent(new Event('change', { bubbles: true })); }";

    // A picture of one dot.
    private const string Dot =
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";

    // An element that still carries the drop-zone attribute, which the tag helper takes away when it draws a part. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+drop-zone[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole with every part drawn, its heading focused only when a
    /// boosted link loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task Get_ThePage_DrawsEveryPart(string kind, bool focused)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, focused, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, with every part drawn.");
    }

    /// <summary>
    /// Integration test to verify that a file HTMX sends reaches the handler, and that one of the wrong kind is refused
    /// by its name.
    /// </summary>
    /// <param name="start">The file's first byte: a PNG's, or another.</param>
    /// <param name="status">The answer's status.</param>
    /// <param name="said">What the answer should say.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(0x89, HttpStatusCode.OK, "Received 1 file. Nothing was saved.", DisplayName = "A picture")]
    [DataRow(0x00, HttpStatusCode.UnprocessableEntity, "Remove logo.png.", DisplayName = "Something else")]
    public async Task Post_AFileByHtmx_IsReceivedOrNamed(int start, HttpStatusCode status, string said)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        byte[] content = [(byte)start, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        FilePart file = new FilePart { Field = "Input.Files", FileName = "logo.png", Content = content };

        // Act (When)
        Answer answer = await Requests.PostFileAsync(browser, Address, HtmxRequest.Partial, Html.Form(token, []), file)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (status, false),
            (answer.Status, Html.IsWholePage(answer.Body)),
            "HTMX should get the form, not a page.");
        Assert.Contains(
            said,
            answer.Body,
            "The answer should say what came of the file.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that files dropped and then chosen are listed together, the picture drawn, that
    /// a refused form keeps them, and that Remove takes one out of what is sent and moves the keyboard to the next.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Drop_FilesThenRemoveAndSend_SendsWhatTheListShows()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.EvaluateAsync(DropTwo).ConfigureAwait(false);
            await page.Locator("#Input_Files").SetInputFilesAsync(Picture()).ConfigureAwait(false);
            ILocator rows = page.Locator("#drop-form [data-drop-list] li");
            string[] listed = [.. await rows.Locator("[data-drop-name]").AllInnerTextsAsync().ConfigureAwait(false)];
            await page.Locator("#drop-form canvas:visible").First.WaitForAsync().ConfigureAwait(false);
            await page.ClickAsync("#drop-form button[type=submit]").ConfigureAwait(false);
            await page.Locator("#Input_Files[aria-invalid=true]").WaitForAsync().ConfigureAwait(false);
            int kept = await rows.CountAsync().ConfigureAwait(false);
            await Remove(page, "notes.txt").ClickAsync().ConfigureAwait(false);
            await Remove(page, "more.txt").ClickAsync().ConfigureAwait(false);
            bool moved = await Remove(page, "dot.png").EvaluateAsync<bool>("button => button === document.activeElement")
                .ConfigureAwait(false);
            await page.ClickAsync("#drop-form button[type=submit]").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string said = await edge.Toast.InnerTextAsync().ConfigureAwait(false);
            int left = await rows.CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("notes.txt, more.txt, dot.png", 3, true, 0),
                (string.Join(", ", listed), kept, moved, left),
                "Every file should be listed, kept by a refusal, and gone once sent.");
            Assert.StartsWith(
                "Received 1 file.",
                said,
                "Only the file left should have been sent.");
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
    /// Makes the picture the test chooses.
    /// </summary>
    /// <returns>The file.</returns>
    private static FilePayload Picture()
    {
        return new FilePayload { Name = "dot.png", MimeType = "image/png", Buffer = Convert.FromBase64String(Dot) };
    }

    /// <summary>
    /// Finds a file's Remove by its name.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="file">The file's name.</param>
    /// <returns>The button.</returns>
    private static ILocator Remove(IPage page, string file)
    {
        return page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remove " + file });
    }

    #endregion Private Methods
}
