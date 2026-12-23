namespace HTMX.Test.Unit.Application.Web.Pages.Components.Dialog;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using IndexModel = HTMX.Application.Web.Pages.Components.Dialog.IndexModel;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Dialog page, which opens
/// a dialog, a confirm dialog in each of its tones and a preview dialog, and whose HTMX section ends with files whose
/// Delete, asked first in a dialog or on a page, removes a file for good, with HTMX and without it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new SavedFiles(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "Only a page that HTMX loaded should put the keyboard on its heading.");
    }

    /// <summary>
    /// Unit test to verify that the preview dialog's diff lists only fields whose value the roll-back would change, as
    /// the brand's diff does.
    /// </summary>
    [TestMethod]
    public void RollBack_EachField_ChangesItsValue()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new SavedFiles(), HtmxRequest.None);

        // Act (When)
        int changes = page.RollBack.Changes.Count;
        bool eachChanges = page.RollBack.Changes.All(change => change.Before != change.After);

        // Assert (Then)
        Assert.AreEqual(
            (2, true),
            (changes, eachChanges),
            "The diff should list its two fields, each with a value that changes.");
    }

    /// <summary>
    /// Unit test to verify that a delete HTMX sent from a file's dialog answers the list as it is now and a toast, the
    /// keyboard going to the Delete of the row now in the deleted row's place, or of the last row when it was last.
    /// </summary>
    /// <param name="file">The file deleted.</param>
    /// <param name="focused">The file whose Delete should take the keyboard.</param>
    [TestMethod]
    [DataRow(10002L, 10003L, DisplayName = "A row in the middle")]
    [DataRow(10003L, 10002L, DisplayName = "The last row")]
    public void OnPostDelete_ByHtmx_AnswersTheListWithTheKeyboardInPlace(long file, long focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new SavedFiles(), HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostDelete(file);

        // Assert (Then)
        Assert.AreEqual(
            ("_FilesSampleAnswer", 2, focused, false),
            ((result as PartialViewResult)?.ViewName, page.Files.Length, page.FocusedFile, page.FilesHeadingFocused),
            "HTMX should get the list without the file, the keyboard on the row in its place.");
        Assert.EndsWith(
            "deleted for good.",
            page.Toast?.Message ?? string.Empty,
            "The toast should say the file is gone for good.");
    }

    /// <summary>
    /// Unit test to verify that deleting the only file left puts the keyboard on the files' heading.
    /// </summary>
    [TestMethod]
    public void OnPostDelete_TheLastFileLeft_FocusesTheFilesHeading()
    {
        // Arrange (Given)
        SavedFiles files = new SavedFiles();
        files.Delete(10001);
        files.Delete(10002);
        IndexModel page = CreatePage(files, HtmxRequest.Partial);

        // Act (When)
        page.OnPostDelete(10003);

        // Assert (Then)
        Assert.AreEqual(
            (0, null, true),
            (page.Files.Length, page.FocusedFile, page.FilesHeadingFocused),
            "With no row left, the files' heading should take the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that a delete not sent to swap the list, as from a confirmation page's form, is redirected
    /// back to the files, its toast left in TempData.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), DisplayName = "The browser on its own")]
    [DataRow(nameof(HtmxRequest.Boosted), DisplayName = "A boosted form")]
    public void OnPostDelete_NotForTheList_RedirectsWithTheToast(string kind)
    {
        // Arrange (Given)
        SavedFiles files = new SavedFiles();
        IndexModel page = CreatePage(files, Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnPostDelete(10001);

        // Assert (Then)
        Assert.AreEqual(
            "files",
            (result as RedirectToPageResult)?.Fragment,
            "The browser should be sent back to the files.");
        Assert.AreEqual(
            ("Placeholder invoice.pdf deleted for good.", null),
            (page.TempData["ToastMessage"], files.Find(10001)),
            "The file should be gone, and the toast wait in TempData for the list.");
    }

    /// <summary>
    /// Unit test to verify that deleting a file already gone, as from a page left open in another tab, says so.
    /// </summary>
    [TestMethod]
    public void OnPostDelete_AlreadyGone_SaysSo()
    {
        // Arrange (Given)
        SavedFiles files = new SavedFiles();
        files.Delete(10002);
        IndexModel page = CreatePage(files, HtmxRequest.Partial);

        // Act (When)
        page.OnPostDelete(10002);

        // Assert (Then)
        Assert.AreEqual(
            "That file was already deleted.",
            page.Toast?.Message,
            "The toast should say the file was already gone.");
    }

    /// <summary>
    /// Unit test to verify that Put them all back brings the files back and moves no keyboard, since its button keeps
    /// its id.
    /// </summary>
    [TestMethod]
    public void OnPostPutBack_ByHtmx_BringsTheFilesBack()
    {
        // Arrange (Given)
        SavedFiles files = new SavedFiles();
        files.Delete(10001);
        IndexModel page = CreatePage(files, HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostPutBack();
        string? view = (result as PartialViewResult)?.ViewName;

        // Assert (Then)
        Assert.AreEqual(
            ("_FilesSampleAnswer", 3, null, false, "Every file is back."),
            (view, page.Files.Length, page.FocusedFile, page.FilesHeadingFocused, page.Toast?.Message),
            "HTMX should get every file back, the keyboard left where it is.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request: the headers HTMX 4 sends for that kind of request,
    /// TempData, and what a partial needs to render.
    /// </summary>
    /// <param name="files">The files.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(SavedFiles files, HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Dialog/Index");
        return new IndexModel(files)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
