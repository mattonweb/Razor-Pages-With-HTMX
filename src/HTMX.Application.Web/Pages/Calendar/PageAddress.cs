namespace HTMX.Application.Web.Pages.Calendar;

using System.Collections.Generic;

/// <summary>
/// Where a form or an action goes next: a page, and the route and query string values that bring it back as it was.
/// </summary>
public sealed record PageAddress
{
    /// <summary>
    /// Gets the page, such as <c>/Calendar/Index</c>.
    /// </summary>
    required public string Page { get; init; }

    /// <summary>
    /// Gets the page's route and query string values.
    /// </summary>
    required public Dictionary<string, string> Values { get; init; }
}
