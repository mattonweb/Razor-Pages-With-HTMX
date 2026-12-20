namespace HTMX.Test.Unit.Application.Web.Pages.Components.ProgressBar;

using System;
using HTMX.Application.Web.Pages.Components.ProgressBar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LongJobs = HTMX.Application.Web.Pages.Components.LongJobs;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Progress bar page, whose
/// HTMX section's pretend job asks the server how far it has got every second until it has finished.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as by a boosted link or
    /// Back, and not when the browser loaded it on its own.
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
        IndexModel page = CreatePage(new LongJobs(new FakeTimeProvider()), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that HTMX's poll gets the job alone while it runs, and the job and a toast once it has
    /// finished.
    /// </summary>
    /// <param name="seconds">How long after the job started the poll comes.</param>
    /// <param name="partial">The partial the poll should get.</param>
    /// <param name="running">Whether the job should still be running.</param>
    [TestMethod]
    [DataRow(4.0, "_Job", true, DisplayName = "Running")]
    [DataRow(10.0, "_JobFinished", false, DisplayName = "Finished")]
    public void OnGet_PollByHtmx_AnswersTheJobUntilItFinishes(double seconds, string partial, bool running)
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider();
        LongJobs jobs = new LongJobs(clock);
        long job = jobs.Start();
        clock.Advance(TimeSpan.FromSeconds(seconds));
        IndexModel page = CreatePage(jobs, HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(job);

        // Assert (Then)
        Assert.AreEqual(
            (partial, running, !running),
            ((result as PartialViewResult)?.ViewName, page.Running, page.Toast is not null),
            "The poll should get the job while it runs, and the job and a toast once it has finished.");
    }

    /// <summary>
    /// Unit test to verify that an address naming a job that does not exist gets the page, which says so, with 404.
    /// </summary>
    [TestMethod]
    public void OnGet_UnknownJob_Answers404()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new LongJobs(new FakeTimeProvider()), HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnGet(99999);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, StatusCodes.Status404NotFound),
            (result is PageResult, page.Missing, page.Response.StatusCode),
            "An unknown job should get the page, which says so, with 404.");
    }

    /// <summary>
    /// Unit test to verify that Start starts a job and, without HTMX, redirects to its address at the job, or, with
    /// HTMX, answers the job and pushes its address.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="fragment">Where on the page the redirect should go, or an empty text for no redirect.</param>
    /// <param name="pushed">The address that should go into the history, or an empty text for none.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), "job", "", DisplayName = "Without HTMX")]
    [DataRow(nameof(HtmxRequest.Partial), "", "/Components/ProgressBar/Index?job=10001", DisplayName = "With HTMX")]
    public void OnPost_EachKindOfRequest_StartsTheJobAndShowsIt(string kind, string fragment, string pushed)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new LongJobs(new FakeTimeProvider()), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnPost();
        string? redirected = (result as RedirectToPageResult)?.Fragment;
        string? view = (result as PartialViewResult)?.ViewName;
        IHeaderDictionary headers = page.Response.Headers;

        // Assert (Then)
        Assert.AreEqual(
            (fragment, fragment.Length == 0 ? "_Job" : null, pushed),
            (redirected ?? string.Empty, view, headers["HX-Push-Url"].ToString()),
            "Start should redirect to the job, or answer HTMX with the job and push its address.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request: the headers HTMX 4 sends for that kind of request,
    /// and stand-ins for routing and what a partial needs to render.
    /// </summary>
    /// <param name="jobs">The jobs the page starts and reads.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(LongJobs jobs, HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/ProgressBar/Index");
        return new IndexModel(jobs)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
