namespace HTMX.Application.Web.Pages.Components.ItemList;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The List page, at /components/list: items that are each read on their own, drawn by <see cref="ListTagHelper"/>,
/// which sits beside this page, so that the component is one folder. Its HTMX section ends with a list that grows as
/// its last item comes into view: the active organizations by name, ten at first and up to a hundred.
/// </summary>
/// <remarks>
/// The growing list is <see cref="GrowingListModel"/>'s, which holds the handler and keeps how many items show in the
/// address, <c>?shown=20</c>. The last item asks for the next ten as it comes into view, and they take no keyboard,
/// since the user did not ask for them; a status line says what came. Load more, in the pager at the head of the list,
/// adds ten as well, and its first new item takes the keyboard. The page's own samples need nothing from the model.
/// </remarks>
public sealed class IndexModel : GrowingListModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="organizations">Reads the organizations the growing list shows.</param>
    public IndexModel(IOrganizationService organizations)
        : base(organizations)
    {
    }

    /// <inheritdoc/>
    protected override string PageName => "/Components/ItemList/Index";

    /// <inheritdoc/>
    protected override string AnswerPartial => "_GrowingAnswer";

    /// <inheritdoc/>
    protected override bool GrowsOnScroll => true;
}
