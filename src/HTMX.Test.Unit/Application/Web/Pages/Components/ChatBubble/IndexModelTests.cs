namespace HTMX.Test.Unit.Application.Web.Pages.Components.ChatBubble;

using System;
using System.Globalization;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ChatBubble;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Chat bubble page, whose
/// form sends a message and is answered with the messages the page has not seen for HTMX, and with a redirect to the
/// answer otherwise.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // The time the thread starts at, and the page's clock reads.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 11, 10, 0, 0, TimeSpan.Zero);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the whole thread with the newest message's number, its heading focused
    /// only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_AnyRequest_ShowsTheThread(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), NewThread());

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            (3, 10003L, focused),
            (page.Messages.Count, page.Newest, page.HeadingFocused),
            "The whole thread should be shown, the heading focused only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that a message sent by HTMX is answered with every message after the newest the page
    /// shows, a message someone else sent in the meantime among them, and the form empty with its field focused.
    /// </summary>
    [TestMethod]
    public void OnPost_HtmxRequest_AnswersTheMessagesNotSeen()
    {
        // Arrange (Given)
        ChatThread thread = NewThread();
        thread.Send(new UserId(10002), "Sam Sample", "Sent in the meantime.");
        IndexModel page = CreatePage(HtmxRequest.Partial, thread);
        page.Input.Text = "Can I change the delivery day?";

        // Act (When)
        PartialViewResult? partial = page.OnPost(10003) as PartialViewResult;
        long[] numbers = page.Messages.Select(static message => message.Number).ToArray();

        // Assert (Then)
        Assert.AreEqual(
            ("_Answer", "10004,10005,10006,10007", 10007L, string.Empty, true),
            (partial?.ViewName, string.Join(",", numbers), page.Newest, page.Input.Text, page.TextFocused),
            "HTMX should get the four messages after 10003 and the form empty, its field focused.");
    }

    /// <summary>
    /// Unit test to verify that a message sent without HTMX is kept and redirected to the page, at the help desk's
    /// answer, so that refreshing the page sends nothing again.
    /// </summary>
    [TestMethod]
    public void OnPost_WithoutHtmx_RedirectsToTheAnswer()
    {
        // Arrange (Given)
        ChatThread thread = NewThread();
        IndexModel page = CreatePage(HtmxRequest.None, thread);
        page.Input.Text = "Hello.";

        // Act (When)
        RedirectToPageResult? redirect = page.OnPost(10003) as RedirectToPageResult;

        // Assert (Then)
        Assert.AreEqual(
            ("message-10005", 5),
            (redirect?.Fragment, thread.All().Length),
            "The post should redirect to the help desk's answer, both messages kept.");
    }

    /// <summary>
    /// Unit test to verify that a message refused with HTMX answers 422 with the form and no message, and keeps
    /// nothing.
    /// </summary>
    [TestMethod]
    public void OnPost_RefusedByHtmx_AnswersTheFormAlone()
    {
        // Arrange (Given)
        ChatThread thread = NewThread();
        IndexModel page = CreatePage(HtmxRequest.Partial, thread);
        page.ModelState.AddModelError("Input.Text", "Write a message.");

        // Act (When)
        PartialViewResult? partial = page.OnPost(10003) as PartialViewResult;

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, "_Answer", 0, 10003L, 3),
            (page.Response.StatusCode, partial?.ViewName, page.Messages.Count, page.Newest, thread.All().Length),
            "HTMX should get 422 and the form with no message, and the thread keep nothing.");
    }

    /// <summary>
    /// Unit test to verify that a message refused without HTMX answers 422 with the whole page and the whole thread.
    /// </summary>
    [TestMethod]
    public void OnPost_RefusedWithoutHtmx_AnswersThePage()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, NewThread());
        page.ModelState.AddModelError("Input.Text", "Write a message.");

        // Act (When)
        IActionResult result = page.OnPost(10003);

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, true, 3),
            (page.Response.StatusCode, result is PageResult, page.Messages.Count),
            "The browser should get 422 and the page with the whole thread.");
    }

    /// <summary>
    /// Unit test to verify that a message the signed-in user wrote is theirs and headed "You", and the help desk's is
    /// headed by its name.
    /// </summary>
    [TestMethod]
    public void AuthorOf_EachMessage_NamesYouOrTheAuthor()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, NewThread());
        page.OnGet();

        // Act (When)
        string authors = string.Join(",", page.Messages.Select(page.AuthorOf));
        string yours = string.Join(",", page.Messages.Select(page.IsYours));

        // Assert (Then)
        Assert.AreEqual(
            ("Sam Sample,You,Sam Sample", "False,True,False"),
            (authors, yours),
            "Demo User's message should be theirs and headed You, the help desk's headed by its name.");
    }

    /// <summary>
    /// Unit test to verify that a message's time is shown in the clock's time zone, as the user's language writes it.
    /// </summary>
    [TestMethod]
    public void TimeOf_AMessage_ShowsTheTimeOfDayInTheClocksZone()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(Now);
        TimeZoneInfo zone = TimeZoneInfo.CreateCustomTimeZone("Test", TimeSpan.FromHours(-6), "Test", "Test");
        clock.SetLocalTimeZone(zone);
        IndexModel page = CreatePage(HtmxRequest.None, new ChatThread(clock), clock);
        page.OnGet();
        string expected = new DateTime(2026, 12, 11, 3, 56, 0, DateTimeKind.Unspecified).ToString("t", CultureInfo.CurrentCulture);

        // Act (When)
        string time = page.TimeOf(page.Messages[2]);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            time,
            "The message sent four minutes before 10:00 UTC should show as 03:56, six hours behind.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes a thread that starts at <see cref="Now"/>.
    /// </summary>
    /// <returns>The thread.</returns>
    private static ChatThread NewThread()
    {
        return new ChatThread(new FakeTimeProvider(Now));
    }

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="thread">The conversation.</param>
    /// <param name="clock">The page's clock, or <see langword="null"/> for one at <see cref="Now"/>.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind, ChatThread thread, TimeProvider? clock = null)
    {
        return new IndexModel(thread, clock ?? new FakeTimeProvider(Now))
        {
            PageContext = PageRequests.Create(kind, "/Components/ChatBubble/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
