namespace HTMX.Test.Unit.Application.Web.Pages.Components.Countdown;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components.Countdown;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Countdown page, whose hold
/// on two seats ends at the moment its query string names, decided by the server's clock, starts with a post, and
/// answers its own countdown's request with a toast once it has ended.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // The address of a hold started at Now, as the stub writes it.
    private const string Pushed = "/Components/Countdown/Index?until=2026-12-11T09:31:00Z";

    // The server's time in every test.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 11, 9, 30, 0, TimeSpan.Zero);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the hold stands where the server's clock puts it, with the whole seconds left rounded
    /// up.
    /// </summary>
    /// <param name="secondsFromNow">When the hold ends, in seconds from now, or <see langword="null"/> for none.</param>
    /// <param name="hold">Where the hold should stand, by its name in <see cref="CountdownHold"/>.</param>
    /// <param name="left">The seconds that should be left.</param>
    [TestMethod]
    [DataRow(null, nameof(CountdownHold.None), 0, DisplayName = "No hold")]
    [DataRow(42.0, nameof(CountdownHold.Running), 42, DisplayName = "Running")]
    [DataRow(0.2, nameof(CountdownHold.Running), 1, DisplayName = "Under a second left, rounded up")]
    [DataRow(0.0, nameof(CountdownHold.Ended), 0, DisplayName = "Ending now")]
    [DataRow(-30.0, nameof(CountdownHold.Ended), 0, DisplayName = "Ended")]
    public void OnGet_AHold_StandsWhereTheServerClockPutsIt(double? secondsFromNow, string hold, int left)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        DateTimeOffset? until = secondsFromNow is double seconds ? Now.AddSeconds(seconds) : null;

        // Act (When)
        page.OnGet(until);

        // Assert (Then)
        Assert.AreEqual(
            (Enum.Parse<CountdownHold>(hold), left, null),
            (page.Hold, page.SecondsLeft, page.Toast),
            "The hold should stand where the server's clock puts it, with no toast on the whole page.");
    }

    /// <summary>
    /// Unit test to verify that the card's own request, sent when its countdown ran out, gets a toast only when the
    /// hold has really ended, and moves the keyboard nowhere; a request from the card's action moves it to the new one.
    /// </summary>
    /// <param name="source">The HX-Source header HTMX sent.</param>
    /// <param name="secondsFromNow">When the hold ends, in seconds from now.</param>
    /// <param name="toast">Whether a toast should say the hold has ended.</param>
    /// <param name="focused">Whether the card's action should take the keyboard.</param>
    [TestMethod]
    [DataRow("section#hold", -1.0, true, false, DisplayName = "The countdown ran out, and so did the hold")]
    [DataRow("section#hold", 5.0, false, false, DisplayName = "The countdown ran out early")]
    [DataRow("a#hold-release", 5.0, false, true, DisplayName = "Release was pressed")]
    public void OnGet_PartialRequest_AnswersTheCard(string source, double secondsFromNow, bool toast, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        IHeaderDictionary headers = page.Request.Headers;
        headers["HX-Source"] = source;

        // Act (When)
        IActionResult result = page.OnGet(Now.AddSeconds(secondsFromNow));

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.AnswerPartial, toast, focused),
            ((result as PartialViewResult)?.ViewName, page.Toast is not null, page.ActionFocused),
            "HTMX should get the card, a toast only when the hold has ended, and the keyboard moved only by a press.");
    }

    /// <summary>
    /// Unit test to verify that Hold seats sent by HTMX gets the card, running a minute from now to the second, with
    /// its address pushed and Release taking the keyboard.
    /// </summary>
    [TestMethod]
    public void OnPost_ByHtmx_AnswersTheCardRunningAMinute()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, Now.AddMilliseconds(400));

        // Act (When)
        IActionResult result = page.OnPost();
        string pushed = page.Response.Headers["HX-Push-Url"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.AnswerPartial, CountdownHold.Running, Now.AddMinutes(1), true, Pushed),
            ((result as PartialViewResult)?.ViewName, page.Hold, page.Until, page.ActionFocused, pushed),
            "HTMX should get the card running a minute from now, its address pushed and Release focused.");
    }

    /// <summary>
    /// Unit test to verify that Hold seats sent without HTMX is redirected back to the page with the hold's end in its
    /// address, so that refreshing the page does not start another.
    /// </summary>
    [TestMethod]
    public void OnPost_WithoutHtmx_RedirectsWithTheHoldsEnd()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        RedirectToPageResult? redirect = page.OnPost() as RedirectToPageResult;
        object? until = redirect?.RouteValues?[IndexModel.UntilKey];

        // Assert (Then)
        Assert.AreEqual(
            "2026-12-11T09:31:00Z",
            until,
            "The form should redirect with the hold's end, a minute from now, in the address.");
    }

    /// <summary>
    /// Unit test to verify that the hold's end is written in universal time, to the second, whatever its offset.
    /// </summary>
    [TestMethod]
    public void UntilRouteValues_AMoment_WritesItInUniversalTime()
    {
        // Arrange (Given)
        DateTimeOffset until = new DateTimeOffset(2026, 12, 11, 4, 31, 0, TimeSpan.FromHours(-5));

        // Act (When)
        Dictionary<string, string> values = IndexModel.UntilRouteValues(until);

        // Assert (Then)
        Assert.AreEqual(
            "2026-12-11T09:31:00Z",
            values[IndexModel.UntilKey],
            "The hold's end should be written in universal time.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, on a clock at <see cref="Now"/> or the time given.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="now">The server's time, or <see langword="null"/> for <see cref="Now"/>.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind, DateTimeOffset? now = null)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Countdown/Index");
        return new IndexModel(new FakeTimeProvider(now ?? Now))
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
