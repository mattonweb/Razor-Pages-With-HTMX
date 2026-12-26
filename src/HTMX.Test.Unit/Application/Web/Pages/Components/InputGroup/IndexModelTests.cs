namespace HTMX.Test.Unit.Application.Web.Pages.Components.InputGroup;

using System;
using HTMX.Application.Web.Pages.Components.InputGroup;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Input group page,
/// which says whether an invented site's address is free.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_AnyRequest_FocusesTheHeadingOnlyForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(Enum.Parse<HtmxRequest>(kind), "/Components/InputGroup/Index"),
        };

        // Act (When)
        page.OnGet(site: null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that a name is checked in small letters, without the spaces around it, and refused when it
    /// is taken or cannot be an address.
    /// </summary>
    /// <param name="sent">The name, as sent.</param>
    /// <param name="site">The name checked.</param>
    /// <param name="refusal">Why it is refused, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow(" Orchard ", "orchard", null, DisplayName = "Free")]
    [DataRow("Atlas", "atlas", "Another site already has this address.", DisplayName = "Taken")]
    [DataRow("", "", "Use 3 to 30 small letters, figures or hyphens.", DisplayName = "Empty")]
    [DataRow("two words", "two words", "Use 3 to 30 small letters, figures or hyphens.", DisplayName = "A space")]
    public void OnGet_ASite_SaysWhetherItIsFree(string sent, string site, string? refusal)
    {
        // Arrange (Given)
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(HtmxRequest.Partial, "/Components/InputGroup/Index"),
        };

        // Act (When)
        page.OnGet(sent);

        // Assert (Then)
        Assert.AreEqual(
            (site, refusal),
            (page.Site, page.Refusal),
            "The page should say whether the name is free, and why when it is not.");
    }

    #endregion Public Methods
}
