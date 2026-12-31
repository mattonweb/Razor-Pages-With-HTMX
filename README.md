# Razor Pages With HTMX

ASP.NET Core Razor Pages with [HTMX](https://htmx.org/) is a viable alternative to a single-page application (SPA),
and this repository makes that case with a working application. Its create, read, update, delete and list pages
filter as you type, save in place and offer an Undo, as an SPA's would. The server draws the HTML for all of it: there
is no JSON API, no client-side router or store, and no Node in the build. HTMX is a layer over ordinary Razor Pages,
so every page still works without it.

To make the comparison a fair one, the application also has a page for every component
[daisyUI](https://daisyui.com/components/) lists, so that nothing an SPA starter kit offers is missing here. Each
of those pages ends with an HTMX section, which says how the component uses HTMX, or that it needs none, and often what
an SPA would do instead.

## Where to start

Run the application, then open these pages. Try each one again with script turned off in the browser.

- **`/comparison`** — how an SPA and this application each meet the same needs, when an SPA is the better choice, and
  what this approach costs.
- **`/organizations`** — a list that filters, sorts and pages in place, with the view kept in its address. Archive a
  row, then press **Undo**.
- **`/contacts/10017/edit`** — a form with a picker that searches as you type and rows you can add and remove. Save it
  from two tabs to see how a conflict is shown.
- **`/calendar`** — a month of appointments that filters in place and opens each one in a side panel, with the month,
  the filters and the panel kept in its address. Add an appointment, edit or move one in a dialog over it, or
  delete one, then press **Undo**. Make the window narrow, and it is a list by day.
- **`/components/grid`** — rows edited in place, each saved on its own.
- **`/components/list`** — a list that loads more as it scrolls.
- **`/components/progress-bar`** — a long job that reports its progress.
- **`/components/app-shell`** — a sign-in that expires, and a page the user may not see.

[The talk](docs/talk.md) is a 20-minute route through some of these, for showing the application to an audience.
[Pages](#pages) describes every page in detail, and [Versions and choices](#versions-and-choices) gives the reasons
behind the stack.

## What is in the repository

- `src/HTMX Pages Solution.slnx` — the solution: the Razor Pages application in `src/HTMX.Application.Web/`, the
  customer database and everything that reads and writes it in `src/HTMX.Adapter.Customers/`, the unit tests in
  `src/HTMX.Test.Unit/`, and the integration tests, which run the whole application in memory and, for the browser
  tests among them, in Microsoft Edge, in `src/HTMX.Test.Integration/`.
- `docs/talk.md` — notes for presenting the application: what to click, what to say, and questions to expect.
- `CLAUDE.md` — the working agreement for AI coding sessions in this repository.
- `src/.editorconfig` — the house C# style, a verbatim copy of the one in [Signalbox](https://github.com/mattonweb/Signalbox).

## Running it

```bash
dotnet run --project src/HTMX.Application.Web --launch-profile http
```

Then open <http://localhost:5049>. The tests run with `dotnet test "src/HTMX Pages Solution.slnx"`. The browser tests
need Microsoft Edge installed; on a machine without it, leave them out with `--filter "TestCategory!=Browser"`. The
first build on a machine downloads the Tailwind CSS CLI that compiles the stylesheet, so it needs a connection once;
see Versions and choices.

While changing the pages, run `dotnet watch` and Tailwind's own watcher side by side. A class added to a page then
reaches the stylesheet as the file is saved, and `dotnet watch` applies both changes and reloads the browser:

```bash
dotnet watch --project src/HTMX.Application.Web run --launch-profile http
```

```bash
cd src/HTMX.Application.Web && ../../artifacts/tailwindcss/4.3.5/tailwindcss-windows-x64.exe --input Styles/app.css --output wwwroot/css/app.css --watch
```

On Linux or macOS the CLI's file is named for the system instead, such as `tailwindcss-macos-arm64`. The watcher adds
classes but never takes one away; the build's own compile, after the next change to a page or a stylesheet, leaves
out any class no page uses.

## Pages

- **`/organizations`** — the list: filter, status, sort and key-based paging, each view its own URL, swapped in place
  by HTMX and working without it. Each row's menu archives or restores its organization at once, with a toast whose
  **Undo** does the opposite. The row's form posts to the list's own address with the handler and the organization
  added (`?organization=10216&handler=Archive`), so the answer is the same view of the list: with HTMX the list's
  card, its counts included, and without it a redirect to the same view. In the Active view an archived row leaves
  the list and the keyboard goes to the row now in its place, or to the empty list's heading; Undo puts the row back
  and the keyboard on it. The toast stays while the list pages or filters, so every answer names the view it drew in
  an `HX-Replace-Url` header, and an Undo pressed after **Next** shows the page the row came back on, with the
  address to match. A filter that matches nothing offers Clear filter, whose answer with HTMX puts the keyboard in the
  filter box, since the link goes with the empty list: the handler knows the link sent it by its id in `HX-Source`.
- **`/organizations/create`** — a new organization: the same fields, rules and answers as the edit form below. It is
  saved at version 1, with a Created version in its history, at the next identifier (11001 on a fresh start). With HTMX
  **New organization** opens the form as a dialog over the list; without it the same address is a page. Either way the
  save goes back to the list as it was, its filter, sort and page kept in the form's address, with a toast whose **Show
  it** leads to the new organization, which may be on another page of the list. A name another organization has, however it is capitalized, is refused with 422.
- **`/organizations/{id}`** — one organization: its name, status and version, who changed it last, and every value it
  holds. It is read in one query that joins the users who created, last changed and archived it. An identifier that
  names no organization gets the same page saying so, with the status 404 Not Found. **Archive** and **Restore** post to
  the page's named handlers (`?handler=Archive`, `?handler=Restore`), run at once, and say so in a toast whose **Undo**
  posts the opposite; each is a version in the organization's history. With HTMX one answer carries both the page's
  content and the toast, in an `<hx-partial>`. Without HTMX the post is redirected back to the page, and the toast waits
  in TempData for it. **Delete permanently**, beside Restore on an archived organization's page, works as a user's does:
  a confirm dialog with its own form, the version it shows, and the list afterwards with a toast. Only an archived
  organization that no contact belongs to and no appointment is with can be deleted, so Mockup Media's button opens a
  dialog that says how many contacts keep it, and that appointments do, with a link to its Contacts tab and one to its
  Calendar tab at the latest of the appointments. A contact's history that names a deleted organization keeps its identifier
  and shows it as a deleted organization.
- **`/organizations/{id}/contacts`** — the Contacts tab: the people who belong to the organization,
  archived ones muted among the rest, ten to a page, paged by key as the list is (`?after=10017`). Every column sorts
  (`?sort=email&dir=descending`), and the rows' actions keep the sort; contacts with no email address or telephone
  number come last either way. Each row's menu
  archives or restores its contact at once, with a toast whose Undo does the opposite. The row's form posts to the
  list's own address with the handler and the contact added (`?after=10017&contact=10018&handler=ArchiveContact`), so
  the answer is the same page of the list: with HTMX the tab's whole content, header included, with the keyboard back on
  that row's menu button; without it, a redirect to the same page. The answer names that page's address in
  `HX-Replace-Url`, so an Undo pressed after **Next** shows the page the contact came back on, with the address to
  match. An archived contact's menu ends with **Delete permanently**, which asks first in a confirm dialog that posts
  the version the row shows, or, while an appointment is with the contact, says why not and leads to their Calendar tab.
  The list is read again from the same cursor, so the rows after the deleted one move up, the keyboard goes to the row
  now in its place, and the toast has no Undo; a delete that leaves no row on the page shows the first page. Previous
  and Next redraw the whole tab too: the header's Archive and Restore post to the page's address, and a delete changes
  the count on the Contacts tab's label. An archived organization offers no **New contact**, but its contacts are
  archived, restored and deleted as any others are, since it can be deleted only once none belongs to it. Each name
  links to the contact's own page.
- **`/organizations/{id}/calendar`** — the Calendar tab: the appointments with the organization, in the same card as
  `/calendar`, with its months, its person and kind filters, its side panel and its dialogs, and no organization filter.
  Another view redraws the whole tab, as on the Contacts tab, since the header's forms post to the page's address, and
  the keyboard stays on the control used. **New appointment** starts with the organization chosen. Each form and action
  opened here carries the tab in its address (`?organizationTab=10003`), so a save, a delete and its Undo come back to
  the tab in the same view. An appointment given to another organization leaves the tab, and the toast's **Show it**
  leads to `/calendar`. An archived organization's tab adds no appointments, and those it has can still be changed.
- **`/organizations/{id}/history`** — the History tab: every version, newest first, in a timeline, each with the fields
  it changed. An earlier version whose values differ from now offers **Roll back**, previewed in a dialog with the
  change from now; rolling back saves those values as a new version, under the same rules as an edit, and its toast's
  Undo rolls back again. The page's tabs share one base page model, so Archive and Restore work on any of them and
  answer with the tab they were pressed on.
- **`/contacts/create`** — a new contact: the edit form's fields, organization field and answers, saved at version 1
  with a Created version, at the next identifier (11501 on a fresh start); the save goes to their page. The Contacts
  tab's **New contact** opens it as `/contacts/create?organization=10003`, with that organization chosen and the
  breadcrumbs and Cancel leading back to its tab; an archived organization is not chosen. The organization field's
  handlers are the edit form's, on a base page model both share; on this page their addresses name no contact.
- **`/contacts/{id}`** — one contact: their name, status and version, who changed them last, the organization they
  belong to, as a link to it, and every value they hold, read in one query that joins the organization and the users.
  The breadcrumbs lead back through the organization's Contacts tab. **Archive** and **Restore** work as an
  organization's do, with Undo, and **Edit** goes to the edit form. While the organization is archived the contact can
  be archived, restored and deleted but not edited or rolled back, and the page says why. An identifier that names no contact gets the page saying so, with 404.
  **Delete permanently**, beside Restore on an archived contact's page, works as a user's does, with the same confirm
  dialog, and goes to the organization's Contacts tab, which shows the toast. An archived contact can be deleted while
  no appointment on the calendar is with them, as Darcy Dataset can. For one with an
  appointment, the same button opens a dialog that says so and leads to their Calendar tab at the latest of them.
- **`/contacts/{id}/calendar`** — the contact's Calendar tab: the appointments with them, in the same card as an
  organization's Calendar tab, which it works as. **New appointment** starts with the contact and their organization
  chosen, and what is opened here comes back here (`?contactTab=10001`). A contact keeps their appointments when they
  move to another organization, so the tab shows those with any. An appointment given to someone else, or to no one in
  particular, leaves the tab. An archived contact, or one of an archived organization, takes no new appointments, and
  those they have can still be changed.
- **`/contacts/{id}/edit`** — the contact's edit form: name, organization, job title, email, phone numbers and notes,
  saved as the next version, with the same answers as an organization's edit form (422, 409 with the saved values beside
  the edited ones, and a 204 with `HX-Location` after a save). The organization starts as a select of every active
  organization, which works without HTMX. As the page loads, HTMX swaps it (`hx-trigger="load"`) for the brand's
  relation field, whose **Change** opens a picker that filters the organizations as you type, ten at a time,
  and sorts them by any column; a refused
  save that HTMX sent draws the relation field straight away. An organization archived while the form was open is
  refused with 422, under its field. A contact has up to five telephone numbers, a row each in the form: **Add a phone
  number** and each row's **Remove** post the form to their own handlers (`?handler=AddPhoneNumber`), which save nothing
  and draw the field again, alone for HTMX and as the whole page without it, with the keyboard in the new row or in the
  row that took the removed one's place. Every row's field is named `Input.PhoneNumbers`, so the rows bind to one list,
  which the contact keeps in order as a JSON array in one column. Hadley Handout has two numbers. Enter in a field
  saves, here and on the create form: Enter presses a form's first submit button, which would be a row's **Remove** or
  **Add a phone number**, so each form starts with a hidden button that does what its save does. While a save runs,
  every submit button in the form is disabled, the hidden one too, so a second Enter sends nothing.
- **`/contacts/{id}/history`** — the contact's History tab, in the same timeline as an organization's. A roll-back saves
  an earlier version's values, the organization among them: rolling Ainsley Archetype back to version 2 moves them back
  to Fictional Freight. A version whose organization has since been archived or deleted can't be rolled back to, and
  its entry says why. Both kinds of record share `RecordPageModel`, which holds the identifier, the toast and the two
  answers an action gives, and the `_Timeline` partial.
- **`/organizations/{id}/edit`** — the edit form: name, industry and website. A save becomes the organization's next
  version, recorded in its history. A form that fails validation comes back with 422 and its messages: the whole page
  without HTMX, and with HTMX only the page's content, swapped in place, with the cursor on the first field to fix. A
  save that succeeds goes to the organization's page: a redirect without HTMX, and with HTMX a 204 with `HX-Location`,
  because `fetch` would follow a redirect itself and HTMX would swap the whole of the next page into the form. An
  archived organization can't be edited, so its page offers no Edit and its edit page says why.
- **`/calendar`** — the appointments with organizations, a month at a time, in whole weeks, so the days of the months
  beside it are shown too. The month, the filters and what the side panel shows are in the address
  (`?month=2027-01&kind=visit&owner=10001&organization=Fictional%20Freight`). **Previous month**, **Today** and **Next
  month** are links, and so are the kinds; the person is a select and the organization a combo box, in a GET form whose
  **Apply** shows only without HTMX. Both offer only those with appointments. The card declares `hx-boost:inherited`
  with itself as the target, so HTMX asks for the card alone, and the keyboard stays on the control used. A day shows
  three appointments, or two and a **+4 more** link that opens the whole day in the side panel. An appointment's line is
  a link to its own page, which works without script; its `hx-get` asks instead for the calendar with that appointment
  in the panel. Closing the panel puts the keyboard back on the line, or on its day's link when the month has no room
  for the line. One list of days draws both layouts: in a card narrower than 576px a container query makes the month a
  list by day, which leaves out the days with nothing on them. An appointment that names a record archived since is
  marked. A month is one query, however many appointments it has. **New appointment**, and the plus on each day, open the
  form for a new one, in a dialog with HTMX; it starts from the day and from what the calendar is narrowed to.
- **`/calendar/create`** and **`/calendar/{id}/edit`** — the form that adds an appointment and the one that edits it: a
  page of its own, or, for the same address asked for by HTMX, a dialog over the calendar or the appointment's page. The
  organization is a combo box, and choosing one loads its contacts; the day is a date field, whose calendar is submit
  buttons, so another month keeps what was typed. A refused save answers 422, or 409 when someone else saved first, with
  the fields alone, so the dialog stays open. A save goes back to the calendar as it was, filters and all, with a toast
  whose **Show it** leads to the appointment, since the calendar may not be showing it. An appointment at the time of
  another of its owner's is saved, and the toast warns of the other. A record archived since the appointment was made
  may stay on it, but cannot be chosen for another.
- **`/calendar/{id}/move`** — the same dialog or page with only a day and a start: the appointment keeps its length and
  everything else, and one that would then end after midnight is refused. The calendar stays on the month it was
  showing, and the toast names the new day and links to it.
- **`/calendar/{id}`** — one appointment: when it is, whom it is with, whose it is, and who made and last changed it,
  each a link to its own page. **Show on the calendar** opens it there, in its month, and **Edit** and
  **Move** open its forms. **Delete**, here and in the side panel, takes effect at once and goes to the calendar, where the
  toast's **Undo** brings the same appointment back; one that someone has changed since the page was shown is not deleted.
  An identifier that names no
  appointment gets the page saying so, with 404.
- **`/users`** — the people who use the application, in the side nav under Organizations: the same list as
  `/organizations`, filtered by name, username or email address, with Active, Archived and All, headers that sort by
  name, username, email, status or last change, key-based paging and Rows per page. Both lists read and write their
  query string through `ListQuery`, so their URLs take the same names. Each name links to the user's own page.
- **`/users/create`** — a new user, from **New user** on the list: the edit form's fields, rules and answers, saved at
  version 1 with a Created version, at the next identifier (10050 on a fresh start). It opens as a dialog over the list,
  and a save goes back there, as a new organization's does.
  A username or an email address another user has, archived users included, however it is capitalized, is refused
  with 422 under its own field.
- **`/users/{id}`** — one user: their name, status and version, who changed them last, their username and email
  address, read in one query that joins the Users table to itself for who created, last changed and archived them.
  **Archive** and **Restore** work as an organization's do, with Undo, except that nobody may archive themselves:
  Demo User's own page offers no Archive and says why, and the service refuses one sent anyway; it still offers
  **Edit**, since anyone may change their own values. Wherever a page names who created, changed or archived a
  record, the name links here, muted and marked Archived once that user is; a timeline entry names them as text,
  because its summary line is the button that opens it. An identifier that names no user gets the page saying so,
  with 404.

  **Delete permanently**, beside Restore on an archived user's page, is the one action that cannot be undone, so it
  asks first, in the brand's confirm dialog: a `<dialog>` the button opens with `commandfor`, needing no script, that
  holds its own form. The form posts to the tab's Delete handler with the version it shows, with HTMX or without it.
  A delete goes to the users list, by `HX-Location` or a redirect, and the list shows the toast it left in TempData,
  with no Undo; the user's history goes with them. Only an archived user can be deleted, and only one whom no version
  of any record names as who changed or archived it: Casey Mockup can be, but for Sam Sample the same button opens a
  dialog that says why not, with no way to force it. A delete from an out-of-date dialog is refused in a toast.
- **`/users/{id}/history`** — the user's History tab, in the same timeline. Rolling Pat Example back to version 1
  brings back the misspelled name and the old email address. A roll-back to a username or email address another user
  has taken since, however it is capitalized, is refused, and its toast names the one taken.
- **`/users/{id}/edit`** — the user's edit form: name, username and email address, saved as the next version, with
  the same answers as an organization's edit form (422, 409 with the saved values beside the edited ones, and a 204
  with `HX-Location` after a save). A username takes letters, digits, dots, hyphens and underscores. A username or an
  email address another user has, however it is capitalized, is refused with 422 under its own field. An archived user
  can't be edited, so their page offers no Edit and their edit page says why.
- **`/comparison`** — the comparison with an SPA, in the side nav and on the home page: a card for each of nine needs,
  such as validation or a sign-in that expires, with what an SPA usually does, what this application does, and links to
  the HTMX sections that show it. Three more cards give the requests and bytes this application sends, say when an SPA
  is the better choice, and say what this approach costs. The figures were measured on 2026-12-31 and nothing keeps them
  current. To measure them again, publish a Release build, run it, and read each step in the Network panel of Edge's
  developer tools, from an empty cache, then again with script turned off; KB is 1,000 bytes, headers included. The
  save is on an organization's edit page: empty its name, wait a second, and press Save. The
  links to a section say `hx-boost="false"`, by inheritance from the row that holds them, so the browser loads the page
  itself and starts the keyboard at the section, where HTMX would put it on the page's heading.
- **`/components`** — the Components section, in the side nav: a card for each component, in alphabetical order,
  leading to a page that shows the component on its own, apart from the records, with HTMX and without it. The cards
  and the megamenu's sample read one list, `MegamenuGroups.cs`. Each card is headed by a small drawing of its component,
  drawn for this application. The drawings are symbols in one file, `wwwroot/illustrations.svg`, each under its
  component's folder name, so the browser asks for them once and keeps them. They are painted with the brand's tokens
  alone, which they read from the page, so they follow the theme with no second set for dark mode, and in forced colors
  the page gives those tokens the system's own colors. A component added to the list needs its drawing, which an
  integration test holds to the file.
- **`/components/button`** — every look of the button (secondary, primary, ghost, danger, icon, and the ghost and
  icon looks for an inverse surface such as a toast), the quieter designs of primary (soft) and danger (soft and
  outline), three sizes, an icon before or after the label, full width, a group of buttons joined edge to edge, and the
  states (disabled, a link with nowhere to go, busy, and a link drawn as a button). One table lists the options, and
  each has an example with its code, as on the alert's page. Its folder, `Pages/Components/Button/`, also holds
  `ButtonTagHelper.cs`, which draws every button in the application, and `ButtonGroupTagHelper.cs`. Its HTMX
  section ends with three invented articles, shared by everyone, each with **Publish** or **Unpublish** for a user the
  Publishing policy lets publish, which the page asks as it draws the list and the handler asks again. **Withdraw the
  permission** at `/components/publishing-permission`, in another tab, and the next Publish answers 403 with the list
  drawn without its buttons, the keyboard on its heading and a toast that says why: the list alone with HTMX, the whole
  page without it. An action that runs without HTMX is redirected back to the articles, with its toast.
- **`/components/icon`** — every icon in the sprite, by the groups `wwwroot/icons.svg` puts them in, with its name;
  each size (20px, 16px with `size="sm"`, 18px in a button, 40px in an empty state); the logo, which the app shell
  draws in its own colors; and how to add an icon. Its folder, `Pages/Components/Icon/`, also holds
  `IconTagHelper.cs`, which draws every icon in the application, and `IconGroups.cs`, the list the page draws, which
  an integration test holds to the sprite.
- **`/components/chip`** — the chip, a label for a state or a kind, in six tones (neutral, success, info, warning,
  danger and brand), three designs (soft, outline and solid) and three sizes, with its dot, with an icon in the dot's
  place, or with neither. One table lists the options, and each has an example with its code, as on the alert's page.
  The removable example is a row of filters, each a chip whose x is a link to the page without that filter
  (`?lead=any`): HTMX swaps the row alone, puts the address in the history and the keyboard on the next x, and without
  HTMX the link loads the page at the row (`#filters`). Its folder, `Pages/Components/Chip/`, also holds
  `ChipTagHelper.cs`, which draws every chip in the application.
- **`/components/card`** — the card's options, each an example: a header with an action, a footer, a picture above and
  one beside, tabs in the header, three dense cards, and a card in each tone, soft and outline. A tone sets the card's
  own `--border`, so every line inside it takes the color. The tabs keep the current one in the query string
  (`?tab=items`), and HTMX replaces the order's card alone. The pictures here and on other pages, `wwwroot/images/`,
  were drawn for this application. Its folder, `Pages/Components/Card/`, also holds `CardTagHelper.cs`, which draws
  every card in the application. Its HTMX section is followed by two cards on one board of notes shared by everyone who
  opens the page, which keeps the newest ten. With HTMX the note's card answers with itself, empty again, and
  `HX-Trigger: notes-changed`; the notes' card, which listens with `hx-trigger="notes-changed from:document"`, asks for
  itself again at the page's own address and moves no keyboard. The note's card knows nothing of the notes' card. A
  refused note raises nothing. Without HTMX the note's card posts, and the redirect back draws the page at that card
  (`#note-card`), with the notes as they are then.
- **`/components/dialog`** — the dialog: one holding a short form; one of each other size, small, large and extra
  large, the last two of which fill a phone's window; a confirm dialog in each of its tones, danger for a permanent
  delete, warning for an action that is not allowed and info for one that removes nothing; one that Escape does not
  close, since it needs an answer (`closedby="none"`); and a preview with a diff. Each button opens its dialog with
  `commandfor`, with no script, and each of those dialogs' forms says `method="dialog"`, so nothing is sent. Its
  folder, `Pages/Components/Dialog/`, also holds `DialogTagHelper.cs`, which draws every dialog in the application.
  Its HTMX section ends with three invented files on one list shared by everyone, each with a **Delete** that asks
  first. Delete is a link to the file's page at `/components/dialog/delete/{file}`, which asks the same question and
  posts to the same handler, so it works on any browser, with script or without it. A `<template>` beside it holds the
  button that opens the file's `<dialog>`, and `app.js` puts that button in the link's place when the browser has
  invoker commands. The dialog's form deletes with HTMX and leaves the keyboard on the next row's Delete; the page's
  form is redirected back to the files (`#files`) with its toast. **Put them all back** starts again.
- **`/components/alert`** — the alert, a banner about a state that lasts, in three designs (soft, outline and solid)
  and five tones (neutral, info, success, warning and danger). One table lists its options, and each has an example
  under a heading and a sentence: without an icon, with a title, with a list, with actions, in a narrow space, and
  dismissible. An example switches between **Preview** and **Code**, two radio buttons that need no script, and
  **Copy** copies the code. Each is a view of its own, such as `_SolidExample.cshtml`, which `_Example.cshtml` draws
  and whose text, embedded in the assembly, `ExampleSource.cs` reads, so the code shown is the code that ran.
  **Dismiss** is a form: a cookie keeps the choice, HTMX swaps the alert alone and moves the keyboard to **Show it
  again**, and without HTMX the browser is redirected back to the example (`#announcement`). Its folder,
  `Pages/Components/Alert/`, also holds `AlertTagHelper.cs`, which draws every alert in the application. Its HTMX
  section ends with an alert that says how many of sixteen invented notices are new, on one board shared by everyone,
  over the notices. Each new notice marks itself seen as it scrolls into view (`hx-trigger="revealed"`), which answers
  204; its New chip and the alert's count stay until they are drawn again. That request has no form around it, so the
  list sends the antiforgery token in the `RequestVerificationToken` header through `hx-headers:inherited`. The alert's
  **Mark all as seen** and **Mark all as new** are forms, which draw the alert and the notices together with HTMX, and
  redirect back to them (`#notices`) without it, when nothing marks itself.
- **`/components/grid`** — the grid's options, each an example: one that sorts by every column, with a chip,
  an archived row, a column of numbers and a menu on each row; a selection column, whose checked rows are tinted with
  no script; a read-only grid with a totals row; dense, striped and roomy rows; a report whose header and first column
  stay in place as it scrolls, by the keyboard too; and suppliers whose columns are chosen in a menu and exported. The
  first sorts as a record list does, its sort in the query string, and HTMX replaces its card alone. The columns are in
  the query string as well: HTMX takes the table and the Export link out of the same answer (`hx-select-oob`), and the
  menu stays open. **Export CSV** is a plain link to a page handler, whose file `CsvFile.cs` writes: UTF-8 with a byte
  order mark, and any value that starts as a formula made harmless. The folder, `Pages/Components/Grid/`, also holds
  `GridTagHelper.cs`, which draws every grid in the application, and the samples it shows. Its Options table, like each
  component page's table of parts, states, tones, looks, sizes or options, is a stacking grid, `grid="stack"`: on a
  card narrower than 576px each row stacks, its sentence under its
  name, rather than squeezing the sentence into a column a word wide. Its HTMX section ends with a grid of four invented
  items and how many of each are on hand, on one shelf shared by everyone, each row saving its own count from 0 to 999.
  A form can't hold a table row's cells, so each row's form sits in its last cell around **Save**, and the count's field
  names it with the `form` attribute; the browser and HTMX both post the field with that form, antiforgery token
  included. With HTMX the answer is the row alone and a toast, and what is typed in the other rows stays. Without it, a
  redirect back draws the page at that grid (`#stock`), with the toast and the first grid sorted as it was. A refused
  count answers 422 with only its row marked.
- **`/components/menu`** — the menu: an invented contact's actions under a header, two of them pressed by a key while
  the menu is open (`app.js`, from `aria-keyshortcuts`); links in groups with titles; checkboxes and radio buttons
  that choose a table's columns and order; a split button; and a list long enough to scroll. Each menu is a popover,
  which its button opens with `popovertarget` and Escape or a click outside closes, with no script. An action posts,
  and the answer replaces the button and its menu and names the action in a toast; nothing is changed. The choices are
  a GET form whose answer HTMX takes the table from, so the menu stays open; without HTMX it has an Apply button. Its
  folder, `Pages/Components/Menu/`, also holds `MenuTagHelper.cs`, which draws every menu in the application.
- **`/components/popover`** — the popover: a small panel beside its button, opened and placed by the browser with no
  script, on any of four sides and below its button on a phone. A supplier's details are fetched the first time theirs
  opens (`hx-trigger="toggle once"`), in place of a link to the supplier's page, which is there without HTMX. A filter
  in the second is a GET form whose answer HTMX takes the list from, so the popover stays open; without HTMX it has an
  Apply button. Its folder, `Pages/Components/Popover/`, also holds `PopoverTagHelper.cs`, which draws every popover
  in the application.
- **`/components/segmented`** — the segmented control and its options, with icons and with counts: a status filter at
  the right end of a list's toolbar, over six invented projects, whose segments (Active, Archived and All, each with its
  count) show the active ones, the archived ones or all of them. The view is in the query string under the record lists'
  key, and HTMX replaces the list's card alone, keeping the keyboard on the segment pressed by its id; without HTMX each
  segment loads the page. Its folder, `Pages/Components/Segmented/`, also holds `SegmentedTagHelper.cs`, which draws
  every segmented control in the application, and the projects it shows, `SegmentedSamples.cs`.
- **`/components/tabs`** — the tabs and their options: an invented contact, Pat Example, with Details, History and
  Notes, the last two each with a count of its entries. Each tab shows one section, at an address of its own in the
  query string, and HTMX replaces the record's card alone, keeping the keyboard on the tab pressed by its id; without
  HTMX each tab loads the page. The options are examples: icons, a tab that cannot be opened yet, and a column of tabs,
  a row again where there is no room, whose section HTMX takes out of the whole page with `hx-select`. Its folder,
  `Pages/Components/Tabs/`, also holds `TabsTagHelper.cs`, which draws every set of tabs in the application, and the
  entries it shows, `TabsSamples.cs`.
- **`/components/pager`** — the pager and its parts: the foot of a list of 128 invented orders, with how many rows
  show and of how many, Previous and Next, and Rows per page. It pages by key, as the record lists do, with the cursor
  and the page size in the query string under their keys, and Previous, Next and Rows per page take the page's main
  content, the keyboard going to its heading; without HTMX they are a link and a GET form. Its folder,
  `Pages/Components/Pager/`, also holds `PagerTagHelper.cs`, which draws every pager in the application, and the
  orders it shows, `PagerSamples.cs`, which also reads a page of them. Its HTMX section ends with the same orders in a
  list that grows instead: ten at first, and **Load more** for the next ten, up to a hundred. The address says how
  many rows show, `?shown=20`, beside the paged list's cursor and size, and each sample's links keep the other's
  place. Without HTMX, Load more is a link to that address, at the first new row (`#more-11`). With HTMX it asks for
  the ten after the last row, by key (`&last=10010`), adds them to the table (`hx-swap="beforeend"`), draws both
  pagers again in the same answer through `<hx-partial>` elements, so that the paged list's links carry the new count,
  names the new address in `HX-Replace-Url`, and puts the keyboard on the first new row; `hx-sync="this:drop"` drops a
  second press while the first is on its way. Two examples show its other forms: page numbers (`?at=5`), seven places
  at most, chosen by `PagerNumbers.cs`, whose card HTMX replaces alone, keeping the keyboard on the control pressed; and
  a compact pager on one line, for a small card.
- **`/components/breadcrumbs`** — the breadcrumbs and their options: a table gives the trail each kind of page in the
  application draws, from a list to a contact's edit form. The "/" between items has empty alternative text, so a screen
  reader does not read it. The examples are a trail, one that starts with a home icon, and a long one, whose middle
  folds into a menu; each names its landmark as a sample, since a page has one Breadcrumb. Its folder,
  `Pages/Components/Breadcrumbs/`, also holds `BreadcrumbsTagHelper.cs`, which draws every trail in the application.
- **`/components/page-header`** — the page header and its parts: the page's own header, with its trail, its title
  and a muted line, and a sample of the header a record's page draws, an invented contact with its status chip, its
  version badge, and Archive and Edit, whose buttons do nothing. The sample sits in a card, so its heading is an `h2`
  and it has no trail, which keeps the page's one `h1` and one trail. Its folder, `Pages/Components/PageHeader/`,
  also holds `PageHeaderTagHelper.cs`, which draws every page's header in the application.
- **`/components/combo-box`** — the combo box: an invented venue found by its name or its town. The input asks for its
  own suggestions as the typing pauses (`hx-trigger="input changed delay:200ms, suggest"`), and the server searches
  and draws them; `wwwroot/js/form-fields.js` opens them, moves through them with the arrow keys and fills in the one
  chosen, the focus staying in the input. The text is what counts: a name two venues share is answered with both as
  buttons, so the form works as a plain text input without HTMX or script. Its folder, `Pages/Components/ComboBox/`,
  also holds `ComboBoxTagHelper.cs`, which draws every combo box in the application, and `ComboSearch.cs`, the search.
- **`/components/multi-select`** — the multi-select: invented people chosen in a combo box, each becoming a tag with a
  Remove. The people chosen are hidden inputs in the form, which each press sends, so the server alone keeps the list;
  `hx-include` sends them with each question too, so that the suggestions leave them out. The address holds them
  (`HX-Replace-Url`), and a status line says what each press did. Without HTMX an Add button adds what was typed. Its
  folder, `Pages/Components/MultiSelect/`, also holds `MultiSelectTagHelper.cs`, which draws every multi-select in the
  application.
- **`/components/filter-box`** — the filter box and its parts: a list of twelve invented projects that narrows as you
  type, by a project's name or by who leads it, 300ms after the last key or at once on Enter. The filter is in the query string under the
  record lists' key, and HTMX replaces the list's card alone, keeping the keyboard and the caret in the box by its id; a
  filter that matches nothing says so, with Clear filter, which puts the keyboard back in the box. Without HTMX, Enter
  or Apply sends the form. Its folder, `Pages/Components/FilterBox/`, also holds `FilterBoxTagHelper.cs`, which draws
  every filter box in the application, and the projects it shows, `FilterBoxSamples.cs`.
- **`/components/busy-bar`** — the busy bar and what runs it: a card whose Ask again the server answers only after two
  seconds, on purpose, so the line along the card's toolbar has time to cross it while HTMX marks the card
  `htmx-request`, and `htmx-requests.js` marks it `aria-busy="true"` for as long, so that assistive technology is told
  it is busy too. HTMX replaces the card alone and keeps the address, Ask again pressed again replaces the request still
  running, and the keyboard stays on it by its id. Without HTMX the link loads the page once the answer is ready. Its
  folder, `Pages/Components/BusyBar/`, also holds `BusyBarTagHelper.cs`, which draws every busy bar in the application.
- **`/components/spinner`** — the spinner: a ring that turns while something small is waited for, in three sizes. **Check
  the server** is a link the server answers only after two seconds, on purpose; while it waits, `hx-indicator` has HTMX
  mark the line the answer lands in, which shows the spinner in place of the last answer. The answer is the whole page,
  and `hx-select` takes that line out of it, so without HTMX the link loads the same page. Its folder,
  `Pages/Components/Spinner/`, also holds `SpinnerTagHelper.cs`; a busy button draws its own spinner.
- **`/components/empty-state`** — the empty state and its parts: one of each kind the application has, a list with
  nothing in it yet, a filter that matches nothing, with Clear filter, and an address that names nothing, with Back
  to orders, each in a card, so its heading is an `h3` under the card's. The two actions lead to the Filter box and
  Pager pages, whose lists are not empty, and the missing order is one past the Pager's last. Its folder,
  `Pages/Components/EmptyState/`, also holds `EmptyStateTagHelper.cs`, which draws every empty state in the
  application.
- **`/components/toolbar`** — the toolbar and what it holds: a list of eight invented projects under a filter box at the
  left and a status filter at the right end, both in the query string under the record lists' keys. Each keeps the
  other's choice: the box sends its form, which holds the view, and each segment's link holds the filter, whose matches
  it counts. HTMX replaces the list's card alone; a filter that matches nothing in the view says so, with a Clear filter
  that keeps the view and puts the keyboard back in the box. On a narrow window the status filter wraps under the box.
  Its folder, `Pages/Components/Toolbar/`, also holds `ToolbarTagHelper.cs`, which draws every toolbar in the
  application, and the projects it shows, `ToolbarSamples.cs`. Its optional actions, such as Columns and Export, are on
  the Grid page.
- **`/components/hero`** — the hero and its parts: the page's one hero, which opens a landing page for the invented
  projects, with the home page's illustration, whose alternative text is empty since it only decorates, and two
  actions, Projects and Archived projects, which lead to the Toolbar page's views. On a card narrower than 576px the
  illustration shrinks and moves above the text. Its folder, `Pages/Components/Hero/`, also holds
  `HeroTagHelper.cs`, which draws every hero in the application, the home page's too.
- **`/components/version`** — the version badge and its two looks: an invented record's five versions, newest first,
  each badge's look chosen as the page is drawn, as a record's history chooses it, so that the current version is
  filled, and three numbers of different lengths. A view that chooses writes `current` or an empty value, since a
  null one would leave the badge undrawn. Its folder, `Pages/Components/Version/`, also holds `VersionTagHelper.cs`,
  which draws every version badge in the application.
- **`/components/related`** — the related-record link and its looks: links to invented people in a record's fields,
  one of them archived, muted and followed by its chip, and in a sentence, where it is underlined only under the
  pointer. The people have no records of their own, so Pat Example's link leads to their sample record on the Tabs
  page, and the others to the projects they lead, the Filter box sample filtered by their name. Its folder,
  `Pages/Components/Related/`, also holds `RelatedTagHelper.cs`, which draws every related-record link in the
  application.
- **`/components/relation`** — the relation field and its looks: an invented project's lead, chosen from five
  invented people in a picker, a dialog that lists them as radios, sorted by name. The lead is in the query string,
  so each choice has its own address: with HTMX, Choose replaces the sample's card alone, which closes the picker,
  pushes the address and puts the keyboard back on Change; without HTMX the browser sends the picker's form and loads
  the page. A sixth person is archived, so the picker leaves them out, and only the address names them, muted and
  followed by their chip. Its folder, `Pages/Components/Relation/`, also holds `RelationTagHelper.cs`, which draws
  every relation field's box in the application, the contact form's too, and the people it lists,
  `RelationSamples.cs`.
- **`/components/field`** — the field and its states: a form that starts an invented project, checks it and keeps
  nothing. Name, Kind and Starts are required, each saying so to a screen reader with `aria-required`, the red asterisk
  after its label for sight alone; Code and Ends have hints, Owner is read-only and Status disabled. A refused form
  comes back with 422, each invalid control marked and naming its message, and the keyboard on the first: the form's
  card alone with HTMX, the whole page without it. An end before the start belongs to neither day, so it goes in the
  summary at the top, which takes the keyboard when no control is invalid. The name is checked as it is typed: Atlas,
  one of the Filter box sample's projects, is taken. A form that passes comes back empty with a toast, or, without HTMX,
  redirects back to the page, which shows it. Its folder, `Pages/Components/Field/`, also holds `FieldTagHelper.cs`,
  which draws every field in the application, and the two tag helpers that tie each invalid control to its message,
  `InvalidControlTagHelper.cs` and `ValidationMessageIdTagHelper.cs`, and the one that has a required control say so,
  `RequiredControlTagHelper.cs`. `ControlSizeTagHelper.cs` gives a control a small or a large size. An example shows a
  select whose options are in groups.
- **`/components/input-group`** — the input group: an input joined to words, an icon, a select or a button, in three
  sizes. **Check** says whether an invented site's address is free: a GET form, so the address holds the name, whose
  field HTMX takes out of the whole page with `hx-select` and morphs in place, so the keyboard stays in the input.
  Without HTMX the page loads with the answer. Its folder, `Pages/Components/InputGroup/`, also holds
  `InputGroupTagHelper.cs`, which draws every input group in the application.
- **`/components/radio-group`** — the radio group: one value from a few, stacked with a hint each or in a row. Choosing
  how an invented order is delivered sends the GET form (`hx-trigger="change, submit"`), and HTMX takes the new total
  out of the answer and leaves the rest, so the arrow keys go on working. Without HTMX an Apply button, shown only
  then, sends the form. Its folder, `Pages/Components/RadioGroup/`, also holds `RadioGroupTagHelper.cs`, which draws
  every radio group in the application.
- **`/components/option-cards`** — option cards: answers worth comparing, a card for each around its radio button or its
  checkbox, all of it the click target. It has no HTMX of its own. Its folder, `Pages/Components/OptionCards/`, also
  holds `OptionCardsTagHelper.cs`, which draws every option card in the application.
- **`/components/number-field`** — the number field: a small number between a minus and a plus button, with its limits
  and its step. The server prices an invented workshop's seats at each change: the buttons, in
  `wwwroot/js/form-fields.js`, step the browser's own input and raise its `change`, which sends the GET form, and
  HTMX morphs it in place, so the keyboard stays where it was. A number typed outside the limits is refused with 422.
  Without script the browser's own arrows are there instead, and an Apply button sends the form. Its folder,
  `Pages/Components/NumberField/`, also holds `NumberFieldTagHelper.cs`, which draws every number field in the
  application.
- **`/components/password-field`** — the password field: a button that shows what was typed, and a new password's
  strength, with the rules it meets and those it does not, which the server works out as it is typed. The check is a
  post, so a password is in no address, and no answer holds one. A refused form is morphed and keeps the password; one
  that passes answers with `HX-Reswap: outerHTML`, which empties it. No password is kept. Without HTMX the strength is
  checked when the form is sent. Its folder, `Pages/Components/PasswordField/`, also holds
  `PasswordFieldTagHelper.cs`, which draws every password field in the application, and `PasswordChecks.cs`, the rules.
- **`/components/date-field`** — the date field: an invented visit's day, and time off as a range of days, typed or
  chosen from the calendar that the field's button opens. Each day and each month in the calendar is a submit button of
  the field's own GET form, so what was typed goes with it. A morph keeps the calendar open while the month changes;
  once the last day is chosen, `HX-Reswap: outerHTML` replaces the form, so the calendar closes and the keyboard is
  back on the button. Without HTMX each press loads the page. Its folder, `Pages/Components/DateField/`, also holds
  `DateFieldTagHelper.cs`, which draws every date field in the application.
- **`/components/drop-zone`** — the drop zone: several files dropped or chosen together, each listed with its picture
  or an icon, its size and a Remove button. `wwwroot/js/form-fields.js` draws the list by copying a row the server drew
  in a `<template>`, and keeps the browser's own file input holding what the list shows, so the form sends just that.
  The server checks the number, size and kind of the files and keeps none. A refused form is morphed, so the input keeps
  its files. Without script the browser's own input shows in the area. Its folder, `Pages/Components/DropZone/`, also
  holds `DropZoneTagHelper.cs`, which draws every drop zone in the application.
- **`/components/form-actions`** — the form action bar: a long form that edits an invented project, Atlas, and
  ends with the bar, which sticks above the bottom of the window until the form's end comes into view, except
  in a window narrower than 768px, where it wraps and would cover too much of the window. Duplicate and
  Archive, at its left, act on the whole record, so they belong to an empty form of their own by their `form`
  attribute, and Enter in a field presses Save changes. Each button keeps nothing and says so in a toast: with
  HTMX the form comes back as it was and the keyboard goes back to the button; without HTMX the browser is
  redirected back to the page, which shows the toast. Its folder, `Pages/Components/FormActions/`, also holds
  `FormActionsTagHelper.cs`, which draws every form's bar in the application.
- **`/components/tree`** — the tree view: the component pages by section with the current one marked, folders that ask
  for what is in them the first time they open, and folders and files with checkboxes. Each branch is a `<details>`,
  so the browser opens it. One that loads says `hx-trigger="toggle once"`, and holds a link to the page with that
  folder open (`?open=10001`) until the answer takes its place, which is the way in without HTMX. `form-fields.js`
  keeps a folder's checkbox in step with those in it. Its folder, `Pages/Components/Tree/`, also holds
  `TreeTagHelper.cs`, which draws every tree in the application.
- **`/components/reorder`** — the reorder list: the steps of an invented day, put in order by dragging a row by its
  handle or with its Move up and Move down buttons. Each row holds its id in a hidden input, so the form posts the
  order the rows stand in, and one handler answers a drag and a button with the list and a toast. The script moves the
  rows, and puts them back on Escape or when the request fails. The order is in the address, by a redirect without
  HTMX. Its folder, `Pages/Components/Reorder/`, also holds `ReorderTagHelper.cs`, which draws every reorder list in
  the application.
- **`/components/fields`** — the fields: an invented person's details, as a record's Details card draws them, with each
  kind of value the brand names: an email and a web address as links, two phone numbers under one label, a manager as a
  related-record link, a job title never set, which reads "Not set", an identifier in monospace, and notes that span the
  row. The pairs fill as many columns at least 260px wide as fit, three in a 1280px window and one in a 320px window.
  Its folder, `Pages/Components/Fields/`, also holds `FieldsTagHelper.cs`, which draws every record's fields in the
  application, and every form's columns.
- **`/components/field-rows`** — the rows: an invented person's telephone numbers, a row for each, which **Add a phone
  number** and each row's **Remove** post to handlers of their own, which keep nothing and draw the rows again: the
  field alone with HTMX, the page without it. The new row, or the row in the removed one's place, takes the keyboard;
  Add goes at five rows, and Remove shows beside two or more. **Save** checks the numbers by the contact form's own rule
  and keeps nothing: a wrong number answers 422 with the field's message and only that row marked, and a Save that
  passes says in a toast how many numbers it would keep, the form as kept and the keyboard on Save with HTMX, or,
  without HTMX, after a redirect back to the page. Enter in a row presses Save, not a row's Remove, since the form
  starts with a hidden button that does what Save does, and Enter presses a form's first submit button. Its HTMX
  section ends with an order of up to five lines, each a product and a quantity of 1 to 99, which says what it received
  in a toast and keeps nothing. A line holds two fields, so they post with its position in their names,
  `Order.Lines[1].Quantity`; **Add a line** and each line's **Remove** clear ModelState and draw the lines again,
  numbered afresh, since model binding stops at the first position missing. A refused order answers 422 with each wrong
  field marked and its message under the lines, with its line's number. Without HTMX an order received redirects back
  to the page at the order (`#order`). The order binds as a parameter of its own handlers, so that Save does not check
  it. Its folder, `Pages/Components/FieldRows/`, also holds `FieldRowsTagHelper.cs`, which draws every field of rows in
  the application, the contact form's too.
- **`/components/list`** — the list's options, each an example: the Grid page's invented people, each led by an icon
  with a second line, a status chip and an Email link; three notes, newest first, in an `ol` with neither; people
  chosen by a checkbox, whose label is the row's title; settings with a switch in each row, saved as they turn; and
  suppliers beside the details of the current one, at an address of its own (`?supplier=10003`). The two forms work
  with script off and keep nothing. Its HTMX section says a list needs no HTMX of its own, and ends with one that grows as it scrolls: the active organizations
  by name, ten at first and the next ten as the list's end comes into view, up to a hundred. An empty element after
  the last item asks for them (`hx-trigger="revealed"`), sharing the list's queue with Load more, in the pager at the
  list's head (`hx-sync="#more-rows:drop"`); each answer draws the pager and that element again through
  `<hx-partial>` elements, so that a Load more pressed first leaves no request behind to add the same ten twice, and
  names the new address, `?shown=20`, in `HX-Replace-Url`. A load the user did not ask for, marked `&scrolled=True`,
  moves no keyboard and writes what came into a status line that a screen reader says; a pressed Load more puts the
  keyboard on the first new item. Without HTMX, Load more is a link to the address that shows ten more. Its folder, `Pages/Components/ItemList/`, also holds `ListTagHelper.cs`, which draws every list in the application;
  the folder is not `List/`, since a namespace named `List` would hide `List<T>` from the rest of the Components
  namespace.
- **`/components/collapse`** — the collapse's options, each an example: an order's details as three collapses in a
  column, the middle one open; one with an icon before its title; two whose chevron is at the right end; and Read more,
  the rest of a text, whose summary says "Read less" once it is open and stays where it was. Each is a `details` whose
  `summary` is its title, which the browser opens and closes with no script, as its HTMX section says. Its folder,
  `Pages/Components/Collapse/`, also holds `CollapseTagHelper.cs`, which draws every collapse in the application.
- **`/components/accordion`** — the accordion: three questions about the page in one frame, the first open, each a
  collapse with the same `name`, so the browser closes the open one as another opens, with no script; then the same with
  an icon before each title, and with the chevrons at the right end. Its folder, `Pages/Components/Accordion/`, also
  holds `AccordionTagHelper.cs`, which frames the collapses and stands them together.
- **`/components/skeleton`** — the skeleton, its shapes and its ready-made layouts: this month's figures, which the
  server holds back for a second and a half on purpose, so the page arrives at once with three rows of gray shapes in
  their place. The shapes' element says `hx-get` with the Figures handler's address and `hx-trigger="load"`, so HTMX
  asks for the figures as soon as it sees the page and the answer, a partial, takes its place with
  `hx-swap="outerHTML"`; it says `aria-busy="true"` until then. Without HTMX the shapes hold a link to the same handler,
  which loads the whole page with the figures drawn. Three partial views, `_ListSkeleton`, `_CardSkeleton` and
  `_GridSkeleton`, draw a whole layout from a `SkeletonLayout`, each with the list, card or grid it stands for, so its
  rows and padding are the same. Its folder, `Pages/Components/Skeleton/`, also holds `SkeletonTagHelper.cs`, which
  draws every skeleton in the application, and `Styles/app.css` gains the shapes' fade, `animate-pulse`.
- **`/components/steps`** — the steps and their options, below a form that sets up a workspace in three steps: a name, a
  region and a review. Each step posts the whole form to the page, the earlier steps' values in hidden fields, and the
  server checks the steps so far and answers with the form's card at the next step, or at the step to fix with 422; HTMX
  swaps the card, so the steps move on with it, and the step's heading takes the keyboard. Back is a submit button of
  its own, and so is each finished step, which posts its number to go back to it, and a hidden default button first in
  the form makes Enter move on. Without HTMX each answer is the whole page, and the last step redirects back with a
  toast. The sample keeps nothing. The options are examples: the states, one with an error, a line of detail, links back
  to finished steps, and a column. Its folder, `Pages/Components/Steps/`, also holds `StepsTagHelper.cs`, which draws
  every set of steps in the application.
- **`/components/tooltip`** — the tooltip and its four sides: a toolbar of icon-only buttons, each named by its
  tooltip through `aria-labelledby`, and buttons whose tooltips describe them through `aria-describedby`. The
  stylesheet shows a tooltip while the pointer or the keyboard is on its control, and lets the pointer move onto it;
  `wwwroot/js/app.js` hides it on Escape without moving the keyboard. It uses no HTMX, and its HTMX section says so.
  Its folder, `Pages/Components/Tooltip/`, also holds `TooltipTagHelper.cs`, which draws every tooltip in the
  application.
- **`/components/stat`** — the stat and its parts: four invented figures for this week, month or year, each with its
  change from the period before in words. A segmented control chooses the period, which is in the query string,
  `?period=week` or `?period=year`; the card says `hx-boost:inherited`, so HTMX follows a segment's link, asks for the
  card alone and pushes the address, and Back restores it. Without HTMX each segment loads the page. The tiles go one,
  two or four to a row by the card's width, for which `Styles/app.css` gains Tailwind's `3xl` container size. Examples
  add an icon to each tile, a progress bar for a figure on its way to a total, and a link or a small button. Its folder,
  `Pages/Components/Stat/`, also holds `StatTagHelper.cs`, which draws every stat in the application.
- **`/components/rating`** — the rating: five radio buttons out of sight, each followed by a `star` icon as its label,
  which the stylesheet fills up to the one chosen, with no script of the page's own. The form says `hx-trigger="change,
  submit"`, so HTMX sends it as a star is chosen and swaps it in again with a toast, the keyboard staying on the star;
  with no star chosen it answers 422. Without HTMX an Apply button sends it, and the post redirects back with the score
  and the toast. **Clear rating**, a submit button with a name of its own, takes the score back and puts the keyboard on
  the first star. A score that cannot be changed is shown as one image named by the score, and an average to the nearest
  half star, with its figures and how many gave one. The sprite gains `star`. Its folder, `Pages/Components/Rating/`,
  also holds `RatingTagHelper.cs`, which draws every rating in the application.
- **`/components/range-slider`** — the range slider: the browser's own slider in the accent color, with its value beside
  its label and its scale under it, limiting a list of invented projects by the size of their teams. The slider says
  `hx-trigger="input changed delay:250ms"` and `hx-target="#projects"`, so HTMX asks for the list a moment after the
  thumb stops and swaps the list alone, never the slider under the pointer; an `hx-partial` updates the count in the
  live region above it, and the size goes in the address, so Back returns to the last one. The application's script
  keeps the value and `aria-valuetext` in step as the thumb moves. Without HTMX an Apply button sends the slider's form.
  Examples show a mark under every step, and a range from one value to another: two sliders over one track, which
  `form-fields.js` keeps in order, whose answer is taken from the whole page with `hx-select`. Its folder,
  `Pages/Components/RangeSlider/`, also holds `RangeTagHelper.cs`, which draws every range slider in the application.
- **`/components/divider`** — the divider's kinds, each an example: an `hr` across a card, a word such as "or" centered
  on a line, a date at the start of one, an `hr` between the items of a row that says `aria-orientation="vertical"`, and
  a vertical line with a word in the middle. Every line is a border, so forced colors draw it. It needs no HTMX, and its
  page says so. Its folder, `Pages/Components/Divider/`, also holds `DividerTagHelper.cs`, which draws every divider in
  the application.
- **`/components/kbd`** — the kbd: the keys this application answers to and what each does, each a `kbd` drawn
  as a keycap, a combination such as Shift + Tab a `kbd` around the keys' own, as HTML nests them, and an arrow key
  shown as its arrow and named in words to a screen reader. It needs no HTMX, and its page says so. Its folder,
  `Pages/Components/Kbd/`, also holds `KbdTagHelper.cs`, which draws every key in the application.
- **`/components/indicator`** — the indicator and its options: a badge pinned to the corner of an inbox's icon, counting
  the invented notices shown. Each notice has a Hide link that adds it to `?hidden=` in the address; the card declares
  `hx-boost:inherited` with itself as the target, so HTMX asks for the card alone and the badge is redrawn with the list
  it counts. The answer marks the next Hide link `autofocus`, since the one pressed has gone, and Show all brings every
  notice back. The badge's figures are hidden from a screen reader, which hears "Inbox, 3 notices" in the heading.
  Examples show a dot for a state with no number, a word such as "New" on a card or a button, the four corners, a dot on
  the edge of a round avatar, and six tones. Its folder, `Pages/Components/Indicator/`, also holds
  `IndicatorTagHelper.cs`, which draws every indicator in the application.
- **`/components/status-dot`** — the status dot: a dot in one of five tones, beside the words that say what it means, in
  three sizes, and alone in a narrow column, where it is there or not and has a name. A screen reader skips a dot with
  words beside it. It has no HTMX of its own: the server draws the dot and its words together. Its folder,
  `Pages/Components/StatusDot/`, also holds `StatusDotTagHelper.cs`, which draws every status dot in the application.
- **`/components/countdown`** — the countdown: a hold on two seats at an invented workshop that ends a minute after
  Hold seats posts, the moment it ends in `?until=` in the address. The application's script counts the minutes and
  seconds down on the page's own clock and, at zero, raises `countdown-ended`; the card says
  `hx-trigger="countdown-ended"`, so HTMX asks the server for it again, and the server, by its own clock, answers
  with the hold ended and a toast, or with the time really left. The countdown is a timer, which a screen reader does
  not announce every second. Without HTMX the post redirects to the hold's address. Its folder,
  `Pages/Components/Countdown/`, also holds `CountdownTagHelper.cs`, which draws every countdown in the application.
- **`/components/radial-progress`** — the radial progress and its options: a checklist of invented tasks before a
  workshop, with a ring above it showing the share done. Each task's link marks it done or not done in `?done=` in the
  address; the card declares `hx-boost:inherited` with itself as the target, so HTMX asks for the card alone and the
  ring is redrawn with the list it measures, the server working out the percentage. The link pressed keeps its id, so
  HTMX puts the keyboard back on it. The ring is an SVG behind the figure, since the page's security policy allows no
  inline style, and the element is a progressbar that says "2 of 5 tasks done" in words. Examples show three sizes, a
  tone for what is finished, held up or stopped short, and small rings in a row. Its folder,
  `Pages/Components/RadialProgress/`, also holds `RadialProgressTagHelper.cs`, which draws every radial progress in the
  application.
- **`/components/swap`** — the swap: invented workshop sessions, each with a star button that says whether it is starred
  in `aria-pressed` and shows it by which of two icons it holds, an outline or a filled star. The button posts the state
  it turns its session to, kept on one list for everyone who opens the page, and the server answers with the button's
  form in that state; `hx-swap="outerMorph"` copies its attributes onto the form and button already in the page, so the
  keyboard stays on the button and its icons turn as `aria-pressed` changes. The session's number is sent as `session`,
  not `id`, which would hide the form's own id from the morph. An example swaps words, "Follow" and "Unfollow", which
  are the button's name and so take the place of `aria-pressed`. Without HTMX the post redirects to the page at the
  session. Its folder, `Pages/Components/Swap/`, also holds `SwapTagHelper.cs`, which draws every swap in the
  application.
- **`/components/stack`** — the stack: tips about this application read one at a time, the tip shown in a card on
  top of the edges of the next two, so that more are seen to be coming. Previous and Next go to `?tip=` in the
  address; the stack declares `hx-boost:inherited` with itself as the target, so HTMX asks for the stack alone and the
  edges are redrawn with the card, none under the last tip. The links keep their ids, so the keyboard stays on the one
  pressed; at the first or last tip, where it has gone, Next or Start again is marked `autofocus`. The edges are
  hidden from a screen reader, which hears "Tip 2 of 5" in the card's heading. Its folder, `Pages/Components/Stack/`,
  also holds `StackTagHelper.cs`, which draws every stack in the application.
- **`/components/chat-bubble`** — the chat bubble: a conversation with an invented help desk, your messages at the end
  of the line and its answers at the start, each headed by who wrote it, "You" for yours, in a thread that is a log, so
  that a screen reader reads what is added. The form posts the message with the number of the newest message the page
  shows, in `after`; HTMX gets back every message after that one, the help desk's answer among them, and adds them to
  the end of the thread with `hx-swap="beforeend"`, and the same answer draws the form again, empty and with its field
  focused, in an `<hx-partial>`. An empty message answers 422 with the form alone, so HTMX adds nothing. Without HTMX
  the post redirects to the page at the answer. Two examples show messages with their authors' avatars and a "Seen"
  footer, and one with a file to download, whose link says `hx-boost="false"`. Its folder,
  `Pages/Components/ChatBubble/`, also holds `ChatBubbleTagHelper.cs`, which draws every chat in the application.
- **`/components/otp`** — the one-time code field: a code that verifies an invented address, typed into one input
  drawn over a row of six boxes, so that a paste, the browser's `autocomplete="one-time-code"` and a screen reader all
  meet one field. The boxes and the digits are measured in `ch`, so each digit lands in its box. The application's
  script sends the form once the field holds six digits, since an HTMX trigger filter is compiled from its attribute
  and the security policy refuses it; Verify sends it too. The form posts with `hx-post` and replaces its card: a
  wrong code answers 422 with the field emptied and focused, and the right one with the card verified, its heading
  focused. Without HTMX the post answers with the page itself, since checking a code changes nothing. A field may take
  letters too, or draw its boxes in two halves, and a code pasted with a space between them loses it. Its folder,
  `Pages/Components/Otp/`, also holds `OtpTagHelper.cs`, which draws every one-time code field in the application.
- **`/components/theme-controller`** — the theme controller, which lives in every page's header: System, Light and Dark
  as three icon buttons, each saying in `aria-pressed` whether it is the choice. A press posts the mode to this page's
  handler, which keeps it in a cookie only the server reads, and the layout writes it on every page's `<html>` as
  `data-theme`, so each page is drawn in that mode from the first byte, with no flash of the other. With HTMX the
  control is answered alone and morphed into the header (`hx-swap="outerMorph"`), keeping the keyboard on the button,
  and `app.js` copies its `data-theme-choice` onto the root, since HTMX swaps elements and not the root's attributes.
  Without HTMX the post redirects to the page it was pressed on. An example draws the control as a menu, for a narrow
  header; each answer raises `theme-changed` (`HX-Trigger`), by which the example follows the header. Below 768px the
  product's name in the header is for screen readers alone, so that the control fits. Its folder,
  `Pages/Components/ThemeController/`, also holds `ThemeControllerTagHelper.cs`, the header's `_ThemeControl.cshtml` and
  `ThemeCookie.cs`.
- **`/components/calendar`** — the calendar: the day of an invented call back, chosen from a month laid out in
  weeks that start on the culture's first day, from today to the end of the eleventh month after this one. The month
  and the day are in the address (`?month=2027-01&day=2027-01-05`); the card declares `hx-boost:inherited` with itself
  as the target, so Previous month, Next month and each day ask for the card alone. The links keep their ids, so the
  keyboard stays on the one pressed; where Previous month or Next month has gone, at either end, the other is marked
  `autofocus`, read from `HX-Source`. Each day is named by its whole date, the chosen one says `aria-current="date"`,
  and `app.js` makes the days one stop for Tab, moved along by the arrow keys. In a date field the days are submit
  buttons, and those inside a range are marked as between its ends. Its folder,
  `Pages/Components/Calendar/`, also holds `CalendarTagHelper.cs`, which draws every calendar in the application, and
  `CalendarWeeks.cs`, which lays a month out.
- **`/components/event-calendar`** — the event calendar, which shows what happens on which day, where the calendar
  chooses one: a month of an invented village hall, the same days as a list in a narrow card, and a line in each tone.
  The month and the day opened are in the address (`?month=2026-12&day=2026-12-12`), and the card declares
  `hx-boost:inherited` with itself as the target, as the Calendar page's does. A day has three lines at most, and the
  third gives way to a link to the rest, whose lines stay in the page for the list. The days are one ordered list in
  both layouts, each with a list of its events, so a screen reader meets the same thing in either; the holder is a CSS
  container, so its own width decides, and no script measures anything. Its folder, `Pages/Components/EventCalendar/`,
  also holds `EventCalendarTagHelper.cs`, which draws every event calendar in the application, `EventCalendarMonth.cs`,
  which lays a month out, and `EventCalendarAddress.cs`, which reads a month and a day from an address.
- **`/components/footer`** — the footer: two examples: the foot a front page for this application would have, with the
  product and its links grouped under Records, Components and Project, each group a `nav` named by its heading. Its
  columns are at least 160px wide and as many to a row as fit, so they stack on a phone with no breakpoint. The other is
  one centered line, for a page such as a sign-in. It needs no HTMX of its own: its links are boosted with every other
  link on the page. The application's own pages have no footer, since the side nav holds every way on. Its folder,
  `Pages/Components/Footer/`, also holds `FooterTagHelper.cs`, which draws every footer in the application.
- **`/components/carousel`** — the carousel: a tour of this application, five slides shown one at a time, each a picture
  drawn from an icon over its caption. Previous and Next go round in a loop and a dot goes to each slide; the slide is
  in the address (`?slide=2`). The controls declare `hx-boost:inherited` with the carousel as the target and
  `hx-swap:inherited="outerMorph"`, so HTMX asks for the carousel alone and morphs it into the page: the link pressed
  keeps the keyboard, and the frame, a polite live region, stays to read the new slide out. The slide says it is a
  slide, named "2 of 5", and never moves by itself. Two examples show its other forms, with three pictures drawn for
  this application: thumbnails and a count, which work as the dots do (`?picture=2`), and a strip of pictures to swipe,
  a list that scrolls sideways with CSS scroll snap and takes the keyboard, with no script. Its folder,
  `Pages/Components/Carousel/`, also holds `CarouselTagHelper.cs`, which draws every carousel in the application, and
  `CarouselSlides.cs`, the tour.
- **`/components/code-sample`** — the code sample: the command that starts this application and what it prints, and the
  Carousel page's controls numbered with the `outerMorph` line marked, each in a frame under a head that says what the
  lines are. Each line keeps its spaces; lines too wide for the frame scroll inside it, and the frame takes the
  keyboard, named by the head. The prompts are hidden from a screen reader and cannot be selected. It needs no HTMX:
  Copy is `app.js`, which writes the lines to the clipboard without their prompts and says "Copied" in a status, and it
  is not on the page without script. A value to copy, such as a link to share, is a read-only field with Copy joined to
  it, which the same script answers. Its folder, `Pages/Components/CodeSample/`, also holds `CodeSampleTagHelper.cs`,
  which draws every code sample in the application, and `_CodeSample.cshtml`, which draws one for any page.
- **`/components/fab`** — the floating action button: a round button fixed at the window's bottom right of a page
  about an invented project, Atlas, whose speed dial holds Add a note, Log time and Ask for a review. The dial is a
  popover that the button opens with `popovertarget`, so the browser opens it, closes it on Escape or a click outside
  and gives the keyboard back to the button, with no script. The dial is a form that says `hx-post`, and each action
  is a submit button whose name and value HTMX sends with it; the action keeps nothing, and the answer is the button
  drawn again, closed and marked `autofocus`, with a toast in an `hx-partial`. Without HTMX the post redirects back
  to the page, which shows the toast with the keyboard on the button. The button is marked `data-bottom-bar`, so a
  toast rises above it. Its folder, `Pages/Components/Fab/`, also holds `FabTagHelper.cs`, which draws every
  floating action button in the application.
- **`/components/browser-frame`** — the browser frame: two views of this application, its home page and the
  Carousel page's second slide, each inside a frame with its address above it. Each address is the host the page was
  asked for and the view's own path, so it is the address that shows the view wherever the application runs, and
  each figure is named by it. On a narrow screen the address is cut short with an ellipsis and still read whole. It
  needs no HTMX. Its folder, `Pages/Components/BrowserFrame/`, also holds `BrowserFrameTagHelper.cs`, which draws
  every browser frame in the application.
- **`/components/window-frame`** — the window frame: this application seen from outside a browser, as the console
  that runs it and as its About box, each inside a frame under a title bar that names it. The console listens on the
  scheme and host the page was asked for, and the About box names the runtime the application runs on, so both say
  what is true wherever it runs. Each figure is named by its title, and the console's lines wrap rather than scroll
  on a narrow screen. It needs no HTMX. Its folder, `Pages/Components/WindowFrame/`, also holds
  `WindowFrameTagHelper.cs`, which draws every window frame in the application.
- **`/components/phone-frame`** — the phone frame: the first five active organizations of the list, on a screen
  inside a phone's body. They are read from the database with the query the list runs, so the screen arrives filled,
  and each is a link to its page. The figure is named by its caption, and the body narrows with its place, so a
  narrow window needs no sideways scroll. It needs no HTMX. Its folder, `Pages/Components/PhoneFrame/`, also holds
  `PhoneFrameTagHelper.cs`, which draws every phone frame in the application.
- **`/components/dock`** — the dock: this application's places, Home, Organizations and Users, in a bar along the
  bottom of a phone's screen, drawn in the phone frame. The place shown is in the address (`?place=users`). The dock
  declares `hx-boost:inherited` with the screen as the target and `outerMorph` as the swap, so a link asks for the
  screen alone, keeps the keyboard, and moves `aria-current` to itself, while the screen's live region reads the new
  place out; Back steps through the places seen. Without HTMX each link loads the page. Its folder,
  `Pages/Components/Dock/`, also holds `DockTagHelper.cs`, which draws every dock in the application.
- **`/components/mask`** — the mask: the application's illustration on a tile, cut to a hexagon, a diamond, a pentagon,
  a five-pointed star, a circle and a squircle, and three pictures that fill their shapes. Each shape is a CSS
  `clip-path` that the tag helper writes as a class, so it needs no script and no HTMX; an integration test reads the
  stylesheet the application serves to prove that Tailwind compiled every shape. Its folder, `Pages/Components/Mask/`,
  also holds `MaskTagHelper.cs`, which draws every mask in the application.
- **`/components/text-rotate`** — the text rotate: a heading whose four words take turns once, 1.5 seconds each,
  and a line whose two do. The motion is a CSS animation in the theme, which reads the number of words that the tag
  helper's classes count, so it needs no script and no HTMX. The words stop by 4.5 seconds, so nothing moves long
  enough to need a pause control; under reduced motion the last word shows from the start. The words are hidden from
  a screen reader, which reads a text alternative written beside them. Its folder, `Pages/Components/TextRotate/`,
  also holds `TextRotateTagHelper.cs`, which draws every text rotate in the application.
- **`/components/tilt-card`** — the tilt card, daisyUI's hover 3D card: three links to other component pages, each a
  card that leans away from the pointer. Nine empty zones lie over the card, and CSS's `:has()` finds the one under
  the pointer, which sets the angles the card turns by, so it needs no script and no HTMX. Only a pointer that can
  hover tilts a card; touch, the keyboard and reduced motion leave it flat, through a `tilt` variant in the theme.
  Its folder, `Pages/Components/TiltCard/`, also holds `TiltCardTagHelper.cs`, which draws every tilt card in the
  application.
- **`/components/hover-gallery`** — the hover gallery: the Carousel page's first four slides as pictures in one
  frame, the one shown chosen by the quarter the pointer is over, and the first when it is over none. CSS's `:has()`
  finds the zone under the pointer, so it needs no script and no HTMX. The gallery is one image named for all four
  slides, and since only a pointer shows the others, a link beside it leads to the tour, where every slide can be
  reached. Its folder, `Pages/Components/HoverGallery/`, also holds `HoverGalleryTagHelper.cs`, which draws every
  hover gallery in the application.
- **`/components/aura`** — the aura: a light around the border of the card to start with, among three links to other
  component pages, and around a button. The light is the holder's own background, a conic gradient from an angle that
  the stylesheet registers with `@property`, so that a CSS animation turns it smoothly; it turns only while the
  pointer is over it or the keyboard is in it, never under reduced motion, and the card says "Start here" in words
  too. It needs no script and no HTMX. Its folder, `Pages/Components/Aura/`, also holds `AuraTagHelper.cs`, which
  draws every aura in the application.
- **`/components/megamenu`** — the megamenu: a bar of the brand's five sections, each a button that opens a panel of
  links to its component pages, 86 in all, each with a line about it. A second bar ends with a search and a user menu.
  Each button opens the popover after it with `popovertarget`, so the browser keeps one panel open at a time and closes
  it on Escape or a click outside, and CSS anchor positioning places it under the bar, as wide as it. It needs no script
  and no HTMX: the server draws every panel with the page, so they are there without HTMX too. Its folder,
  `Pages/Components/Megamenu/`, also holds `MegamenuTagHelper.cs`, which draws every megamenu in the application, and
  `MegamenuGroups.cs`, the places it lists.
- **`/components/progress-bar`** — the progress bar: invented tasks held still at three points on their way, each a
  field whose label says how far it has got in words or figures, so the bar is never the only way to tell, and three no
  longer moving, in the tones for finished, held up and stopped short. The bar is
  a `<progress>`, which gives it the progressbar role, its value and its maximum. It has no HTMX of its own: what moves
  it is the task, as the HTMX section's pretend job shows, which takes ten seconds, a step a second, counted from when
  it started. **Start the job** goes to the job's own address, `?job=10001`: by a redirect to the job without HTMX, and
  with HTMX by the job alone and `HX-Push-Url`. While the job runs, it polls that address every second
  (`hx-trigger="every 1s"`) and shows the brand's busy bar and its steps done on the bar; the finished job is drawn
  without the trigger, which stops the polling, and comes with a toast. Without HTMX its **Check again** link loads the
  page at the job. Its folder, `Pages/Components/ProgressBar/`, also holds `ProgressBarTagHelper.cs`, which draws every
  progress bar in the application, the File input page's among them.
- **`/components/app-shell`** — the app shell: the frame around every page, which is the page's own sample, so it points
  at the parts around it rather than drawing a second frame. The header sticks to the top with the menu button, the
  product and, at its end, the theme controller and the avatar; the side nav is full in a wide window and an icon rail
  in a narrower one, and fills a narrow window when the menu button opens it, until Escape or a link closes it. Three
  examples show what a header may also hold: a search, which is a GET form to the organizations; the notices, a button
  that counts the new ones over a popover, where marking them seen morphs the header (`outerMorph`), so that the popover
  stays open; and a user menu, whose Sign out only says that the demo has no sign-in. In a window at least 1024px wide
  the menu button's choice lasts from page to page: the script keeps a rail in a cookie named `nav` for a year, and
  `NavCookie.cs`, beside the page, reads it as the layout draws the shell. Its one HTMX attribute is
  `hx-boost:inherited` on the body: the server draws the shell with every page, its current link marked, and HTMX swaps
  it in whole. Its folder, `Pages/Components/AppShell/`, also holds `AppShellTagHelper.cs`, which the layout draws the
  shell with. Its HTMX section ends with a clock, the server's time, which only a signed-in visitor may see, and which
  has a page of its own at `/components/app-shell/clock`. The visitor signs in at `/components/visitor-sign-in` for
  thirty seconds that do not slide, through a cookie scheme of its own beside the Demo sign-in. With no sign-in, or once
  it has expired, **Check the time** gets 204 and `HX-Redirect`, so that HTMX loads the sign-in page in the window
  rather than drawing it, shell and all, inside the clock, and the sign-in comes back to the App shell page, which
  `HX-Current-URL` named. Without HTMX the link loads the clock's page, and the browser is redirected to the sign-in and
  back there. Below the clock is the Visitors' room, which only a visitor signed in with a pass may enter, by a policy
  that names the visitor's cookie sign-in, and which has a page of its own at `/components/app-shell/room`. A visitor
  without a pass is refused before that page's handler runs: **Enter the room** gets 204 and `HX-Redirect`, so that HTMX
  loads `/components/visitor-access-denied` in the window, whose **Sign in again** comes back to the App shell page.
  Without HTMX the browser is redirected to the same page, and comes back to the room's own.
- **`/components/avatar`** — the avatar's options, each an example: initials beside a name, a picture, three sizes, and
  a group that ends in "+3". The signed-in user's is in every page's header, an image to a screen reader named "Signed
  in as" and the user's name; an avatar beside a written name is hidden from a screen reader, which would read the name
  twice. Grids and histories show names alone. It needs no script and no HTMX. Its folder, `Pages/Components/Avatar/`,
  also holds `AvatarTagHelper.cs`, which draws every avatar in the application. The people are invented and their
  pictures drawn for this application.
- **`/components/side-nav`** — the side nav: the application's pages drawn again full and as an icon rail, with what the
  layout's short nav has no need of: group labels, counts, and branches, each a `<details>` the browser opens and
  closes. In the rail, which has no room for a second level, a plain link takes a branch's place. The current section's
  link says `aria-current="page"`, which both a screen reader and the stylesheet read; in the rail the labels leave the
  screen but stay for a screen reader, and each link's title gives a tooltip. It has no HTMX of its own: its links are
  boosted, and the server draws the nav again with each page, its section marked. Its folder,
  `Pages/Components/SideNav/`, also holds `SideNavTagHelper.cs`, which the layout draws the nav with.
- **`/components/toast`** — the toast: an invented reminder, sent and withdrawn, each answered with a toast, the first
  with Undo. One answer updates two places: the card that replaces the reminder's, and an `<hx-partial>` that HTMX swaps
  into the layout's toast region, a polite status region in every page. Undo is a form that posts the withdrawal, so it
  works without script too, and the keyboard stays on the card's button throughout. Without HTMX each post redirects
  back, the reminder's state in the address, with the toast waiting in TempData. A button for each tone shows a toast
  with its icon: most toasts have none, and one that says something finished, was only partly done or failed has one,
  as when a request HTMX sent fails. Its folder,
  `Pages/Components/Toasts/`, named so that its namespace hides no page's `Toast` record, also holds
  `ToastTagHelper.cs`, which draws every toast in the application and the region they appear in.
- **`/components/switch`** — the switch: three invented notification settings in a fieldset, each a checkbox with the
  switch role, drawn as a track with a sliding knob, inside the label that is its click target. The form says
  `hx-trigger="change, submit"`, so turning a switch saves it, and the answer is the form again with a toast that says
  how many are on; the switch keeps the keyboard by its id. Without HTMX an Apply button, shown only then, sends the
  form. A switch is always answered, so its tag helper takes away the required mark ASP.NET gives a `bool`. Examples
  show a disabled switch, one with a hint and a list of settings. Its folder, `Pages/Components/Switch/`, also holds
  `SwitchTagHelper.cs`, which draws every switch in the application.
- **`/components/choices`** — choices: invented meeting rooms narrowed by what each has, chosen in a fieldset of
  checkboxes drawn as pills, each accented while checked and ringed by the focus rather than its box. The choices are a
  GET form, so the address holds them, one `has` value each; the form says `hx-trigger="change, submit"`, so checking
  a choice asks for the sample's card alone and pushes its address, and the choice keeps the keyboard by its id.
  Without HTMX an Apply button, shown only then, sends the form. Choices that need a hint are stacked instead. Its
  folder, `Pages/Components/Choices/`, also holds
  `ChoicesTagHelper.cs`, which draws every set of choices in the application.
- **`/components/timeline`** — the timeline: an invented depot's versions, newest first, in the shared `_Timeline`
  partial that every record's History tab draws. Each entry is a `<details>` that opens on what that version changed,
  and Roll back opens its dialog with `commandfor`, neither needing script. The dialog's form posts with HTMX and
  replaces the sample's card, the new version at the top, with a toast whose Undo rolls back again; without HTMX it
  redirects. The sample keeps nothing: each roll-back is a `back` value in the address, which HTMX pushes. An example
  shows the same component as an activity log: what invented people did, day by day, with an icon for each kind of
  event. **Show more** asks for the log alone with four more events, the first of which takes the keyboard; without HTMX
  it is a link to the page showing them (`?shown=8#event-5`). Its folder, `Pages/Components/Timelines/` (plural, so that
  its namespace does not hide the `Timeline` record), also holds `TimelineTagHelper.cs`, which draws every record's
  history.
- **`/components/diff`** — the diff: what changed between two versions of an invented contact, only the fields that
  differ, the old value struck through and the new one beside it, in the shared `_Diff` partial that every record's
  history and roll-back dialog draw. The two versions are a GET form of two selects, so the address holds them,
  `from` and `to`; the form says `hx-trigger="change, submit"`, so choosing a version asks for the sample's card alone
  and pushes its address, and the select keeps the keyboard by its id. Without HTMX an Apply button, shown only then,
  sends the form. Its folder, `Pages/Components/Diffs/` (plural, so that its namespace does not hide the `Diff`
  record), also holds `DiffTagHelper.cs`, which draws every diff in the application.
- **`/components/side-panel`** — the side panel: invented suppliers in a grid, any one shown in a panel that covers
  the window's right edge, not modal, so the grid stays usable beside it, its row marked `aria-selected`. The server
  draws the panel as an open `<dialog>` whenever the address says `selected`, so no script has to show it. A
  supplier's name is a link to its own page, which works without script; its `hx-get` asks instead for the sample's
  card with that supplier's panel and pushes its address, so Back closes the panel. The close link is boosted to the
  page without a panel and says `hx-swap="outerHTML swap:200ms show:none"`, so the panel slides out while HTMX marks the card
  `htmx-swapping` and the page stays where it was scrolled to; `app.js` presses it on Escape or a click outside, first giving the keyboard back to the name that
  opened the panel. A second panel is modal and wide and holds a form that asks for another supplier, which the server
  checks and does not keep. The browser opens it with `commandfor`. A refused form comes back with its panel drawn
  open, morphed in place with HTMX and as part of the page without it; one that passes says `HX-Reswap: outerHTML`,
  which closes the panel. Its folder, `Pages/Components/SidePanel/`, also holds `SidePanelTagHelper.cs`,
  which draws every side panel in the application, and `Record.cshtml`, each supplier's own page.
- **`/components/bulk-bar`** — the bulk bar: invented tasks in a grid with a selection column, and the bar after it
  that acts on the boxes checked. The boxes and the bar's actions are one form that posts, and the stylesheet shows
  the bar while a box in it is checked, so it needs no script to appear; `app.js` only counts the boxes checked.
  Clear is the form's reset button. Each action, Mark done, Reopen and Archive, is a submit button whose `formaction`
  names its handler; the card is boosted on itself, so HTMX posts the form and swaps the card, with a toast whose
  Undo takes the opposite action, and pushes the new address. Without HTMX the handler redirects, the toast waiting
  in TempData. The sample keeps nothing: which tasks are done and which archived is in the address. Its folder,
  `Pages/Components/BulkBar/`, also holds `BulkBarTagHelper.cs`, which draws every bulk bar in the application.
- **`/components/file-input`** — the file input: the browser's own, in a field, with its button drawn as the brand's,
  for one file, for several, disabled and invalid. Its folder, `Pages/Components/FileInput/`, also holds
  `FileInputTagHelper.cs`, which draws every file input in the application. Its HTMX section ends with a form that sends
  a title and a file, a PNG or JPEG image or a PDF document of 1 MB or less, and says what it received in a toast; it
  keeps nothing. The handler tells the file's kind by its first bytes, not its name. A form refused for its title keeps
  the chosen file: with HTMX the answer's file input says `hx-preserve`, and HTMX keeps the one on the page; without
  HTMX the page asks for the file again. The page caps a request at 10 MB: a larger one is refused before it is read,
  and the browser sees the connection lost. HTMX 4 sends with `fetch`, which reports no upload progress, so
  `htmx-requests.js` sends this form itself, with `XMLHttpRequest`, through the `ctx.fetch` HTMX sends each request
  with, and fills in a progress bar, and the amount its label gives, hidden until then. A file received without HTMX is
  redirected back to the form (`#send-file`), with its toast.

## Sample data

The database starts with invented data, built in `src/HTMX.Adapter.Customers/Data/Seed/`. Users, organizations and
contacts are written as histories, one version per change, with each current row built from its latest version;
appointments keep a version number and no history:

- **49 users**, 42 active and 7 archived, so the list runs to five pages of ten with a last page of nine.
- **1,000 organizations**, 946 active and 54 archived, so paging is tested properly at every page size, the Archived
  filter included. Fifteen are written out because each has a part to play; the other 985 are generated from two word
  lists (Example Freight, Stand-In Software), the same ones on every run. Every 19th generated organization is
  archived: 19 shares no factor with the 40 first words or the other cycles in the generator, so the archived ones
  take every name, size and industry instead of repeating one pattern.
- **1,500 contacts**, 1,440 active and 60 archived, every one belonging to exactly one organization. Eight are written
  out because each has a part to play; the other 1,492 are generated, none to three for each generated organization
  and 18 in all at Placeholder Logistics, so its own list of contacts pages. Each joined their organization while it
  was active.
- **About 265 appointments**, visits, calls and meetings, from 60 days before the day the application starts to 60 days
  after it; the exact number depends on the day of the week. Eight are written out, four of them today, so the calendar
  is never empty; the rest fill the weekdays, one to six a day. An appointment is by the office's clock, with no time
  zone, and starts and ends on one day. `/calendar` shows them.

The seed is written without logging its SQL, so the console shows only the SQL each request runs.

- **Identifiers run from 10001** for every kind of record. Every identifier is five digits wide, a comfortable target
  when it is a link. New records carry on from the seed's highest (users from 10050, organizations from 11001, contacts
  from 11501, appointments from the one after the seed's last), and a deleted record's identifier is never given out
  again.
- **Dates are always recent.** Every date is written as a time before the application starts, such as
  `startedOn.AddDays(-236)`, so the demo looks the same whenever it runs: Pat Example was edited 13 minutes ago, and
  the oldest user was created about eight months ago.
- **Some records have a part to play.** Pat Example (10007) has the longest history, five versions; Sam Sample
  (10009) archived Pat and was archived, so cannot be deleted; Casey Mockup (10002) is archived and can. Among the
  organizations, Placeholder Logistics (10003) has a history of two versions, Mockup Media (10009) is archived with
  two contacts and an appointment, so cannot be deleted until they are, and Draft Distribution (10013) is archived with none, so can. Among the contacts,
  Ainsley Archetype (10001) moved from Fictional Freight to Placeholder Logistics, so Fictional Freight can be deleted
  once it is archived, although Ainsley's history names it, and Darcy Dataset (10004) is archived and can be deleted.
  Among the appointments, "Review the mockups" (10006) is with Mockup Media and "Tour of the sample warehouse" (10007) is
  Sam Sample's, each made before the other was archived.
- **An appointment keeps what it names.** An organization, a contact or a user cannot be deleted while an appointment on
  the calendar names them. A deleted appointment keeps its row, so that Undo can bring the same one back, but keeps
  nothing else from being deleted.

## Versions and choices

- **.NET 10** (SDK 10.0.402) and **C# 14**.
- **Browsers:** current Chrome, Edge, Firefox and Safari. The pages use `<dialog>`, popovers and invoker commands
  (`commandfor`), which every current browser has had only since December 2025; on an older one, a button that opens a
  dialog does nothing. The Dialog page's files show how a page reaches older browsers too, through a link to a
  page that asks the dialog's question.
- **Persistence: Entity Framework Core 10.0.15 over SQLite, in memory.** The database, named `Customers` and owned by
  `HTMX.Adapter.Customers`, is created when the application starts and filled from seed data written in C#; it
  disappears when the application stops. Nothing is written to
  disk, so a clone needs no setup, and every run starts from the same known data. Restarting the application resets
  the demo.
- **Tests:** MSTest 4.5.3. The integration tests start the whole application in memory with `WebApplicationFactory`
  (Microsoft.AspNetCore.Mvc.Testing 10.0.13, the version of the ASP.NET Core it runs on) and send requests as the
  browser and HTMX would: each kind of request's answer, the antiforgery check, the Content Security Policy, the HTML's
  compression, and what an archive and a create answer. Each test's application has a database of its own, named through
  the `Customers:DatabaseName` setting that `Program` reads; nothing sets it when the application runs, so its database
  is `Customers`. The browser tests (category `Browser`) start the application on Kestrel at a port of its own and drive
  the installed Microsoft Edge, headless, with Playwright (Microsoft.Playwright 1.65.1), so no browser is downloaded.
  Each checks the console for errors and runs on its own, and some run again without HTMX's script or with script off:
  an example on the Alert page switched to its code by an arrow key and its announcement dismissed, the keyboard after
  Remove on the Rows page's order, Enter in a row of the Grid page's stock grid, a column chosen and exported there, its
  report's header and first column staying as it scrolls, the keyboard after a page number and after Next on the Pager
  page, a switch and a current row on the List page, the tabs in a card's header, older events added to the Timeline
  page's activity log, a thumbnail and the swiped strip on the Carousel page, Read more on the Collapse page, a link
  copied on the Code sample page, a venue chosen with the arrow keys on the Combo box page, people added and removed on
  the Multi-select page, folders loaded as they open on the Tree view page, a row dragged, and put back, on the Reorder
  list page, Enter in the contact forms and in that order, notices marked seen as they scroll into view, a boosted link
  and Back, a filter typed again while the first answer is held back, a second Enter while a save is held back, which
  sends nothing, Publish refused once the permission was withdrawn, the Visitors' room entered without a pass, and an
  answer that holds a script, swapped in without running it, a boosted link whose answer holds a script from a file, as
  Visual Studio writes, loading its page without the file, a link from the Comparison page starting the keyboard at the
  section it names, a file sent over a slowed connection, whose progress bar and its label show part of it gone, the
  List page's organizations growing as the last item comes into view, up to a hundred, and the Dialog page's Delete
  asking in its dialog with invoker commands, and on its own page without them or with script off, the menu button
  switching the side nav, for the pages after too, and in a window 320px wide filling the window with it until Escape or
  a link, the notices in the App shell page's header marked with their popover open, a vertical tab, a folded trail, a
  branch of a side nav, open and in a rail, and a panel under each megamenu, two thumbs of one range kept in order, a
  rating cleared, a code pasted with a space in it, a button whose words change, the theme's menu and the header's
  control in step, a toast leaving on Dismiss and once it has faded, Edge drawing the favicon from its SVG, the
  keyboard's focus drawn as an outline on each kind of control, in the page's own colors and in the forced colors of a
  Windows contrast theme, a link in a paragraph underlined and a grid's title not, the Grid page's Options table
  stacking its rows in a window 320px wide and keeping its table, rows, headers and cells for a screen reader, a
  required field named without its asterisk and said to be required, and pages that grew too wide fitting a window 320px
  wide without scrolling sideways. They find what they check by role, text, id or a `data-` attribute, never by a class,
  so restyling a page cannot break one; the application's script finds what it works on the same way.
- **Look:** the HTMLX Pages brand, `.claude/skills/brand-htmlx-pages`. Its icon sprite was copied from the skill's
  `assets/` into `wwwroot`, and its tokens into `Styles/tokens.css`. Tailwind's theme in `Styles/app.css` is those
  tokens and nothing else, so `bg-accent` is the brand's accent and there is no `bg-red-500`, and each utility reads
  the token itself, which is already right in light and dark. The brand's type sizes, weights, radii, spinner and
  breakpoints are Tailwind's own, under its names and at its values, so `text-sm`, `font-semibold`, `rounded-lg`,
  `animate-spin` and `max-lg:` mean here what they mean in Tailwind's documentation. `Styles/base.css` holds the
  brand's element defaults.
  In a Windows contrast theme the browser draws every page in the theme's colors, and what a fill or a shadow showed,
  such as focus or the current link, is kept in the theme's own system colors, as the brand's Forced colors gives it.
  Every page fits a window 320px wide, a phone's or a 1280px window's at 400% zoom, without scrolling sideways, and
  below 1024px the full side nav fills the window, over the page, until the menu button, Escape or a link closes it.
  Each of the brand's components is drawn by a tag helper, which keeps its utilities in one place, beside the
  component's page in the Components section: the button's `ButtonTagHelper.cs` is in `Pages/Components/Button/`, the
  icon's in `Pages/Components/Icon/`, the chip's in `Pages/Components/Chip/`, the card's in `Pages/Components/Card/`,
  the dialog's in `Pages/Components/Dialog/`, the alert's in `Pages/Components/Alert/`, the grid's in
  `Pages/Components/Grid/`, the menu's in `Pages/Components/Menu/`, the segmented control's in
  `Pages/Components/Segmented/`, the tabs' in `Pages/Components/Tabs/`, the pager's in `Pages/Components/Pager/`, the
  breadcrumbs' in `Pages/Components/Breadcrumbs/`, the page header's in `Pages/Components/PageHeader/`, the filter box's
  in `Pages/Components/FilterBox/`, the busy bar's in `Pages/Components/BusyBar/`, the empty state's in
  `Pages/Components/EmptyState/`, the toolbar's in `Pages/Components/Toolbar/`, the hero's in `Pages/Components/Hero/`,
  the version badge's in `Pages/Components/Version/`, the related-record link's in `Pages/Components/Related/`, the
  relation field's in `Pages/Components/Relation/`, the field's in `Pages/Components/Field/`, the form action bar's in
  `Pages/Components/FormActions/`, the fields' in `Pages/Components/Fields/` and the rows' in
  `Pages/Components/FieldRows/`. The base class they share, `ComponentTagHelper`, stays in `TagHelpers/`.
  An attribute names the component, or one of its parts, on the element the view writes, so the view keeps its own
  markup, ARIA and `hx-` attributes: `<a asp-page="./Edit" button="primary">`, `<icon name="edit" />`,
  `<span chip="success">Active</span>`, and `<section card>` with `<header card="header">` and
  `<div card="body">` inside. Every view is written this way. The home page's robot, `wwwroot/images/robot.svg`, is
  "Artificial intelligence technology concept" from
  [FreeSVG](https://freesvg.org/artificial-intelligence-technology-concept), CC0 (public domain), with the blue square
  behind it removed. The favicon is the logo as an SVG, an `.ico` and a touch icon, copied from the skill's `assets/`
  like the sprite.
- **Tailwind CSS 4.3.5**, pinned, run as its standalone CLI, so nothing here runs on Node. Before each build the web
  project compiles `Styles/app.css`, with the class names it finds in the pages and tag helpers, into
  `wwwroot/css/app.css`, which git ignores: readable in Debug, minified in Release, and served fingerprinted like any
  other file. It compiles again only when a stylesheet, a page or a tag helper has changed. The first build on a
  machine downloads the CLI for its operating system from the
  [v4.3.5 release](https://github.com/tailwindlabs/tailwindcss/releases/tag/v4.3.5) into `artifacts/tailwindcss/`,
  which git ignores, and checks it against the SHA-256 the release publishes in `sha256sums.txt`, copied into the
  project file for each system; the Windows x64 file is 111,161,344 bytes, with SHA-256
  `2803583268c53f4713e89943e211081fddb186c0a4a7d07b5c342c6ae853ec95`. Windows on Arm runs that x64 build. Cascade
  layers set which rules win, in this order: Tailwind's theme; the base, which is Tailwind's reset, the brand's
  tokens and its element defaults; components, which stays empty, since the views use utilities and the tag helpers
  write them; and the utilities, which win.
- **HTMX 4.0.2**, pinned: `wwwroot/js/htmx.min.js`, downloaded from <https://unpkg.com/htmx.org@4.0.2/dist/htmx.min.js>.
  Its SHA-256 is `fd25ba3fe5e44768756f23862a6daa4f928192199a121e825e882e719bc8aabd`, the integrity unpkg publishes for
  that file, so the copy here is the one released; `Get-FileHash` checks it again. Every page still works without
  HTMX, as plain Razor Pages of links and forms that GET. With it, a list's links and
  forms swap only the list's card: HTMX 4 sends `HX-Request-Type: partial` when it will swap part of the page, and the
  page handler then returns the card's partial view instead of the whole page. Previous, Next and Rows per page are the
  exception: they take the page's `<main>` from the whole page (`hx-select="#main"`), and a page that HTMX asked for
  marks its `<h1>` `autofocus`, so after a page change the keyboard starts on the heading, as it would after a page
  loaded without HTMX, instead of on nothing at the bottom of the grid, and the user can tell the change happened. A
  record's page does the same when HTMX loads it, as after a save or for another page of its Contacts tab. Two HTMX 4
  rules shape the markup: an attribute reaches an element's descendants only when written with `:inherited`
  (`hx-boost:inherited="true"`), and the scripts load in `<head>`, because the back button swaps in a whole new body.
- **Every link is boosted.** The layout's `<body>` says `hx-boost:inherited="true"`, so every link to another page of
  the application, and every form without an `hx-post` of its own, loads the page in place: HTMX fetches it, swaps its
  body in, takes its title and pushes its address. Every page's heading takes the keyboard when HTMX loaded the page,
  Back and Forward included, the home page and the not-found pages too. HTMX 4.0.2 sends Back's request without
  `HX-Request`, so `HtmxHeaders.IsHtmxRequest` also reads `HX-History-Restore-Request`. A link to another site, one
  that opens a new tab, `mailto:` and the skip link work as they always did.
- **Paging is key-based** (also called keyset or seek paging), the pattern that stays fast however deep a list goes.
  Next and Previous name the organization the page starts after or ends before, `?after=10459` or `?before=10001`, never
  a page number. The database seeks to that organization through an index on the sorted column and the identifier, where
  an offset would read and throw away every row before the page. A page is read one row longer than it shows, which says
  whether there is a next page without counting. A cursor doesn't know where in the list its page starts, so the pager
  shows the rows on the page and the total ("Showing 10 of 946"). A cursor whose organization is gone starts again at
  the first page. Sorting by Contacts pages the same way but cannot use an index, because the count is worked out for
  each organization. Nor can sorting by Status: active or archived first, and by name, A to Z, within each. With 1,000
  rows in memory the difference cannot be measured; the demo pages this way because it is the pattern to copy. An
  organization's contacts page the same way, by name, through one index on the organization, the name and the
  identifier; their other sorts read all of the organization's contacts, of which there are few.
- **Every URL is lower case** (`/organizations`), and the list's query string uses short names: `filter`, `status`,
  `sort`, `dir`, `size`, `after` and `before`.
- **A save never overwrites a newer one** (optimistic concurrency). The edit form carries the version it was filled
  from, and the save names it: `UPDATE "Organizations" … WHERE "Id" = @id AND "Version" = @version`, then the new
  version's row, in one transaction. If another save got there first, from someone else or from the same person in
  another tab, nothing is written and the form comes back with 409, the values being edited, and the saved value under
  each field that differs; saving again then replaces the newer version on purpose.
- **A Content Security Policy on every answer**, set in `Security/ContentSecurityPolicy.cs`: only the scripts that
  carry the answer's nonce, new for each answer, which the layout writes on its three; stylesheets and images only
  from the application's own files; requests and form posts only to the application; no frames; and nothing inline or
  compiled from a string. It also asks for Trusted Types, so HTML is made from a string only through the policy
  `wwwroot/js/htmx-trusted-types.js` gives HTMX, which passes each answer on and gives a script in one no text; the
  same file's default policy gives a script from a file no address, since HTMX copies a script's `src` as a string,
  and Visual Studio writes such scripts into every answer. HTMX needs nothing relaxed for it, because no page uses
  `hx-on`, a trigger filter or a `js:` value. In Development the policy also runs hot reload's script, which
  `dotnet watch` adds without a nonce, by its path, and lets its WebSocket reach `dotnet watch` or Visual Studio on
  another port of `localhost`. Visual Studio's Browser Link is refused, so leave it off: hot reload does what it
  would.
- **The HTML is compressed**, whole pages and HTMX's partials alike, except in Development, where hot reload adds its
  script to it. Each row repeats the same utility classes, so ten organizations go from 96 KB to 6 KB. ASP.NET Core
  leaves compression over HTTPS off until asked, because the size of a compressed answer can give away a secret on a
  page that also repeats something from its address (the BREACH attack). The secrets in these pages, the antiforgery
  token and the policy's nonce, are written differently in every answer, so there is nothing to guess; a page that
  shows a secret that stays the same should not be compressed. The level is `Optimal`: the default compresses each
  piece Razor writes on its own, and sends about twice as much. The build compresses the static files.
- **Who is signed in.** There is no sign-in page: `DemoAuthenticationHandler` signs every request in as Demo User
  (10001), and a page reads who made a change from its `User`, as it would behind a real sign-in.

## License

MIT, see `LICENSE`.
