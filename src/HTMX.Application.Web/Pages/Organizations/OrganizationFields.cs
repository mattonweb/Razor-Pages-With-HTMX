namespace HTMX.Application.Web.Pages.Organizations;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What the <c>_OrganizationFields</c> and <c>_OrganizationNameField</c> partials show: the form's values, where the
/// name is checked as it is typed, and, after another save overtook this one, the values that save left, to show
/// beside the ones being edited.
/// </summary>
public sealed record OrganizationFields
{
    /// <summary>
    /// Gets the form's values. The partial names its fields <c>Input.Name</c> and so on, as the pages bind them.
    /// </summary>
    required public OrganizationInput Input { get; init; }

    /// <summary>
    /// Gets a value indicating whether the name takes the keyboard, as it does when the fields open in a dialog.
    /// </summary>
    public bool NameFocused { get; init; }

    /// <summary>
    /// Gets the organization as another save left it, or <see langword="null"/> when no save overtook this one.
    /// </summary>
    public OrganizationSingleResponse? Saved { get; init; }

    /// <summary>
    /// Gets the address the name is checked at as it is typed, or <see langword="null"/> when it is not checked.
    /// </summary>
    public string? CheckNameAddress { get; init; }
}
