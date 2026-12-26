namespace HTMX.Application.Web.Pages.Components.RadioGroup;

using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Radio group page, at /components/radio-group: each layout of the group as an example with its code, drawn by
/// <see cref="RadioGroupTagHelper"/>, which sits beside this page, so that the component is one folder. One example
/// chooses how an invented order is delivered, which is in the query string.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the way the order is delivered.
    /// </summary>
    public DeliveryOption Delivery { get; private set; } = DeliveryOption.All[0];

    /// <summary>
    /// Shows the page with the order's total. HTMX takes the total out of the same page.
    /// </summary>
    /// <param name="delivery">The way chosen, by its key; the first when it is none of them.</param>
    public void OnGet(string? delivery)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Delivery = DeliveryOption.All.FirstOrDefault(
            option => string.Equals(option.Key, delivery, StringComparison.Ordinal),
            DeliveryOption.All[0]);
    }
}
