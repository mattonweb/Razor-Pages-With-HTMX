namespace HTMX.Application.Web.Pages.Components.PhoneFrame;

using System;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Phone frame page, at /components/phone-frame: the first active organizations by name on a phone's screen,
/// in a frame drawn by <see cref="PhoneFrameTagHelper"/>, which sits beside this page, so that the component is one
/// folder. It needs no HTMX.
/// </summary>
/// <remarks>
/// The organizations are read from the database as the list reads them, so the screen shows what the list would.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// How many organizations the phone's screen shows.
    /// </summary>
    public const int Shown = 5;

    private readonly IOrganizationService _organizations;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="organizations">Reads the organizations.</param>
    public IndexModel(IOrganizationService organizations)
    {
        ArgumentNullException.ThrowIfNull(organizations);
        this._organizations = organizations;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the organizations the phone's screen shows: the first <see cref="Shown"/> active ones by name.
    /// </summary>
    public OrganizationSummary[] Organizations { get; private set; } = [];

    /// <summary>
    /// Shows the page, its heading focused when HTMX loaded it.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>A task that completes when the organizations are read.</returns>
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        OrganizationCollectionRequest request = new OrganizationCollectionRequest
        {
            Status = RecordStatus.Active,
            Sort = OrganizationSortColumn.Name,
            Direction = SortDirection.Ascending,
            PageSize = new PageSize(Shown),
        };
        OrganizationCollectionResponse response = await this._organizations
            .ListAsync(request, cancellationToken)
            .ConfigureAwait(false);
        this.Organizations = response.Items;
    }
}
