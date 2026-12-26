namespace HTMX.Test.Unit.Application.Web.Pages.Components.DropZone;

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.DropZone;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Drop zone page, which
/// receives several files and keeps none.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // The bytes a PNG file starts with.
    private static readonly byte[] PngStart = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_AnyRequest_FocusesTheHeadingOnlyForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that files received are answered to HTMX with the empty form and a toast that counts them,
    /// and that the answer replaces the form, since a morph would keep the files.
    /// </summary>
    /// <param name="count">How many files are sent.</param>
    /// <param name="message">What the toast should say.</param>
    [TestMethod]
    [DataRow(1, "Received 1 file. Nothing was saved.", DisplayName = "One")]
    [DataRow(IndexModel.MostFiles, "Received 5 files. Nothing was saved.", DisplayName = "The most")]
    public async Task OnPostAsync_ReceivedByHtmx_ReplacesTheFormWithAnEmptyOne(int count, string message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = new DropZoneInput { Files = Pictures(count) };

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        string swap = page.Response.Headers["HX-Reswap"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            ("_Received", "outerHTML", message, true),
            ((result as PartialViewResult)?.ViewName, swap, page.Toast?.Message, page.AreaFocused),
            "HTMX should get the empty form in place of the one on the page, and the toast.");
    }

    /// <summary>
    /// Unit test to verify that files received without HTMX redirect back to the page, with the toast waiting.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_ReceivedWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = new DropZoneInput { Files = Pictures(2) };

        // Act (When)
        IActionResult result = await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "The browser should be sent back to the page.");
        Assert.AreEqual(
            "Received 2 files. Nothing was saved.",
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that a form with files it does not take is refused with 422 and a message that names each of
    /// them and no other, and that only a page the browser loaded asks for the files again.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="again">Whether the page should ask for the files again.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task OnPostAsync_WrongFiles_NamesEachOfThem(string kind, bool again)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));
        byte[] large = new byte[1_500_000];
        PngStart.CopyTo(large, 0);
        FormFile notes = CreateFile(new byte[20], "notes.png");
        page.Input = new DropZoneInput { Files = [notes, .. Pictures(1), CreateFile(large, "large.png")] };

        // Act (When)
        await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);
        string? message = page.ModelState["Input.Files"]?.Errors[0].ErrorMessage;

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, again),
            (page.Response.StatusCode, page.ChooseAgain),
            "The form should be refused, and the files asked for again only where they are lost.");
        Assert.AreEqual(
            "Remove notes.png, large.png. Each file must be a PNG or JPEG image or a PDF document, of 1 MB or less.",
            message,
            "The message should name the two files that are wrong.");
    }

    /// <summary>
    /// Unit test to verify that more files than the form takes are refused.
    /// </summary>
    [TestMethod]
    public async Task OnPostAsync_TooManyFiles_IsRefused()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = new DropZoneInput { Files = Pictures(IndexModel.MostFiles + 1) };

        // Act (When)
        await page.OnPostAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            "Send 5 files or fewer at a time.",
            page.ModelState["Input.Files"]?.Errors[0].ErrorMessage,
            "Six files should be refused with the limit.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes small PNG files.
    /// </summary>
    /// <param name="count">How many.</param>
    /// <returns>The files.</returns>
    private static IFormFile[] Pictures(int count)
    {
        return [.. Enumerable.Range(1, count).Select(static number => CreateFile(PngStart, $"picture-{number}.png"))];
    }

    /// <summary>
    /// Makes a file as model binding gives it, over the content.
    /// </summary>
    /// <param name="content">The file's bytes.</param>
    /// <param name="name">The file's name, as the browser sent it.</param>
    /// <returns>The file.</returns>
    private static FormFile CreateFile(byte[] content, string name)
    {
        return new FormFile(new MemoryStream(content), 0, content.Length, "Input.Files", name);
    }

    /// <summary>
    /// Creates the page as the framework would for one request, with TempData and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/DropZone/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
