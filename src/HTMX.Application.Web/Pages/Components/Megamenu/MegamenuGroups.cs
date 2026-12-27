namespace HTMX.Application.Web.Pages.Components.Megamenu;

using System.Collections.Generic;

/// <summary>
/// The groups of the Megamenu page's sample: every component page, in the brand's five sections, each with a line
/// about it. Button and Icon, which the brand gives sections of their own, join Inputs and Data display.
/// </summary>
public static class MegamenuGroups
{
    /// <summary>
    /// Gets every group, in the brand's order.
    /// </summary>
    public static IReadOnlyList<MegamenuGroup> All { get; } =
    [
        new MegamenuGroup
        {
            Name = "Layout",
            Key = "layout",
            Links =
            [
                Link("App shell", "AppShell", "The frame of every page: header, nav and content"),
                Link("Avatar", "Avatar", "The signed-in user's initials in the header"),
                Link("Page header", "PageHeader", "Where a page sits, its title and its actions"),
                Link("Card", "Card", "The surface every list and form sits on"),
                Link("Tilt card", "TiltCard", "A card that leans away from the pointer"),
                Link("Hero", "Hero", "The opening of a landing page"),
                Link("Toolbar", "Toolbar", "A filter box and a status filter over a list"),
                Link("Tabs", "Tabs", "Links to the sections of one page"),
                Link("Collapse", "Collapse", "A section whose body shows when opened"),
                Link("Accordion", "Accordion", "Collapses of which at most one is open"),
                Link("Divider", "Divider", "A line between two groups in one card"),
                Link("Stack", "Stack", "Cards laid over each other, the top one whole"),
                Link("Footer", "Footer", "The links and notes at the end of a page"),
                Link("Mask", "Mask", "A picture cut to a shape"),
            ],
        },
        new MegamenuGroup
        {
            Name = "Navigation",
            Key = "navigation",
            Links =
            [
                Link("Side nav", "SideNav", "The application's pages, down the left"),
                Link("Breadcrumbs", "Breadcrumbs", "Where a page sits, from Home down"),
                Link("Menu", "Menu", "A short list of actions on one thing"),
                Link("Popover", "Popover", "A small panel beside the button that opens it"),
                Link("Megamenu", "Megamenu", "A bar of places, each opening a panel of links"),
                Link("Segmented control", "Segmented", "A few views of the same content"),
                Link("Pager", "Pager", "Previous, Next and rows per page"),
                Link("Steps", "Steps", "Where the user is in a task of a few steps"),
                Link("Dock", "Dock", "The main places along the bottom of a phone"),
            ],
        },
        new MegamenuGroup
        {
            Name = "Data display",
            Key = "data-display",
            Links =
            [
                Link("Grid", "Grid", "A list of records, sorted and paged"),
                Link("Chip", "Chip", "A label for a state or a kind"),
                Link("Indicator", "Indicator", "A count or a dot on an element's corner"),
                Link("Status dot", "StatusDot", "A dot in a tone, beside its words"),
                Link("Aura", "Aura", "A light around the card to start with"),
                Link("Empty state", "EmptyState", "What a list says when it has nothing"),
                Link("List", "ItemList", "Items each read on their own"),
                Link("Event calendar", "EventCalendar", "What happens on which day, a month at a time"),
                Link("Tree view", "Tree", "Things inside things, opened where they stand"),
                Link("Reorder list", "Reorder", "A list whose order the user sets"),
                Link("Fields", "Fields", "Label-over-value pairs in columns"),
                Link("Countdown", "Countdown", "The time left until a moment the server set"),
                Link("Text rotate", "TextRotate", "Words that take turns in a sentence"),
                Link("Kbd", "Kbd", "A key the user presses, as a keycap"),
                Link("Related-record link", "Related", "A link to another record, by its name"),
                Link("Side panel", "SidePanel", "A quick look at one record beside the page"),
                Link("Version badge", "Version", "A version number, the current one filled"),
                Link("Timeline", "Timelines", "A record's versions, newest first"),
                Link("Diff", "Diffs", "What changed, before and after"),
                Link("Stat", "Stat", "A few figures that sum something up"),
                Link("Chat bubble", "ChatBubble", "A conversation, one message at a time"),
                Link("Carousel", "Carousel", "A tour of the application, one slide at a time"),
                Link("Hover gallery", "HoverGallery", "Pictures in one frame, chosen by the pointer"),
                Link("Code sample", "CodeSample", "Code to read and copy"),
                Link("Browser frame", "BrowserFrame", "A page drawn inside a browser's window"),
                Link("Window frame", "WindowFrame", "A desktop window around its content"),
                Link("Phone frame", "PhoneFrame", "A screen drawn inside a phone"),
                Link("Icon", "Icon", "The brand's icons, drawn from one sprite"),
            ],
        },
        new MegamenuGroup
        {
            Name = "Inputs",
            Key = "inputs",
            Links =
            [
                Link("Button", "Button", "Every button in the application"),
                Link("Field", "Field", "One value in a form, with its label and message"),
                Link("Input group", "InputGroup", "An input joined to words, an icon or a button"),
                Link("Switch", "Switch", "A yes-or-no value that takes effect as it changes"),
                Link("Swap", "Swap", "A button whose icon says whether it is on"),
                Link("Theme controller", "ThemeController", "Light, dark, or as the system says"),
                Link("Choices", "Choices", "Several values from a short fixed list"),
                Link("Radio group", "RadioGroup", "One value from a few, all in sight"),
                Link("Option cards", "OptionCards", "Answers to compare, a card for each"),
                Link("Rating", "Rating", "A score from one to five stars"),
                Link("Range slider", "RangeSlider", "A number chosen along a line"),
                Link("Number field", "NumberField", "A small number with a minus and a plus button"),
                Link("OTP", "Otp", "A one-time code, a box for each figure"),
                Link("Password field", "PasswordField", "A password shown on demand, and its strength"),
                Link("File input", "FileInput", "A file chosen from the user's device"),
                Link("Drop zone", "DropZone", "Several files dropped, listed and sent"),
                Link("Calendar", "Calendar", "A day chosen from a month in weeks"),
                Link("Date field", "DateField", "A day or a range, typed or from a calendar"),
                Link("Rows", "FieldRows", "Several values of one kind, a row for each"),
                Link("Relation field", "Relation", "Another record, chosen by its name"),
                Link("Combo box", "ComboBox", "A text input that suggests matches"),
                Link("Multi-select", "MultiSelect", "Several values from a long list, each a tag"),
                Link("Filter box", "FilterBox", "Words that narrow a list as you type"),
                Link("Form action bar", "FormActions", "The last thing in a form, kept in sight"),
                Link("Floating action button", "Fab", "The one action a page is for"),
            ],
        },
        new MegamenuGroup
        {
            Name = "Feedback",
            Key = "feedback",
            Links =
            [
                Link("Dialog", "Dialog", "A short task that must finish first"),
                Link("Skeleton", "Skeleton", "The shape of what is still loading"),
                Link("Spinner", "Spinner", "A ring that turns while something is waited for"),
                Link("Busy bar", "BusyBar", "A line that runs while a card waits"),
                Link("Progress bar", "ProgressBar", "How far a task has got, along a line"),
                Link("Radial progress", "RadialProgress", "How much is done, around a ring"),
                Link("Bulk bar", "BulkBar", "What can be done to the rows checked"),
                Link("Alert", "Alert", "A banner about a state that lasts"),
                Link("Toast", "Toasts", "A short message about an action that just ran"),
                Link("Tooltip", "Tooltip", "A short label shown on a control"),
            ],
        },
    ];

    /// <summary>
    /// Makes the link to a component page in its folder under Pages/Components.
    /// </summary>
    /// <param name="name">The component's name.</param>
    /// <param name="folder">The component's folder, such as "TiltCard".</param>
    /// <param name="about">The line about it.</param>
    /// <returns>The link.</returns>
    private static MegamenuLink Link(string name, string folder, string about)
    {
        return new MegamenuLink
        {
            Name = name,
            Page = $"/Components/{folder}/Index",
            About = about,
            Illustration = folder,
        };
    }
}
