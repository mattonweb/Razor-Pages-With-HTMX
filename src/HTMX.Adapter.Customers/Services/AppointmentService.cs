namespace HTMX.Adapter.Customers.Services;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Entities;
using HTMX.Adapter.Customers.Providers;

/// <summary>
/// The rules over appointments, behind <see cref="IAppointmentService"/>; the queries themselves are the provider's.
/// </summary>
internal sealed class AppointmentService : IAppointmentService
{
    private readonly AppointmentProvider _provider;
    private readonly AppointmentPartyProvider _parties;
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentService"/> class.
    /// </summary>
    /// <param name="provider">Runs the queries over appointments.</param>
    /// <param name="parties">Reads whom a new appointment can name.</param>
    /// <param name="clock">Says when a change is made.</param>
    public AppointmentService(AppointmentProvider provider, AppointmentPartyProvider parties, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(parties);
        ArgumentNullException.ThrowIfNull(clock);
        this._provider = provider;
        this._parties = parties;
        this._clock = clock;
    }

    /// <inheritdoc/>
    public Task<AppointmentSummary[]> ListAsync(
        AppointmentCollectionRequest request,
        CancellationToken cancellationToken = default)
    {
        return this._provider.ListAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<AppointmentSingleResponse?> FindAsync(AppointmentId id, CancellationToken cancellationToken = default)
    {
        return this._provider.FindAsync(id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<AppointmentChoicesResponse> ListChoicesAsync(CancellationToken cancellationToken = default)
    {
        AppointmentOrganization[] organizations = await this._provider
            .ListOrganizationsAsync(cancellationToken)
            .ConfigureAwait(false);
        UserReference[] owners = await this._provider.ListOwnersAsync(cancellationToken).ConfigureAwait(false);
        return new AppointmentChoicesResponse { Organizations = organizations, Owners = owners };
    }

    /// <inheritdoc/>
    public async Task<AppointmentPartyChoicesResponse> ListPartyChoicesAsync(
        CancellationToken cancellationToken = default)
    {
        AppointmentOrganization[] organizations = await this._parties
            .ListOrganizationsAsync(cancellationToken)
            .ConfigureAwait(false);
        UserReference[] owners = await this._parties.ListOwnersAsync(cancellationToken).ConfigureAwait(false);
        return new AppointmentPartyChoicesResponse { Organizations = organizations, Owners = owners };
    }

    /// <inheritdoc/>
    public Task<ContactReference[]> ListContactChoicesAsync(
        OrganizationId organization,
        CancellationToken cancellationToken = default)
    {
        return this._parties.ListContactsAsync(organization, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<AppointmentCreateResponse> CreateAsync(
        AppointmentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        AppointmentOutcome? refusal = await this
            .FindRefusalAsync(request.Values, before: null, cancellationToken)
            .ConfigureAwait(false);
        if (refusal is AppointmentOutcome refused)
        {
            return new AppointmentCreateResponse { Outcome = refused };
        }

        Appointment appointment = AppointmentChanges.Start(request, this._clock.GetUtcNow().UtcDateTime);
        AppointmentId id = await this._provider.AddAsync(appointment, cancellationToken).ConfigureAwait(false);
        return new AppointmentCreateResponse { Outcome = AppointmentOutcome.Saved, Id = id };
    }

    /// <inheritdoc/>
    public async Task<AppointmentOutcome> UpdateAsync(
        AppointmentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        Appointment? current = await this._provider
            .FindForChangeAsync(request.Id, cancellationToken)
            .ConfigureAwait(false);
        if (current is null || current.DeletedOn is not null)
        {
            return AppointmentOutcome.NotFound;
        }

        if (current.Version != request.Version)
        {
            return AppointmentOutcome.Overtaken;
        }

        AppointmentValues before = AppointmentChanges.ReadValues(current);
        if (before == request.Values)
        {
            return AppointmentOutcome.Unchanged;
        }

        AppointmentOutcome? refusal = await this
            .FindRefusalAsync(request.Values, before, cancellationToken)
            .ConfigureAwait(false);
        if (refusal is AppointmentOutcome refused)
        {
            return refused;
        }

        Appointment changed = AppointmentChanges.Edit(current, request, this._clock.GetUtcNow().UtcDateTime);
        return await this.SaveAsync(current, changed, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<AppointmentOutcome> DeleteAsync(
        AppointmentDeleteRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        Appointment? current = await this._provider
            .FindForChangeAsync(request.Id, cancellationToken)
            .ConfigureAwait(false);
        if (current is null || current.DeletedOn is not null)
        {
            return AppointmentOutcome.NotFound;
        }

        if (current.Version != request.Version)
        {
            return AppointmentOutcome.Overtaken;
        }

        DateTime now = this._clock.GetUtcNow().UtcDateTime;
        Appointment deleted = AppointmentChanges.Delete(current, request.DeletedBy, now);
        return await this.SaveAsync(current, deleted, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Undo names no version: whatever version the delete left, the appointment can only come back as it was. It asks
    /// nothing of the records the appointment names either, since they may have been archived while it was gone, and an
    /// appointment on the calendar keeps those.
    /// </remarks>
    public async Task<AppointmentOutcome> RestoreAsync(
        AppointmentRestoreRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        Appointment? current = await this._provider
            .FindForChangeAsync(request.Id, cancellationToken)
            .ConfigureAwait(false);
        if (current is null)
        {
            return AppointmentOutcome.NotFound;
        }

        if (current.DeletedOn is null)
        {
            return AppointmentOutcome.Unchanged;
        }

        DateTime now = this._clock.GetUtcNow().UtcDateTime;
        Appointment restored = AppointmentChanges.Restore(current, request.RestoredBy, now);
        return await this.SaveAsync(current, restored, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Says whether a period starts and ends on one day. An end at midnight is already the next day.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool IsWithinOneDay(OfficePeriod period)
    {
        DateTime start = period.Start.Value;
        DateTime end = period.End.Value;
        return start.Date == end.Date;
    }

    /// <summary>
    /// Finds the first rule an appointment's values break: they must start and end on one day, and name an active
    /// organization, a contact who is active and belongs to it, if any, and an active owner. A value the appointment
    /// already held is not asked about, so it keeps a record that was archived, or a contact who moved, since.
    /// </summary>
    /// <param name="values">The values sent.</param>
    /// <param name="before">The values the appointment holds, or <see langword="null"/> for a new one.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>Why the values are refused, or <see langword="null"/> when they are not.</returns>
    private async Task<AppointmentOutcome?> FindRefusalAsync(
        AppointmentValues values,
        AppointmentValues? before,
        CancellationToken cancellationToken)
    {
        if (!IsWithinOneDay(values.Period))
        {
            return AppointmentOutcome.SpansDays;
        }

        bool sameOrganization = values.Organization == before?.Organization;
        bool organizationKept = sameOrganization || await this._provider
            .IsOrganizationActiveAsync(values.Organization, cancellationToken)
            .ConfigureAwait(false);
        if (!organizationKept)
        {
            return AppointmentOutcome.OrganizationUnavailable;
        }

        // A contact is kept only with their organization: at another one, they are a new choice.
        bool sameContact = sameOrganization && values.Contact == before?.Contact;
        bool contactKept = sameContact || values.Contact is not ContactId contact || await this._provider
            .IsContactActiveAsync(contact, values.Organization, cancellationToken)
            .ConfigureAwait(false);
        if (!contactKept)
        {
            return AppointmentOutcome.ContactUnavailable;
        }

        bool ownerKept = values.Owner == before?.Owner || await this._provider
            .IsUserActiveAsync(values.Owner, cancellationToken)
            .ConfigureAwait(false);
        return ownerKept ? null : AppointmentOutcome.OwnerUnavailable;
    }

    /// <summary>
    /// Saves an appointment's next version, unless another request saved it since it was read.
    /// </summary>
    /// <param name="current">The row as it was read.</param>
    /// <param name="changed">The row's new values.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the answer.</param>
    /// <returns>Saved or Overtaken.</returns>
    private async Task<AppointmentOutcome> SaveAsync(
        Appointment current,
        Appointment changed,
        CancellationToken cancellationToken)
    {
        bool saved = await this._provider.SaveChangeAsync(current, changed, cancellationToken).ConfigureAwait(false);
        return saved ? AppointmentOutcome.Saved : AppointmentOutcome.Overtaken;
    }
}
