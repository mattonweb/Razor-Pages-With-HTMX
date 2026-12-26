namespace HTMX.Test.Unit.Application.Web.Pages.Components.ItemList;

using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ItemList;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the List page, whose HTMX
/// section's list of organizations grows ten at a time, as its last item comes into view or as Load more is pressed.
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
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public async Task OnGetAsync_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubOrganizationService(organizations: []), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        await page.OnGetAsync(null, null, CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the whole page reads as many items as the address asks, from the first, never fewer
    /// than ten nor more than a hundred, and ignores a load's last organization without HTMX.
    /// </summary>
    /// <param name="shown">How many items the address asks for, or <see langword="null"/> for none.</param>
    /// <param name="read">How many items the page should read.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(null, 10, DisplayName = "No count")]
    [DataRow(30, 30, DisplayName = "Thirty")]
    [DataRow(3, 10, DisplayName = "Fewer than ten")]
    [DataRow(500, 100, DisplayName = "More than a hundred")]
    public async Task OnGetAsync_WholePage_ReadsTheItemsTheAddressAsks(int? shown, int read)
    {
        // Arrange (Given)
        StubOrganizationService organizations = new StubOrganizationService(organizations: CreateOrganizations(10));
        IndexModel page = CreatePage(organizations, HtmxRequest.None);

        // Act (When)
        IActionResult result = await page.OnGetAsync(shown, after: 10005, CancellationToken.None).ConfigureAwait(false);
        OrganizationCollectionRequest? sent = organizations.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            (true, read, (OrganizationCursor?)null, RecordStatus.Active, OrganizationSortColumn.Name),
            (result is PageResult, sent?.PageSize.Value, sent?.Cursor, sent?.Status, sent?.Sort),
            "The page should read that many active organizations by name, from the first.");
    }

    /// <summary>
    /// Unit test to verify that a load HTMX sends reads the ten after the last item and names the page's new address,
    /// and that its first item takes the keyboard only when Load more was pressed, not when the last item came into
    /// view.
    /// </summary>
    /// <param name="scrolled">Whether the last item sent the load, rather than a press of Load more.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(true, DisplayName = "The last item, as it comes into view")]
    [DataRow(false, DisplayName = "Load more, pressed")]
    public async Task OnGetAsync_LoadByHtmx_AnswersTheNextTenTakingTheKeyboardOnlyWhenPressed(bool scrolled)
    {
        // Arrange (Given)
        StubOrganizationService organizations = new StubOrganizationService(organizations: CreateOrganizations(10));
        IndexModel page = CreatePage(organizations, HtmxRequest.Partial);
        page.Scrolled = scrolled;

        // Act (When)
        IActionResult result = await page.OnGetAsync(20, after: 10010, CancellationToken.None).ConfigureAwait(false);
        OrganizationCollectionRequest? sent = organizations.LastRequest();
        string? view = (result as PartialViewResult)?.ViewName;
        string address = page.Response.Headers["HX-Replace-Url"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            (new OrganizationCursor(new OrganizationId(10010), CursorPosition.After), 10),
            (sent?.Cursor, sent?.PageSize.Value),
            "A load should read the ten after the last item.");
        Assert.AreEqual(
            ("_GrowingAnswer", 11, 20, !scrolled, "/Components/ItemList/Index?shown=20"),
            (view, page.FirstPosition, page.Shown, page.FirstRowFocused, address),
            "HTMX should get items 11 to 20, the first taking the keyboard only when pressed, and the new address.");
    }

    /// <summary>
    /// Unit test to verify that when no organization follows the last item the page asks for nothing more as it
    /// scrolls, on the page and in a load's answer alike.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), DisplayName = "The page")]
    [DataRow(nameof(HtmxRequest.Partial), DisplayName = "A load")]
    public async Task OnGetAsync_NothingFollows_GrowsNoFurther(string kind)
    {
        // Arrange (Given)
        StubOrganizationService organizations = new StubOrganizationService(organizations: CreateOrganizations(10));
        IndexModel page = CreatePage(organizations, Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        await page.OnGetAsync(20, after: 10010, CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.IsNull(
            page.GrowsFrom,
            "With no organization after the last item, the page should ask for nothing more.");
    }

    /// <summary>
    /// Unit test to verify that the details are of the supplier the address names, or of the first.
    /// </summary>
    /// <param name="id">The supplier, as sent.</param>
    /// <param name="name">The name of the one that should show.</param>
    [TestMethod]
    [DataRow(null, "Example Freight", DisplayName = "None named")]
    [DataRow(10003, "Placeholder Parts", DisplayName = "One named")]
    [DataRow(99, "Example Freight", DisplayName = "No such supplier")]
    public void Supplier_AnId_IsTheOneShown(int? id, string name)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubOrganizationService(organizations: []), HtmxRequest.None);

        // Act (When)
        page.SupplierId = id;

        // Assert (Then)
        Assert.AreEqual(
            (name, $"/Components/ItemList/Index?supplier={page.Supplier.Id}"),
            (page.Supplier.Name, page.SupplierAddress(page.Supplier)),
            "The supplier named should show, at an address that names it.");
    }

    /// <summary>
    /// Unit test to verify that the invitation answers HTMX with its form as sent and a toast that counts the people
    /// chosen.
    /// </summary>
    /// <param name="ids">The people, as sent, with spaces between them.</param>
    /// <param name="message">What the toast should say.</param>
    [TestMethod]
    [DataRow("", "Nobody was chosen.", DisplayName = "Nobody")]
    [DataRow("10001", "1 person chosen. No invitation was sent.", DisplayName = "One")]
    [DataRow("10001 10003 99", "2 people chosen. No invitation was sent.", DisplayName = "Two, and one there is not")]
    public void OnPostInvite_ByHtmx_AnswersTheFormAndTheToast(string ids, string message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubOrganizationService(organizations: []), HtmxRequest.Partial);
        long[] people = [.. ids
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(static id => long.Parse(id, CultureInfo.InvariantCulture))];

        // Act (When)
        IActionResult result = page.OnPostInvite(people);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.InvitedPartial, message, 0),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message, page.TempData.Count),
            "HTMX should get the form and the toast, with nothing left for a page.");
    }

    /// <summary>
    /// Unit test to verify that settings sent without HTMX redirect to the page, which shows them as sent, with the
    /// toast.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task OnPostSettings_WithoutHtmx_LeavesThemForThePage()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubOrganizationService(organizations: []), HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnPostSettings(["archived", "mentions", "nowhere"]);
        await page.OnGetAsync(null, null, CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (true, "mentions archived", "Saved: 2 of 3 settings on. Nothing was kept."),
            (result is RedirectToPageResult, string.Join(' ', page.SettingsOn), page.Toast?.Message),
            "The browser should be sent back to the page, which shows the settings and the toast.");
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
    /// Creates the page as the framework would for one request: the headers HTMX 4 sends for that kind of request,
    /// and stand-ins for routing and what a partial needs to render.
    /// </summary>
    /// <param name="organizations">The organization service the page reads through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(StubOrganizationService organizations, HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/ItemList/Index");
        return new IndexModel(organizations)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
