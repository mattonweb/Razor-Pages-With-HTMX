namespace HTMX.Application.Web;

using System;
using System.IO.Compression;
using System.Threading.Tasks;
using HTMX.Adapter.Customers;
using HTMX.Adapter.Customers.Configuration;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Authentication;
using HTMX.Application.Web.Authorization;
using HTMX.Application.Web.Pages.Components;
using HTMX.Application.Web.Pages.Components.ChatBubble;
using HTMX.Application.Web.Pages.Components.Swap;
using HTMX.Application.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

/// <summary>
/// The application's entry point and composition root: it registers the services, builds the request pipeline, and
/// decides what runs before the first request.
/// </summary>
/// <remarks>
/// A sealed class rather than a static one, so that the integration tests can name the application they start as
/// <c>WebApplicationFactory&lt;Program&gt;</c>: a static class cannot be a type argument. Nothing creates one.
/// </remarks>
public sealed class Program
{
    /// <summary>
    /// The configuration key that names the customers adapter's in-memory database. Nothing sets it when the
    /// application runs; each integration test sets a name of its own, so that two hosts in one test run never share
    /// a database.
    /// </summary>
    private const string CustomersDatabaseKey = "Customers:DatabaseName";

    /// <summary>
    /// The name of the customers adapter's in-memory database, which is created each time the application starts,
    /// when configuration names no other.
    /// </summary>
    private static readonly DatabaseName DefaultCustomersDatabaseName = new DatabaseName("Customers");

    /// <summary>
    /// Prevents a default instance of the <see cref="Program"/> class from being created: it has only static members.
    /// </summary>
    private Program()
    {
    }

    /// <summary>
    /// Builds the application, creates the customer database, and runs the application until it is stopped.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>A task that completes when the application has stopped.</returns>
    public static async Task Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        AddServices(builder.Services, builder.Configuration);

        WebApplication application = builder.Build();
        UsePipeline(application);

        // The host is the application's, so it decides when the adapter's database is made: here, once, before the
        // application runs and so before the first request can arrive.
        ICustomersDatabase customersDatabase = application.Services.GetRequiredService<ICustomersDatabase>();
        await customersDatabase.CreateAsync().ConfigureAwait(false);
        await application.RunAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Registers Razor Pages, with every URL they write in lower case, compression, the sign-in schemes and
    /// authorization, the customers adapter, which owns the database, and the Components pages' own state.
    /// </summary>
    /// <param name="services">The application's service collection.</param>
    /// <param name="configuration">The application's configuration, which may name the database.</param>
    private static void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddRazorPages();

        // Links and form actions come out as /organizations, not /Organizations; a request matches either way.
        // Query string values keep their case (LowercaseQueryStrings stays off), so a filter keeps its capitals.
        services.AddRouting(static options => options.LowercaseUrls = true);

        // The default level, Fastest, compresses each piece of a page as Razor writes it, and pages here come out about
        // twice the size they do at this one.
        services.AddResponseCompression(CompressHtml);
        services.Configure<BrotliCompressionProviderOptions>(
            static options => options.Level = CompressionLevel.Optimal);
        services.Configure<GzipCompressionProviderOptions>(
            static options => options.Level = CompressionLevel.Optimal);

        // Every request is signed in as Demo User, so a page reads who made a change from its User, as it would behind
        // a real sign-in.
        AuthenticationBuilder authentication = services.AddAuthentication(DemoAuthenticationHandler.SchemeName);
        authentication.AddScheme<AuthenticationSchemeOptions, DemoAuthenticationHandler>(
            DemoAuthenticationHandler.SchemeName,
            configureOptions: null);

        // The visitors' own sign-in, a cookie that lasts thirty seconds, and the authorization that sends a request
        // without it to the sign-in page, and a visitor without a pass from the Visitors' room to the access-denied
        // page. The Publishing policy, which the Button page asks before it offers or runs an action that
        // publishes, is met for the users the Publishing permission page says may.
        authentication.AddCookie(VisitorSignIn.SchemeName, VisitorSignIn.Configure);
        services.AddAuthorization(AddPolicies);
        services.AddSingleton<Publishers>();
        services.AddSingleton<IAuthorizationHandler, PublishingHandler>();

        string? configuredName = configuration[CustomersDatabaseKey];
        CustomersOptions customers = new CustomersOptions
        {
            DatabaseName = configuredName is null ? DefaultCustomersDatabaseName : new DatabaseName(configuredName),
        };
        services.AddCustomersAdapter(customers);

        // The Components pages' own state, one of each for the application: the Progress bar page's pretend
        // jobs, counted by the system clock, the Card page's notes, the Grid page's shelf, the Alert page's notices,
        // the Button page's articles, the Dialog page's files, the Swap page's sessions and the Chat bubble page's
        // thread.
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<LongJobs>();
        services.AddSingleton<NoteBoard>();
        services.AddSingleton<StockShelf>();
        services.AddSingleton<NoticeBoard>();
        services.AddSingleton<ArticleDesk>();
        services.AddSingleton<SavedFiles>();
        services.AddSingleton<SwapSessions>();
        services.AddSingleton<ChatThread>();
    }

    /// <summary>
    /// Compresses the HTML the pages send, whole pages and HTMX's partials alike, over HTTPS too. The static files
    /// need nothing here: the build compresses them, and <c>MapStaticAssets</c> sends them that way.
    /// </summary>
    /// <remarks>
    /// ASP.NET Core leaves compression over HTTPS off until it is asked for, because of an attack named BREACH: when a
    /// page holds a secret and also repeats something from its address, the size of the compressed answer lets an
    /// attacker guess the secret a little at a time. The secrets in these pages are the antiforgery token and the
    /// policy's nonce, and both are written differently in every answer, so there is nothing to guess. A page that
    /// shows a secret that stays the same, such as an API key, should not be compressed.
    /// </remarks>
    /// <param name="options">The application's response compression options.</param>
    private static void CompressHtml(ResponseCompressionOptions options)
    {
        options.EnableForHttps = true;
        options.MimeTypes = ["text/html"];
    }

    /// <summary>
    /// Adds the application's authorization policies: the Publishing policy, and the Visitors' room's pass.
    /// </summary>
    /// <param name="options">The application's authorization options.</param>
    private static void AddPolicies(AuthorizationOptions options)
    {
        PublishingPolicy.Configure(options);
        VisitorPassPolicy.Configure(options);
    }

    /// <summary>
    /// Builds the request pipeline: compression, error handling, HTTPS, the Content Security Policy, static files,
    /// sign-in, the authorization that pages asking for a sign-in need, and the Razor Pages.
    /// </summary>
    /// <param name="application">The application being built.</param>
    private static void UsePipeline(WebApplication application)
    {
        if (!application.Environment.IsDevelopment())
        {
            // First, so that it compresses what everything after it writes, the error page included. Not in
            // Development, where hot reload adds its script to the HTML on its way out.
            application.UseResponseCompression();
            application.UseExceptionHandler("/error");
            application.UseHsts();
        }

        application.UseHttpsRedirection();

        // Every answer, a static file's included, tells the browser what its page may load and run.
        application.UseContentSecurityPolicy(application.Environment);
        application.MapStaticAssets();
        application.UseAuthentication();
        application.UseAuthorization();

        PageActionEndpointConventionBuilder pages = application.MapRazorPages();
        pages.WithStaticAssets();
    }
}
