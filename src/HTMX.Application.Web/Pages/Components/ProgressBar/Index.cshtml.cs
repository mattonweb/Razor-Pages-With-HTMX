namespace HTMX.Application.Web.Pages.Components.ProgressBar;

using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Progress bar page, at /components/progress-bar: invented tasks at three points on their way, each a field whose
/// label says how far it has got and whose bar is drawn by <see cref="ProgressBarTagHelper"/>, which sits beside this
/// page, so that the component is one folder. Its HTMX section ends with a pretend job that takes ten seconds, whose
/// bar the server moves: the job asks it how far it has got every second until it has finished, and then stops asking.
/// </summary>
/// <remarks>
/// The job's number is in the address, <c>?job=10001</c>, which loads the page with the job as it stands, so the
/// address holds the view. While the job runs, it says <c>hx-get</c> with its own address and
/// <c>hx-trigger="every 1s"</c>, and each answer is the job again; the answer for a finished job leaves both out, so
/// the polling stops, and brings a toast. Without HTMX the job's Check again link loads the page, as it stands then.
/// </remarks>
public sealed class IndexModel : PageModel
{
    // The job, which the page draws and an HTMX request gets alone, and the answer to the poll that finds the job
    // finished: the job and a toast.
    private const string JobPartial = "_Job";
    private const string FinishedPartial = "_JobFinished";

    // The page's name, for the job's address.
    private const string PageName = "/Components/ProgressBar/Index";

    // Where on the page the job is, which an address without HTMX goes to, since the job ends the page.
    private const string JobFragment = "job";

    private readonly LongJobs _jobs;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="jobs">The jobs, which start one and say how far one has got.</param>
    public IndexModel(LongJobs jobs)
    {
        ArgumentNullException.ThrowIfNull(jobs);
        this._jobs = jobs;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the number of the job the page shows, or <see langword="null"/> before one is started.
    /// </summary>
    public long? Job { get; private set; }

    /// <summary>
    /// Gets how many steps the job has done, or <see langword="null"/> when no job is shown or none has its number.
    /// </summary>
    public int? StepsDone { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the job is still running, so that it asks again in a second.
    /// </summary>
    public bool Running => this.StepsDone < LongJobs.Steps;

    /// <summary>
    /// Gets a value indicating whether the address names a job that does not exist, or no longer does.
    /// </summary>
    public bool Missing => this.Job is not null && this.StepsDone is null;

    /// <summary>
    /// Gets the toast that says the job finished, which the poll that finds it finished brings, or
    /// <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Writes the address of a job, at the job, for the links that load the page without HTMX.
    /// </summary>
    /// <param name="job">The job's number.</param>
    /// <returns>The address.</returns>
    public string JobAddress(long job)
    {
        string? address = this.Url.Page(
            PageName,
            pageHandler: null,
            values: new { job },
            protocol: null,
            host: null,
            fragment: JobFragment);
        return address
            ?? throw new InvalidOperationException("The Progress bar page has no address.");
    }

    /// <summary>
    /// Shows the page with the job the address names, or with the Start button when it names none. HTMX's poll gets
    /// the job alone, and with it, once the job has finished, the toast that says so; anything else gets the whole
    /// page. A number no job has answers 404, with the job saying so.
    /// </summary>
    /// <param name="job">The job's number, from the query string, if any.</param>
    /// <returns>The job or the page.</returns>
    public IActionResult OnGet(long? job)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Show(job);
        if (this.Missing)
        {
            this.Response.StatusCode = StatusCodes.Status404NotFound;
        }

        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Page();
        }

        if (this.Running || this.StepsDone is null)
        {
            return this.Partial(JobPartial, this);
        }

        this.Toast = new Toast { Message = $"Job {this.Job} has finished.", Tone = ToastTone.Success };
        return this.Partial(FinishedPartial, this);
    }

    /// <summary>
    /// Starts a job. Without HTMX the browser is redirected to the job's address, at the job, so that refreshing it
    /// does not start another; with HTMX the answer is the job, polling, and the job's address goes into the history.
    /// </summary>
    /// <returns>The job, or the redirect.</returns>
    public IActionResult OnPost()
    {
        long job = this._jobs.Start();
        if (!HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.RedirectToPage(
                pageName: null,
                pageHandler: null,
                routeValues: new { job },
                fragment: JobFragment);
        }

        string address = this.Url.Page(PageName, new { job })
            ?? throw new InvalidOperationException("The Progress bar page has no address.");
        HtmxHeaders.PushAddress(this.Response, address);
        this.Show(job);
        return this.Partial(JobPartial, this);
    }

    /// <summary>
    /// Reads how far a job has got, for the page.
    /// </summary>
    /// <param name="job">The job's number, or <see langword="null"/> for none.</param>
    private void Show(long? job)
    {
        this.Job = job;
        this.StepsDone = job is long number ? this._jobs.StepsDone(number) : null;
    }
}
