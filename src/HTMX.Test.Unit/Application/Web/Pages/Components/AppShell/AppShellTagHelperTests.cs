namespace HTMX.Test.Unit.Application.Web.Pages.Components.AppShell;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.AppShell;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AppShellTagHelper"/> class: the utilities the
/// shell and each of its parts get, and that a part the shell does not have is refused.
/// </summary>
[TestClass]
public sealed class AppShellTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the shell and each of its parts get their utilities.
    /// </summary>
    /// <param name="part">The part, as the layout names it, or an empty name for the shell itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "min-h-screen", DisplayName = "The shell, at least the window's height")]
    [DataRow("", "rail:[--nav:var(--nav-rail-width)]", DisplayName = "The shell, the nav a rail when chosen")]
    [DataRow("", "menu:[--nav:var(--nav-rail-width)]", DisplayName = "The shell, a rail's width under the full nav")]
    [DataRow("root", "menu:overflow-hidden", DisplayName = "The root, still while the full nav fills the window")]
    [DataRow("skip-link", "focus:top-2", DisplayName = "The skip link, shown when the keyboard reaches it")]
    [DataRow("header", "sticky", DisplayName = "The header, sticking to the top")]
    [DataRow("header", "col-span-2", DisplayName = "The header, across the top")]
    [DataRow("header", "border-b", DisplayName = "The header, its bottom border")]
    [DataRow("product", "hover:no-underline", DisplayName = "The product, never underlined")]
    [DataRow("logo", "size-7", DisplayName = "The logo, 28px square")]
    [DataRow("end", "ml-auto", DisplayName = "The header's end, at its right")]
    [DataRow("search", "md:flex", DisplayName = "The search, from 768px")]
    [DataRow("search", "[&>*]:max-w-[360px]", DisplayName = "The search, 360px wide at most")]
    [DataRow("search-link", "md:hidden", DisplayName = "The search's link, below 768px")]
    [DataRow("user", "rounded-full", DisplayName = "The user menu's button, round")]
    [DataRow("nav", "top-header", DisplayName = "The nav, sticking below the header")]
    [DataRow("nav", "overflow-y-auto", DisplayName = "The nav, scrolling on its own")]
    [DataRow("nav", "menu:fixed", DisplayName = "The nav, filling a narrow window when full")]
    [DataRow("main", "max-lg:p-4", DisplayName = "The main content, 16px all round in a narrow window")]
    [DataRow("main", "menu:invisible", DisplayName = "The main content, hidden under the full nav")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("app-shell")
            : new TagHelperAttribute("app-shell", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AppShellTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the shell does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("app-shell", new HtmlString("footer"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new AppShellTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The app shell has no footer part, so footer should be refused.");
    }

    #endregion Public Methods
}
