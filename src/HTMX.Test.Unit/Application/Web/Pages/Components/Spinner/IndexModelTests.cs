namespace HTMX.Test.Unit.Application.Web.Pages.Components.Spinner;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.Spinner;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Spinner page, whose check
/// answers only after a wait, so that its spinner has time to show.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // When each test's clock starts.
    private static readonly DateTimeOffset Start = new DateTimeOffset(2026, 12, 25, 17, 42, 5, TimeSpan.Zero);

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
    /// Unit test to verify that the page has no check to show until one is asked for, and that its heading takes the
    /// focus only when HTMX loaded the page.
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
        IndexModel page = CreatePage(new FakeTimeProvider(Start), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (null, focused),
            (page.CheckedAt, page.HeadingFocused),
            "The page should show no check, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a check waits for the whole delay, then says when the server answered.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnGetCheckAsync_DelayOver_SaysWhenItAnswered()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);

        // Act (When)
        Task answer = page.OnGetCheckAsync(CancellationToken.None);
        clock.Advance(IndexModel.AnswerDelay - TimeSpan.FromMilliseconds(1));
        bool early = answer.IsCompleted;
        clock.Advance(TimeSpan.FromMilliseconds(1));
        await answer.ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (false, "17:42:07"),
            (early, page.CheckedAt),
            "The check should be answered once the delay is over, with the time it was.");
    }

    /// <summary>
    /// Unit test to verify that a check given up while it waits stops waiting rather than answer.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnGetCheckAsync_GivenUp_ThrowsOperationCanceledException()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Start);
        IndexModel page = CreatePage(clock, HtmxRequest.Partial);
        using CancellationTokenSource givenUp = new CancellationTokenSource();
        bool exceptionThrown = false;

        // Act (When)
        Task answer = page.OnGetCheckAsync(givenUp.Token);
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
    /// Makes the page for one request.
    /// </summary>
    /// <param name="clock">The clock the page waits by.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(TimeProvider clock, HtmxRequest kind)
    {
        return new IndexModel(clock)
        {
            PageContext = PageRequests.Create(kind, "/Components/Spinner/Index"),
        };
    }

    #endregion Private Methods
}
