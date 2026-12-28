namespace HTMX.Test.Unit.Application.Web.Pages;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Stands in for the appointment service in page tests: it keeps each list the page asks for, and answers with the
/// appointments, the choices and the one appointment it was given, and keeps what a page saves, so a test sees what the
/// page asked for without a database.
/// </summary>
internal sealed class StubAppointmentService : IAppointmentService
{
    private readonly List<AppointmentCollectionRequest> _received = [];
    private readonly AppointmentSummary[] _appointments;
    private readonly AppointmentChoicesResponse _choices;
    private readonly AppointmentSingleResponse? _found;
    private readonly List<AppointmentCreateRequest> _created = [];
    private readonly List<AppointmentUpdateRequest> _updated = [];
    private readonly List<AppointmentDeleteRequest> _deleted = [];
    private readonly List<AppointmentRestoreRequest> _restored = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="StubAppointmentService"/> class.
    /// </summary>
    /// <param name="appointments">The appointments every list answers with.</param>
    /// <param name="choices">The organizations and owners to filter by, or <see langword="null"/> for none.</param>
    /// <param name="found">The appointment a lookup answers with, when it asks for its identifier.</param>
    public StubAppointmentService(
        AppointmentSummary[]? appointments = null,
        AppointmentChoicesResponse? choices = null,
        AppointmentSingleResponse? found = null)
    {
        this._appointments = appointments ?? [];
        this._choices = choices ?? new AppointmentChoicesResponse { Organizations = [], Owners = [] };
        this._found = found;
    }

    /// <summary>
    /// Gets whom an appointment's form can name.
    /// </summary>
    public AppointmentPartyChoicesResponse Parties { get; init; } =
        new AppointmentPartyChoicesResponse { Organizations = [], Owners = [] };

    /// <summary>
    /// Gets the contacts of every organization.
    /// </summary>
    public ContactReference[] Contacts { get; init; } = [];

    /// <summary>
    /// Gets what every save answers.
    /// </summary>
    public AppointmentOutcome Outcome { get; init; } = AppointmentOutcome.Saved;

    /// <summary>
    /// Gives the last appointment a page added.
    /// </summary>
    /// <returns>The request, or <see langword="null"/> before the page sends one.</returns>
    public AppointmentCreateRequest? LastCreated()
    {
        return this._created.LastOrDefault();
    }

    /// <summary>
    /// Gives the last change a page saved.
    /// </summary>
    /// <returns>The request, or <see langword="null"/> before the page sends one.</returns>
    public AppointmentUpdateRequest? LastUpdated()
    {
        return this._updated.LastOrDefault();
    }

    /// <summary>
    /// Gives the last delete a page asked for.
    /// </summary>
    /// <returns>The request, or <see langword="null"/> before the page sends one.</returns>
    public AppointmentDeleteRequest? LastDeleted()
    {
        return this._deleted.LastOrDefault();
    }

    /// <summary>
    /// Gives the last restore a page asked for.
    /// </summary>
    /// <returns>The request, or <see langword="null"/> before the page sends one.</returns>
    public AppointmentRestoreRequest? LastRestored()
    {
        return this._restored.LastOrDefault();
    }

    /// <summary>
    /// Gives the last list the page asked for.
    /// </summary>
    /// <returns>The request, or <see langword="null"/> before the page sends one.</returns>
    public AppointmentCollectionRequest? LastRequest()
    {
        return this._received.LastOrDefault();
    }

    /// <inheritdoc/>
    public Task<AppointmentSummary[]> ListAsync(
        AppointmentCollectionRequest request,
        CancellationToken cancellationToken = default)
    {
        this._received.Add(request);
        return Task.FromResult(this._appointments);
    }

    /// <inheritdoc/>
    public Task<AppointmentSingleResponse?> FindAsync(AppointmentId id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(this._found?.Id == id ? this._found : null);
    }

    /// <inheritdoc/>
    public Task<AppointmentChoicesResponse> ListChoicesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(this._choices);
    }

    /// <inheritdoc/>
    public Task<AppointmentPartyChoicesResponse> ListPartyChoicesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(this.Parties);
    }

    /// <inheritdoc/>
    public Task<ContactReference[]> ListContactChoicesAsync(
        OrganizationId organization,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(this.Contacts);
    }

    /// <inheritdoc/>
    public Task<AppointmentCreateResponse> CreateAsync(
        AppointmentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        this._created.Add(request);
        AppointmentId? id = this.Outcome == AppointmentOutcome.Saved ? new AppointmentId(10300) : null;
        return Task.FromResult(new AppointmentCreateResponse { Outcome = this.Outcome, Id = id });
    }

    /// <inheritdoc/>
    public Task<AppointmentOutcome> UpdateAsync(
        AppointmentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        this._updated.Add(request);
        return Task.FromResult(this.Outcome);
    }

    /// <inheritdoc/>
    public Task<AppointmentOutcome> DeleteAsync(
        AppointmentDeleteRequest request,
        CancellationToken cancellationToken = default)
    {
        this._deleted.Add(request);
        return Task.FromResult(this.Outcome);
    }

    /// <inheritdoc/>
    public Task<AppointmentOutcome> RestoreAsync(
        AppointmentRestoreRequest request,
        CancellationToken cancellationToken = default)
    {
        this._restored.Add(request);
        return Task.FromResult(this.Outcome);
    }
}
