namespace HTMX.Test.Unit.Application.Web.Pages.Components.PasswordField;

using System;
using HTMX.Application.Web.Pages.Components.PasswordField;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Password field page,
/// which checks a new password and keeps nothing.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // A password that meets every rule.
    private const string Strong = "tall blue hats sing";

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
    /// Unit test to verify that a password that passes is answered to HTMX with the empty form and a toast, and that
    /// the answer replaces the form, since a morph would keep what was typed.
    /// </summary>
    [TestMethod]
    public void OnPost_StrongByHtmx_ReplacesTheFormWithAnEmptyOne()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = new PasswordFieldInput { Password = Strong };

        // Act (When)
        IActionResult result = page.OnPost();
        string swap = page.Response.Headers["HX-Reswap"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ReceivedPartial, "outerHTML", string.Empty, true),
            ((result as PartialViewResult)?.ViewName, swap, page.Input.Password, page.PasswordFocused),
            "HTMX should get the empty form in place of the one on the page, the password focused.");
        Assert.AreEqual(
            "The password passed every check. Nothing was saved.",
            page.Toast?.Message,
            "The toast should say the password passed.");
    }

    /// <summary>
    /// Unit test to verify that a password that passes without HTMX redirects back to the page, with the toast waiting.
    /// </summary>
    [TestMethod]
    public void OnPost_StrongWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = new PasswordFieldInput { Password = Strong };

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "The browser should be sent back to the page.");
        Assert.AreEqual(
            "The password passed every check. Nothing was saved.",
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that a weak password is refused with 422 and one message, and that its strength is drawn
    /// only where the form still holds it, with HTMX.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="level">The strength the form should show.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), PasswordLevel.Weak, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), PasswordLevel.None, DisplayName = "Without HTMX")]
    public void OnPost_Weak_IsRefused(string kind, PasswordLevel level)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));
        page.Input = new PasswordFieldInput { Password = "abc" };

        // Act (When)
        page.OnPost();
        ModelStateEntry? entry = page.ModelState["Input.Password"];

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, level, "Choose a password that meets the first three rules."),
            (page.Response.StatusCode, page.Strength.Level, entry?.Errors[0].ErrorMessage),
            "A weak password should be refused with its message.");
    }

    /// <summary>
    /// Unit test to verify that a password that failed the field's own rule keeps that message alone.
    /// </summary>
    [TestMethod]
    public void OnPost_FailedItsOwnRule_KeepsThatMessageAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.ModelState.AddModelError("Input.Password", "Enter a password.");

        // Act (When)
        page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            1,
            page.ModelState.ErrorCount,
            "The strength should add no second message.");
    }

    /// <summary>
    /// Unit test to verify that the check answers with the strength alone and refuses nothing.
    /// </summary>
    [TestMethod]
    public void OnPostStrength_Weak_AnswersTheStrengthAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = new PasswordFieldInput { Password = "abc" };

        // Act (When)
        IActionResult result = page.OnPostStrength();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.StrengthPartial, StatusCodes.Status200OK, PasswordLevel.Weak),
            ((result as PartialViewResult)?.ViewName, page.Response.StatusCode, page.Strength.Level),
            "The check should answer 200 with the strength.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request, with TempData and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/PasswordField/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
