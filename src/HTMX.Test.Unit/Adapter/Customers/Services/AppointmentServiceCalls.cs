namespace HTMX.Test.Unit.Adapter.Customers.Services;

using System;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data;
using HTMX.Adapter.Customers.Data.Seed;
using HTMX.Adapter.Customers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Calls the adapter's services over a started set of them, each call in a scope of its own as one request would be, so
/// that a test can make several requests of one database in turn.
/// </summary>
internal static class AppointmentServiceCalls
{
    /// <summary>
    /// Makes one call to a service.
    /// </summary>
    /// <typeparam name="TService">The service's contract.</typeparam>
    /// <typeparam name="TAnswer">What the call answers.</typeparam>
    /// <param name="services">The started services.</param>
    /// <param name="call">The call.</param>
    /// <returns>The answer.</returns>
    internal static async Task<TAnswer> CallAsync<TService, TAnswer>(
        ServiceProvider services,
        Func<TService, Task<TAnswer>> call)
        where TService : notnull
    {
        using (IServiceScope scope = services.CreateScope())
        {
            TService service = scope.ServiceProvider.GetRequiredService<TService>();
            return await call(service).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Reads an appointment's row straight from the database, deleted or not.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="id">The appointment's identifier.</param>
    /// <returns>The row, or <see langword="null"/> when there is none.</returns>
    internal static Task<Appointment?> ReadRowAsync(ServiceProvider services, AppointmentId id)
    {
        return CallAsync<CustomersDatabaseContext, Appointment?>(
            services,
            context => context.Set<Appointment>().FirstOrDefaultAsync(appointment => appointment.Id == id));
    }

    /// <summary>
    /// Creates an appointment that the rules allow.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="values">The appointment's values.</param>
    /// <returns>The new appointment's identifier.</returns>
    internal static async Task<AppointmentId> CreateAsync(ServiceProvider services, AppointmentValues values)
    {
        AppointmentCreateRequest request = new AppointmentCreateRequest
        {
            Values = values,
            CreatedBy = UserSeed.DemoUser,
        };
        AppointmentCreateResponse response = await CallAsync<IAppointmentService, AppointmentCreateResponse>(
            services,
            appointments => appointments.CreateAsync(request)).ConfigureAwait(false);
        return response.Id ?? throw new InvalidOperationException($"The appointment was refused: {response.Outcome}.");
    }

    /// <summary>
    /// Deletes an appointment, as Demo User.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="version">The version the page showed.</param>
    /// <returns>What became of the request.</returns>
    internal static Task<AppointmentOutcome> DeleteAsync(ServiceProvider services, AppointmentId id, int version = 1)
    {
        AppointmentDeleteRequest request = new AppointmentDeleteRequest
        {
            Id = id,
            Version = new VersionNumber(version),
            DeletedBy = UserSeed.DemoUser,
        };
        return CallAsync<IAppointmentService, AppointmentOutcome>(
            services,
            appointments => appointments.DeleteAsync(request));
    }

    /// <summary>
    /// Brings a deleted appointment back, as Taylor Dummy.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="id">The appointment's identifier.</param>
    /// <returns>What became of the request.</returns>
    internal static Task<AppointmentOutcome> RestoreAsync(ServiceProvider services, AppointmentId id)
    {
        AppointmentRestoreRequest request = new AppointmentRestoreRequest
        {
            Id = id,
            RestoredBy = UserSeed.TaylorDummy,
        };
        return CallAsync<IAppointmentService, AppointmentOutcome>(
            services,
            appointments => appointments.RestoreAsync(request));
    }

    /// <summary>
    /// Makes the values of a call on March 1, 2027, long after the seed's last appointment.
    /// </summary>
    /// <param name="organization">The organization it is with.</param>
    /// <param name="contact">The contact it is with, or <see langword="null"/> for no one in particular.</param>
    /// <param name="owner">The owner, or <see langword="null"/> for Demo User.</param>
    /// <param name="end">When it ends, or <see langword="null"/> for 10:00; it starts at 9:00.</param>
    /// <returns>The values.</returns>
    internal static AppointmentValues CreateValues(
        OrganizationId organization,
        ContactId? contact = null,
        UserId? owner = null,
        OfficeTime? end = null)
    {
        return new AppointmentValues
        {
            Title = new AppointmentTitle("Read the readme"),
            Kind = AppointmentKind.Call,
            Period = new OfficePeriod(At(1, 9, 0), end ?? At(1, 10, 0)),
            Organization = organization,
            Contact = contact,
            Owner = owner ?? UserSeed.DemoUser,
        };
    }

    /// <summary>
    /// Makes an office time in March 2027.
    /// </summary>
    /// <param name="day">The day of the month.</param>
    /// <param name="hour">The hour.</param>
    /// <param name="minute">The minute.</param>
    /// <returns>The office time.</returns>
    internal static OfficeTime At(int day, int hour, int minute)
    {
        return new OfficeTime(new DateTime(2027, 3, day, hour, minute, 0, DateTimeKind.Unspecified));
    }
}
