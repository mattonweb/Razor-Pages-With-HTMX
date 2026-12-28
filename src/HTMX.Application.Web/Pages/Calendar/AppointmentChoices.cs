namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Application.Web.Pages.Organizations;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// The records an appointment's form offers: the active ones and, for an appointment being edited, those it already
/// names, which it may keep once they are archived. One that is archived says so.
/// </summary>
public static class AppointmentChoices
{
    /// <summary>
    /// The field name the organization's suggestions take their ids from.
    /// </summary>
    public const string OrganizationField = "appointment-organization";

    /// <summary>
    /// Makes the list the organization's combo box searches.
    /// </summary>
    /// <param name="active">The active organizations.</param>
    /// <param name="current">The appointment being edited, or <see langword="null"/> for a new one.</param>
    /// <returns>The list.</returns>
    public static ComboList Organizations(
        IReadOnlyList<AppointmentOrganization> active,
        AppointmentSingleResponse? current)
    {
        ArgumentNullException.ThrowIfNull(active);
        List<ComboOption> all =
        [
            .. active.Select(static choice => new ComboOption
            {
                Id = choice.Organization.Id.Value,
                Name = choice.Organization.Name.Value,
                Detail = IndustryNames.Of(choice.Industry),
            }),
        ];
        OrganizationReference? kept = current?.Organization;
        if (kept is not null && !all.Exists(option => option.Id == kept.Id.Value))
        {
            all.Add(new ComboOption { Id = kept.Id.Value, Name = kept.Name.Value, Detail = "Archived" });
        }

        return new ComboList
        {
            Field = OrganizationField,
            One = "organization",
            Several = "organizations",
            All = all,
        };
    }

    /// <summary>
    /// Makes the options of the owner's select.
    /// </summary>
    /// <param name="active">The active users.</param>
    /// <param name="current">The appointment being edited, or <see langword="null"/> for a new one.</param>
    /// <returns>The options, the archived owner of the appointment last.</returns>
    public static IReadOnlyList<SelectListItem> Owners(
        IReadOnlyList<UserReference> active,
        AppointmentSingleResponse? current)
    {
        ArgumentNullException.ThrowIfNull(active);
        List<SelectListItem> options =
            [.. active.Select(static user => Option(user.Id.Value, user.Name.Value))];
        UserReference? kept = current?.Owner;
        if (kept is not null && active.All(user => user.Id != kept.Id))
        {
            options.Add(Option(kept.Id.Value, $"{kept.Name.Value} (archived)"));
        }

        return options;
    }

    /// <summary>
    /// Makes the options of the contact's select.
    /// </summary>
    /// <param name="active">The organization's active contacts.</param>
    /// <param name="organization">The organization's identifier.</param>
    /// <param name="current">The appointment being edited, or <see langword="null"/> for a new one.</param>
    /// <returns>The options. The appointment's own contact is last when they are archived or have moved to another
    /// organization since, and is offered only with the organization the appointment is with.</returns>
    public static IReadOnlyList<SelectListItem> Contacts(
        IReadOnlyList<ContactReference> active,
        long organization,
        AppointmentSingleResponse? current)
    {
        ArgumentNullException.ThrowIfNull(active);
        List<SelectListItem> options =
            [.. active.Select(static contact => Option(contact.Id.Value, contact.Name.Value))];
        ContactReference? kept = current?.Organization.Id.Value == organization ? current.Contact : null;
        if (kept is not null && active.All(contact => contact.Id != kept.Id))
        {
            string since = kept.ArchivedOn is null ? "moved" : "archived";
            options.Add(Option(kept.Id.Value, $"{kept.Name.Value} ({since})"));
        }

        return options;
    }

    /// <summary>
    /// Makes one option.
    /// </summary>
    /// <param name="id">The record's identifier.</param>
    /// <param name="text">What the option says.</param>
    /// <returns>The option.</returns>
    private static SelectListItem Option(long id, string text)
    {
        return new SelectListItem(text, ListQuery.Number(id));
    }
}
