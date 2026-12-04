namespace HTMX.Test.Unit.Application.Web.Pages.Components.BusyBar;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.BusyBar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Busy bar page, whose
/// sample card answers Ask again only after a wait, so that its busy bar has time to show, and answers HTMX with the
/// card alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // When each test's clock starts.
    private static readonly DateTimeOffset Start = new DateTimeOffset(2026, 12, 4, 17, 42, 5, TimeSpan.Zero);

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
            "A page without a clock should be refused.");
    }

    /// <summary>
    /// Unit test to verify that the page answers at once, and that its heading takes the focus when HTMX loaded the
    /// page, as a boosted link or Back does, and not when the browser loaded it on its own.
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
        IndexModel page = CreatePage(new FakeTimeProvider(Start), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (Start, focused),
            (page.AnsweredAt, page.HeadingFocused),
            "The page should answer at once, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that Ask again is still waiting for its answer until the whole delay has passed.
    /// </summary>
    [TestMethod]
    public void OnGetAnswerAsync_DelayNotOver_IsStillWaiting()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);

        // Act (When)
        Task<IActionResult> answer = page.OnGetAnswerAsync(CancellationToken.None);
        clock.Advance(IndexModel.AnswerDelay - TimeSpan.FromMilliseconds(1));

        // Assert (Then)
        Assert.IsFalse(
            answer.IsCompleted,
            "The answer should still be on its way a moment before the delay is over.");
    }

    /// <summary>
    /// Unit test to verify that Ask again sent by HTMX gets the sample card alone once the delay is over, saying when
    /// it was answered, and moves no keyboard to the page's heading.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnGetAnswerAsync_PartialRequest_AnswersTheSampleCardAfterTheDelay()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);

        // Act (When)
        Task<IActionResult> answer = page.OnGetAnswerAsync(CancellationToken.None);
        clock.Advance(IndexModel.AnswerDelay);
        IActionResult result = await answer.ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleAnswerPartial, Start + IndexModel.AnswerDelay, false),
            ((result as PartialViewResult)?.ViewName, page.AnsweredAt, page.HeadingFocused),
            "HTMX should get the sample card alone, answered once the delay is over, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that Ask again loaded as a whole page, by the browser on its own or by HTMX, gets the whole
    /// page once the delay is over, its heading focused only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task OnGetAnswerAsync_WholePageRequest_AnswersTheWholePage(string kind, bool focused)
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        Task<IActionResult> answer = page.OnGetAnswerAsync(CancellationToken.None);
        clock.Advance(IndexModel.AnswerDelay);
        IActionResult result = await answer.ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that Ask again given up while it waits, as when it is pressed again, stops waiting rather
    /// than answer.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnGetAnswerAsync_GivenUp_ThrowsOperationCanceledException()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);
        using CancellationTokenSource givenUp = new CancellationTokenSource();
        bool exceptionThrown = false;

        // Act (When)
        Task<IActionResult> answer = page.OnGetAnswerAsync(givenUp.Token);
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
            PageContext = PageRequests.Create(kind, "/Components/BusyBar/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
