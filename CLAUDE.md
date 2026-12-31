# CLAUDE.md — Razor Pages With HTMX

## Recent changes (attended edits to this file — read, then carry on)

- **2026-12-31 (attended session with Matt): a contact has a Calendar tab.** `/contacts/{id}/calendar` draws
  `CalendarCard` as an organization's tab does, with the appointments with that contact, whatever organization each is
  with. `CalendarTab` says whose tab holds the card, and `CalendarTabId` names it in an address (`?contactTab=10001`).
  The delete dialog of a contact leads there now, and is a partial of its own at the end of every tab.
- **2026-12-30 (attended session with Matt): every list sorts, adding is a dialog, and an archived organization can be
  cleared out.** Every column of every list of records sorts, in every view of it, even a view where the order cannot
  change. New user and New organization open as dialogs over their lists, and a save goes back to the same filter, sort
  and page; New contact and every edit stay pages. An archived organization's contacts can be archived, restored and
  deleted, so that it can be deleted after them; adding, editing and rolling back its contacts wait until it is
  restored.
- **2026-12-27, night (attended session with Matt): an organization has a Calendar tab.** `/organizations/{id}/calendar`
  draws the calendar's own card, `CalendarCard`, with that organization's appointments alone, and what is opened from it
  comes back to it (`CalendarPlaces`). The delete dialog of an organization leads there now, and is a partial of its own
  at the end of every tab.
- **2026-12-27, later (attended session with Matt): an appointment is moved and deleted.** Move, at
  `/calendar/{id}/move`, asks for a day and a start and keeps the length; Delete runs at once, with Undo. Both are on the
  side panel and the appointment's page, and leave the calendar on the month it was showing. This ends the Calendar's
  three planned steps. A toast now rises above a side panel's footer too.
- **2026-12-27 (attended session with Matt): an appointment is added and edited.** `/calendar/create` and
  `/calendar/{id}/edit` are pages, and with HTMX the same addresses answer with a dialog (`code-htmx-pages`, section 29).
  An overlap with another of the owner's appointments is saved with a warning. The calendar keeps its filters after a
  save, and the toast links to the appointment.
- **2026-12-26, night (attended session with Matt): the Calendar's month view.** `/calendar` shows the appointments a
  month at a time and is in the side nav after Users; `/calendar/{id}` is an appointment's own page. Both only
  read. The month is drawn by a component of its own,
  Event calendar, at `/components/event-calendar`; Calendar stays the component that chooses a day. Of the 86 component
  pages, 57 have the new layout. The delete dialogs of an organization and a contact now say when appointments keep
  them, and lead to the calendar.
- **2026-12-26, later (attended session with Matt): appointments, the first step of a Calendar.**
  `HTMX.Adapter.Customers` owns a fourth record, the appointment: a visit, a call or a meeting with an organization. The
  month view and then the form come next. Matt chose how it differs from the other three: its
  times are the office's wall-clock (`OfficeTime`), never UTC; it starts and ends on one day; it keeps a version number
  and no history; and it is deleted in one step, with Undo, rather than archived first. While it is on the calendar, the
  organization, the contact and the users it names cannot be deleted.
- **2026-12-26 (attended session with Matt): each component's card has a drawing, and every component that was to gain
  options has them.** 56 of the 85 pages have the new layout, the one the entry below describes; the other 29 keep
  theirs. A skeleton's ready-made layouts are partial views in its folder (`_ListSkeleton`, `_CardSkeleton`,
  `_GridSkeleton`), each drawn with the component it stands for. Each card at `/components` is headed by an
  illustration, a symbol named for the component's folder in `wwwroot/illustrations.svg`, painted with the brand's
  tokens alone; a new component needs one, which an integration test checks. The application's script is three files,
  none over 500 lines: `app.js` for the pages, `htmx-requests.js` for the requests HTMX sends, and `form-fields.js`.
- **2026-12-25 (attended session with Matt): each component is being given more options, and its page a new layout.** A
  component page shows each option as an example, a heading and a sentence over a frame with **Preview**, **Code** and
  **Copy**, drawn by `Pages/Components/_Example.cshtml` from a view of its own. Alert is the first, and the model for the
  rest. The `/components` page is cards in alphabetical order; their illustrations, our own SVGs, come once every
  component has its options.
- **2026-12-23 (attended session with Matt): component parity is reached, and the 12 pattern pages are gone.** Every
  page under `/components` is a component's, in a folder with its tag helper, and each pattern is in its host's HTMX
  section, as Component parity below lists. The types a host's sample uses, such as `StockShelf`, and the pages two
  samples share or lead to, such as `VisitorSignIn`, stay in `Pages/Components/` itself.
- **2026-12-10, later (attended session with Matt): the project is a comparison with SPA technologies.** The
  purpose below now says so, and a new section, Component parity, plans a page for each of daisyUI's 68
  components with an HTMX section on each, the 12 pattern pages to be folded into them and deleted last. The brand
  is for demonstration only: nobody matches its images, and brand 3.4.0 no longer asks anyone to.
- **2026-12-10 (attended session with Matt): the clones moved.** This repository is at `C:\Workspace\code\htmx`
  and Signalbox, which the junctions point into, is at `C:\Workspace\code\signalbox`. The skills section and the
  junctions' lines in `.gitignore` say so; anything else that names `C:\Source` predates this.
- **2026-11-25 (attended session with Matt): a component's tag helper lives beside its page.**
  `Pages/Components/Button/` holds the Button page and `ButtonTagHelper.cs`, which draws every button in the
  application, so that someone who clones the repository finds a component in one folder. Button is the first; the
  other tag helpers stay in `TagHelpers/` until each gets a page of its own there, and then its page and its tag
  helper move in together.
- **2026-11-20 (attended session with Matt): every view is drawn with Tailwind.** The organizations', contacts',
  users' and components' pages, and the home page, use the component tag helpers, so `Styles/legacy/` and its
  cascade layer are gone. Entries below that name them predate this.
- **2026-11-18 (attended session with Matt): every component is a tag helper, part by part.** The atoms' pattern
  now covers the composite components too (`card`, `dialog="confirm"`, `grid="title"` and so on, on a shared
  `ComponentTagHelper`), breadcrumbs and tabs included, rather than partial views. The organizations' pages are
  drawn this way. The stack says so.
- **2026-11-16, later (attended session with Matt): the theme, the base layer and the shell are Tailwind's.**
  `Styles/app.css` maps the brand's tokens into Tailwind's theme, with the `busy:`, `rail:` and `htmx:` variants;
  `Styles/base.css` holds the element defaults; the layout's shell is utilities. Buttons and icons are tag helpers
  (`ButtonTagHelper`, `IconTagHelper`); the chip's comes with its first view. The stack says so.
- **2026-11-16 (attended session with Matt): the stylesheet compiles with Tailwind CSS.** The web project compiles
  `Styles/app.css` into `wwwroot/css/app.css`, which is built, ignored by git and never edited. The stylesheets that
  were in `wwwroot/css` are in `Styles/legacy/`, in a cascade layer of their own, and the views move to Tailwind's
  utilities one area at a time; the data grid's class is `data-grid`, since `grid` is a utility. Matt chose pure
  Tailwind: no component classes, and markup that repeats becomes a partial view. The stack and the layout say so.
- **2026-11-15 (attended session with Matt): `brand-htmlx-pages` holds no stylesheet now.** It specifies the brand
  for any web application, whatever its styling: the tokens, the icon sprite, and each component's parts,
  measurements, states and accessibility, with reference images in light and dark. Its stylesheets, specimen pages
  and status table are gone; the application's own stylesheets in `wwwroot/css` build the components. Older entries
  that say to read its status table, or that the application copies its CSS, predate this.
- **2026-11-13 (attended session with Matt): browser tests exist, in `HTMX.Test.Integration`.** They drive the
  installed Microsoft Edge with Playwright, against the application on Kestrel, and carry `[TestCategory("Browser")]`
  and `[DoNotParallelize]`. The stack and the layout say so. Microsoft.Playwright 1.64.1 came from the local NuGet
  cache, and Playwright downloads no browser; a machine without Edge leaves the category out.
- **2026-11-12 (attended session with Matt): integration tests exist, in `HTMX.Test.Integration`.** The stack, the
  layout and the solution-architecture paragraph name the project, and the `tests` scope covers it. `Program` is now
  a sealed class, so the tests can start it, and reads the database's name from `Customers:DatabaseName`.
- **2026-11-10, later (attended session with Matt): `code-htmx-pages` now stands on its own in any repository.** It
  names nothing in this one, and it has no status table: its intro names HTMX 4.0.1, section 1 says it was read in the
  source, and section 13 holds what is still open. Older entries that say to read its status table predate this.
- **2026-11-10 (attended session with Matt): one Adapter per data store it owns, not per database.** What groups a
  set of tables depends on the engine, a database in some and a schema in others, so the solution-architecture
  paragraph now says data store. Nothing in the solution changes: `HTMX.Adapter.Customers` still owns the one
  database.
- **2026-11-08, later (attended session with Matt): the `code-htmx-pages` skill was started.** It is the
  second real folder under `.claude/skills/`: how Razor Pages and HTMX 4 work together, drafted here beside the
  application that proves each pattern, and written to be copied into other repositories. Read its status table before
  writing any HTMX. The skills section, the edit rule and the `skills` scope below now cover it.
- **2026-11-08 (attended session with Matt): the adapter is now `HTMX.Adapter.Customers`**, named for the customer
  database it owns: organizations and their contacts, and the internal users who manage them. The layout and the
  solution-architecture paragraph say so. The entries below that name `HTMX.Adapter.Contacts` predate the rename.
- **2026-11-07, late (attended session with Matt): the database moved into `HTMX.Adapter.Contacts`.** The layout
  and the solution-architecture paragraph name it; the web project now only registers it. No entity exists yet.
- **2026-11-07, night (attended session with Matt): the `dotnet-solution-architecture` skill was adopted**, this
  repository being its first adopter. A fifth junction, a row in the skills table, and an adoption state of
  `conforming` below. The two existing projects already fit its naming; anything new follows it.
- **2026-11-07, evening (attended session with Matt): the solution exists.** The layout section names it and its
  projects; the stack section records the persistence choice. No entity exists yet; the first is the user.
- **2026-11-07, later (attended session with Matt): the `brand-htmlx-pages` skill was started.** It is a real
  folder under `.claude/skills/`, the one skill whose home is this repository, and it is a draft: read its status
  table before building any UI. The skills section, the edit rule and the `skills` scope below now cover it.
- **2026-11-07 (attended session with Matt): this file was written and the repository set up.** Nothing here has
  run yet. The solution does not exist until the first session creates it; the layout section below says where.

Orientation for Claude Code sessions in this repository. It is **public** and exists for one purpose: an
apples-to-apples comparison with single-page application (SPA) technologies, making the case that ASP.NET Core Razor
Pages with [HTMX](https://htmx.org/) is a viable alternative to them. It is a prototype Razor Pages application
whose create, read, update, delete and list (CRUDL) operations are made interactive with HTMX, and a catalog of
components with parity to what other Tailwind CSS frameworks offer, so that nothing an SPA starter has is missing
here. HTMX is an invisible layer: the pages are Razor Pages, and HTMX makes them as interactive as an SPA's.
Everything in the tree may be shown on a screen to an audience. Build it so that it reads well that way:
conventional, and explained by its own code and comments rather than by anything outside the repository.

## Component parity (planned 2026-12-10 with Matt, reached 2026-12-23)

`/components` has a page for every component [daisyUI](https://daisyui.com/components/) lists, all 68,
under the brand's own name where it has one (daisyUI's Modal is our dialog, Table our grid, Pagination our pager).
Each component page ends with an **HTMX** section that says which HTMX pattern the component uses and how, or that
it needs none. It was done in this order:

1. **Every missing component was built** (done 2026-12-19), each specified in `brand-htmlx-pages` first, as the brand
   requires, and drawn by a tag helper beside its page. The 34 missing were Accordion, Aura, Calendar, Carousel, Chat
   bubble, Collapse, Countdown, Divider, Dock, FAB / Speed Dial, Footer, Hover 3D Card, Hover Gallery, Indicator, Kbd,
   List, Mask, Megamenu, the browser, code, phone and window mockups, OTP, Radial progress, Range slider, Rating,
   Skeleton, Stack, Stat, Steps, Swap, Text Rotate, Theme Controller and Tooltip. Components the brand specifies but
   `/components` did not show (the app shell, avatar, switch, choices, progress bar, toast and others) got their pages
   too.
2. **Each HTMX pattern moved into its host component's HTMX section** (done 2026-12-23), with its tests and its
   `README.md` entry: File field to the file input; Long job to the progress bar; Load more to the pager; Load on
   scroll to the list; Reload on event to the card; Order lines to rows; Stock table to the grid; Seen notices to the
   alert; Sign-in expiry and Visitors' room to the app shell; Not allowed to the button; Confirmation page to the
   dialog.
3. **The 12 pattern pages were deleted last** (done 2026-12-23), once every one of them had a host that shows it.

## Working agreement — Matt commits; you never do

All work happens on `main`. There are no feature branches, no pull requests and no pipeline. You change files in the
working tree, build and test, and stop. **Matt reviews the tree and makes every commit himself, under his own
identity.** A hook (`.claude/hooks/git-guardrail`, `handback` profile) denies `git commit`, `git push`, `git merge`,
`git rebase`, `git reset`, forced or destructive forms of the other git commands, and anything that rewrites history.
If it denies a command you were about to run, that is the agreement working, not a defect: do not look for another
way to make the same change.

- **End every session with a drafted commit message** in the form the `devops-git-conventions` skill gives
  (`.claude/skills/devops-git-conventions/references/commit-messages.md`): a Conventional Commits subject of at most
  72 characters, a body that says why, and a last line that names the verification you ran. Put it in your final
  message so Matt can paste it. A drafted message with no verification line means the work was not verified, and
  say so plainly if that is the case.
- **Leave the tree in a state that builds.** If you must stop midway, say exactly which files are half done.
- **Never touch files you did not change.** No reformatting passes, no `dotnet format` across the solution unless the
  session asks for it.
- **Read-only git is always fine:** `status`, `diff`, `log`, `show`, `branch`.

**This repository is public: nothing private goes into it.** No keys, no credentials, no connection strings, no
personal data, no reference to any other person's or company's internal systems, and nothing copied from a private
repository. Sample data is invented and obviously so. If a request would put anything of that kind into the tree,
decline it and say why.

## Stack

- .NET 10 SDK (10.0.x is installed on this machine) and C# 14, the versions the house C# skill is written for.
- ASP.NET Core Razor Pages. No Blazor, no MVC controllers, no minimal-API endpoints except where a Razor Page
  handler genuinely cannot do the job, and then the file says why.
- HTMX for the interactive CRUDL work: partial page updates from page handlers that return partial views, with the
  page still working as plain Razor Pages when HTMX is absent (progressive enhancement). Pin HTMX to one exact
  version and record it in `README.md`.
- Styling: Tailwind CSS, run as its standalone CLI, so the repository has no Node and no `package.json`. The version
  and each system's SHA-256 are pinned in the web project file, and `README.md` records the version. Utilities only,
  with no `@apply` and no component classes. Each of the brand's components is drawn by a tag helper that holds its
  utilities, named by an attribute on the element that is the component or one of its parts (`button="primary"`,
  `<icon name="edit" />`, `<section card>`, `<header card="header">`; Matt's choice), so a view keeps its own
  markup, ARIA and `hx-` attributes. A hook for HTMX, the script or a test is an id or a `data-` attribute, never
  a class. The theme in `Styles/app.css` maps the brand's tokens and empties Tailwind's own palette and scales.
- Persistence is whatever the presentation needs and nothing more. Chosen 2026-11-07: Entity Framework Core over an
  in-memory SQLite database, created when the application starts and seeded from code; see `README.md`.
- Tests: MSTest. Unit tests are written as the `code-csharp-mstest` skill describes. That skill does not cover
  integration tests, which take the unit tests' shape and `code-htmx-pages` section 6, nor the browser tests among
  them, which drive the installed Microsoft Edge with Playwright (`Microsoft.Playwright`, no MSTest adapter).

## Layout (created 2026-11-07)

```
src/
  HTMX Pages Solution.slnx          the one solution file
  Directory.Build.props             house build settings for every project (code-csharp-standards, section 1)
  HTMX.Adapter.Customers/           the in-memory customer database, its entities and their data access
  HTMX.Application.Web/             the Razor Pages application; its stylesheets are in Styles/
  HTMX.Test.Integration/            the integration tests: the whole application, in memory or, for a browser test,
                                    on Kestrel, driven in Edge
  HTMX.Test.Unit/                   the unit tests
  .editorconfig                     house copy, see below
```

`artifacts/` at the root, which git ignores, holds what the build downloads: the Tailwind CSS CLI.

## Skills: owned by Matt

`.claude/skills/` holds 5 Windows junctions, never copies, each gitignored. They point into the public
[Signalbox](https://github.com/mattonweb/Signalbox) repository, cloned at `C:\Workspace\code\signalbox`; its
`REPO-SETUP.md` explains the mechanism. It also holds two real folders, tracked in this repository:
`brand-htmlx-pages`, because the brand was drawn for this application, though written so that any web application
can adopt it, and
`code-htmx-pages`, because its patterns are proven by building this application.

| Skill | Home | What it governs |
|---|---|---|
| `code-software-standards` | Signalbox | The language-neutral half of the house code standards, read before the language skill |
| `code-csharp-standards` | Signalbox | House C# rules: file layout, type taxonomy, method shape, the 500-line ceiling, allowed language features. Its enforceable half is `src/.editorconfig` plus the analyzers |
| `code-csharp-mstest` | Signalbox | How tests are written: naming, assertion patterns, structure |
| `dotnet-solution-architecture` | Signalbox | Which projects exist and what each may reference: `{{solution}}.{{kind}}.{{name}}` naming, the four project kinds, the dependency rules, and the public surface of a class library. Read it before creating a project or adding a project reference |
| `devops-git-conventions` | Signalbox | The commit-message form you draft for Matt. Its branch, pull-request and tag sections do not apply here; this repository has no branches and no pipeline |
| `brand-htmlx-pages` | this repository | The HTMLX Pages brand: tokens, the icon sprite and the favicon, and a specification of every UI component (its parts, measurements, states and accessibility) with reference images in light and dark. It holds no stylesheet and names no class; the web project's `Styles/` builds the components. Read it before building or styling any UI |
| `code-htmx-pages` | this repository | How Razor Pages and HTMX 4 work together: the HTMX 4 changes that break HTMX 2 habits, loading HTMX, a handler that returns a partial or the whole page by `HX-Request-Type`, history, testing, and the patterns still open. Read it before writing any `hx-` attribute or a handler that answers HTMX. A draft |

⛔ **Matt owns every skill. Never edit a file inside one of the five junctions**, however wrong it looks; report the
defect in your final message instead. An edit through a junction lands in Signalbox's working tree.
`brand-htmlx-pages` and `code-htmx-pages` are Matt's too, and change only in a session he attends; an
unattended session that finds one wrong reports the defect and leaves it.

**Commit scopes (`devops-git-conventions` section 3): one scope per drafted commit, from this list, or none when the
change spans the repository.** `web` (the Razor Pages application), `htmx` (the client-side interaction layer and
its partials), `data` (the store and its models), `tests` (the unit and integration tests), `deps` (package
updates), `docs` (`README.md` and presentation notes), `skills` (the `brand-htmlx-pages` and `code-htmx-pages` skills,
the junctions and their gitignore lines), `charter` (this file). A scope
that is not here is added to this list in its own commit before the commit that uses it; never invented in the
message.

**The 500-line ceiling (`code-csharp-standards` section 8): the named-exception list for this repository is
EMPTY**, and the repository starts with no files over it. A file that needs to exceed the ceiling gets its entry
here, with its line count and a reason, in the same session that creates it.

**Solution architecture (`dotnet-solution-architecture` section 7): adoption state `conforming`.** The solution holds
one Application (`HTMX.Application.Web`), one Adapter (`HTMX.Adapter.Customers`) and both optional test projects
(`HTMX.Test.Unit` and `HTMX.Test.Integration`). **One Adapter per data store it owns:** a database, or a schema
where the engine groups tables that way. `HTMX.Adapter.Customers` owns the in-memory `Customers` database and every
entity in it (organizations,
their contacts, the appointments with them, and the internal users who manage them), with each entity's provider
(its Entity Framework queries)
and service (its rules) beside it; a new entity type joins this Adapter,
never a new one. A data source or an external system that earns its own
project is an `HTMX.Adapter.<Name>` exposing only `Configuration/`, `Contracts/` and
`ServiceCollectionExtensions`; a workflow across capabilities is an
`HTMX.Orchestrator.<Name>`; page models stay presentation. A change that would break a dependency rule or make an
internal type public is declined with the reason.

The house `.editorconfig` (`src/.editorconfig`) and `.gitattributes` are verbatim copies of Signalbox's root files,
applied 2026-11-07. A copy that differs from Signalbox is drift: it is fixed in Signalbox first, never here.

## Session start

1. `git status` and `git log -1` in this repository, so you know what Matt last committed and whether the tree
   already holds uncommitted work from an earlier session. **Uncommitted work is Matt's to commit, not yours to
   discard.** Build on it or ask; never revert it.
2. Read this file in full. If a tool's behavior disagrees with it, stop that thread and report the surprise in your
   final message rather than working around it.
3. If the junctioned skills under `.claude/skills/` look stale or missing, say so; Matt pulls Signalbox. Do not pull
   it yourself.
