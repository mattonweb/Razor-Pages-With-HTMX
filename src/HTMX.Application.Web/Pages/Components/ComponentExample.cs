namespace HTMX.Application.Web.Pages.Components;

/// <summary>
/// One example on a component's page: a small view that shows one option of the component, which the page draws twice,
/// as it looks and as its code.
/// </summary>
public sealed record ComponentExample
{
    /// <summary>
    /// Gets the example's id, unique on its page, such as <c>solid</c>, from which the ids of its parts are made. The
    /// heading over the example has the id with <c>-heading</c> after it.
    /// </summary>
    required public string Id { get; init; }

    /// <summary>
    /// Gets the component's folder under Pages/Components, such as "Alert".
    /// </summary>
    required public string Folder { get; init; }

    /// <summary>
    /// Gets the example's view in that folder, such as "_SolidExample".
    /// </summary>
    required public string View { get; init; }

    /// <summary>
    /// Gets the model the view takes, or <see langword="null"/> for a view that takes none.
    /// </summary>
    public object? Data { get; init; }
}
