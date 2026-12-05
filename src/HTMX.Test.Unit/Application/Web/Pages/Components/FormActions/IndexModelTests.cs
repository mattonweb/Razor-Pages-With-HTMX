namespace HTMX.Test.Unit.Application.Web.Pages.Components.FormActions;

using System;
using HTMX.Application.Web.Pages.Components.FormActions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Form action bar page,
/// whose sample form edits an invented project, and whose Save changes, Duplicate and Archive each keep nothing and
/// say so in a toast.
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
    /// Unit test to verify that the page shows the toast a button pressed without HTMX left in TempData before its
    /// redirect, with nothing to undo.
    /// </summary>
    [TestMethod]
    public void OnGet_ToastLeftByAButton_ShowsItWithoutUndo()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.TempData["ToastMessage"] = IndexModel.ArchivedMessage;

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ArchivedMessage, null),
            (page.Toast?.Message, page.Toast?.UndoAction),
            "The page should show the toast, with nothing to undo.");
    }

    /// <summary>
    /// Unit test to verify that each button HTMX sends is answered with the form, drawn again as it was, and a toast
    /// that says what the button would have done.
    /// </summary>
    /// <param name="button">The button's words.</param>
    /// <param name="message">What its toast should say.</param>
    [TestMethod]
    [DataRow("Save changes", IndexModel.SavedMessage, DisplayName = "Save changes")]
    [DataRow("Duplicate", IndexModel.DuplicatedMessage, DisplayName = "Duplicate")]
    [DataRow("Archive", IndexModel.ArchivedMessage, DisplayName = "Archive")]
    public void Press_WithHtmx_AnswersTheFormAndItsToast(string button, string message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = Press(page, button);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.AnswerPartial, message),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message),
            "HTMX should get the form and the button's toast.");
    }

    /// <summary>
    /// Unit test to verify that each button sent without HTMX is redirected back to the page, with its toast left in
    /// TempData for it, so that refreshing the page does not post again.
    /// </summary>
    /// <param name="button">The button's words.</param>
    /// <param name="message">What its toast should say.</param>
    [TestMethod]
    [DataRow("Save changes", IndexModel.SavedMessage, DisplayName = "Save changes")]
    [DataRow("Duplicate", IndexModel.DuplicatedMessage, DisplayName = "Duplicate")]
    [DataRow("Archive", IndexModel.ArchivedMessage, DisplayName = "Archive")]
    public void Press_WithoutHtmx_RedirectsWithItsToast(string button, string message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        IActionResult result = Press(page, button);

        // Assert (Then)
        Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "A button pressed without HTMX should be redirected back to the page.");
        Assert.AreEqual(
            message,
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that Save changes posts to the page itself, and Duplicate and Archive each to a handler of
    /// its own.
    /// </summary>
    [TestMethod]
    public void Addresses_Always_NameThePagesHandlers()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        (string?, string?, string?) addresses = (page.SaveAddress, page.DuplicateAddress, page.ArchiveAddress);

        // Assert (Then)
        Assert.AreEqual(
            (
                "/Components/FormActions/Index",
                "/Components/FormActions/Index?handler=Duplicate",
                "/Components/FormActions/Index?handler=Archive"),
            addresses,
            "Save changes should post to the page, and Duplicate and Archive to their own handlers.");
    }

    /// <summary>
    /// Unit test to verify that the form edits Atlas, with a value in every field, so that it is long enough for the
    /// bar to stick while it scrolls.
    /// </summary>
    [TestMethod]
    public void Project_Always_IsAtlasWithEveryValue()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        FormActionsSample project = page.Project;
        bool everyValue = project.Code is not null
            && project.Ends is not null
            && project.Summary is not null
            && project.Goals is not null
            && project.Risks is not null;

        // Assert (Then)
        Assert.AreEqual(
            ("Atlas", true),
            (project.Name, everyValue),
            "The form should edit Atlas, with a value in every field.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Presses a button of the bar, by its words, as its handler answers it.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="button">The button's words: Save changes, Duplicate or Archive.</param>
    /// <returns>The handler's answer.</returns>
    private static IActionResult Press(IndexModel page, string button)
    {
        return button switch
        {
            "Save changes" =>
                page.OnPost(),
            "Duplicate" =>
                page.OnPostDuplicate(),
            "Archive" =>
                page.OnPostArchive(),
            _ =>
                throw new ArgumentOutOfRangeException(nameof(button), button, "The bar has no such button."),
        };
    }

    /// <summary>
    /// Makes the page as a request of the given kind would reach it.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, with its context, TempData and URL helper.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/FormActions/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
