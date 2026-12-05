namespace HTMX.Test.Integration.Application.Web.Pages.Contacts;

using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for a contact's page, at /contacts/{id}, run through the whole application: how it names
/// an organization that has been archived. Bellamy Benchmark, contact 10002, works for Mockup Media, organization
/// 10009, which the seed archived.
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
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods
}
