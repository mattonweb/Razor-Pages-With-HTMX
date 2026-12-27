namespace HTMX.Application.Web.Pages.Components.AppShell;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws the application shell as the brand gives it, the frame of every page: <c>app-shell</c> on the element that
/// holds the header, the side nav and the main content, and <c>app-shell="part"</c> on each of its parts. The root
/// element, the skip link, the header with the product and its end, the nav and the main content are parts, so the
/// layout keeps its own markup, landmarks and ARIA. A header may also hold a search, with the link that stands for it
/// in a narrow window, and the button that opens the user's menu.
/// </summary>
/// <remarks>
/// The nav is full from <c>lg</c> and an icon rail below that; the menu button switches it, and the application's
/// script records the choice in <c>data-nav</c> on the shell, which the <c>rail:</c> and <c>menu:</c> variants in
/// app.css read, and keeps a rail for the next page (<see cref="NavCookie"/>). <c>--nav</c> holds the nav's width for
/// the grid. Below <c>lg</c> the full nav fills the window under the header (the <c>menu:</c> variant), and the page
/// keeps its place under it, hidden, while the root stops the window scrolling. The nav's look and its links are the
/// side nav's (Pages/Components/SideNav). Tailwind finds the class names it generates by reading this file, so each is
/// written out whole. It sits beside the App shell page, so that the component is one folder; the base class it shares
/// with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class AppShellTagHelper : ComponentTagHelper
{
    private const string Name = "app-shell";

    private const string Shell = "grid min-h-screen grid-cols-[var(--nav)_minmax(0,1fr)] "
        + "grid-rows-[var(--header-height)_1fr] [--nav:var(--nav-width)] rail:[--nav:var(--nav-rail-width)] "
        + "menu:[--nav:var(--nav-rail-width)]";

    private const string Root = "menu:overflow-hidden";

    private const string SkipLink = "absolute -top-[100px] left-2 z-100 rounded-sm bg-surface px-3 py-2 focus:top-2";

    private const string Header = "sticky top-0 z-10 col-span-2 flex items-center gap-2 border-b border-line "
        + "bg-surface px-2";

    private const string Product = "inline-flex items-center gap-2 text-base font-semibold text-fg hover:no-underline";

    private const string Logo = "size-7 flex-none";

    private const string End = "ml-auto flex items-center gap-2";

    // The search takes the room between the product and the end, its field in the middle of it. Below md there is no
    // room for it, and the link to the page it searches shows instead.
    private const string Search = "hidden flex-1 justify-center md:flex [&>*]:max-w-[360px]";

    private const string SearchLink = "ml-auto md:hidden max-md:[&+*]:ml-0";

    private const string User = "inline-flex cursor-pointer rounded-full hover:ring-2 hover:ring-line "
        + "focus-visible:rounded-full";

    private const string Nav = "sticky top-header h-[calc(100vh-var(--header-height))] overflow-y-auto menu:fixed "
        + "menu:inset-x-0 menu:border-r-0";

    private const string Main = "col-start-2 px-8 pt-6 pb-8 max-lg:p-4 menu:invisible";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Shell,
            "root" =>
                Root,
            "skip-link" =>
                SkipLink,
            "header" =>
                Header,
            "product" =>
                Product,
            "logo" =>
                Logo,
            "end" =>
                End,
            "search" =>
                Search,
            "search-link" =>
                SearchLink,
            "user" =>
                User,
            "nav" =>
                Nav,
            "main" =>
                Main,
            _ =>
                throw new InvalidOperationException(
                    "An app shell's part is root, skip-link, header, product, logo, search, search-link, end, user, "
                    + $"nav or main, or none for the shell itself, not \"{part}\"."),
        };
    }
}
