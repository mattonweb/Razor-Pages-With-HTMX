namespace HTMX.Application.Web.Pages.Components.MultiSelect;

using HTMX.Application.Web.Pages.Components.ComboBox;

/// <summary>
/// The invented people the Multi-select page's sample chooses from.
/// </summary>
public static class Colleagues
{
    /// <summary>
    /// Gets the people, in order of name.
    /// </summary>
    public static ComboList List { get; } = new ComboList
    {
        Field = "find",
        One = "person",
        Several = "people",
        All =
        [
            new ComboOption { Id = 10001, Name = "Alex Placeholder", Detail = "Drawings" },
            new ComboOption { Id = 10002, Name = "Ash Specimen", Detail = "Accounts" },
            new ComboOption { Id = 10003, Name = "Blake Prototype", Detail = "Workshop" },
            new ComboOption { Id = 10004, Name = "Casey Mockup", Detail = "Drawings" },
            new ComboOption { Id = 10005, Name = "Drew Stub", Detail = "Accounts" },
            new ComboOption { Id = 10006, Name = "Jamie Template", Detail = "Front desk" },
            new ComboOption { Id = 10007, Name = "Jordan Demo", Detail = "Workshop" },
            new ComboOption { Id = 10008, Name = "Kit Dummy", Detail = "Workshop" },
            new ComboOption { Id = 10009, Name = "Lee Sampler", Detail = "Front desk" },
            new ComboOption { Id = 10010, Name = "Morgan Draft", Detail = "Drawings" },
            new ComboOption { Id = 10011, Name = "Pat Example", Detail = "Leads the workshops", Picture = "/images/pat.svg" },
            new ComboOption { Id = 10012, Name = "Robin Fixture", Detail = "Accounts" },
            new ComboOption { Id = 10013, Name = "Sam Sample", Detail = "Leads the workshops", Picture = "/images/sam.svg" },
            new ComboOption { Id = 10014, Name = "Taylor Testcase", Detail = "Front desk" },
        ],
    };
}
