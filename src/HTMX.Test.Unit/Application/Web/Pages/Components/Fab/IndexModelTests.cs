namespace HTMX.Test.Unit.Application.Web.Pages.Components.Fab;

using System;
using HTMX.Application.Web.Pages.Components.Fab;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Floating action button
/// page, whose dial's actions keep nothing and say so in a toast, with the button drawn again for HTMX and a redirect
/// without it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page, and the button
    /// takes it only after an action.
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
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (focused, false, null),
            (page.HeadingFocused, page.FabFocused, page.Toast),
            "The heading should take the focus only when HTMX loaded the page, and nothing else should.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the toast an action left without HTMX, with the keyboard on the button.
    /// </summary>
    [TestMethod]
    public void OnGet_ToastLeftByAnAction_ShowsItWithTheButtonFocused()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        string message = IndexModel.MessageFor(QuickAction.Time);
        page.TempData["ToastMessage"] = message;

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (message, null, true),
            (page.Toast?.Message, page.Toast?.UndoAction, page.FabFocused),
            "The page should show the toast, with nothing to undo, and the keyboard on the button.");
    }

    /// <summary>
    /// Unit test to verify that an action HTMX sends is answered with the button, holding the keyboard, and the toast.
    /// </summary>
    /// <param name="action">The action pressed.</param>
    [TestMethod]
    [DataRow(QuickAction.Note, DisplayName = "Add a note")]
    [DataRow(QuickAction.Time, DisplayName = "Log time")]
    [DataRow(QuickAction.Review, DisplayName = "Ask for a review")]
    public void OnPostAct_WithHtmx_AnswersTheButtonAndTheToast(QuickAction action)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPostAct(action);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.AnswerPartial, IndexModel.MessageFor(action), true),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message, page.FabFocused),
            "HTMX should get the button, holding the keyboard, and the action's toast.");
    }

    /// <summary>
    /// Unit test to verify that an action sent without HTMX is redirected back to the page, its toast waiting.
    /// </summary>
    [TestMethod]
    public void OnPostAct_WithoutHtmx_RedirectsWithItsToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnPostAct(QuickAction.Note);

        // Assert (Then)
        Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "An action pressed without HTMX should be redirected back to the page.");
        Assert.AreEqual(
            IndexModel.MessageFor(QuickAction.Note),
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that a post that names no action the dial has is refused.
    /// </summary>
    /// <param name="action">The action as bound, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow(null, DisplayName = "No action")]
    [DataRow(7, DisplayName = "A number the dial has no action for")]
    public void OnPostAct_NoActionTheDialHas_AnswersBadRequest(int? action)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        QuickAction? quick = action is int number ? (QuickAction)number : null;

        // Act (When)
        IActionResult result = page.OnPostAct(quick);

        // Assert (Then)
        Assert.AreEqual(
            (true, null),
            (result is BadRequestResult, page.Toast),
            "A post with no action the dial has should be refused, with no toast.");
    }

    /// <summary>
    /// Unit test to verify that the dial's actions post to the page's Act handler.
    /// </summary>
    [TestMethod]
    public void ActAddress_Always_NamesTheActHandler()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        string? address = page.ActAddress;

        // Assert (Then)
        Assert.AreEqual(
            "/Components/Fab/Index?handler=Act",
            address,
            "The dial should post to the page's Act handler.");
    }

    /// <summary>
    /// Unit test to verify that an action the dial does not have has no message.
    /// </summary>
    [TestMethod]
    public void MessageFor_AnActionTheDialDoesNotHave_ThrowsArgumentOutOfRangeException()
    {
        // Arrange (Given)
        QuickAction action = (QuickAction)7;
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            IndexModel.MessageFor(action);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An action the dial does not have should have no message.");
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
        PageContext context = PageRequests.Create(kind, "/Components/Fab/Index");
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
