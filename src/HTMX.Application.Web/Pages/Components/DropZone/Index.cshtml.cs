namespace HTMX.Application.Web.Pages.Components.DropZone;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Drop zone page, at /components/drop-zone: a form that takes several files at once, drawn by
/// <see cref="DropZoneTagHelper"/>, which sits beside this page, so that the component is one folder. It says what it
/// received and keeps nothing.
/// </summary>
/// <remarks>
/// The files stay on the user's device until the form is sent, all of them together. A refused form that HTMX sent
/// keeps them: the answer is morphed into the page, which leaves the file input, and what it holds, where it is.
/// Without HTMX the whole page comes back, and no browser lets a page fill in a file input, so it asks for them again.
/// </remarks>
[RequestSizeLimit(RequestLimit)]
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The most files the form takes at once.
    /// </summary>
    public const int MostFiles = 5;

    // The largest file the form takes: one megabyte.
    private const long LargestFile = 1024 * 1024;

    // The most a request to this page may carry, well above the most the form takes: a body over it is refused before
    // the handler runs, and the browser sees no answer at all.
    private const long RequestLimit = 4 * MostFiles * LargestFile;

    // The form's partial, and the answer to HTMX for files received: the form, empty again, and the toast.
    private const string FormPartial = "_SendExample";
    private const string ReceivedPartial = "_Received";

    // The form's name for the files, as ModelState keys them.
    private const string FilesKey = nameof(Input) + "." + nameof(DropZoneInput.Files);

    // The element a toast's Undo would replace; the sample's toasts have none.
    private const string FormTarget = "#drop-form";

    /// <summary>
    /// Gets or sets the form's files, as the browser posted them.
    /// </summary>
    [BindProperty]
    public DropZoneInput Input { get; set; } = new DropZoneInput();

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a link.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page asks for the files to be chosen again: after a form sent without HTMX
    /// that was refused, since the page that comes back cannot hold them.
    /// </summary>
    public bool ChooseAgain { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the area takes the keyboard: after HTMX sent files that were received.
    /// </summary>
    public bool AreaFocused { get; private set; }

    /// <summary>
    /// Gets the toast that says what the form received, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Shows the empty form, and the toast files received without HTMX left before the redirect.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, FormTarget);
    }

    /// <summary>
    /// Receives the files, says how many, and keeps none. A form with a file it does not take is answered with 422 and
    /// a message that names each such file. One that passes is answered with the empty form and a toast with HTMX, and
    /// with a redirect back to the page without it.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The form, the page, or the redirect.</returns>
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        IFormFile[] files = this.Input.Files ?? [];
        await this.CheckFilesAsync(files, cancellationToken).ConfigureAwait(false);
        bool partial = HtmxHeaders.IsPartialRequest(this.Request);
        if (!this.ModelState.IsValid)
        {
            this.ChooseAgain = !partial && files.Length > 0;
            this.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
            return HtmxAnswers.PartOrPage(this, FormPartial);
        }

        string count = files.Length == 1 ? "1 file" : $"{files.Length} files";
        Toast toast = new Toast { Message = $"Received {count}. Nothing was saved." };
        if (!partial)
        {
            TempDataToasts.Leave(this.TempData, toast);
            return this.RedirectToPage();
        }

        // The form morphs, which would keep the files, so this answer replaces it instead.
        HtmxHeaders.SwapAs(this.Response, "outerHTML");
        this.ModelState.Clear();
        this.Input = new DropZoneInput();
        this.Toast = toast;
        this.AreaFocused = true;
        return this.Partial(ReceivedPartial, this);
    }

    /// <summary>
    /// Says whether the form takes a file: of 1 MB or less, and of a kind it takes, by its first bytes.
    /// </summary>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static async Task<bool> IsTakenAsync(IFormFile file, CancellationToken cancellationToken)
    {
        return file.Length <= LargestFile
            && await FileSignature.KindOfAsync(file, cancellationToken).ConfigureAwait(false) is not null;
    }

    /// <summary>
    /// Checks the files, and marks the field when there are too many or when one is not taken.
    /// </summary>
    /// <param name="files">The files.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>A task that completes when every file has been checked.</returns>
    private async Task CheckFilesAsync(IFormFile[] files, CancellationToken cancellationToken)
    {
        if (files.Length > MostFiles)
        {
            this.ModelState.AddModelError(FilesKey, $"Send {MostFiles} files or fewer at a time.");
            return;
        }

        List<string> refused = [];
        foreach (IFormFile file in files)
        {
            bool taken = await IsTakenAsync(file, cancellationToken).ConfigureAwait(false);
            refused.AddRange(taken ? [] : [Path.GetFileName(file.FileName)]);
        }

        if (refused.Any())
        {
            string names = string.Join(", ", refused);
            this.ModelState.AddModelError(
                FilesKey,
                $"Remove {names}. Each file must be a PNG or JPEG image or a PDF document, of 1 MB or less.");
        }
    }
}
