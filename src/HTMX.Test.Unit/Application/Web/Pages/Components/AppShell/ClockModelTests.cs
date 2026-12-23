namespace HTMX.Test.Unit.Application.Web.Pages.Components.AppShell;

using System;
using System.Security.Claims;
using HTMX.Application.Web.Authentication;
using HTMX.Application.Web.Pages.Components.AppShell;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ClockModel"/> class: the server's time, which only
/// a signed-in visitor may see, alone for HTMX and on a page of its own without it.
/// </summary>
[TestClass]
public sealed class ClockModelTests
{
    #region Private Fields

    // The server's time in the tests, and when the visitor's sign-in ends, thirty seconds later.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 23, 9, 15, 20, TimeSpan.Zero);
    private static readonly DateTimeOffset Ends = Now.AddSeconds(30);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that HTMX asking for part of the page gets the clock alone, with the server's time and when
    /// the sign-in ends, read from the visitor's claim.
    /// </summary>
    [TestMethod]
    public void OnGet_PartByHtmx_AnswersTheClock()
    {
        // Arrange (Given)
        ClockModel page = CreatePage(HtmxRequest.Partial, VisitorSignIn.Visitor(Ends, pass: false));

        // Act (When)
        IActionResult result = page.OnGet();
        PartialViewResult? partial = result as PartialViewResult;

        // Assert (Then)
        Assert.AreEqual(
            ("_Clock", new ClockReading { Now = Now, Ends = Ends }, false),
            (partial?.ViewName, partial?.Model as ClockReading, page.HeadingFocused),
            "HTMX should get the clock alone, with the time and when the sign-in ends.");
    }

    /// <summary>
    /// Unit test to verify that the whole page is drawn for a boosted link and for the browser on its own, with the
    /// heading taking the keyboard only for HTMX.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the keyboard.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "A boosted link")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "The browser on its own")]
    public void OnGet_WholePage_DrawsThePage(string kind, bool focused)
    {
        // Arrange (Given)
        ClockModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), VisitorSignIn.Visitor(Ends, pass: false));

        // Act (When)
        IActionResult result = page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (true, focused, Ends),
            (result is PageResult, page.HeadingFocused, page.Reading.Ends),
            "The page should be drawn, its heading focused only for HTMX.");
    }

    /// <summary>
    /// Unit test to verify that a sign-in that does not say when it ends still gets the time.
    /// </summary>
    [TestMethod]
    public void OnGet_NoEndInTheSignIn_ShowsTheTimeAlone()
    {
        // Arrange (Given)
        ClockModel page = CreatePage(HtmxRequest.Partial, new ClaimsPrincipal(new ClaimsIdentity()));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            new ClockReading { Now = Now },
            page.Reading,
            "The clock should show the time, and no end.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request from the signed-in visitor: the headers HTMX 4 sends for
    /// that kind of request, and a clock in UTC set to the tests' time.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="visitor">The signed-in visitor.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static ClockModel CreatePage(HtmxRequest kind, ClaimsPrincipal visitor)
    {
        FakeTimeProvider clock = new FakeTimeProvider(Now);
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        PageContext context = PageRequests.Create(kind, "/Components/AppShell/Clock");
        context.HttpContext.User = visitor;
        return new ClockModel(clock)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
