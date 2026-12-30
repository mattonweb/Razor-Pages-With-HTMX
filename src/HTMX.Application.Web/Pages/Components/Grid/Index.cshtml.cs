namespace HTMX.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.SidePanel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Grid page, at /components/grid: an example of each of the grid's options, drawn by
/// <see cref="GridTagHelper"/>, which sits beside this page, so that the component is one folder. The first example's
/// sort is in the query string, as a record list's is, and HTMX asks for the grid's card alone. The suppliers' columns
/// are in the query string too, and the same columns are exported as a CSV file. Its HTMX
/// section ends with a grid of items whose rows each save how many are on hand, with a form of their own.
/// </summary>
/// <remarks>
/// A form cannot hold a table row's cells, so each row's form sits in the row's last cell, around its Save button, and
/// the row's field, in another cell, names that form with the <c>form</c> attribute. The browser posts the field with
/// the form, and so does HTMX, which finds an element's form as the browser does; the form brings the antiforgery
/// token. With HTMX the answer is the row and a toast. Without it a save is redirected back to the page, at that grid,
/// and the form's address carries the sample grid's sort, so that the page comes back sorted as it was.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The partial view that draws the sample grid's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string SampleGridPartial = "_SortExample";

    /// <summary>
    /// The id of the stock grid's section, where the redirect after a save without HTMX lands, since it ends a long
    /// page.
    /// </summary>
    public const string StockFragment = "stock";

    /// <summary>
    /// The handler that answers with the suppliers as a CSV file.
    /// </summary>
    public const string ExportHandler = "Export";

    // The query string's name for a column the suppliers show, once for each.
    private const string ColumnsKey = "columns";

    // A stock row alone, which a refused save answers HTMX with, and a row saved, with its toast.
    private const string StockRowPartial = "_StockSampleRow";
    private const string StockSavedPartial = "_StockSampleSaved";

    // The field every stock row's form posts, by the name model binding gives its value and its messages, and the
    // query string's name for the item it is for.
    private const string OnHandField = "Input.OnHand";
    private const string ItemKey = "item";

    private readonly StockShelf _shelf;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="shelf">The items, which the stock grid lists and each of its rows' forms saves to.</param>
    public IndexModel(StockShelf shelf)
    {
        ArgumentNullException.ThrowIfNull(shelf);
        this._shelf = shelf;
    }

    /// <summary>
    /// Gets or sets the values a stock row's form posted.
    /// </summary>
    [BindProperty]
    public StockInput Input { get; set; } = new StockInput();

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own or when HTMX
    /// asked for the sample grid alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the column the sample grid is sorted by.
    /// </summary>
    public GridSampleColumn SortedBy { get; private set; } = GridSampleColumn.Name;

    /// <summary>
    /// Gets which way the sample grid is sorted.
    /// </summary>
    public SortDirection Direction { get; private set; } = SortDirection.Ascending;

    /// <summary>
    /// Gets the sample grid's rows, in its order.
    /// </summary>
    public IReadOnlyList<GridSample> Rows { get; private set; } = GridSamples.All;

    /// <summary>
    /// Gets the samples that are active, in order of name, which the other grids of people show.
    /// </summary>
    public IReadOnlyList<GridSample> ActiveSamples { get; } =
        [.. GridSamples.All.Where(static sample => sample.Status == GridSampleStatus.Active)];

    /// <summary>
    /// Gets the columns the suppliers show beside their name, in order.
    /// </summary>
    public IReadOnlyList<GridSupplierColumn> Columns { get; private set; } = GridSuppliers.DefaultColumns;

    /// <summary>
    /// Gets the query string of the export's link, which names the columns shown, so that the file holds the same. An
    /// empty name comes first, as in the form, so that no column is a choice too.
    /// </summary>
    public string ExportQuery => QueryString.Create(
    [
        new KeyValuePair<string, string?>("handler", ExportHandler),
        new KeyValuePair<string, string?>(ColumnsKey, string.Empty),
        .. this.Columns.Select(static column =>
            new KeyValuePair<string, string?>(ColumnsKey, ListQuery.Name(column))),
    ]).ToUriComponent();

    /// <summary>
    /// Gets the stock grid's rows, one for each item, in order.
    /// </summary>
    public GridStockRow[] StockRows { get; private set; } = [];

    /// <summary>
    /// Gets the row a save answers HTMX with, or <see langword="null"/>.
    /// </summary>
    public GridStockRow? SavedRow { get; private set; }

    /// <summary>
    /// Gets the toast that says what was saved, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the page, or the sample grid's card alone when HTMX asked for it, sorted as the query string says, under
    /// the names the record lists use. A column or a direction it does not know falls back to the default: by name,
    /// the column's natural way. The page shows the toast a save without HTMX left before its redirect.
    /// </summary>
    /// <param name="sort">The column to sort by, as sent.</param>
    /// <param name="direction">Which way to sort, as sent.</param>
    /// <param name="columns">The columns the suppliers show, as sent.</param>
    /// <returns>The sample grid's card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet(
        [FromQuery(Name = ListQuery.SortKey)] string? sort,
        [FromQuery(Name = ListQuery.DirectionKey)] string? direction,
        [FromQuery(Name = ColumnsKey)] string?[]? columns)
    {
        this.SortSamples(sort, direction);
        this.Columns = GridSuppliers.Choose(columns);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(SampleGridPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, "#" + StockFragment);
        this.StockRows = Array.ConvertAll(this._shelf.Items(), this.CountedRow);
        return this.Page();
    }

    /// <summary>
    /// Answers with every supplier as a CSV file, with the columns the grid shows, under the grid's headers.
    /// </summary>
    /// <param name="columns">The columns, as sent.</param>
    /// <returns>The file, which the browser saves.</returns>
    public FileContentResult OnGetExport([FromQuery(Name = ColumnsKey)] string?[]? columns)
    {
        IReadOnlyList<GridSupplierColumn> chosen = GridSuppliers.Choose(columns);
        IEnumerable<string> header = ["Supplier", .. chosen.Select(static column => column.ToString())];
        IEnumerable<IEnumerable<string>> rows = SidePanelSamples.All.Select(supplier =>
            chosen.Select(column => GridSuppliers.Read(supplier, column)).Prepend(supplier.Name));
        return this.File(CsvFile.Write(rows.Prepend(header)), CsvFile.ContentType, "suppliers.csv");
    }

    /// <summary>
    /// Saves how many of one item are on hand. An item the shelf does not have answers 404. A count that fails answers
    /// 422 with the row, its field marked. A count saved answers HTMX with the row and a toast, and the browser on its
    /// own with a redirect back to the page, at the stock grid, which shows the toast.
    /// </summary>
    /// <param name="item">The item's number, which the row's form names in its address.</param>
    /// <param name="sort">The column the sample grid is sorted by, as sent.</param>
    /// <param name="direction">Which way the sample grid is sorted, as sent.</param>
    /// <returns>The row, the page or the redirect.</returns>
    public IActionResult OnPostSave(
        long item,
        [FromQuery(Name = ListQuery.SortKey)] string? sort,
        [FromQuery(Name = ListQuery.DirectionKey)] string? direction)
    {
        StockItem? found = this._shelf.Find(item);
        if (found is null)
        {
            return this.NotFound();
        }

        this.SortSamples(sort, direction);
        if (!this.ModelState.IsValid)
        {
            return this.Refuse(found);
        }

        StockItem counted = this._shelf.Count(item, this.Input.OnHand ?? 0) ?? found;
        string onHand = counted.OnHand.ToString("N0", CultureInfo.CurrentCulture);
        Toast toast = new Toast { Message = $"{counted.Name}: {onHand} on hand." };
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage(
                pageName: null,
                pageHandler: null,
                routeValues: this.KeptSort(),
                fragment: StockFragment);
        }

        this.SavedRow = this.CountedRow(counted);
        this.Toast = toast;
        return this.Partial(StockSavedPartial, this);
    }

    /// <summary>
    /// Writes the query string of a sort header's link: the sorted column's turns the order round, and another
    /// column's sorts by it its natural way.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> SortRouteValues(GridSampleColumn column)
    {
        SortDirection direction = ListQuery.NextDirection(
            column,
            this.SortedBy,
            this.Direction,
            NaturalDirection(column));
        return new Dictionary<string, string>
        {
            [ListQuery.SortKey] = ListQuery.Name(column),
            [ListQuery.DirectionKey] = ListQuery.Name(direction),
        };
    }

    /// <summary>
    /// Says how a column's header is sorted, for its <c>aria-sort</c> attribute.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <returns><c>ascending</c> or <c>descending</c> for the sorted column, and <see langword="null"/> for the
    /// others, which leaves the attribute out.</returns>
    public string? AriaSort(GridSampleColumn column)
    {
        return ListQuery.AriaSort(column, this.SortedBy, this.Direction);
    }

    /// <summary>
    /// Says which way a column sorts when it is first chosen: the newest and the most first, names and
    /// groups A to Z, and active before archived.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <returns>Its natural direction.</returns>
    private static SortDirection NaturalDirection(GridSampleColumn column)
    {
        return column is GridSampleColumn.Updated or GridSampleColumn.Items
            ? SortDirection.Descending
            : SortDirection.Ascending;
    }

    /// <summary>
    /// Puts the samples in order by a column, then by name, so that the order is the same on every request.
    /// </summary>
    /// <param name="column">The column to sort by.</param>
    /// <param name="direction">Which way to sort.</param>
    /// <returns>The samples, in order.</returns>
    private static GridSample[] Order(GridSampleColumn column, SortDirection direction)
    {
        IOrderedEnumerable<GridSample> ordered = (column, direction) switch
        {
            (GridSampleColumn.Group, SortDirection.Descending) =>
                GridSamples.All.OrderByDescending(static sample => sample.Group, StringComparer.Ordinal),
            (GridSampleColumn.Group, _) =>
                GridSamples.All.OrderBy(static sample => sample.Group, StringComparer.Ordinal),
            (GridSampleColumn.Status, SortDirection.Descending) =>
                GridSamples.All.OrderByDescending(static sample => sample.Status),
            (GridSampleColumn.Status, _) =>
                GridSamples.All.OrderBy(static sample => sample.Status),
            (GridSampleColumn.Updated, SortDirection.Ascending) =>
                GridSamples.All.OrderBy(static sample => sample.Updated),
            (GridSampleColumn.Updated, _) =>
                GridSamples.All.OrderByDescending(static sample => sample.Updated),
            (GridSampleColumn.Items, SortDirection.Ascending) =>
                GridSamples.All.OrderBy(static sample => sample.Items),
            (GridSampleColumn.Items, _) =>
                GridSamples.All.OrderByDescending(static sample => sample.Items),
            (_, SortDirection.Descending) =>
                GridSamples.All.OrderByDescending(static sample => sample.Name, StringComparer.Ordinal),
            _ =>
                GridSamples.All.OrderBy(static sample => sample.Name, StringComparer.Ordinal),
        };
        return [.. ordered.ThenBy(static sample => sample.Name, StringComparer.Ordinal)];
    }

    /// <summary>
    /// Sorts the sample grid as the query string says. A column or a direction it does not know falls back to the
    /// default.
    /// </summary>
    /// <param name="sort">The column to sort by, as sent.</param>
    /// <param name="direction">Which way to sort, as sent.</param>
    private void SortSamples(string? sort, string? direction)
    {
        this.SortedBy = ListQuery.ParseOrDefault(sort, GridSampleColumn.Name);
        this.Direction = ListQuery.ParseOrDefault(direction, NaturalDirection(this.SortedBy));
        this.Rows = Order(this.SortedBy, this.Direction);
    }

    /// <summary>
    /// Writes the sample grid's sort as the query string holds it, and nothing for the default, by name from A to Z,
    /// so that the default view's address stays plain.
    /// </summary>
    /// <returns>The query string's values.</returns>
    private Dictionary<string, string> KeptSort()
    {
        if (this.SortedBy == GridSampleColumn.Name && this.Direction == SortDirection.Ascending)
        {
            return [];
        }

        return new Dictionary<string, string>
        {
            [ListQuery.SortKey] = ListQuery.Name(this.SortedBy),
            [ListQuery.DirectionKey] = ListQuery.Name(this.Direction),
        };
    }

    /// <summary>
    /// Writes the query string of the address an item's row posts to: its number, and the sample grid's sort.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The query string's values.</returns>
    private Dictionary<string, string> SaveRoute(StockItem item)
    {
        Dictionary<string, string> route = this.KeptSort();
        route[ItemKey] = item.Number.ToString(CultureInfo.InvariantCulture);
        return route;
    }

    /// <summary>
    /// Draws an item's row as the shelf holds it.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The row, its field showing the count on hand.</returns>
    private GridStockRow CountedRow(StockItem item)
    {
        return new GridStockRow
        {
            Item = item,
            SaveRoute = this.SaveRoute(item),
            Value = item.OnHand.ToString(CultureInfo.InvariantCulture),
        };
    }

    /// <summary>
    /// Answers a refused save with 422: the row alone for HTMX, the whole page otherwise, the row's field showing what
    /// was posted and marked with the message.
    /// </summary>
    /// <param name="item">The item whose row was refused.</param>
    /// <returns>The row or the page.</returns>
    private IActionResult Refuse(StockItem item)
    {
        ModelStateEntry? entry = this.ModelState[OnHandField];
        GridStockRow refused = new GridStockRow
        {
            Item = item,
            SaveRoute = this.SaveRoute(item),
            Value = entry?.AttemptedValue,
            Message = entry?.Errors.Count > 0 ? entry.Errors[0].ErrorMessage : null,
        };
        this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        this.StockRows = Array.ConvertAll(
            this._shelf.Items(),
            shelved => shelved.Number == item.Number ? refused : this.CountedRow(shelved));
        return HtmxHeaders.IsPartialRequest(this.Request) ? this.Partial(StockRowPartial, refused) : this.Page();
    }
}
