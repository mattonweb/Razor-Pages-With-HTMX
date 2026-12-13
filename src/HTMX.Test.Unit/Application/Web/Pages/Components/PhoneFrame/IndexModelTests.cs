namespace HTMX.Test.Unit.Application.Web.Pages.Components.PhoneFrame;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.PhoneFrame;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Phone frame page, whose
/// screen shows the first active organizations by name, and whose heading takes the focus only when HTMX loaded it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public async Task OnGetAsync_AnyRequest_FocusesTheHeadingOnlyForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubOrganizationService(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the page reads the first five active organizations by name, as the list does, and
    /// shows what it read.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnGetAsync_AnyRequest_ShowsTheFirstFiveActiveByName()
    {
        // Arrange (Given)
        StubOrganizationService organizations = new StubOrganizationService(organizations: CreateOrganizations(5));
        IndexModel page = CreatePage(organizations, HtmxRequest.None);

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        OrganizationCollectionRequest? sent = organizations.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            (5, (OrganizationCursor?)null, RecordStatus.Active, OrganizationSortColumn.Name, SortDirection.Ascending),
            (sent?.PageSize.Value, sent?.Cursor, sent?.Status, sent?.Sort, sent?.Direction),
            "The page should read the first five active organizations by name.");
        Assert.AreEqual(
            (5, "Sample Organization 1"),
            (page.Organizations.Length, page.Organizations[0].Name.Value),
            "The screen should show the organizations read.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates active organizations, numbered from 10001.
    /// </summary>
    /// <param name="count">How many.</param>
    /// <returns>The organizations, as the list reads them.</returns>
    private static OrganizationSummary[] CreateOrganizations(int count)
    {
        OrganizationSummary[] organizations = new OrganizationSummary[count];
        for (int index = 0; index < count; index++)
        {
            organizations[index] = new OrganizationSummary
            {
                Id = new OrganizationId(10001 + index),
                Name = new OrganizationName($"Sample Organization {index + 1}"),
                Industry = Industry.Manufacturing,
                Contacts = new RecordCount(0),
                LastModifiedOn = new DateTime(2026, 11, 8, 9, 30, 0, DateTimeKind.Utc),
            };
        }

        return organizations;
    }

    /// <summary>
    /// Makes the page for one request.
    /// </summary>
    /// <param name="organizations">The organization service the page reads through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(StubOrganizationService organizations, HtmxRequest kind)
    {
        return new IndexModel(organizations)
        {
            PageContext = PageRequests.Create(kind, "/Components/PhoneFrame/Index"),
        };
    }

    #endregion Private Methods
}
