namespace HTMX.Test.Unit.Adapter.Customers.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data.Seed;
using HTMX.Adapter.Customers.Entities;
using HTMX.Test.Unit.Adapter.Customers.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the contact service behind <see cref="IContactService"/>, over a
/// seeded in-memory database: the pages of an organization's contacts, one contact and their versions, and creating,
/// changing, archiving, restoring, rolling back and deleting a contact.
/// </summary>
[TestClass]
public sealed class ContactServiceTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that following Next through Placeholder Logistics's 18 contacts gives a page of ten and a
    /// page of eight, every contact once, in name order.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_FollowingNextToTheEnd_VisitsEveryContactOnceInNameOrder()
    {
        // Arrange (Given)
        ContactCollectionRequest first = ContactServiceCalls.PageOf(OrganizationSeed.PlaceholderLogistics);

        // Act (When)
        ContactCollectionResponse[] pages =
            await ContactServiceCalls.ReadInTurnAsync(first, CursorPosition.After).ConfigureAwait(false);
        string[] names = [.. pages.SelectMany(static page => page.Items).Select(static contact => contact.Name.Value)];

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { 10, 8 },
            pages.Select(static page => page.Items.Length).ToArray(),
            "The 18 contacts should come as a page of ten and a page of eight.");
        CollectionAssert.AreEqual(
            names.Order(StringComparer.OrdinalIgnoreCase).ToArray(),
            names,
            "The contacts should be in name order across both pages.");
        Assert.HasCount(
            18,
            names.Distinct(),
            "Every contact should appear once.");
        Assert.AreEqual(
            (new RecordCount(18), (ContactCursor?)null),
            (pages[^1].Total, pages[^1].Next),
            "The last page should count all 18 and have no next page.");
    }

    /// <summary>
    /// Unit test to verify that Previous from the second page gives the first page again, with no page before it.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_PreviousFromTheSecondPage_ReturnsTheFirstPage()
    {
        // Arrange (Given)
        ContactCollectionRequest first = ContactServiceCalls.PageOf(OrganizationSeed.PlaceholderLogistics);

        // Act (When)
        ContactCollectionResponse[] pages = await ContactServiceCalls
            .ReadInTurnAsync(first, CursorPosition.After, CursorPosition.Before)
            .ConfigureAwait(false);

        // Assert (Then)
        CollectionAssert.AreEqual(
            pages[0].Items.Select(static contact => contact.Id).ToArray(),
            pages[2].Items.Select(static contact => contact.Id).ToArray(),
            "Previous from the second page should give the first page's contacts, in the same order.");
        Assert.IsNull(
            pages[2].Previous,
            "The first page should have no page before it.");
    }

    /// <summary>
    /// Unit test to verify that every column sorts both ways and pages: following Next to the last page and Previous back
    /// shows every contact in the column's order each way. Contacts with no email address or telephone number come last
    /// whichever way the column goes, and contacts who tie are by name, A to Z.
    /// </summary>
    /// <param name="sort">What to sort by.</param>
    /// <param name="direction">Which way to sort.</param>
    [TestMethod]
    [DataRow(ContactSortColumn.Name, SortDirection.Ascending)]
    [DataRow(ContactSortColumn.Name, SortDirection.Descending)]
    [DataRow(ContactSortColumn.Email, SortDirection.Ascending)]
    [DataRow(ContactSortColumn.Email, SortDirection.Descending)]
    [DataRow(ContactSortColumn.Phone, SortDirection.Ascending)]
    [DataRow(ContactSortColumn.Phone, SortDirection.Descending)]
    [DataRow(ContactSortColumn.Status, SortDirection.Ascending)]
    [DataRow(ContactSortColumn.Status, SortDirection.Descending)]
    public async Task ListAsync_EachSortThereAndBack_ShowsEveryContactInOrder(
        ContactSortColumn sort,
        SortDirection direction)
    {
        // Arrange (Given)
        ContactCollectionRequest first = new ContactCollectionRequest
        {
            Organization = OrganizationSeed.PlaceholderLogistics,
            Sort = sort,
            Direction = direction,
            PageSize = new PageSize(4),
        };
        CursorPosition[] steps =
        [
            .. Enumerable.Repeat(CursorPosition.After, 4),
            .. Enumerable.Repeat(CursorPosition.Before, 4),
        ];

        // Act (When)
        ContactCollectionResponse[] pages = await ContactServiceCalls
            .ReadInTurnAsync(first, steps)
            .ConfigureAwait(false);
        ContactSummary[] there = [.. pages.Take(5).SelectMany(static page => page.Items)];
        ContactSummary[] back = [.. pages.Skip(4).Reverse().SelectMany(static page => page.Items)];
        ContactId[] expected = [.. Sorted(there, sort, direction).Select(static contact => contact.Id)];

        // Assert (Then)
        Assert.HasCount(
            18,
            there.DistinctBy(static contact => contact.Id),
            "Every contact should be shown once.");
        CollectionAssert.AreEqual(
            expected,
            there.Select(static contact => contact.Id).ToArray(),
            "Next should show the contacts in the column's order.");
        CollectionAssert.AreEqual(
            expected,
            back.Select(static contact => contact.Id).ToArray(),
            "Previous should show the same pages on the way back.");
    }

    /// <summary>
    /// Unit test to verify that a cursor naming another organization's contact starts again at the first page, as an
    /// old link to a contact who has since moved would.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_CursorNamesAnotherOrganizationsContact_ReturnsTheFirstPage()
    {
        // Arrange (Given)
        ContactCursor elsewhere = new ContactCursor(ContactSeed.DarcyDataset, CursorPosition.After);
        ContactCollectionRequest request = ContactServiceCalls.PageOf(OrganizationSeed.PlaceholderLogistics, elsewhere);

        // Act (When)
        ContactCollectionResponse[] pages = await ContactServiceCalls.ReadInTurnAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.IsNull(
            pages[0].Request.Cursor,
            "The page should say it is the first page.");
        Assert.AreEqual(
            ContactSeed.AinsleyArchetype,
            pages[0].Items[0].Id,
            "The first page should start with Ainsley Archetype, first by name.");
    }

    /// <summary>
    /// Unit test to verify that an organization nobody belongs to gives an empty page with no page either side.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_OrganizationWithoutContacts_ReturnsAnEmptyPage()
    {
        // Arrange (Given)
        ContactCollectionRequest request = ContactServiceCalls.PageOf(OrganizationSeed.DraftDistribution);

        // Act (When)
        ContactCollectionResponse[] pages = await ContactServiceCalls.ReadInTurnAsync(request).ConfigureAwait(false);
        ContactCollectionResponse page = pages[0];

        // Assert (Then)
        Assert.AreEqual(
            (0, new RecordCount(0), (ContactCursor?)null, (ContactCursor?)null),
            (page.Items.Length, page.Total, page.Previous, page.Next),
            "Draft Distribution's page should be empty, with nowhere to go.");
    }

    /// <summary>
    /// Unit test to verify that each contact on a page carries the version they are at, which their row's confirm
    /// dialog sends with a delete.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_PlaceholderLogistics_GivesEachContactTheirVersion()
    {
        // Arrange (Given)
        ContactCollectionRequest request = ContactServiceCalls.PageOf(OrganizationSeed.PlaceholderLogistics);

        // Act (When)
        ContactCollectionResponse[] pages = await ContactServiceCalls.ReadInTurnAsync(request).ConfigureAwait(false);
        ContactSummary ainsley = pages[0].Items.Single(static contact => contact.Id == new ContactId(10001));

        // Assert (Then)
        Assert.AreEqual(
            new VersionNumber(4),
            ainsley.Version,
            "Ainsley Archetype should be at version 4, their latest.");
    }

    /// <summary>
    /// Unit test to verify that archiving an active contact saves an Archived version, keeps their values and their
    /// organization, and leaves them archived at that version.
    /// </summary>
    [TestMethod]
    public async Task ArchiveAsync_ActiveContact_ArchivesThemAsTheNextVersion()
    {
        // Arrange (Given)
        ContactStatusRequest request =
            CreateRequest(ContactSeed.AinsleyArchetype, OrganizationSeed.PlaceholderLogistics);

        // Act (When)
        (UpdateOutcome outcome, Contact? after, ContactVersion[] history) =
            await ContactServiceCalls.ChangeStatusAsync(request, ChangeKind.Archived).ConfigureAwait(false);
        ContactVersion latest = history[^1];

        // Assert (Then)
        Assert.AreEqual(
            UpdateOutcome.Saved,
            outcome,
            "An active contact should be archived.");
        Assert.AreEqual(
            (TestDatabase.StartedOn, (UserId?)UserSeed.DemoUser, new VersionNumber(5)),
            (after?.ArchivedOn, after?.ArchivedBy, after?.Version),
            "Ainsley Archetype should be archived now, by Demo User, at version 5.");
        Assert.AreEqual(
            (ChangeKind.Archived, OrganizationSeed.PlaceholderLogistics, "Ainsley Archetype"),
            (latest.Change, latest.OrganizationId, latest.Name.Value),
            "The new version should record the archiving and keep the contact's values.");
    }

    /// <summary>
    /// Unit test to verify that restoring an archived contact saves a Restored version and leaves them active.
    /// </summary>
    [TestMethod]
    public async Task RestoreAsync_ArchivedContact_RestoresThemAsTheNextVersion()
    {
        // Arrange (Given)
        ContactStatusRequest request = CreateRequest(ContactSeed.DarcyDataset, new OrganizationId(10005));

        // Act (When)
        (UpdateOutcome outcome, Contact? after, ContactVersion[] history) =
            await ContactServiceCalls.ChangeStatusAsync(request, ChangeKind.Restored).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            UpdateOutcome.Saved,
            outcome,
            "An archived contact should be restored.");
        Assert.AreEqual(
            ((DateTime?)null, (UserId?)null, new VersionNumber(3)),
            (after?.ArchivedOn, after?.ArchivedBy, after?.Version),
            "Darcy Dataset should be active now, at version 3.");
        Assert.AreEqual(
            ChangeKind.Restored,
            history[^1].Change,
            "The new version should record the restoring.");
    }

    /// <summary>
    /// Unit test to verify that an archive or a restore that is refused, or that asks for what is already so, saves
    /// nothing and says why.
    /// </summary>
    /// <param name="contact">The contact's identifier.</param>
    /// <param name="organization">The organization the request is made among.</param>
    /// <param name="change">Archived or Restored.</param>
    /// <param name="expected">What should become of it.</param>
    [TestMethod]
    [DataRow(10001L, 10003L, ChangeKind.Restored, UpdateOutcome.Unchanged, DisplayName = "Already active")]
    [DataRow(10004L, 10005L, ChangeKind.Archived, UpdateOutcome.Unchanged, DisplayName = "Already archived")]
    [DataRow(10001L, 10002L, ChangeKind.Archived, UpdateOutcome.NotFound, DisplayName = "Moved to another")]
    [DataRow(99999L, 10003L, ChangeKind.Archived, UpdateOutcome.NotFound, DisplayName = "An unknown identifier")]
    public async Task ChangeStatus_RefusedOrAlreadyThatWay_SavesNothing(
        long contact,
        long organization,
        ChangeKind change,
        UpdateOutcome expected)
    {
        // Arrange (Given)
        ContactStatusRequest request = CreateRequest(new ContactId(contact), new OrganizationId(organization));

        // Act (When)
        (UpdateOutcome outcome, Contact? _, ContactVersion[] history) =
            await ContactServiceCalls.ChangeStatusAsync(request, change).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            outcome,
            "The request should be answered with why nothing was changed.");
        Assert.IsFalse(
            history.Any(static version => version.ChangedOn == TestDatabase.StartedOn),
            "No version should have been saved.");
    }

    /// <summary>
    /// Unit test to verify that archiving from the contact's own page, which names no organization, archives them
    /// wherever they belong.
    /// </summary>
    [TestMethod]
    public async Task ArchiveAsync_NoOrganizationNamed_ArchivesThem()
    {
        // Arrange (Given)
        ContactStatusRequest request = new ContactStatusRequest
        {
            Id = ContactSeed.AinsleyArchetype,
            ChangedBy = UserSeed.DemoUser,
        };

        // Act (When)
        (UpdateOutcome outcome, Contact? after, ContactVersion[] _) =
            await ContactServiceCalls.ChangeStatusAsync(request, ChangeKind.Archived).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (UpdateOutcome.Saved, (DateTime?)TestDatabase.StartedOn),
            (outcome, after?.ArchivedOn),
            "Ainsley Archetype should be archived.");
    }

    /// <summary>
    /// Unit test to verify that one contact is read with their values, the organization they belong to, and who
    /// created and last changed them.
    /// </summary>
    [TestMethod]
    public async Task FindAsync_AinsleyArchetype_ReturnsTheirValuesAndOrganization()
    {
        // Arrange (Given)
        ContactId id = ContactSeed.AinsleyArchetype;

        // Act (When)
        ContactSingleResponse? contact = await ContactServiceCalls.FindAsync(id).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            ("Placeholder Logistics", new VersionNumber(4), "Head of Examples"),
            (contact?.Organization.Name.Value, contact?.Version, contact?.JobTitle?.Value),
            "Ainsley Archetype should be at Placeholder Logistics, at version 4, as Head of Examples.");
        Assert.AreEqual(
            (UserSeed.DemoUser, (RecordChange?)null),
            (contact?.Created.By.Id, contact?.Archived),
            "Demo User created them, and they are active.");
    }

    /// <summary>
    /// Unit test to verify that an identifier no contact has is answered with nothing.
    /// </summary>
    [TestMethod]
    public async Task FindAsync_UnknownIdentifier_ReturnsNull()
    {
        // Arrange (Given)
        ContactId id = new ContactId(99999);

        // Act (When)
        ContactSingleResponse? contact = await ContactServiceCalls.FindAsync(id).ConfigureAwait(false);

        // Assert (Then)
        Assert.IsNull(
            contact,
            "No contact has the identifier 99999.");
    }

    /// <summary>
    /// Unit test to verify that a contact's versions come newest first, each naming the organization it left them in.
    /// </summary>
    [TestMethod]
    public async Task ListVersionsAsync_AinsleyArchetype_ReturnsNewestFirstWithEachOrganization()
    {
        // Arrange (Given)
        ContactId id = ContactSeed.AinsleyArchetype;

        // Act (When)
        ContactVersionResponse[] versions = await ContactServiceCalls.ListVersionsAsync(id).ConfigureAwait(false);

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { 4, 3, 2, 1 },
            versions.Select(static version => version.Version.Value).ToArray(),
            "The four versions should come newest first.");
        CollectionAssert.AreEqual(
            new[] { "Placeholder Logistics", "Placeholder Logistics", "Fictional Freight", "Fictional Freight" },
            versions.Select(static version => version.Organization?.Name.Value).ToArray(),
            "Each version should name the organization it left Ainsley Archetype in.");
    }

    /// <summary>
    /// Unit test to verify that rolling back to a version in another organization saves its values, the organization
    /// among them, as a RolledBack version that names the version it went back to.
    /// </summary>
    [TestMethod]
    public async Task RollBackAsync_ToAVersionInAnotherOrganization_MovesThemBack()
    {
        // Arrange (Given)
        ContactRollBackRequest request = CreateRollBack(ContactSeed.AinsleyArchetype, version: 4, to: 2);

        // Act (When)
        (UpdateOutcome outcome, Contact? after, ContactVersion[] history) =
            await ContactServiceCalls.RollBackAsync(request).ConfigureAwait(false);
        ContactVersion latest = history[^1];

        // Assert (Then)
        Assert.AreEqual(
            UpdateOutcome.Saved,
            outcome,
            "The roll-back should be saved.");
        Assert.AreEqual(
            (new OrganizationId(10002), "Head of Samples", new VersionNumber(5)),
            (after?.OrganizationId, after?.JobTitle?.Value, after?.Version),
            "Ainsley Archetype should be back at Fictional Freight as Head of Samples, at version 5.");
        Assert.AreEqual(
            (ChangeKind.RolledBack, (VersionNumber?)new VersionNumber(2)),
            (latest.Change, latest.RolledBackTo),
            "The new version should record a roll-back to version 2.");
    }

    /// <summary>
    /// Unit test to verify that a roll-back to a version whose organization is now archived is refused, and saves
    /// nothing.
    /// </summary>
    [TestMethod]
    public async Task RollBackAsync_ToAnArchivedOrganization_SavesNothing()
    {
        // Arrange (Given)
        ContactRollBackRequest request = CreateRollBack(ContactSeed.AinsleyArchetype, version: 4, to: 2);
        OrganizationId fictionalFreight = new OrganizationId(10002);

        // Act (When)
        (UpdateOutcome outcome, Contact? after, ContactVersion[] _) =
            await ContactServiceCalls.RollBackAsync(request, fictionalFreight).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (UpdateOutcome.OrganizationUnavailable, OrganizationSeed.PlaceholderLogistics),
            (outcome, after?.OrganizationId),
            "Fictional Freight is archived, so Ainsley Archetype should stay at Placeholder Logistics.");
    }

    /// <summary>
    /// Unit test to verify that a roll-back that is refused, or that asks for what is already so, saves nothing and
    /// says why.
    /// </summary>
    /// <param name="contact">The contact's identifier.</param>
    /// <param name="version">The version the request says they are at.</param>
    /// <param name="to">The version to roll back to.</param>
    /// <param name="expected">What should become of it.</param>
    [TestMethod]
    [DataRow(10001L, 3, 1, UpdateOutcome.Overtaken, DisplayName = "From a version moved on from")]
    [DataRow(10001L, 4, 4, UpdateOutcome.Unchanged, DisplayName = "To the version they are at")]
    [DataRow(10004L, 2, 1, UpdateOutcome.Archived, DisplayName = "An archived contact")]
    [DataRow(10002L, 1, 1, UpdateOutcome.Archived, DisplayName = "Organization archived")]
    [DataRow(10001L, 4, 9, UpdateOutcome.NotFound, DisplayName = "To a version never had")]
    [DataRow(99999L, 1, 1, UpdateOutcome.NotFound, DisplayName = "An unknown identifier")]
    public async Task RollBackAsync_RefusedOrUnchanged_SavesNothing(
        long contact,
        int version,
        int to,
        UpdateOutcome expected)
    {
        // Arrange (Given)
        ContactRollBackRequest request = CreateRollBack(new ContactId(contact), version, to);

        // Act (When)
        (UpdateOutcome outcome, Contact? _, ContactVersion[] history) =
            await ContactServiceCalls.RollBackAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            outcome,
            "The roll-back should be answered with why nothing was changed.");
        Assert.IsFalse(
            history.Any(static saved => saved.ChangedOn == TestDatabase.StartedOn),
            "No version should have been saved.");
    }

    /// <summary>
    /// Unit test to verify that a new contact at an active organization is created at version 1, created and last
    /// changed by whoever sent them, with one Created version holding their values.
    /// </summary>
    [TestMethod]
    public async Task CreateAsync_ActiveOrganization_CreatesThemWithTheirFirstVersion()
    {
        // Arrange (Given)
        ContactCreateRequest request = CreateNew(10002);

        // Act (When)
        (ContactCreateResponse response, Contact? after, ContactVersion[] history, int added) =
            await ContactServiceCalls.CreateAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (CreateOutcome.Created, 1),
            (response.Outcome, added),
            "One contact should be created.");
        Assert.AreEqual(
            ("Quinn Quickstart", new OrganizationId(10002), new VersionNumber(1)),
            (after?.Name.Value, after?.OrganizationId, after?.Version),
            "Quinn Quickstart should be at Fictional Freight, at version 1.");
        Assert.AreEqual(
            (UserSeed.DemoUser, TestDatabase.StartedOn, TestDatabase.StartedOn, (DateTime?)null),
            (after?.CreatedBy, after?.CreatedOn, after?.LastModifiedOn, after?.ArchivedOn),
            "The contact should be active, created and last changed by Demo User when they were created.");
        Assert.HasCount(
            1,
            history,
            "A new contact should have one version.");
        Assert.AreEqual(
            (ChangeKind.Created, "Quinn Quickstart", "Head of Onboarding", new OrganizationId(10002)),
            (history[0].Change, history[0].Name.Value, history[0].JobTitle?.Value, history[0].OrganizationId),
            "The first version should be a Created one holding the contact's values.");
    }

    /// <summary>
    /// Unit test to verify that a new contact at an organization that takes no one in is not created.
    /// </summary>
    /// <param name="organization">The organization the new contact names.</param>
    [TestMethod]
    [DataRow(10009L, DisplayName = "An archived organization")]
    [DataRow(99999L, DisplayName = "An unknown organization")]
    public async Task CreateAsync_OrganizationUnavailable_CreatesNothing(long organization)
    {
        // Arrange (Given)
        ContactCreateRequest request = CreateNew(organization);

        // Act (When)
        (ContactCreateResponse response, Contact? _, ContactVersion[] _, int added) =
            await ContactServiceCalls.CreateAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (CreateOutcome.OrganizationUnavailable, (ContactId?)null, 0),
            (response.Outcome, response.Id, added),
            "The contact should be refused, with no identifier, and nothing saved.");
    }

    /// <summary>
    /// Unit test to verify that a change to a contact's values and organization is saved as an Edited version, and the
    /// contact takes its values.
    /// </summary>
    [TestMethod]
    public async Task UpdateAsync_NewValuesAndOrganization_SavesTheNextVersion()
    {
        // Arrange (Given)
        ContactUpdateRequest request = CreateUpdate(10001, version: 4, organization: 10002, "Head of Samples");

        // Act (When)
        (UpdateOutcome outcome, Contact? after, ContactVersion[] history) =
            await ContactServiceCalls.UpdateAsync(request).ConfigureAwait(false);
        ContactVersion latest = history[^1];

        // Assert (Then)
        Assert.AreEqual(
            UpdateOutcome.Saved,
            outcome,
            "The change should be saved.");
        Assert.AreEqual(
            (new OrganizationId(10002), "Head of Samples", new VersionNumber(5)),
            (after?.OrganizationId, after?.JobTitle?.Value, after?.Version),
            "Ainsley Archetype should be at Fictional Freight as Head of Samples, at version 5.");
        Assert.AreEqual(
            (ChangeKind.Edited, (VersionNumber?)null, UserSeed.DemoUser),
            (latest.Change, latest.RolledBackTo, latest.ChangedBy),
            "The new version should record an edit by Demo User.");
    }

    /// <summary>
    /// Unit test to verify that a contact's telephone numbers are saved in the order given, read back from the
    /// database the same, and recorded in the new version; reordering numbers is a change.
    /// </summary>
    [TestMethod]
    public async Task UpdateAsync_NumbersAddedAndReordered_SavesThemInOrder()
    {
        // Arrange (Given)
        PhoneNumbers numbers = new PhoneNumbers([new PhoneNumber("+1 555-0199"), new PhoneNumber("+1 555-0142")]);
        ContactUpdateRequest request = CreateUpdate(10001, version: 4, organization: 10003, "Head of Examples", numbers);

        // Act (When)
        (UpdateOutcome outcome, Contact? after, ContactVersion[] history) =
            await ContactServiceCalls.UpdateAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (UpdateOutcome.Saved, numbers, numbers),
            (outcome, after?.PhoneNumbers, history[history.Length - 1].PhoneNumbers),
            "The numbers should be saved, read back and recorded in the order given.");
    }

    /// <summary>
    /// Unit test to verify that a change that is refused, or that sends the values the contact already holds, saves
    /// nothing and says why.
    /// </summary>
    /// <param name="contact">The contact's identifier.</param>
    /// <param name="version">The version the change started from.</param>
    /// <param name="organization">The organization the change names.</param>
    /// <param name="expected">What should become of it.</param>
    [TestMethod]
    [DataRow(10001L, 3, 10003L, UpdateOutcome.Overtaken, DisplayName = "From a version moved on from")]
    [DataRow(10001L, 4, 10003L, UpdateOutcome.Unchanged, DisplayName = "The values they hold")]
    [DataRow(10001L, 4, 10009L, UpdateOutcome.OrganizationUnavailable, DisplayName = "Into an archived organization")]
    [DataRow(10004L, 2, 10005L, UpdateOutcome.Archived, DisplayName = "An archived contact")]
    [DataRow(10002L, 1, 10009L, UpdateOutcome.Archived, DisplayName = "Organization archived")]
    [DataRow(99999L, 1, 10003L, UpdateOutcome.NotFound, DisplayName = "An unknown identifier")]
    public async Task UpdateAsync_RefusedOrUnchanged_SavesNothing(
        long contact,
        int version,
        long organization,
        UpdateOutcome expected)
    {
        // Arrange (Given)
        ContactUpdateRequest request = CreateUpdate(contact, version, organization, "Head of Examples");

        // Act (When)
        (UpdateOutcome outcome, Contact? _, ContactVersion[] history) =
            await ContactServiceCalls.UpdateAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            outcome,
            "The change should be answered with why nothing was saved.");
        Assert.IsFalse(
            history.Any(static saved => saved.ChangedOn == TestDatabase.StartedOn),
            "No version should have been saved.");
    }

    /// <summary>
    /// Unit test to verify that an archived contact is deleted, with their history, at the
    /// version the page showed.
    /// </summary>
    [TestMethod]
    public async Task DeleteAsync_DarcyDataset_DeletesThemAndTheirHistory()
    {
        // Arrange (Given)
        ContactDeleteRequest request = CreateDelete(ContactSeed.DarcyDataset, 2);

        // Act (When)
        (DeleteOutcome outcome, Contact? after, ContactVersion[] history) =
            await ContactServiceCalls.DeleteAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            DeleteOutcome.Deleted,
            outcome,
            "Darcy Dataset, archived in an active organization, should be deleted.");
        Assert.IsNull(
            after,
            "Darcy Dataset should no longer be found.");
        Assert.IsEmpty(
            history,
            "Their history should go with them.");
    }

    /// <summary>
    /// Unit test to verify that a contact of an archived organization can be archived, restored and archived again, and
    /// then deleted, since the organization can be deleted only once no contact belongs to it.
    /// </summary>
    [TestMethod]
    public async Task DeleteAsync_OrganizationArchived_ArchivesRestoresAndDeletes()
    {
        // Arrange (Given)
        ContactId carmen = new ContactId(10003);
        ContactStatusRequest status = CreateRequest(carmen, OrganizationSeed.MockupMedia);
        UpdateOutcome archived;
        UpdateOutcome restored;
        UpdateOutcome archivedAgain;
        DeleteOutcome deleted;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        using (IServiceScope scope = services.CreateScope())
        {
            IContactService contacts = scope.ServiceProvider.GetRequiredService<IContactService>();
            archived = await contacts.ArchiveAsync(status).ConfigureAwait(false);
            restored = await contacts.RestoreAsync(status).ConfigureAwait(false);
            archivedAgain = await contacts.ArchiveAsync(status).ConfigureAwait(false);
            deleted = await contacts.DeleteAsync(CreateDelete(carmen, 4)).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            (UpdateOutcome.Saved, UpdateOutcome.Saved, UpdateOutcome.Saved, DeleteOutcome.Deleted),
            (archived, restored, archivedAgain, deleted),
            "An archived organization should close its contacts' values, not their status, and let them be deleted.");
    }

    /// <summary>
    /// Unit test to verify that a delete the rules refuse deletes nothing. The rules run in order, and each row passes
    /// every rule before the one it breaks.
    /// </summary>
    /// <param name="id">The contact's identifier.</param>
    /// <param name="version">The version the page showed them at.</param>
    /// <param name="organization">The organization whose contacts the request was made among, if any.</param>
    /// <param name="expected">What should become of the request.</param>
    [TestMethod]
    [DataRow(99999L, 1, null, DeleteOutcome.NotFound, DisplayName = "An unknown identifier")]
    [DataRow(10004L, 2, 10009L, DeleteOutcome.NotFound, DisplayName = "Among another organization's contacts")]
    [DataRow(10003L, 1, null, DeleteOutcome.Active, DisplayName = "An active contact of an archived organization")]
    [DataRow(10001L, 4, null, DeleteOutcome.Active, DisplayName = "An active contact")]
    [DataRow(10004L, 1, null, DeleteOutcome.Overtaken, DisplayName = "From a version they have moved on from")]
    public async Task DeleteAsync_Refused_DeletesNothing(
        long id,
        int version,
        long? organization,
        DeleteOutcome expected)
    {
        // Arrange (Given)
        OrganizationId? among = organization is long named ? new OrganizationId(named) : null;
        ContactDeleteRequest request = CreateDelete(new ContactId(id), version, among);
        ContactSingleResponse? before = await ContactServiceCalls.FindAsync(request.Id).ConfigureAwait(false);

        // Act (When)
        (DeleteOutcome outcome, Contact? after, ContactVersion[] history) =
            await ContactServiceCalls.DeleteAsync(request).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            outcome,
            $"The delete should be answered {expected}.");
        Assert.AreEqual(
            before?.Version,
            after?.Version,
            "The contact should still be there, at the version they were.");
        Assert.HasCount(
            before is null ? 0 : before.Version.Value,
            history,
            "The history should keep every version.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Sorts contacts as the list should: by the column's text ignoring capitals, those with none last, or by whether
    /// they are archived, and then by name, A to Z.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="sort">What to sort by.</param>
    /// <param name="direction">Which way to sort.</param>
    /// <returns>The contacts in the order expected.</returns>
    private static ContactSummary[] Sorted(
        ContactSummary[] contacts,
        ContactSortColumn sort,
        SortDirection direction)
    {
        // Active sorts before archived as text too, so every column can be compared as text.
        Func<ContactSummary, string?> key = sort switch
        {
            ContactSortColumn.Email =>
                static contact => contact.Email?.Value,
            ContactSortColumn.Phone =>
                static contact => contact.PhoneNumbers.Values.FirstOrDefault().Value,
            ContactSortColumn.Status =>
                static contact => contact.ArchivedOn is null ? "1" : "2",
            _ =>
                static contact => contact.Name.Value,
        };
        IOrderedEnumerable<ContactSummary> grouped = contacts.OrderBy(contact => key(contact) is null);
        IOrderedEnumerable<ContactSummary> ordered = direction == SortDirection.Descending
            ? grouped.ThenByDescending(key, StringComparer.OrdinalIgnoreCase)
            : grouped.ThenBy(key, StringComparer.OrdinalIgnoreCase);
        return
        [
            .. ordered
                .ThenBy(static contact => contact.Name.Value, StringComparer.OrdinalIgnoreCase)
                .ThenBy(static contact => contact.Id.Value),
        ];
    }

    /// <summary>
    /// Creates a delete as a contact's confirm dialog would send it: from their own page, or from their row on an
    /// organization's Contacts tab.
    /// </summary>
    /// <param name="contact">The contact to delete.</param>
    /// <param name="version">The version the dialog showed them at.</param>
    /// <param name="organization">The organization whose Contacts tab sent it, or <see langword="null"/> for the
    /// contact's own page.</param>
    /// <returns>The delete.</returns>
    private static ContactDeleteRequest CreateDelete(
        ContactId contact,
        int version,
        OrganizationId? organization = null)
    {
        return new ContactDeleteRequest
        {
            Id = contact,
            Organization = organization,
            Version = new VersionNumber(version),
        };
    }

    /// <summary>
    /// Creates a new contact from Demo User, Quinn Quickstart, with invented values, at the organization given.
    /// </summary>
    /// <param name="organization">The organization they would belong to.</param>
    /// <returns>The new contact.</returns>
    private static ContactCreateRequest CreateNew(long organization)
    {
        return new ContactCreateRequest
        {
            Name = new DisplayName("Quinn Quickstart"),
            JobTitle = new JobTitle("Head of Onboarding"),
            Email = new EmailAddress("quinn.quickstart@freight.example"),
            Organization = new OrganizationId(organization),
            CreatedBy = UserSeed.DemoUser,
        };
    }

    /// <summary>
    /// Creates a request from Demo User to archive or restore a contact.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <param name="organization">The organization the request is made among.</param>
    /// <returns>The request.</returns>
    private static ContactStatusRequest CreateRequest(ContactId contact, OrganizationId organization)
    {
        return new ContactStatusRequest
        {
            Id = contact,
            Organization = organization,
            ChangedBy = UserSeed.DemoUser,
        };
    }

    /// <summary>
    /// Creates a roll-back from Demo User.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <param name="version">The version the request says they are at.</param>
    /// <param name="to">The version to roll back to.</param>
    /// <returns>The request.</returns>
    private static ContactRollBackRequest CreateRollBack(ContactId contact, int version, int to)
    {
        return new ContactRollBackRequest
        {
            Id = contact,
            Version = new VersionNumber(version),
            To = new VersionNumber(to),
            ChangedBy = UserSeed.DemoUser,
        };
    }

    /// <summary>
    /// Creates a change from Demo User that sends Ainsley Archetype's seeded values, with the job title and the
    /// organization given.
    /// </summary>
    /// <param name="contact">The contact the change is for.</param>
    /// <param name="version">The version the change started from.</param>
    /// <param name="organization">The organization the change names.</param>
    /// <param name="jobTitle">The job title the change sends.</param>
    /// <param name="phoneNumbers">The telephone numbers the change sends, or <see langword="null"/> for the one
    /// Ainsley Archetype has.</param>
    /// <returns>The change.</returns>
    private static ContactUpdateRequest CreateUpdate(
        long contact,
        int version,
        long organization,
        string jobTitle,
        PhoneNumbers? phoneNumbers = null)
    {
        return new ContactUpdateRequest
        {
            Id = new ContactId(contact),
            Version = new VersionNumber(version),
            Name = new DisplayName("Ainsley Archetype"),
            JobTitle = new JobTitle(jobTitle),
            Email = new EmailAddress("ainsley.archetype@placeholder.example"),
            PhoneNumbers = phoneNumbers ?? new PhoneNumbers([new PhoneNumber("+1 555-0142")]),
            Notes = new Notes("Prefers email to phone. Follow up in January about the placeholder order."),
            Organization = new OrganizationId(organization),
            ChangedBy = UserSeed.DemoUser,
        };
    }

    #endregion Private Methods
}
