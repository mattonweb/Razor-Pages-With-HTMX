namespace HTMX.Test.Unit.Application.Web.Pages.Components.Otp;

using System;
using HTMX.Application.Web.Pages.Components.Otp;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the OTP page, whose form
/// checks a code and answers with the card verified, or with 422 and the form, its field emptied.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the form, its heading focused only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_AnyRequest_ShowsTheForm(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (false, focused),
            (page.Verified, page.HeadingFocused),
            "The form should be shown, the heading focused only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the right code sent by HTMX is answered with the card, verified.
    /// </summary>
    [TestMethod]
    public void OnPost_RightCodeByHtmx_AnswersTheCardVerified()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Code = IndexModel.SampleCode;

        // Act (When)
        PartialViewResult? partial = page.OnPost() as PartialViewResult;

        // Assert (Then)
        Assert.AreEqual(
            ("_Card", true, StatusCodes.Status200OK),
            (partial?.ViewName, page.Verified, page.Response.StatusCode),
            "HTMX should get the card, verified.");
    }

    /// <summary>
    /// Unit test to verify that the right code sent without HTMX is answered with the page itself, verified, since
    /// checking a code changes nothing that a redirect would protect.
    /// </summary>
    [TestMethod]
    public void OnPost_RightCodeWithoutHtmx_AnswersThePageVerified()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input.Code = IndexModel.SampleCode;

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (true, true),
            (result is PageResult, page.Verified),
            "The browser should get the page, verified.");
    }

    /// <summary>
    /// Unit test to verify that a wrong code answers 422 with the form, its field emptied and the reason given.
    /// </summary>
    [TestMethod]
    public void OnPost_WrongCode_AnswersTheFormEmptied()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Code = "135790";

        // Act (When)
        PartialViewResult? partial = page.OnPost() as PartialViewResult;
        ModelStateEntry? entry = page.ModelState["Input.Code"];

        // Assert (Then)
        Assert.AreEqual(
            ("_Card", StatusCodes.Status422UnprocessableEntity, false, string.Empty, 1),
            (partial?.ViewName, page.Response.StatusCode, page.Verified, entry?.AttemptedValue, entry?.Errors.Count),
            "A wrong code should answer 422 with the form, the field emptied and one error.");
    }

    /// <summary>
    /// Unit test to verify that a code the binder already refused, such as one too short, is not checked again and
    /// answers 422 with its own error alone.
    /// </summary>
    [TestMethod]
    public void OnPost_CodeAlreadyRefused_KeepsItsOwnError()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input.Code = "123";
        page.ModelState.AddModelError("Input.Code", "Enter the 6 digits of the code.");

        // Act (When)
        page.OnPost();
        ModelStateEntry? entry = page.ModelState["Input.Code"];

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, "Enter the 6 digits of the code.", 1),
            (page.Response.StatusCode, entry?.Errors[0].ErrorMessage, entry?.Errors.Count),
            "The binder's error should stand alone.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel
        {
            PageContext = PageRequests.Create(kind, "/Components/Otp/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
