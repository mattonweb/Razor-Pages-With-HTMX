namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DetailsModel"/> class: an appointment's own page.
/// </summary>
[TestClass]
public sealed class DetailsModelTests
{
    private static readonly DateOnly Day = new DateOnly(2026, 12, 16);

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the appointment its address names, and answers 404 when there is none,
    /// with the heading focused only when HTMX asked.
    /// </summary>
    /// <param name="id">The identifier in the address.</param>
    /// <param name="kind">What sent the request.</param>
    /// <param name="status">The answer's status.</param>
    /// <param name="heading">Whether the heading should take the keyboard.</param>
    [TestMethod]
    [DataRow(10002, nameof(HtmxRequest.None), StatusCodes.Status200OK, false, DisplayName = "There, from the browser")]
    [DataRow(10002, nameof(HtmxRequest.Boosted), StatusCodes.Status200OK, true, DisplayName = "There, from a link")]
    [DataRow(99, nameof(HtmxRequest.None), StatusCodes.Status404NotFound, false, DisplayName = "Not there")]
    public async Task OnGetAsync_AnIdentifier_ShowsItOrAnswersNotFound(long id, string kind, int status, bool heading)
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9));
        DetailsModel page = new DetailsModel(service)
        {
            PageContext = PageRequests.Create(Enum.Parse<HtmxRequest>(kind), "/Calendar/Details"),
        };

        // Act (When)
        await page.OnGetAsync(id, CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (status, status == StatusCodes.Status200OK, heading, id),
            (page.Response.StatusCode, page.Appointment is not null, page.HeadingFocused, page.Missing.Id),
            "The page should show the appointment, or say with 404 that there is none.");
    }

    /// <summary>
    /// Unit test to verify that the link to the calendar leads to the appointment's month, with it open.
    /// </summary>
    [TestMethod]
    public void CalendarRouteValues_AnAppointment_LeadToItsMonthWithItOpen()
    {
        // Arrange (Given)
        Dictionary<string, string> expected = new Dictionary<string, string>
        {
            ["month"] = "2026-12",
            ["appointment"] = "10002",
        };

        // Act (When)
        Dictionary<string, string> values =
            DetailsModel.CalendarRouteValues(SampleAppointments.FullCall(10002, Day, 9));

        // Assert (Then)
        CollectionAssert.AreEquivalent(
            expected,
            values,
            "The link should name the month and the appointment.");
    }

    #endregion Public Methods
}
