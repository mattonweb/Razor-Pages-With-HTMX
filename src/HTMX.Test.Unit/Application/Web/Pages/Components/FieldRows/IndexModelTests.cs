namespace HTMX.Test.Unit.Application.Web.Pages.Components.FieldRows;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components;
using HTMX.Application.Web.Pages.Components.FieldRows;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using IndexModel = HTMX.Application.Web.Pages.Components.FieldRows.IndexModel;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Rows page, whose sample
/// form holds an invented person's telephone numbers, a row for each, which Add and Remove change and Save checks,
/// keeping nothing, and whose order holds lines of a product and a quantity, which its own Add and Remove draw again
/// numbered afresh.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // A number the rule refuses, since it is not a telephone number.
    private const string NotANumber = "call me";

    // The message a refused Save leaves for the rows, which the rule writes.
    private const string Refused = "Enter each telephone number as a number.";

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the sample person's numbers as kept, a row for each, with room for more
    /// and no row taking the keyboard.
    /// </summary>
    [TestMethod]
    public void OnGet_Always_ShowsTheNumbersAsKept()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            ("555-0142|555-0143", true, (int?)null),
            (string.Join("|", page.Rows), page.CanAdd, page.FocusedRow),
            "The form should start with the two numbers as kept, room for more, and no row focused.");
    }

    /// <summary>
    /// Unit test to verify that a form holding no number draws one empty row, so that there is always a row to write
    /// in.
    /// </summary>
    [TestMethod]
    public void Rows_NoNumbers_DrawsOneEmptyRow()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput();

        // Act (When)
        int rows = page.Rows.Count;
        string? first = page.Rows[0];

        // Assert (Then)
        Assert.AreEqual(
            (1, (string?)null),
            (rows, first),
            "A form with no number should draw one empty row.");
    }

    /// <summary>
    /// Unit test to verify that Add answers with one more row, empty and taking the keyboard, and keeps what the other
    /// rows hold: the rows alone for HTMX, the whole page for the browser on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="rowsAlone">Whether the answer should be the rows alone rather than the page.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Without HTMX")]
    public void OnPostAddPhoneNumber_RoomForMore_AddsAnEmptyRowThatTakesTheKeyboard(string kind, bool rowsAlone)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));
        page.Input = CreateInput("555-0142", NotANumber);

        // Act (When)
        IActionResult result = page.OnPostAddPhoneNumber();
        bool answeredRows = (result as PartialViewResult)?.ViewName == IndexModel.RowsPartial;
        bool answeredPage = result is PageResult;

        // Assert (Then)
        Assert.AreEqual(
            ("555-0142|call me|", (int?)2, rowsAlone, !rowsAlone),
            (string.Join("|", page.Rows), page.FocusedRow, answeredRows, answeredPage),
            "Add should answer with an empty third row, which takes the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that Add adds no row once the form holds the most numbers a person can have, leaves the
    /// keyboard in the last row, and offers no more room.
    /// </summary>
    [TestMethod]
    public void OnPostAddPhoneNumber_AtTheMost_AddsNoRow()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput("555-0101", "555-0102", "555-0103", "555-0104", "555-0105");

        // Act (When)
        page.OnPostAddPhoneNumber();

        // Assert (Then)
        Assert.AreEqual(
            (5, (int?)4, false),
            (page.Rows.Count, page.FocusedRow, page.CanAdd),
            "A full form should stay at five rows, the last taking the keyboard, with Add gone.");
    }

    /// <summary>
    /// Unit test to verify that Add clears the messages model binding left, since nothing is checked until Save, so
    /// that no row is marked wrong after it.
    /// </summary>
    [TestMethod]
    public void OnPostAddPhoneNumber_MessagesLeftByBinding_ClearsThem()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput("555-0142", NotANumber);
        page.ModelState.AddModelError("Input.PhoneNumbers", Refused);

        // Act (When)
        page.OnPostAddPhoneNumber();

        // Assert (Then)
        Assert.AreEqual(
            (0, (string?)null, false),
            (page.ModelState.ErrorCount, page.Error, page.IsWrong(NotANumber)),
            "No message should be left, and no row marked wrong.");
    }

    /// <summary>
    /// Unit test to verify that Remove clears the messages model binding left, as Add does, so that no row is marked
    /// wrong after it.
    /// </summary>
    [TestMethod]
    public void OnPostRemovePhoneNumber_MessagesLeftByBinding_ClearsThem()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput("555-0142", NotANumber, "555-0143");
        page.ModelState.AddModelError("Input.PhoneNumbers", Refused);

        // Act (When)
        page.OnPostRemovePhoneNumber(2);

        // Assert (Then)
        Assert.AreEqual(
            (0, (string?)null, false),
            (page.ModelState.ErrorCount, page.Error, page.IsWrong(NotANumber)),
            "No message should be left, and no row marked wrong.");
    }

    /// <summary>
    /// Unit test to verify that Remove takes away the row it names, keeps the others in their order, and gives the
    /// keyboard to the row now in its place, or to the new last row when it was last.
    /// </summary>
    /// <param name="position">The position Remove names, from 0.</param>
    /// <param name="left">The rows left, a bar between each.</param>
    /// <param name="focused">The row that should take the keyboard, from 0.</param>
    [TestMethod]
    [DataRow(0, "555-0102|555-0103", 0, DisplayName = "The first row")]
    [DataRow(1, "555-0101|555-0103", 1, DisplayName = "A row in the middle")]
    [DataRow(2, "555-0101|555-0102", 1, DisplayName = "The last row")]
    public void OnPostRemovePhoneNumber_RowNamed_TakesItAwayAndFocusesTheRowInItsPlace(
        int position,
        string left,
        int focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput("555-0101", "555-0102", "555-0103");

        // Act (When)
        IActionResult result = page.OnPostRemovePhoneNumber(position);

        // Assert (Then)
        Assert.AreEqual(
            (left, (int?)focused, IndexModel.RowsPartial),
            (string.Join("|", page.Rows), page.FocusedRow, (result as PartialViewResult)?.ViewName),
            "Remove should answer HTMX with the other rows, the keyboard in the row now in its place.");
    }

    /// <summary>
    /// Unit test to verify that Remove keeps the only row, whose number goes by emptying it, and that a position the
    /// form does not have removes nothing: the browser on its own gets the whole page.
    /// </summary>
    /// <param name="position">The position Remove names, from 0.</param>
    /// <param name="numbers">The rows the form holds, a bar between each.</param>
    [TestMethod]
    [DataRow(0, "555-0101", DisplayName = "The only row")]
    [DataRow(5, "555-0101|555-0102", DisplayName = "A position after the last row")]
    [DataRow(-1, "555-0101|555-0102", DisplayName = "A position before the first row")]
    public void OnPostRemovePhoneNumber_NoRowToTake_RemovesNothing(int position, string numbers)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = CreateInput(numbers.Split('|'));

        // Act (When)
        IActionResult result = page.OnPostRemovePhoneNumber(position);

        // Assert (Then)
        Assert.AreEqual(
            (numbers, true),
            (string.Join("|", page.Rows), result is PageResult),
            "Every row should be kept, and the browser should get the whole page.");
    }

    /// <summary>
    /// Unit test to verify that a Save HTMX sent that passes is answered with the form as kept, Save taking the
    /// keyboard, and a toast that counts the numbers Save would keep, leaving out the rows left empty.
    /// </summary>
    /// <param name="numbers">The rows posted, a bar between each, an empty one left empty.</param>
    /// <param name="message">What the toast should say.</param>
    [TestMethod]
    [DataRow(
        "555-0101||555-0103",
        "Save would keep 2 phone numbers for Pat Example. Nothing was saved.",
        DisplayName = "Two numbers and an empty row")]
    [DataRow(
        "555-0101",
        "Save would keep 1 phone number for Pat Example. Nothing was saved.",
        DisplayName = "One number")]
    [DataRow(
        "",
        "Save would keep no phone numbers for Pat Example. Nothing was saved.",
        DisplayName = "One empty row")]
    public void OnPost_NumbersPassWithHtmx_AnswersTheFormAsKeptAndAToast(string numbers, string message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput(Posted(numbers));

        // Act (When)
        IActionResult result = page.OnPost();
        string? answer = (result as PartialViewResult)?.ViewName;

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.AnswerPartial, message, "555-0142|555-0143", true),
            (answer, page.Toast?.Message, string.Join("|", page.Rows), page.SaveFocused),
            "HTMX should get the form as kept, Save focused, and the toast.");
    }

    /// <summary>
    /// Unit test to verify that a Save sent without HTMX that passes is redirected back to the page, with the toast
    /// left in TempData for it, so that refreshing the page does not post the form again.
    /// </summary>
    [TestMethod]
    public void OnPost_NumbersPassWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = CreateInput("555-0101", "555-0102", "555-0103");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.IsInstanceOfType<RedirectToPageResult>(
            result,
            "A Save sent without HTMX should be redirected back to the page.");
        Assert.AreEqual(
            "Save would keep 3 phone numbers for Pat Example. Nothing was saved.",
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that a refused Save is answered with 422 and the form as posted, the field's message drawn
    /// and only the row whose number is wrong marked: the form alone for HTMX, the whole page for the browser on its
    /// own. Save does not take the keyboard; the wrong row does.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="formAlone">Whether the answer should be the form alone rather than the page.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Without HTMX")]
    public void OnPost_NumberRefused_AnswersTheFormWithTheWrongRowMarked(string kind, bool formAlone)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));
        page.Input = CreateInput("555-0142", NotANumber);
        page.ModelState.AddModelError("Input.PhoneNumbers", Refused);

        // Act (When)
        IActionResult result = page.OnPost();
        bool answeredForm = (result as PartialViewResult)?.ViewName == IndexModel.FormPartial;

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, formAlone, !formAlone, false),
            (page.Response.StatusCode, answeredForm, result is PageResult, page.SaveFocused),
            "A refused Save should answer 422 with the form or the page, Save leaving the keyboard alone.");
        Assert.AreEqual(
            ("555-0142|call me", Refused, false, true),
            (string.Join("|", page.Rows), page.Error, page.IsWrong("555-0142"), page.IsWrong(NotANumber)),
            "The rows should be as posted, the field's message drawn, and only the wrong row marked.");
    }

    /// <summary>
    /// Unit test to verify that no row is marked wrong before Save is refused, whatever it holds.
    /// </summary>
    [TestMethod]
    public void IsWrong_NoSaveRefused_MarksNoRow()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = CreateInput(NotANumber);

        // Act (When)
        bool wrong = page.IsWrong(NotANumber);

        // Assert (Then)
        Assert.AreEqual(
            (false, (string?)null),
            (wrong, page.Error),
            "A row should be marked only after a refused Save.");
    }

    /// <summary>
    /// Unit test to verify that Save posts to the page, and Add and Remove to the page's own handlers.
    /// </summary>
    [TestMethod]
    public void Addresses_Always_NameThePageAndItsHandlers()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        string?[] addresses =
        [
            page.SaveAddress,
            page.AddAddress,
            page.RemoveAddress,
            page.SendAddress,
            page.AddLineAddress,
            page.RemoveLineAddress,
        ];

        // Assert (Then)
        Assert.AreEqual(
            "/Components/FieldRows/Index "
                + "/Components/FieldRows/Index?handler=AddPhoneNumber "
                + "/Components/FieldRows/Index?handler=RemovePhoneNumber "
                + "/Components/FieldRows/Index?handler=Order "
                + "/Components/FieldRows/Index?handler=AddLine "
                + "/Components/FieldRows/Index?handler=RemoveLine",
            string.Join(" ", addresses),
            "Save should post to the page, and every other button to its handler.");
    }

    /// <summary>
    /// Unit test to verify that Add draws the lines again with an empty one after them, which takes the keyboard, and
    /// with none of the messages a send would give: HTMX gets the lines alone, the browser on its own the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="linesAlone">Whether the answer should be the lines alone.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Without HTMX")]
    public void OnPostAddLine_EachKindOfRequest_DrawsAnotherFocusedLine(string kind, bool linesAlone)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));
        OrderInput order = CreateOrder(Line("Sample paper", 0));
        page.ModelState.AddModelError("Order.Lines[0].Quantity", "Enter a quantity from 1 to 99.");

        // Act (When)
        IActionResult result = page.OnPostAddLine(order);

        // Assert (Then)
        Assert.AreEqual(
            (linesAlone ? "_OrderSampleLines" : null, !linesAlone, true),
            ((result as PartialViewResult)?.ViewName, result is PageResult, page.ModelState.IsValid),
            "The answer should be the lines or the page, with no message from the post.");
        Assert.AreEqual(
            (2, "Sample paper", null, 1),
            (page.Order.Lines.Length, page.Order.Lines[0].Product, page.Order.Lines[1].Product, page.FocusedLine),
            "The line should be kept, and the new one, last, take the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that Add makes no line once the order has the most it may.
    /// </summary>
    [TestMethod]
    public void OnPostAddLine_MostLines_AddsNone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        OrderLineInput[] posted = Enumerable.Range(1, IndexModel.MostLines)
            .Select(static quantity => Line("Mock mugs", quantity))
            .ToArray();
        OrderInput order = CreateOrder(posted);

        // Act (When)
        page.OnPostAddLine(order);

        // Assert (Then)
        Assert.HasCount(
            IndexModel.MostLines,
            page.Order.Lines,
            "The order should keep the most lines it may, and no more.");
    }

    /// <summary>
    /// Unit test to verify that Remove takes its line away and gives the keyboard to the line now in its place, or to
    /// the new last line when the removed line was last.
    /// </summary>
    /// <param name="position">The position of the line removed.</param>
    /// <param name="left">The quantities of the lines left, joined by a space.</param>
    /// <param name="focused">The position of the line that should take the keyboard.</param>
    [TestMethod]
    [DataRow(0, "3 5", 0, DisplayName = "The first line")]
    [DataRow(1, "2 5", 1, DisplayName = "A middle line")]
    [DataRow(2, "2 3", 1, DisplayName = "The last line")]
    public void OnPostRemoveLine_ByHtmx_TakesTheLineAway(int position, string left, int focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        OrderInput order = CreateOrder(Line("Sample paper", 2), Line("Mock mugs", 3), Line("Placeholder pens", 5));

        // Act (When)
        IActionResult result = page.OnPostRemoveLine(order, position);

        // Assert (Then)
        Assert.AreEqual(
            ("_OrderSampleLines", left, focused),
            ((result as PartialViewResult)?.ViewName, Quantities(page.Order.Lines), page.FocusedLine),
            "The line should go, and the line in its place, or the last, take the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that Remove forgets the values the form posted, so that each line left is drawn with its
    /// own values rather than with what the line once at its position posted, which a tag helper would write first.
    /// </summary>
    [TestMethod]
    public void OnPostRemoveLine_ValuesPosted_ForgetsThem()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        OrderInput order = CreateOrder(Line("Sample paper", 2), Line("Mock mugs", 3), Line("Placeholder pens", 5));
        page.ModelState.SetModelValue("Order.Lines[1].Product", "Mock mugs", "Mock mugs");
        page.ModelState.SetModelValue("Order.Lines[1].Quantity", "3", "3");

        // Act (When)
        page.OnPostRemoveLine(order, 1);

        // Assert (Then)
        Assert.AreEqual(
            (0, "Placeholder pens"),
            (page.ModelState.Count, page.Order.Lines[1].Product),
            "The posted values should be forgotten, and the line at position 1 be the third.");
    }

    /// <summary>
    /// Unit test to verify that Remove keeps the only line, or a line it is asked for by a position the order does not
    /// have, since a form always holds at least one line.
    /// </summary>
    /// <param name="lines">How many lines the order has.</param>
    /// <param name="position">The position Remove is asked for.</param>
    [TestMethod]
    [DataRow(1, 0, DisplayName = "The only line")]
    [DataRow(2, 7, DisplayName = "A position past the last")]
    [DataRow(2, -1, DisplayName = "A position before the first")]
    public void OnPostRemoveLine_NoLineToTake_KeepsEveryLine(int lines, int position)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        OrderLineInput[] posted = Enumerable.Range(1, lines)
            .Select(static quantity => Line("Mock mugs", quantity))
            .ToArray();
        OrderInput order = CreateOrder(posted);

        // Act (When)
        page.OnPostRemoveLine(order, position);

        // Assert (Then)
        Assert.HasCount(
            lines,
            page.Order.Lines,
            "Every line should be kept.");
    }

    /// <summary>
    /// Unit test to verify that an order HTMX sent is received: the answer is a new form of one line, which takes the
    /// keyboard, and a toast that counts the lines and the items.
    /// </summary>
    [TestMethod]
    public void OnPostOrder_OrderReceivedByHtmx_AnswersANewFormAndAToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        OrderInput order = CreateOrder(Line("Sample paper", 2), Line("Mock mugs", 3));

        // Act (When)
        IActionResult result = page.OnPostOrder(order);

        // Assert (Then)
        Assert.AreEqual(
            ("_OrderSampleAnswer", "Received an order of 2 lines and 5 items.", 1, 0),
            ((result as PartialViewResult)?.ViewName, page.Toast?.Message, page.Order.Lines.Length, page.FocusedLine),
            "HTMX should get a new form, its line taking the keyboard, and the toast.");
    }

    /// <summary>
    /// Unit test to verify that an order sent without HTMX is received and redirected back to the page, at the
    /// order, the toast left in TempData for it, so that refreshing the page does not send the order again.
    /// </summary>
    [TestMethod]
    public void OnPostOrder_OrderReceivedWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        OrderInput order = CreateOrder(Line("Dummy desk lamps", 1));

        // Act (When)
        IActionResult result = page.OnPostOrder(order);

        // Assert (Then)
        Assert.AreEqual(
            "order",
            (result as RedirectToPageResult)?.Fragment,
            "The browser should be sent back to the page, at the order.");
        Assert.AreEqual(
            "Received an order of 1 line and 1 item.",
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that a line naming a product the form does not offer, as a post the select did not send
    /// can, is refused with 422 and marked at its own line's product.
    /// </summary>
    [TestMethod]
    public void OnPostOrder_ProductNotOffered_MarksItsLine()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        OrderInput order = CreateOrder(Line("Sample paper", 2), Line("Imaginary invoices", 1));

        // Act (When)
        IActionResult result = page.OnPostOrder(order);
        ModelStateEntry? entry = page.ModelState["Order.Lines[1].Product"];

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, "_OrderSample", "Choose a product from the list."),
            (page.Response.StatusCode, (result as PartialViewResult)?.ViewName, entry?.Errors[0].ErrorMessage),
            "The form should be refused, with the second line's product marked.");
    }

    /// <summary>
    /// Unit test to verify that the page drawn whole after the order's Add still shows the telephone numbers as kept,
    /// since a post from the order's form brings none.
    /// </summary>
    [TestMethod]
    public void OnPostAddLine_WithoutHtmx_ShowsTheNumbersAsKept()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnPostAddLine(new OrderInput());

        // Assert (Then)
        Assert.AreEqual(
            "555-0142|555-0143",
            string.Join("|", page.Rows),
            "The other form should be drawn with the two numbers as kept.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes one of the order's lines.
    /// </summary>
    /// <param name="product">The line's product.</param>
    /// <param name="quantity">The line's quantity.</param>
    /// <returns>The line.</returns>
    private static OrderLineInput Line(string product, int quantity)
    {
        return new OrderLineInput { Product = product, Quantity = quantity };
    }

    /// <summary>
    /// Writes the lines' quantities in order, joined by a space, as a test compares them.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The quantities, such as <c>2 5</c>.</returns>
    private static string Quantities(OrderLineInput[] lines)
    {
        return string.Join(' ', lines.Select(static line => line.Quantity));
    }

    /// <summary>
    /// Creates an order as the browser would post it, of the lines given, in order.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The order.</returns>
    private static OrderInput CreateOrder(params OrderLineInput[] lines)
    {
        return new OrderInput { Lines = lines };
    }

    /// <summary>
    /// Reads rows as a test writes them, a bar between each, an empty one posted as <see langword="null"/>, as model
    /// binding reads a row left empty.
    /// </summary>
    /// <param name="numbers">The rows, a bar between each.</param>
    /// <returns>The rows' values.</returns>
    private static string?[] Posted(string numbers)
    {
        string[] written = numbers.Split('|');
        return Array.ConvertAll<string, string?>(written, static number => number.Length == 0 ? null : number);
    }

    /// <summary>
    /// Creates the form's values as the browser would post them: a row for each number, in order.
    /// </summary>
    /// <param name="numbers">The rows' values.</param>
    /// <returns>The form's values.</returns>
    private static FieldRowsSampleInput CreateInput(params string?[] numbers)
    {
        return new FieldRowsSampleInput { PhoneNumbers = numbers };
    }

    /// <summary>
    /// Creates the page as the framework would for one request: the headers HTMX 4 sends for that kind of request,
    /// TempData, a stand-in for routing, and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/FieldRows/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
