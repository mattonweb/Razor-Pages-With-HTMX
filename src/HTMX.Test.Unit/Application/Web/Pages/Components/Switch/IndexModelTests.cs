namespace HTMX.Test.Unit.Application.Web.Pages.Components.Switch;

using System;
using HTMX.Application.Web.Pages.Components.Switch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Switch page, whose
/// invented notification settings save as a switch changes and say so in a toast, the form drawn again for HTMX and a
/// redirect without it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page, and that the
    /// settings start as the sample has them.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_NothingWaiting_StartsWithTheSampleSettings(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (focused, true, false, true, null),
            (page.HeadingFocused, page.Input.Email, page.Input.Weekly, page.Input.Mentions, page.Toast),
            "The heading should take the focus only for HTMX, with Email and Mentions on and no toast.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the settings and the toast a form sent without HTMX left.
    /// </summary>
    [TestMethod]
    public void OnGet_SettingsLeftByAPost_ShowsThemWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.TempData["ToastMessage"] = "Saved.";
        page.TempData["SwitchEmail"] = false;
        page.TempData["SwitchWeekly"] = true;
        page.TempData["SwitchMentions"] = false;

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (false, true, false, "Saved."),
            (page.Input.Email, page.Input.Weekly, page.Input.Mentions, page.Toast?.Message),
            "The page should show the settings as they were sent, with their toast.");
    }

    /// <summary>
    /// Unit test to verify that settings HTMX sends are answered with the form and a toast that says how many are on.
    /// </summary>
    [TestMethod]
    public void OnPost_WithHtmx_AnswersTheFormAndAToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = new SwitchSampleInput { Email = true, Weekly = true, Mentions = false };

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SavedPartial, "Saved: 2 of 3 notifications on. Nothing was kept."),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message),
            "HTMX should get the form and a toast that says two of the three are on.");
    }

    /// <summary>
    /// Unit test to verify that settings sent without HTMX are redirected back to the page, waiting with their toast.
    /// </summary>
    [TestMethod]
    public void OnPost_WithoutHtmx_RedirectsWithTheSettingsAndTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = new SwitchSampleInput { Email = false, Weekly = false, Mentions = false };

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (true, "Saved: 0 of 3 notifications on. Nothing was kept.", false),
            (result is RedirectToPageResult, page.TempData["ToastMessage"], page.TempData["SwitchEmail"]),
            "Settings sent without HTMX should redirect, with their toast and the settings waiting in TempData.");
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
        PageContext context = PageRequests.Create(kind, "/Components/Switch/Index");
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
