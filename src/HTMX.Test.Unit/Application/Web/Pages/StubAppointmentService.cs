namespace HTMX.Test.Unit.Application.Web.Pages;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Stands in for the appointment service in page tests: it keeps each list the page asks for, and answers with the
/// appointments, the choices and the one appointment it was given, so a test sees what the page asked for without a
/// database. No page changes an appointment, so it refuses to.
/// </summary>
internal sealed class StubAppointmentService : IAppointmentService
{
    private const string NoChanges = "No page changes an appointment.";

    private readonly List<AppointmentCollectionRequest> _received = [];
    private readonly AppointmentSummary[] _appointments;
    private readonly AppointmentChoicesResponse _choices;
    private readonly AppointmentSingleResponse? _found;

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
    public Task<AppointmentCreateResponse> CreateAsync(
        AppointmentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException(NoChanges);
    }

    /// <inheritdoc/>
    public Task<AppointmentOutcome> UpdateAsync(
        AppointmentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException(NoChanges);
    }

    /// <inheritdoc/>
    public Task<AppointmentOutcome> DeleteAsync(
        AppointmentDeleteRequest request,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException(NoChanges);
    }

    /// <inheritdoc/>
    public Task<AppointmentOutcome> RestoreAsync(
        AppointmentRestoreRequest request,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException(NoChanges);
    }
}
