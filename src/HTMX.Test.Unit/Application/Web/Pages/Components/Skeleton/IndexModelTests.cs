namespace HTMX.Test.Unit.Application.Web.Pages.Components.Skeleton;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.Skeleton;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Skeleton page, which
/// arrives at once with a skeleton in place of its figures, and whose Figures handler answers only after a wait, with
/// the figures alone for HTMX and within the whole page otherwise.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // When each test's clock starts.
    private static readonly DateTimeOffset Start = new DateTimeOffset(2026, 12, 11, 9, 30, 0, TimeSpan.Zero);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page needs a clock.
    /// </summary>
    [TestMethod]
    public void Constructor_NullClock_ThrowsArgumentNullException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            _ = new IndexModel(null!);
        }
        catch (ArgumentNullException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A page with no clock should be refused.");
    }

    /// <summary>
    /// Unit test to verify that the page arrives with the skeleton rather than the figures, its heading focused only
    /// when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_AnyRequest_DrawsTheSkeleton(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new FakeTimeProvider(Start), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (false, focused),
            (page.FiguresDrawn, page.HeadingFocused),
            "The page should draw the skeleton, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that the figures are still on their way until the whole delay has passed.
    /// </summary>
    [TestMethod]
    public void OnGetFiguresAsync_DelayNotOver_IsStillWaiting()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);

        // Act (When)
        Task<IActionResult> answer = page.OnGetFiguresAsync(CancellationToken.None);
        clock.Advance(IndexModel.FiguresDelay - TimeSpan.FromMilliseconds(1));

        // Assert (Then)
        Assert.IsFalse(
            answer.IsCompleted,
            "The figures should still be on their way a moment before the delay is over.");
    }

    /// <summary>
    /// Unit test to verify that the figures asked for by HTMX come back alone once the delay is over, moving no
    /// keyboard to the page's heading.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnGetFiguresAsync_PartialRequest_AnswersTheFiguresAlone()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);

        // Act (When)
        Task<IActionResult> answer = page.OnGetFiguresAsync(CancellationToken.None);
        clock.Advance(IndexModel.FiguresDelay);
        IActionResult result = await answer.ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.FiguresPartial, false),
            ((result as PartialViewResult)?.ViewName, page.HeadingFocused),
            "HTMX should get the figures alone once the delay is over, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the figures loaded as a whole page, as the skeleton's link does without HTMX, come back
    /// within the whole page, drawn in place of the skeleton, its heading focused only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task OnGetFiguresAsync_WholePageRequest_DrawsTheFiguresInThePage(string kind, bool focused)
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        Task<IActionResult> answer = page.OnGetFiguresAsync(CancellationToken.None);
        clock.Advance(IndexModel.FiguresDelay);
        IActionResult result = await answer.ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, focused),
            (result is PageResult, page.FiguresDrawn, page.HeadingFocused),
            "The whole page should come back with the figures drawn, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that the figures given up while they wait, as when the user leaves the page, stop waiting
    /// rather than answer.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnGetFiguresAsync_GivenUp_ThrowsOperationCanceledException()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);
        using CancellationTokenSource givenUp = new CancellationTokenSource();
        bool exceptionThrown = false;

        // Act (When)
        Task<IActionResult> answer = page.OnGetFiguresAsync(givenUp.Token);
        await givenUp.CancelAsync().ConfigureAwait(false);
        try
        {
            await answer.ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A request given up while it waits should stop waiting.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="clock">The clock the page waits by.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(TimeProvider clock, HtmxRequest kind)
    {
        return new IndexModel(clock)
        {
            PageContext = PageRequests.Create(kind, "/Components/Skeleton/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
