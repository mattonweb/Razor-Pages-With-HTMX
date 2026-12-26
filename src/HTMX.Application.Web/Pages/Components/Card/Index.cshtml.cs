namespace HTMX.Application.Web.Pages.Components.Card;

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Card page, at /components/card: the card and each of its parts, each drawn by <see cref="CardTagHelper"/>,
/// which sits beside this page, so that the component is one folder. Its HTMX section ends with two cards: one that
/// writes a note, and one that lists the newest notes and loads itself again whenever a note is written. The example
/// with tabs in its header keeps the current tab in the query string.
/// </summary>
/// <remarks>
/// With HTMX the note's card answers with itself, empty again, and the header <c>HX-Trigger: notes-changed</c>. HTMX
/// raises that event once the answer is swapped in, and the notes' card, which listens for it, asks for itself again.
/// That card is the page's own address asked for in part, so one handler draws the page and the card. Without HTMX
/// the form posts, and the redirect back draws the page, at the note's card, with the notes as they are then.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The event a written note raises, which the notes' card listens for.
    /// </summary>
    public const string NotesChanged = "notes-changed";

    /// <summary>
    /// The id of the note's card, where the redirect after a note written without HTMX lands, since the cards end a
    /// long page.
    /// </summary>
    public const string FormFragment = "note-card";

    /// <summary>
    /// The view of the example with tabs in its header, which the page draws and HTMX gets alone for a tab.
    /// </summary>
    public const string TabsExample = "_TabsExample";

    // The query string's name for the current tab.
    private const string TabKey = "tab";

    // The note's card and the notes' card, which the page draws and HTMX gets alone.
    private const string FormPartial = "_NoteCard";
    private const string NotesPartial = "_NotesCard";

    private readonly NoteBoard _board;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="board">The notes, which the note's card writes and the notes' card reads.</param>
    public IndexModel(NoteBoard board)
    {
        ArgumentNullException.ThrowIfNull(board);
        this._board = board;
    }

    /// <summary>
    /// Gets or sets the note's card's values, as the browser posted them.
    /// </summary>
    [BindProperty]
    public NoteInput Input { get; set; } = new NoteInput();

    /// <summary>
    /// Gets or sets the name of the order's current tab, from the query string.
    /// </summary>
    [BindProperty(SupportsGet = true, Name = TabKey)]
    public string? TabName { get; set; }

    /// <summary>
    /// Gets the order's current tab: the one the address names, or the first.
    /// </summary>
    public CardTab CurrentTab => CardTabs.Find(this.TabName);

    /// <summary>
    /// Gets the notes the notes' card shows, newest first.
    /// </summary>
    public Note[] Notes { get; private set; } = [];

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the note's field takes the keyboard: after a note was written with HTMX, so the
    /// next can be written at once.
    /// </summary>
    public bool TextFocused { get; private set; }

    /// <summary>
    /// Writes the address that shows a tab of the order.
    /// </summary>
    /// <param name="tab">The tab.</param>
    /// <returns>The address.</returns>
    public string? TabAddress(CardTab tab)
    {
        ArgumentNullException.ThrowIfNull(tab);
        return this.Url.Page("/Components/Card/Index", new Dictionary<string, string> { [TabKey] = tab.Name });
    }

    /// <summary>
    /// Shows the page, or, when HTMX asks for part of it, that part alone: the order's card at the tab its address
    /// names, or, when it names none, the notes' card asking for itself again after a note was written. That card's
    /// answer moves no keyboard, since nobody asked for it.
    /// </summary>
    /// <returns>One of the two cards or the page.</returns>
    public IActionResult OnGet()
    {
        // One address answers with different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (this.TabName is not null && HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(TabsExample, this);
        }

        this.Notes = this._board.Newest();
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(NotesPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Writes a note. A note that fails answers 422 with its card and raises nothing, since nothing changed. A note
    /// written without HTMX is redirected back to the page, at the note's card; with HTMX the answer is the note's
    /// card, empty again, and the event that tells the notes' card to load itself again.
    /// </summary>
    /// <returns>The note's card, or the redirect.</returns>
    public IActionResult OnPost()
    {
        if (!this.ModelState.IsValid)
        {
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            this.Notes = this._board.Newest();
            return HtmxAnswers.PartOrPage(this, FormPartial);
        }

        this._board.Write(this.Input.Text);
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.RedirectToPage(
                pageName: null,
                pageHandler: null,
                routeValues: null,
                fragment: FormFragment);
        }

        HtmxHeaders.RaiseEvent(this.Response, NotesChanged);
        this.ModelState.Clear();
        this.Input = new NoteInput();
        this.TextFocused = true;
        return this.Partial(FormPartial, this);
    }
}
