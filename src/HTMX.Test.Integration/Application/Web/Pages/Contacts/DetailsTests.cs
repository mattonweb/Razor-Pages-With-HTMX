namespace HTMX.Test.Integration.Application.Web.Pages.Contacts;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for a contact's page, at /contacts/{id}, run through the whole application: how it names
/// an organization that has been archived, and why some contacts cannot be deleted. Bellamy Benchmark, contact 10002,
/// works for Mockup Media, organization 10009, which the seed archived.
/// </summary>
[TestClass]
public sealed class DetailsTests : IDisposable
{
    #region Private Fields

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the contact's page names their archived organization as a muted link that the
    /// Archived chip follows 8px later.
    /// </summary>
    [TestMethod]
    public async Task Get_ArchivedOrganization_FollowsItsLinkWithTheChip()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, "/contacts/10002", HtmxRequest.None).ConfigureAwait(false);
        string chipped = string.Join("|", Html.ArchivedLinksWithTheirChip(page.Body));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "/organizations/10009"),
            (page.Status, chipped),
            "Mockup Media's link should be followed 8px later by the Archived chip.");
    }

    /// <summary>
    /// Integration test to verify that an archived contact whom an appointment on the calendar is with, Hadley Handout,
    /// 10007, of Demo Dairy Co., cannot be deleted from their page nor from their organization's list: each has a
    /// dialog that says so and leads to their Calendar tab, in place of the form that deletes.
    /// </summary>
    /// <param name="address">The page.</param>
    [TestMethod]
    [DataRow("/contacts/10007", DisplayName = "Their page")]
    [DataRow("/organizations/10001/contacts", DisplayName = "Their organization's list")]
    public async Task Get_ArchivedWithAnAppointment_SaysWhyTheyCannotBeDeleted(string address)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, "/contacts/10007").ConfigureAwait(false);
        Answer archived = await Requests
            .PostAsync(browser, "/contacts/10007?handler=Archive", HtmxRequest.None, Html.Form(token, []))
            .ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, address, HtmxRequest.None).ConfigureAwait(false);
        string body = WebUtility.HtmlDecode(answer.Body);
        bool refused = body.Contains("Hadley Handout can't be deleted", StringComparison.Ordinal);
        bool linked = body.Contains("href=\"/contacts/10007/calendar?month=", StringComparison.Ordinal);
        bool deletes = body.Contains("Delete Hadley Handout permanently?", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, true, true, false),
            (archived.Status, refused, linked, deletes),
            "The dialog should say why and lead to their Calendar tab, and offer no delete.");
    }

    /// <summary>
    /// Integration test to verify that a contact of an archived organization, Carmen Casefile, 10003, of Mockup Media,
    /// can be archived and then deleted from their page and from their organization's list, though not edited.
    /// </summary>
    /// <param name="address">The page.</param>
    /// <param name="archive">The handler that archives them there, and what it needs to name them.</param>
    /// <param name="delete">The handler that deletes them there, and what it needs to name them.</param>
    [TestMethod]
    [DataRow("/contacts/10003", "handler=Archive", "handler=Delete", DisplayName = "Their page")]
    [DataRow(
        "/organizations/10009/contacts",
        "contact=10003&handler=ArchiveContact",
        "contact=10003&handler=DeleteContact",
        DisplayName = "Their organization's list")]
    public async Task Post_ArchivedOrganization_ArchivesAndDeletesTheContact(
        string address,
        string archive,
        string delete)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, address).ConfigureAwait(false);
        Dictionary<string, string> version = new Dictionary<string, string> { ["version"] = "2" };

        // Act (When)
        Answer before = await Requests.GetAsync(browser, "/contacts/10003", HtmxRequest.None).ConfigureAwait(false);
        await Requests
            .PostAsync(browser, $"{address}?{archive}", HtmxRequest.None, Html.Form(token, []))
            .ConfigureAwait(false);
        Answer archived = await Requests.GetAsync(browser, address, HtmxRequest.None).ConfigureAwait(false);
        await Requests
            .PostAsync(browser, $"{address}?{delete}", HtmxRequest.None, Html.Form(token, version))
            .ConfigureAwait(false);
        Answer after = await Requests.GetAsync(browser, "/contacts/10003", HtmxRequest.None).ConfigureAwait(false);
        bool edits = before.Body.Contains("href=\"/contacts/10003/edit\"", StringComparison.Ordinal);
        bool offered = archived.Body.Contains("Delete Carmen Casefile permanently?", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (false, true, HttpStatusCode.NotFound),
            (edits, offered, after.Status),
            "The contact should be archived and deleted while their organization is archived, but never edited.");
    }

    /// <summary>
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods
}
