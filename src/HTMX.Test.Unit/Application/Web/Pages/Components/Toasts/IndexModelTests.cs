namespace HTMX.Test.Unit.Application.Web.Pages.Components.Toasts;

using System;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Components.Toasts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Toast page, whose
/// invented reminder is sent and withdrawn, each answered with a toast, the card drawn again for HTMX and a redirect
/// without it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page, and the card's
    /// button does not when no toast is waiting.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_NoToastWaiting_FocusesTheHeadingOnlyForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet(sent: false);

        // Assert (Then)
        Assert.AreEqual(
            (focused, false, null),
            (page.HeadingFocused, page.SendFocused, page.Toast),
            "The heading should take the focus only when HTMX loaded the page, and nothing else should.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the reminder as the address says, with the toast a post left and the
    /// keyboard on the card's button.
    /// </summary>
    /// <param name="sent">Whether the address says the reminder was sent.</param>
    [TestMethod]
    [DataRow(true, DisplayName = "Sent")]
    [DataRow(false, DisplayName = "Not sent")]
    public void OnGet_ToastLeftByAPost_ShowsItWithTheButtonFocused(bool sent)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.TempData["ToastMessage"] = IndexModel.WithdrawnMessage;

        // Act (When)
        page.OnGet(sent);

        // Assert (Then)
        Assert.AreEqual(
            (sent, IndexModel.WithdrawnMessage, true),
            (page.Sent, page.Toast?.Message, page.SendFocused),
            "The page should show the reminder as the address says, the toast, and the keyboard on the button.");
    }

    /// <summary>
    /// Unit test to verify that a send HTMX posts is answered with the card, sent, and a toast whose Undo withdraws it
    /// and replaces the card, the keyboard left on the button that was pressed.
    /// </summary>
    [TestMethod]
    public void OnPostSend_WithHtmx_AnswersTheCardAndAToastWithUndo()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostSend();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.AnswerPartial, true, false),
            ((result as PartialViewResult)?.ViewName, page.Sent, page.SendFocused),
            "HTMX should get the card, sent, the keyboard left on the button that was pressed.");
        Assert.AreEqual(
            (IndexModel.SentMessage, "/Components/Toasts/Index?handler=Withdraw", "#reminder"),
            (page.Toast?.Message, page.Toast?.UndoAction, page.Toast?.UndoTarget),
            "The toast's Undo should withdraw the reminder and replace the card.");
    }

    /// <summary>
    /// Unit test to verify that a withdrawal HTMX posts is answered with the card, not sent, holding the keyboard, and
    /// a toast with nothing to undo.
    /// </summary>
    [TestMethod]
    public void OnPostWithdraw_WithHtmx_AnswersTheCardHoldingTheKeyboard()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostWithdraw();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.AnswerPartial, false, true),
            ((result as PartialViewResult)?.ViewName, page.Sent, page.SendFocused),
            "HTMX should get the card, not sent and holding the keyboard.");
        Assert.AreEqual(
            (IndexModel.WithdrawnMessage, null),
            (page.Toast?.Message, page.Toast?.UndoAction),
            "The toast should say the reminder was withdrawn, with nothing to undo.");
    }

    /// <summary>
    /// Unit test to verify that a send posted without HTMX is redirected back to the page, sent, its toast waiting.
    /// </summary>
    [TestMethod]
    public void OnPostSend_WithoutHtmx_RedirectsWithItsToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        RedirectToPageResult? result = page.OnPostSend() as RedirectToPageResult;

        // Assert (Then)
        Assert.AreEqual(
            ("true", IndexModel.SentMessage, "/Components/Toasts/Index?handler=Withdraw"),
            (result?.RouteValues?["sent"], page.TempData["ToastMessage"], page.TempData["ToastUndo"]),
            "A send without HTMX should redirect to the page, sent, with its toast and Undo waiting in TempData.");
    }

    /// <summary>
    /// Unit test to verify that a withdrawal posted without HTMX is redirected back to the page, not sent, its toast
    /// waiting.
    /// </summary>
    [TestMethod]
    public void OnPostWithdraw_WithoutHtmx_RedirectsWithItsToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        RedirectToPageResult? result = page.OnPostWithdraw() as RedirectToPageResult;

        // Assert (Then)
        Assert.AreEqual(
            (true, null, IndexModel.WithdrawnMessage),
            (result is not null, result?.RouteValues?["sent"], page.TempData["ToastMessage"]),
            "A withdrawal without HTMX should redirect to the page, not sent, with its toast waiting in TempData.");
    }

    /// <summary>
    /// Unit test to verify that an example's button HTMX posts is answered with the toast alone, in the tone it names.
    /// </summary>
    /// <param name="tone">The tone, by its name in <see cref="ToastTone"/>.</param>
    [TestMethod]
    [DataRow(nameof(ToastTone.Neutral), DisplayName = "Neutral")]
    [DataRow(nameof(ToastTone.Success), DisplayName = "Success")]
    [DataRow(nameof(ToastTone.Warning), DisplayName = "Warning")]
    [DataRow(nameof(ToastTone.Danger), DisplayName = "Danger")]
    public void OnPostShow_WithHtmx_AnswersTheToastInItsTone(string tone)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        ToastTone asked = Enum.Parse<ToastTone>(tone);

        // Act (When)
        PartialViewResult? result = page.OnPostShow(asked) as PartialViewResult;
        Toast? toast = result?.Model as Toast;

        // Assert (Then)
        Assert.AreEqual(
            ("_ToastUpdate", asked),
            (result?.ViewName, toast?.Tone),
            "HTMX should get the toast alone, in the tone asked for.");
    }

    /// <summary>
    /// Unit test to verify that an example's button posted without HTMX is redirected back to the examples, its toast
    /// waiting with its tone, which the page then shows without moving the keyboard to the reminder.
    /// </summary>
    [TestMethod]
    public void OnPostShow_WithoutHtmx_RedirectsToTheExampleWithItsToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        RedirectToPageResult? result = page.OnPostShow(ToastTone.Warning) as RedirectToPageResult;
        page.OnGet(sent: false);

        // Assert (Then)
        Assert.AreEqual(
            ("tones-heading", ToastTone.Warning, false),
            (result?.Fragment, page.Toast?.Tone, page.SendFocused),
            "The page should come back at the example with the toast in its tone, the reminder's button unfocused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with TempData, an address builder and the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Toasts/Index");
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
