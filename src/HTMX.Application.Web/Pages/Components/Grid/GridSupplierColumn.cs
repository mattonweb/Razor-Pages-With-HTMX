namespace HTMX.Application.Web.Pages.Components.Grid;

/// <summary>
/// A column the Grid page's suppliers can show beside their name, named in the query string in lower case.
/// </summary>
public enum GridSupplierColumn
{
    /// <summary>
    /// Whether the supplier is active, pending or archived.
    /// </summary>
    Status,

    /// <summary>
    /// The site the supplier delivers to.
    /// </summary>
    Site,

    /// <summary>
    /// The person who looks after the supplier.
    /// </summary>
    Lead,

    /// <summary>
    /// The supplier's email address.
    /// </summary>
    Email,

    /// <summary>
    /// The supplier's phone number.
    /// </summary>
    Phone,
}
