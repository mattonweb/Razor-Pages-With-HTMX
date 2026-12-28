namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Time.Testing;

/// <summary>
/// Gets an appointment's form pages ready for a handler to run, as the framework would, with the values a filled form
/// sends.
/// </summary>
internal static class FormPages
{
    /// <summary>
    /// Gets the contact the organization has.
    /// </summary>
    internal static ContactReference Fern { get; } = new ContactReference
    {
        Id = new ContactId(10006),
        Name = new DisplayName("Fern O'Footnote"),
    };

    /// <summary>
    /// Gets whom an appointment can name: one organization and one owner.
    /// </summary>
    internal static AppointmentPartyChoicesResponse Parties { get; } = new AppointmentPartyChoicesResponse
    {
        Organizations =
        [
            new AppointmentOrganization
            {
                Organization = SampleAppointments.DemoDairy,
                Industry = Industry.Retail,
            },
        ],
        Owners = [SampleAppointments.DemoUser],
    };

    /// <summary>
    /// Creates a clock that stands at 09:15 on Sunday 27 December 2026.
    /// </summary>
    /// <returns>The clock, whose local time is UTC.</returns>
    internal static FakeTimeProvider CreateClock()
    {
        FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 27, 9, 15, 0, TimeSpan.Zero));
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        return clock;
    }

    /// <summary>
    /// Creates a form filled in as an hour with Demo Dairy, with spaces around its title.
    /// </summary>
    /// <returns>The form's values.</returns>
    internal static AppointmentInput CreateInput()
    {
        return new AppointmentInput
        {
            Title = "  Count the chairs ",
            Kind = AppointmentKind.Visit,
            Day = new DateOnly(2027, 3, 8),
            StartsAt = new TimeOnly(9, 0),
            EndsAt = new TimeOnly(10, 0),
            Organization = "demo dairy",
            OwnerId = 10001,
            Version = 1,
        };
    }

    /// <summary>
    /// Gives a page its request, its routing and somewhere to leave a toast.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="kind">What sent the request.</param>
    /// <param name="name">The page's name, such as <c>/Calendar/Create</c>.</param>
    internal static void Prepare(PageModel page, HtmxRequest kind, string name)
    {
        PageContext context = PageRequests.Create(kind, name);
        page.PageContext = context;
        page.MetadataProvider = new EmptyModelMetadataProvider();
        page.Url = new StubUrlHelper(context);
        page.TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider());
    }
}
