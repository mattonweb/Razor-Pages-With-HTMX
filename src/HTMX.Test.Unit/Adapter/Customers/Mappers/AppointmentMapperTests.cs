namespace HTMX.Test.Unit.Adapter.Customers.Mappers;

using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data;
using HTMX.Adapter.Customers.Data.Seed;
using HTMX.Adapter.Customers.Entities;
using HTMX.Adapter.Customers.Mappers;
using HTMX.Test.Unit.Adapter.Customers.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AppointmentMapper"/> class: the rules the
/// Appointments table enforces on every save, whatever the services ask first.
/// </summary>
[TestClass]
public sealed class AppointmentMapperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the database itself refuses to delete a contact an appointment is with. Hadley Handout
    /// has two.
    /// </summary>
    [TestMethod]
    public async Task SaveChanges_DeleteContactWithAppointments_ThrowsDbUpdateException()
    {
        // Arrange (Given)
        ContactId hadley = new ContactId(10007);
        bool exceptionThrown = false;

        // Act (When)
        using (InMemoryDatabase database = await CreateSeededDatabaseAsync().ConfigureAwait(false))
        {
            using (CustomersDatabaseContext context = TestDatabase.CreateContext(database))
            {
                DbSet<Contact> contacts = context.Set<Contact>();
                contacts.Remove(await contacts.SingleAsync(contact => contact.Id == hadley).ConfigureAwait(false));
                try
                {
                    await context.SaveChangesAsync().ConfigureAwait(false);
                }
                catch (DbUpdateException)
                {
                    exceptionThrown = true;
                }
            }
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "Deleting Hadley Handout should be refused with DbUpdateException.");
    }

    /// <summary>
    /// Unit test to verify that of two requests that read the same version of an appointment, only the first saves.
    /// </summary>
    [TestMethod]
    public async Task SaveChanges_RowSavedSinceItWasRead_ThrowsDbUpdateConcurrencyException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        using (InMemoryDatabase database = await CreateSeededDatabaseAsync().ConfigureAwait(false))
        {
            using (CustomersDatabaseContext first = TestDatabase.CreateContext(database))
            {
                using (CustomersDatabaseContext second = TestDatabase.CreateContext(database))
                {
                    await RetitleAsync(first, "First").ConfigureAwait(false);
                    await RetitleAsync(second, "Second").ConfigureAwait(false);
                    await first.SaveChangesAsync().ConfigureAwait(false);
                    try
                    {
                        await second.SaveChangesAsync().ConfigureAwait(false);
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        exceptionThrown = true;
                    }
                }
            }
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The second save should be refused with DbUpdateConcurrencyException.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates a database with its tables and the seed in them, with the clock stopped at the tests' start time.
    /// </summary>
    /// <returns>The database, which the caller disposes.</returns>
    private static Task<InMemoryDatabase> CreateSeededDatabaseAsync()
    {
        return TestDatabase.CreateSeededAsync(TestDatabase.CreateClock());
    }

    /// <summary>
    /// Reads the first appointment and gives it a title and the next version, without saving it.
    /// </summary>
    /// <param name="context">The context of the request that changes it.</param>
    /// <param name="title">The title.</param>
    /// <returns>A task that completes when the change is ready to save.</returns>
    private static async Task RetitleAsync(CustomersDatabaseContext context, string title)
    {
        Appointment appointment = await context.Set<Appointment>()
            .SingleAsync(static appointment => appointment.Id == AppointmentSeed.PlaceholderOrder)
            .ConfigureAwait(false);
        context.Entry(appointment).Property(static row => row.Title).CurrentValue = new AppointmentTitle(title);
        context.Entry(appointment).Property(static row => row.Version).CurrentValue = new VersionNumber(2);
    }

    #endregion Private Methods
}
