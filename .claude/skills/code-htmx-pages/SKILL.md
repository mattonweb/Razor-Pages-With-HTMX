---
name: code-htmx-pages
description: How ASP.NET Core Razor Pages and HTMX 4 work together. Use whenever adding hx- attributes to a Razor page or partial view, writing a page handler that answers HTMX requests, choosing whether a handler returns a partial or the whole page, wiring history, forms, validation or antiforgery for HTMX, testing a page model against HTMX's headers, or reviewing any of those. Covers the principles the patterns share (every page works without HTMX, the address holds the view, one partial draws both answers, the smallest target, where the keyboard goes, HTMX adds no way in), the HTMX 4 changes that break HTMX 2 habits, loading HTMX and moving to a new version, one handler answering with a partial or the whole page by HX-Request-Type, list views kept in the query string with one request queue so the newest answer wins, an Apply button for when HTMX is not there, a Clear filter that puts the keyboard in the filter box by HX-Source and a busy indicator that says aria-busy, Back and Forward, testing, with unit tests, integration tests that run the whole application, and browser tests that drive Edge with Playwright three ways, forms that post and what a save answers with HTMX and without it, one answer that updates the page and a toast, and an Undo pressed after the page has moved on, actions on a row that draw the list again as it was, a field that works without HTMX and is enhanced as the page loads, an action that cannot be undone, asked for first in a dialog that works without HTMX, an action that takes its row out of a list and where the keyboard goes then and after its Undo, a field checked as you type that keeps what the user is typing and leaves the keyboard where it is, an answer the page did not plan for, or none, which changes nothing on the page and says so in a toast, a Content Security Policy with a nonce for each response and Trusted Types, which HTMX needs nothing relaxed in, and the HTMX features it rules out, every link boosted with the keyboard on each new page's heading, Back included, rows added to and removed from a form, whose Add and Remove post the form to draw the field again and which starts with a hidden default button so that Enter saves, rows that hold several fields, numbered afresh by each Add and Remove with ModelState cleared, a request with no form around it, from a field tied to a form in another table cell by the form attribute or with the antiforgery token in a header from hx-headers on a container in the page, a request whose sign-in has expired, sent to sign in with HX-Redirect and back to the page HX-Current-URL names, an action the user may no longer take, refused with 403, the target drawn as the user may now use it and a toast, a page the user may not see, sent to the access-denied page with HX-Redirect by the cookie sign-in's event, a form with a file, which keeps the chosen file across a refused save with hx-preserve and shows how much has gone, sent by the application's script through ctx.fetch, a job whose card polls its progress until it has finished, a list that grows by Load more with the address saying how many rows show, and one that grows as its last row comes into view, moving no keyboard, saying what came in a status line, with nothing under it, an element that reloads itself when an answer's HX-Trigger says something changed, and an action behind a dialog that a browser without invoker commands reaches through a confirmation page, its link swapped for the dialog's button where the browser can use it. Written against HTMX 4.0.2 and ASP.NET Core 10. Draft.
version: 0.48.0
visibility: public
---

# HTMX 4 in Razor Pages

How a Razor Pages application uses HTMX 4: which attributes go in the markup, how a page handler tells an HTMX
request from a browser's and what it sends back, how history and forms behave, and how to test it. It is a baseline
to copy into any repository that pairs the two. A copy belongs to the repository that takes it; nothing keeps the two
in step. It is written for HTMX 4.0.2 and ASP.NET Core 10, and every sentence is meant to hold for any Razor Pages
application on those versions, not only the one it was built in; how one application uses HTMX belongs in its own
code, tests and README.

The evidence differs by part. The patterns in sections 2 to 28 have been built and tried in a browser; where a
section also covers a case that was not built, its citation is the only evidence, unless the section says it was
tried, as output caching was, in a change made for the purpose and taken out again.
Section 1's rows were read in the source and the reference, not all built, and nothing in section 30 is built.
Every HTMX fact cites the reference page or the 4.0.2 source method it came from, and the two kinds of citation
carry different weight. A reference page is what HTMX documents. A method in the 4.0.2 source is what that release
happens to do: the method is private, a later release may change it, and section 2 checks each one again before
moving to a new version.

It is not the HTMX reference, which is linked throughout and is the place to look for anything this skill does not
cover. It says nothing about C# style, tests in general or how a page looks; the repository's own standards and
brand, if it has them, cover those.

Its code samples are sketches: they show what HTMX touches and leave out usings, setup and the application's own
types, such as a product service. An idea taken from Chris Woodruff's htmx Razor Pages workshop, described under
References, is credited to "the workshop" and the chapter it comes from.

## Principles

Every section below applies these, and says why where it does.

- **Every page works without HTMX.** Links are links, filters are GET forms, and actions are buttons in forms that
  post. HTMX only narrows what a response replaces and keeps the address bar in step. A page that cannot be built
  that way is a decision to make out loud, never a default. Without HTMX still means with the HTML the patterns use:
  `<dialog>`, popovers and invoker commands (`commandfor` and `command`), which current browsers have all had only
  since December 2025 ([Invoker Commands API](https://developer.mozilla.org/docs/Web/API/Invoker_Commands_API)). On
  an older browser a button that opens a dialog does nothing, so the action behind it cannot be reached, though it
  cannot be skipped either. Which browsers a repository supports is its own decision, stated in its README; one that
  must reach older browsers opens such a dialog from a link to a page that asks the same question (section 28).
- **The address holds the view.** Everything that decides what a page shows, such as a list's filter, sort and place,
  is in its URL, and that URL loads the whole page on its own. HTMX pushes it into the history, Back and Forward
  fetch it again, and an action on the page posts to it and reads it again (sections 4, 5 and 9). Session state holds
  none of it, since every tab of the browser shares the session and a link cannot carry it. And a handler learns
  where the page is from its own address, never from the `HX-Current-URL` or `HX-Target` headers HTMX sends
  (4.0.2 source, `#createCoreHeaders` and `#createRequestContext`), which a request without HTMX does not carry.
- **One partial draws both answers.** The page renders the same partials that its handlers return to HTMX, so the
  whole page and the part that is swapped cannot disagree, and the browser holds nothing of its own that a swap could
  lose (sections 3 and 8).
- **Swap the smallest element that holds everything the request changes.** A smaller target leaves something out of
  date, such as a count or a form that posts an old address; a larger one redraws what did not change (sections 7, 9
  and 12).
- **The keyboard is never left behind.** An answer that replaces the element that has the focus decides where the
  focus goes next, and each pattern below names the element. HTMX puts the focus back on an element with the same
  `id` (section 8), then moves it to the first `[autofocus]` in the new content, if there is one (section 9). Content
  that arrives without the keyboard, such as a toast, goes into a live region, which a screen reader announces
  (section 8). Only an answer to something the user just did moves the focus: the partial marks `autofocus` from a
  flag its handler sets for that answer, so the same partial drawn as the page loads, on a poll or on any refresh the
  user did not ask for takes the keyboard nowhere. And an `id` alone is not a destination: it puts the focus back
  only on an element that is still there to take it and still where the user was, which a button in a closed menu is
  not (section 9). A request that fails swaps nothing, and the keyboard stays where it was (section 14).
- **HTMX adds no way in.** Every request HTMX sends reaches a Razor Pages handler through the same authorization,
  antiforgery check and model binding as any other, so a handler that only HTMX calls is guarded as any handler is,
  and what it binds, from the query string or a hidden field, is checked as any input is. What HTMX adds is HTML that
  acts: it processes every `hx-` attribute in the content it swaps in. Razor encodes what a page writes, which keeps a
  user's text inert, and a handler answers with a partial for the same reason: HTML it builds as a string, as with
  `Content("<p>…</p>")`, is written as it is, so an `hx-` attribute in a user's text would act. HTML from users that
  must be written raw sits inside an element that says `hx-ignore`, which nothing inside it can turn off
  ([Security considerations](https://four.htmx.org/docs#security-considerations)). If markup gets in anyway, a
  Content Security Policy stops it running a script (section 15).

A departure from any of these, or from a pattern below, is made out loud: a comment where the page departs names
what it departs from and says why, so that the next reader does not put it back. A repository that departs from one
everywhere changes its own copy of this skill instead.

## 1. HTMX 4 against HTMX 2 habits

HTMX written from memory is usually HTMX 2, and most of it still runs on 4 while doing something else. Check this
table first when HTMX behaves oddly. Every row was read in the 4.0.2 source and the reference; not every row has been
built.

| HTMX 2 habit | HTMX 4 | Where it is stated |
|---|---|---|
| An attribute on a parent applies to its children | Only when written with `:inherited`, as in `hx-boost:inherited="true"`. `:append` adds to an inherited value. `hx-inherit` and `hx-disinherit` are gone | [Attribute inheritance](https://four.htmx.org/docs#attribute-inheritance) |
| `this` is the element that sent the request | In an inherited attribute, `this` is the element that declares it: `hx-target:inherited="this"` on a container makes every request inside it replace the container | 4.0.2 source, `#findThisElements` |
| A 4xx or 5xx response is not swapped | Every response is swapped except 204 and 304; 4xx and 5xx also raise `htmx:response:error`. `hx-status:422="…"` sets the target or swap for one code. Section 14 stops the answers a page did not plan for | [hx-status](https://four.htmx.org/reference/attributes/hx-status) |
| `hx-delete` sends the enclosing form | Like `hx-get`, it sends nothing from the form; add `hx-include="closest form"` | [What's new](https://four.htmx.org/docs/whats-new-in-htmx-4) |
| Back restores a snapshot from local storage | Back and Forward fetch the URL again and swap it into `<body>`, or into `[hx-history-elt]`; nothing is stored | [Browser history](https://four.htmx.org/docs#browser-history-support) |
| `htmx:afterSwap`, `htmx:afterOnLoad`, `htmx:load`, `htmx:configRequest` | `htmx:after:swap`, `htmx:after:request`, `htmx:after:process`, `htmx:config:request`: every event is named `htmx:phase:action` | [Events](https://four.htmx.org/reference/events) |
| The `HX-Trigger` request header names the element | `HX-Source`, written `tag#id`; `HX-Target` is `tag#id` too; `HX-Trigger-Name` is gone. New: `HX-Request-Type` (section 3) | [Request headers](https://four.htmx.org/reference/headers) |
| `HX-Trigger-After-Swap` and `HX-Trigger-After-Settle` response headers | Gone; `HX-Trigger` remains, and its events fire once the swap has settled, as `HX-Trigger-After-Settle`'s did (4.0.2 source, `#issueRequest`) | [HX-Trigger](https://four.htmx.org/reference/headers/HX-Trigger) |
| `hx-disable` skips processing; `hx-disabled-elt` disables controls during a request | `hx-ignore` skips processing; `hx-disable` disables controls during a request. Rename `hx-disable` first, then `hx-disabled-elt` | [What's new](https://four.htmx.org/docs/whats-new-in-htmx-4) |
| `hx-ext`, `hx-vars`, `hx-params`, `hx-prompt`, `hx-request`, `hx-history` | Removed. An extension loads from its own `<script>` tag; `hx-vals` with a `js:` prefix replaces `hx-vars` | [What's new](https://four.htmx.org/docs/whats-new-in-htmx-4) |
| `from:(closest form)`; `click queue:all` | `from:'closest form'`, in single quotes; queuing belongs to `hx-sync` alone | [hx-trigger](https://four.htmx.org/reference/attributes/hx-trigger) |
| A request never times out | It times out after 60 seconds (`htmx.config.defaultTimeout`) | [What's new](https://four.htmx.org/docs/whats-new-in-htmx-4) |
| `htmx.logAll()` logs every event | No such function; set `htmx.config.logAll = true` (section 6) | 4.0.2 source, `#trigger` |
| Out-of-band content swaps before the main content | The main content swaps first, then out-of-band content and `<hx-partial>` elements, in document order | [Multi-target updates](https://four.htmx.org/docs#multi-target-updates) |

Unchanged, and worth knowing: the default swap is still `innerHTML`; a boosted link or form with no target still
swaps into `<body>` and pushes its URL; an `hx-get` from an element that is not a form still sends only its own
value, not its form's; an `hx-post` from an element inside a form still sends the whole form (section 13); and the
submit button pressed still posts its own `name` and `value` with its form, as the browser's does, so two buttons can
post one form two ways (4.0.2 source, `#collectFormData`; tried with a sign-in's two buttons, section 26).

The HTMX package ships an upgrade checker that lists HTMX 2 attributes and event names in a folder of templates:
`npx htmx.org@<version> upgrade-check -- <folder>`. That command is a Node wrapper around a Python script in the same
package, `dist/scripts/upgrade-check.py`, which uses Python's standard library alone and only reads, so with Python
and no Node the script runs on its own: `python upgrade-check.py --ext .cshtml <folder>`. Its default file types
are `.html`, `.php`, `.js`, `.ts`, `.jinja`, `.jinja2`, `.j2`, `.erb` and `.hbs`, which leave out Razor, and
`--ext .cshtml` adds it to them (read in the 4.0.2 package). On Windows, with its output going to a file or a pipe,
it needs `python -X utf8`, or it stops at its first report, unable to write the arrow in it. Tried on a Razor
application written for 4: none of its reports was a fault. 4.0.2's checker made fifteen, each asking for
`hx-disable` to become `hx-ignore`, though each was 4's `hx-disable`, which the checker cannot tell from 2's;
following them would turn HTMX off for each form they name. 4.0.1's had also asked three times for `:inherited` on an
`hx-target` or `hx-swap` whose descendants name their own. It reads the markup as written, so an attribute Razor
writes only some of the time counts as always there. On code already written for 4, its reports are a list to read,
not to apply.

## 2. Loading HTMX

- **Pin one exact version and serve it from `wwwroot`.** Download the release's `dist/htmx.min.js` once, keep it as
  `wwwroot/js/htmx.min.js`, and record the version, its source address and its SHA-256 in the README. A pinned file
  cannot change under the application, the checksum shows that the file is still the one released, and section 1
  shows how much a version can change.
- **Read a new version before moving the pin.** Each citation of the 4.0.2 source sits beside the pattern that rests
  on it, so the citations are the list of what to check.
  1. Read the new version's What's new page and its headers reference, and check sections 1 and 3 against them.
  2. Run the new version's upgrade checker over the `.cshtml` files (section 1). It lists HTMX 2 names, which creep
     back in whenever HTMX is written from memory.
  3. Search this skill for "4.0.2 source" and find each method it names in the new `dist/htmx.js`, under a new name
     if need be. Check that each still does what the sentence beside its citation says.
  4. Update every place this skill names 4.0.2, then move the pin: the file in `wwwroot`, and the version and
     checksum in the README.
  5. In the browser, try each pattern that rests on a cited method, as section 6 says: Back and Forward, the focus
     after a swap, a save's `HX-Location`, an answer with an `<hx-partial>`, a refused save's 422, and the others.
     The page models' unit tests and the integration tests set HTMX's headers by hand, so they pass whatever the new
     version sends; the browser tests load the new file and run what they cover (section 6), and the rest is tried
     by hand.
- **Every script goes in `<head>`, with `defer`.** Back and Forward, and a boosted link with no target, swap a new
  `<body>` in, and HTMX runs every `<script>` in swapped content (4.0.2 source, `#processScripts`). A script in the
  body runs again on each such swap, and HTMX itself would load a second time. `defer` keeps the scripts from
  blocking the page, and 4.0.2 starts on `DOMContentLoaded`, or at once when the document is already parsed. Under
  a policy with a nonce, each carries the response's (section 15). The
  [quirks](https://four.htmx.org/docs/quirks) page warns that loading HTMX other than by a plain blocking tag is
  unreliable, mostly where a bundler is involved; `defer` has given no trouble so far.
- **A page's `Scripts` section is in the body.** The default layout renders `@RenderSectionAsync("Scripts")` at the
  end of `<body>`, so a script a page puts there runs again on each body swap. Move it into the layout's `<head>`
  (below), or write it so that running twice does no harm.
- **A swapped page's `<head>` is dropped.** When Back, Forward or a boosted link brings a page, HTMX takes the
  answer's `<title>` for the document's title and drops the rest of its `<head>` (4.0.2 source, `#makeFragment` and
  `swap`): the document keeps the head of the page the browser itself loaded. A stylesheet or script that only one
  page's `<head>` names, such as one a page adds through a section, loads only when the browser loads that page
  itself, so whatever any page needs goes in the layout's `<head>`, the same on every page.
- **The application's own script listens on `document`.** A listener on an element is lost when a swap replaces the
  element. Delegate events from `document`, and refresh any state the script keeps on `htmx:after:swap`. A control
  that only this script makes work, such as a menu toggle, says so with an attribute, and CSS takes it off the page
  under `@media (scripting: none)`
  ([scripting](https://developer.mozilla.org/docs/Web/CSS/@media/scripting)), so that nothing on the page does
  nothing when pressed.

## 3. One handler, two answers

A page that HTMX updates in place answers one URL two ways: with the part being replaced when HTMX asks for it, and
with the whole page otherwise.

- **Decide on `HX-Request-Type`, never on `HX-Request`.** HTMX 4 sends `HX-Request: true` on every request it makes,
  including the ones that need the whole page: Back and Forward, a boosted link that swaps the body, and any request
  with `hx-select`. Those send `HX-Request-Type: full`, and a request that will swap one element sends `partial`
  ([HX-Request-Type](https://four.htmx.org/reference/headers/HX-Request-Type)). Return the partial only for `partial`;
  return the page for `full` and for a request with no HTMX headers at all.
- **Send `Vary: HX-Request-Type` from both branches**, so that a cache never answers a request for the whole page
  with the partial it stored for the same URL, as the browser's own cache can when it goes Back to a URL that HTMX
  pushed ([Caching](https://four.htmx.org/docs#caching); its example still varies by `HX-Request`). A cache that keys
  on the URL alone must be told too: ASP.NET Core's output caching does, unless the page's policy adds the header with
  `SetVaryByHeader("HX-Request-Type")`
  ([Output caching](https://learn.microsoft.com/aspnet/core/performance/caching/output#specify-the-cache-key)).
  Tried, with a policy keyed on the URL: the list's whole page was answered with the card stored for HTMX, though
  that answer said `Vary: HX-Request-Type`, since output caching does not read the answer's `Vary`; with the policy
  varying by the header, each request got its own answer. Output caching's own default policy caches no request
  from a signed-in user and no answer that sets a cookie, such as the antiforgery cookie, so a page of an
  application behind a sign-in is cached only under a policy of its own.
  Add the header to any `Vary` already set rather than replacing it, so that what another part of the application
  varies by survives. `Vary` keeps the two answers apart and does nothing more: whether a page may be cached at all,
  as one drawn for a signed-in user may not, is decided apart from it.
- **The page renders the same partial.** The page's `.cshtml` places it with `<partial name="_ProductList"
  model="Model" />` and the handler returns `this.Partial("_ProductList", this)`, so the two answers cannot differ.
  The partial's model is the page model, the simplest way to keep the two the same; a model of the partial's own
  works as well, as long as the page and the handler pass the same one.
- **The partial's root element is the target, and is replaced whole.** Give it an `id` and swap it with `outerHTML`,
  so that its attributes, counts and state come back with every response. Because the HTMX attributes sit on that
  root, each new copy carries them. A comment at the top of the partial says which element it replaces, how, which
  handlers return it, whether the URL follows, and where the keyboard goes after it, each with its reason, so the
  contract can be read where it is kept (the workshop's "fragment inventory", in "Checkpoint: Make It
  Production-Livable").
- **One static class holds HTMX's headers, and every page model asks it.** It offers what a page means, such as
  whether HTMX asked for part of the page, and keeps the header names private, so that no page decides on
  `HX-Request` by mistake and a version that renames a header changes one file (section 2). A test writes the names
  itself, so a name the class misspells fails the test instead of agreeing with it. The class reads and writes those
  headers and decides nothing else: who may ask, and what a request may change, stay with the handler. A package
  that wraps the headers can stand in for the class if it decides the same way. The 2.x line of
  [Htmx.Net](https://github.com/khalidabuhakmeh/Htmx.Net), written for HTMX 4, does it with `Request.IsHtmxPartial()`,
  which reads `HX-Request-Type`; its `IsHtmx()` is true whenever `HX-Request` is sent, which HTMX 4.0.2 leaves off
  Back and Forward (section 5).

```csharp
public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
{
    ProductCollectionRequest request = CreateRequest(this.Input);
    this.Products = await this._products.ListAsync(request, cancellationToken).ConfigureAwait(false);

    HtmxHeaders.VaryByRequestType(this.Response);
    if (HtmxHeaders.IsPartialRequest(this.Request))
    {
        return this.Partial("_ProductList", this);
    }

    return this.Page();
}
```

```csharp
// The HTMX 4 headers that page models read and write, kept in one place.
public static class HtmxHeaders
{
    // HTMX 4 says on every request whether it will swap one element ("partial") or the whole body ("full").
    private const string RequestType = "HX-Request-Type";
    private const string PartialRequestType = "partial";

    // Makes HTMX load another page as a boosted link would (section 7).
    private const string Location = "HX-Location";

    public static bool IsPartialRequest(HttpRequest request)
    {
        IHeaderDictionary headers = request.Headers;
        return headers[RequestType] == PartialRequestType;
    }

    // One URL, two bodies: a cache must keep them apart by the header that chooses between them. Appended, so that
    // a Vary set elsewhere is kept.
    public static void VaryByRequestType(HttpResponse response)
    {
        IHeaderDictionary headers = response.Headers;
        headers.Append(HeaderNames.Vary, RequestType);
    }

    public static void LoadPage(HttpResponse response, string url)
    {
        IHeaderDictionary headers = response.Headers;
        headers[Location] = url;
    }
}
```

## 4. A list in the query string

- **The list's whole state is in the query string**: filter, status, sort, page size, and where the page lies. Every
  view of the list has its own URL; the GET handler reads it through one bound `InputModel` with
  `[BindProperty(SupportsGet = true)]`, and a value it does not recognize falls back to its default. A URL that HTMX
  pushes into history must load the whole page on its own
  ([Browser history](https://four.htmx.org/docs#browser-history-support)), and this is what makes that true. Where
  the page lies is a cursor, `after=<id>` or `before=<id>`, not a page number: key-based paging, which seeks to the
  page through an index instead of skipping the rows before it. HTMX needs only that the URL says where the page
  lies; key-based paging is this skill's choice, and the pattern to copy. The cursor names the row beside the page:
  the list's query reads that row's sort values and seeks past them, so the order must be fully unique, the sort
  column and then the identifier ([Pagination](https://learn.microsoft.com/ef/core/querying/pagination)). Previous,
  Next and the page size carry the cursor; a new filter, status or sort leaves it out and starts at the first page,
  since the cursor names a place in another order. A cursor whose row has gone, or that leaves too little to show,
  shows the first page, and each page is read as the data stands then, not from a snapshot.
- **The list's container declares the swap once, inherited:**

  ```html
  <div id="product-list"
       hx-boost:inherited="true" hx-target:inherited="this" hx-swap:inherited="outerHTML"
       hx-indicator:inherited="#product-list" hx-sync:inherited="this:replace">
  ```

  Every link and GET form inside it becomes a request that replaces the container, sends `HX-Request-Type: partial`
  because its target is not the body, and pushes its URL, as boosted requests do. Without HTMX they are the same links
  and forms, written with `asp-page` and `asp-all-route-data` like any others.
- **A link that leaves the list says `hx-boost="false"`.** Otherwise it inherits the container as its target, and the
  next page would be swapped into the list.
- **Paging takes the page's main content, and its heading takes the keyboard.** Previous, Next and the page-size
  control replace the main content, heading and all, rather than the list alone (section 9). Each says
  `hx-target="#main" hx-select="#main"`, where `#main` is the layout's `<main>`: `hx-select` makes the request
  `HX-Request-Type: full` (section 3), so the handler answers with the whole page, and HTMX takes the main content
  from it. The page marks its heading `tabindex="-1"` and `autofocus` when HTMX asked for it, and HTMX focuses the
  heading after the swap (4.0.2 source, `#handleAutoFocus`). The control that was pressed may not be on the new page;
  the heading starts the keyboard and the window at the top, as a page loaded without HTMX would, and a screen reader
  reads it out, so the user hears that the page changed. A page the browser loads on its own starts at the top
  already, so the heading is marked only when HTMX asked.
- **Filter as you type** from the list's GET form, which holds the search input:

  ```html
  <form role="search" method="get" hx-get="@Url.Page("./Index")"
        hx-trigger="submit, input changed delay:300ms" hx-push-url="true">
    <input type="search" id="product-filter" name="filter" value="@Model.Input.Filter">
    <input type="hidden" name="sort" value="…">
  </form>
  ```

  The request goes 300 ms after the last key, or after the box's clear button, which raises `input` too, and at once
  on Enter. The form's hidden inputs carry the rest of the list's state, and pressing Enter without HTMX submits the
  same values. A form that says `hx-get` is not boosted, so it pushes its own URL. The `id` lets HTMX put focus and
  the caret back into the new copy of the box after the swap (4.0.2 source, `#insertContent`).
- **One element sends for the box, not two.** With `hx-get` on the input, Enter is heard twice: the browser raises
  `search` on the input and submits the form, which is boosted, so each sends the same request and the second aborts
  the first. The keystroke still waiting may send a third. An element's own triggers stand in for each other: HTMX
  clears what waits for one when another fires. Tried in Edge: Enter sent two requests with `hx-get` on the input,
  the first aborted, and one with it on the form.
- **An aborted request reaches the handler as a cancellation.** The `CancellationToken` a handler passes on is
  cancelled, and its query throws `OperationCanceledException`, which ASP.NET Core takes as the browser going away.
  That is right, and saves the work. But a debugger set to break on that exception stops the whole server there, and
  every request waits until it goes on, so the page looks stuck until HTMX's timeout. Tell the debugger not to break
  on `OperationCanceledException` and `TaskCanceledException`.
- **Clear filter puts the keyboard in the filter box.** A filter that matches nothing draws an empty state whose
  action, Clear filter, links to the list without the filter. Its answer replaces the container, link and all, so
  there is no element with the link's `id` for HTMX to focus, and the keyboard falls to the page's body. Every
  request HTMX sends names the element that sent it in `HX-Source`, written `tag#id` with the id URI-encoded, or the
  tag alone for an element with no `id` (4.0.2 source, `#createCoreHeaders`). So the link carries an `id`, the GET
  handler sets a flag when the header names it, and the partial marks the box `autofocus` from the flag, which Razor
  leaves out when it is false:

  ```csharp
  FilterFocused = Request.Headers["HX-Source"] == "a#product-clear-filter";
  ```

  ```html
  <input type="search" id="product-filter" name="filter" value="@Model.Input.Filter"
         autofocus="@Model.FilterFocused" …>
  <a id="product-clear-filter" asp-page="./Index" asp-all-route-data="…">Clear filter</a>
  ```

  The header decides only where the keyboard goes. What the list shows comes from the address, as it does without
  HTMX, where the link loads the whole page and the browser starts at the top. A key typed in the box or a status
  link sets no flag, so nothing takes the keyboard from where HTMX puts it back by `id`.
- **One queue for the list, and the newest request wins.** With no `hx-sync`, each element keeps its own queue with
  the strategy `queue first`: while one request runs, the next waits, and any after that is dropped (4.0.2 source,
  `#determineSyncStrategy`, `#getRequestQueue` and `RequestQueue.admit`; the reference page names `drop` as the
  default, and the pinned file wins). A filter typed while a slow answer is on its way would end on an earlier value
  than the box holds, and a filter, a sort link and Next would keep three queues whose answers land in any order. So
  the container also says `hx-sync:inherited="this:replace"`: every request in it joins the container's queue, and
  each new one aborts the one running ([hx-sync](https://four.htmx.org/reference/attributes/hx-sync)). An aborted
  fetch fails, and HTMX swaps nothing for it (4.0.2 source, `#issueRequest`). Because the target is the element the
  request replaces (section 3), even an answer that arrived late would land in the old copy, which the newer answer
  has already taken out of the page. An abort stops the browser waiting, not the server, so a row's action that a
  newer request aborts has still run, and the newer answer shows the list as it left it.
- **A form HTMX sends as you go keeps a submit button for when HTMX is not there.** A select whose form says
  `hx-trigger="change"`, such as rows per page, does nothing without HTMX unless its form has a submit button, and a
  filter box sends on Enter but offers a pointer nothing. Give each such form an Apply button, and hide it with CSS
  only while script runs and HTMX is there: under `@media (scripting: enabled)`, and only while the root lacks a mark
  that the application's own script sets when `window.htmx` is missing, which it can tell because HTMX loads first
  (section 2). The button then shows with script off and with HTMX failed to load, the two ways section 6 tries.
- **Show that a request is running** by naming the container in `hx-indicator`. HTMX adds the class `htmx-request` to
  it while the request runs, and CSS keyed on that class dims the rows or runs a progress bar.
- **Say so to assistive technology too.** HTMX sets nothing a screen reader reads, no `aria-busy` (4.0.2 source,
  `#showIndicators` and `#hideIndicators`), so the application's script gives an element `aria-busy="true"` for as
  long as it holds the class, and takes it away again only where the script set it, so that an element a view drew
  busy keeps its own:

  ```js
  const markedBusy = new WeakSet();
  new MutationObserver((changes) => {
    for (const { target } of changes) {
      const busy = target.classList.contains(htmx.config.requestClass);
      if (busy && !target.hasAttribute("aria-busy")) {
        target.setAttribute("aria-busy", "true");
        markedBusy.add(target);
      } else if (!busy && markedBusy.delete(target)) {
        target.removeAttribute("aria-busy");
      }
    }
  }).observe(document.documentElement, { subtree: true, attributeFilter: ["class"] });
  ```

  It follows the class rather than HTMX's events. HTMX counts the requests that marked an element and keeps the
  class until the last has ended, as when `hx-sync`'s replace aborts one request for the next, and it raises
  `htmx:finally:request` before it takes the count down (4.0.2 source, `#issueRequest`), so a listener of that event
  cannot tell whether the element is still waiting. The observer watches the whole document, so a body that HTMX swaps
  in on Back is watched too. Tried: an indicator said it was busy while its request ran, still said so after a
  second request had replaced the first, and lost it with the answer, while an element drawn busy kept its own.

## 5. Back and Forward

- Back or Forward to a URL that HTMX pushed makes HTMX GET that URL again and swap the response over `<body>`
  ([Browser history](https://four.htmx.org/docs#browser-history-support)), sending `HX-Request-Type: full` and
  `HX-History-Restore-Request: true` (4.0.2 source, `#restoreHistory`). The handler in section 3 already answers
  with the whole page; nothing more is needed.
- HTMX 4.0.2 sends no `HX-Request` with it. `#restoreHistory` hands `ajax` a `request` of its own, and `ajax` copies
  it over the request it built with `Object.assign`, which replaces the headers HTMX sends on every other request:
  `HX-Request`, `HX-Source`, `HX-Current-URL` and `Accept` (4.0.2 source, `#restoreHistory` and `ajax`). Tried in a
  browser by wrapping `fetch`. So a handler that asks whether HTMX sent the request, as a page's heading does to take
  the keyboard (section 16), reads `HX-History-Restore-Request` too, and answers Back as it answers a boosted link.
- Beyond that, use `HX-History-Restore-Request` only to skip a side effect, such as counting a page view, never to
  send HTML that differs from what a boosted link gets
  ([HX-History-Restore-Request](https://four.htmx.org/reference/headers/HX-History-Restore-Request)).
- Because the body is replaced, everything in it loses its listeners and runs its scripts again: section 2.
- Three alternatives exist, and a server-rendered page needs none of them: `hx-history-elt` restores one element
  instead of the body, `htmx.config.history = "reload"` reloads the page, and the
  [hx-history-cache](https://four.htmx.org/extensions/hx-history-cache) extension brings back a client-side cache.

## 6. Testing

- **A page model's HTMX branch is a unit test.** Give the page model a `PageContext` over a `DefaultHttpContext`, set
  the headers HTMX would send, call the handler and assert on the result. Four kinds of request cover it, and an enum
  of the four keeps each kind's headers in one place, as HTMX 4.0.2 sends them:

  | Kind | Headers | Result |
  |---|---|---|
  | None | no HTMX headers | `PageResult` |
  | Partial | `HX-Request: true`, `HX-Request-Type: partial` | `PartialViewResult` with the partial's name |
  | Boosted | `HX-Request: true`, `HX-Request-Type: full`, `HX-Boosted: true` | `PageResult` |
  | History restore | `HX-Request-Type: full`, `HX-History-Restore-Request: true`; no `HX-Request` | `PageResult` |

  One more test starts the response with a `Vary` value already set, and checks that the header then names both it
  and `HX-Request-Type`. `this.Partial(…)` reads the page's `ViewData` and `MetadataProvider`, so the test sets both:
  a `ViewDataDictionary` on the `PageContext`, and an `EmptyModelMetadataProvider` for each.
- **A handler that posts is tested the same way** (section 7). A plain post that succeeds gives a
  `RedirectToPageResult`; an HTMX one gives a `StatusCodeResult` of 204, with `HX-Location` among the response's
  headers; a refused one gives a `PageResult` or a `PartialViewResult`, with its status on the response. Two things
  the framework would have done need the test's hand:
  - `this.Url.Page("./Details", …)`, which writes the `HX-Location` address, needs `PageModel.Url`. A stand-in
    `IUrlHelper` will do, but its `ActionContext` must name the current page as the `page` route value: `Url.Page`
    resolves a relative name such as `./Details` against it, and throws without it.
  - A value the test posts and means to be valid: `ModelState.SetModelValue` leaves its entry unvalidated, and
    `ModelState.IsValid` is false while any entry is, so mark it with `MarkFieldValid`.
- **An integration test sends real requests through the whole application.** `WebApplicationFactory<Program>`, from
  the `Microsoft.AspNetCore.Mvc.Testing` package, starts the application in memory on a test server, and its client's
  requests pass through routing, binding, the antiforgery check and every middleware
  ([Integration tests](https://learn.microsoft.com/aspnet/core/test/integration-tests)). So it checks what a unit
  test cannot: that each kind of request in the table above gets its answer, `Vary` included; that a post without the
  antiforgery token gets 400 and no body (section 14); that the Content Security Policy is on every answer, a static
  file's too (section 15); and that a row's action, posted with the page's token and cookie, answers with the card,
  the toast and `HX-Replace-Url`. It sends the headers HTMX 4.0.2 sends, as the unit tests do, so it says nothing
  about what HTMX does with the answer.
- **What it needs from the application.** The factory's type argument is a class in the application, and a static
  class cannot be one, so `Program` is a sealed class with a private constructor. A database kept in memory under a
  name is shared by every host in the test process that uses the name, so the application reads the name from
  configuration, and each test's factory sets one of its own with `UseSetting` in `ConfigureWebHost`: a test that
  changes a record changes it for itself alone, and the tests can run side by side. One test proves it, by archiving
  an organization in one application and finding it still active in another.
- **A post carries the page's antiforgery token.** The factory's client keeps cookies, as a browser does. The test
  loads the page, which sets the antiforgery cookie, reads the token from the form's hidden field in the HTML, and
  posts it with the form's other fields. `AllowAutoRedirect = false` hands a redirect back as it came, so the test
  sees the 302 that a post without HTMX gets.
- **A browser test drives the pinned HTMX in a real browser.** Playwright for .NET
  ([Playwright](https://playwright.dev/dotnet/)), the `Microsoft.Playwright` package, drives one through the DevTools
  protocol. `Channel = "msedge"` launches the Microsoft Edge installed on the machine, so nothing is downloaded, and
  the tests need Edge wherever they run. Its `Microsoft.Playwright.MSTest` package depends on MSTest 2, so the tests
  use the library alone, with the repository's own MSTest. The application runs on Kestrel, since the test server
  has no port a browser can reach: `UseKestrel(0)` before `StartServer()` on the factory (ASP.NET Core 10), and the
  address from the server's `IServerAddressesFeature`. So it checks what the other tests cannot: the keyboard after
  a swap, a boosted link and Back, `revealed`, and a request given up for a newer one.
- **Each browser test opens a browser of its own, three ways.** With every script; with HTMX's file answered by an
  empty script (`IBrowserContext.RouteAsync` and `FulfillAsync`), as when it fails to load; and with script off
  (`JavaScriptEnabled = false`), under which `@media (scripting: none)` matches. Playwright's own queries and waits
  still run with script off, so one test, with the way as its data row, covers all three. A locator waits for what
  it names; a five-second default timeout (`SetDefaultTimeout`) makes a wait that finds nothing fail fast. What a
  request changed is read on the server, from the application's services (`factory.Services`).
- **Each browser test also checks the console.** A Content Security Policy violation and a script's error are both
  reported to it as errors, so a test that finds no error has met neither. A browser asks for `/favicon.ico` on its
  own, and an application that names no icon gets a 404 logged on every page: name one, or answer that request in
  the test. The browser logs every answer of 400 or more there too, a planned one such as a refusal's 403 (section
  25) included, so a test that expects one allows that line and no other. Tried: the first browser test found that
  404.
- **It holds answers back.** A route handler that waits before `ContinueAsync` holds a request's answer, and
  `IPage.RequestFailed` names the requests the page gave up. Tried: a filter typed twice while the first answer was
  held passed with the list's `hx-sync:inherited="this:replace"` (section 4), and failed with it taken out, since
  HTMX's own queue waits for the held answer instead of giving it up. A request that must take time, such as an
  upload whose progress is under test (section 18), is slowed through the browser's own network emulation:
  `Network.emulateNetworkConditions`, with an `uploadThroughput`, on a session from `NewCDPSessionAsync`.
- **Browser tests run one at a time.** Eight at once, each starting Edge and the application, slowed one another past
  five-second waits; alone, each takes about five seconds. So each says `[DoNotParallelize]`, and
  `[TestCategory("Browser")]`, which a run on a machine without Edge leaves out with
  `--filter "TestCategory!=Browser"`.
- **What no test covers is tried in the browser by hand:** which element a swap replaces, inheritance, focus, and
  the URL that is pushed. Read the request headers and the response body in the developer tools' network panel: the
  body holds the target's own outer element, and the target's `id` appears once on the page (workshop, "Checkpoint:
  Troubleshooting + Pattern Review"). To see what HTMX did with a request, set `htmx.config.logAll = true` in the
  console: it then logs every event it raises, with the element and the event's detail, until the page is loaded again.
  Errors and warnings are logged whether it is set or not (4.0.2 source, `#trigger`). One filter typed into a list
  logged 70 events, so set it just before the request in question and back to `false` after it. Then press Back and
  Forward after a few swaps. To see answers land out of order, wrap `window.fetch` in the page first: HTMX looks it up
  for each request (4.0.2 source, `#issueRequest`), so the wrapper can hold one answer back and release it after a newer
  one has landed.
- **Without HTMX is tried two ways.** Once with HTMX's script left out and the application's own still running, as
  when the file fails to load, and once with script turned off in the browser, which takes the application's own
  away too. A page reaches every action both ways. Removing a page's `<script>` elements stops the scripts but not
  the browser's scripting, so `@media (scripting: none)` still does not match; turn script off in the browser's
  settings, or through the DevTools protocol's `Emulation.setScriptExecutionDisabled` before loading the page.

## 7. Forms that post

A form, such as one record's edit form, that posts to its page's own `OnPostAsync`, with HTMX sending it from the
form itself.

- **What each request gets back** (the plan the workshop gives in "Checkpoint: Make It Production-Livable", with the
  answers HTMX 4 needs):

  | Request | Answer |
  |---|---|
  | A plain GET | `Page()` |
  | A plain POST that succeeds | `RedirectToPage()`, so that refreshing the next page does not post again |
  | A plain POST that is refused | `Page()`, with the messages and a status that says why |
  | An HTMX POST that succeeds | 204 No Content, with `HX-Location` naming the next page |
  | An HTMX POST that is refused | The form's partial, with the messages and the same status |

  The handler tells the two apart by section 3's test: the form's target is not the body, so HTMX sends
  `HX-Request-Type: partial`.
- **The form posts to one address, with HTMX or without it.**

  ```cshtml
  @{ string? action = Url.Page("./Edit", new { id = Model.Id }); }
  <form method="post" action="@action" asp-antiforgery="true" novalidate
        hx-post="@action" hx-target="#product-edit" hx-swap="outerHTML"
        hx-indicator="find button[type=submit]" hx-disable="find button[type=submit]">
  ```

  HTMX sends every field in the form, the antiforgery token among them, and Razor Pages checks the token as it would
  for a plain post. An `hx-post` pushes no URL unless told to (4.0.2 source, `#resolveHistoryAction`), so a refused
  save leaves the address bar and the history alone.
- **Antiforgery.** The form tag helper writes the token into a `<form method="post">` whose address it builds with
  `asp-page`, but not into one whose `action` is written by hand; `asp-antiforgery="true"` puts it back. Without the
  token Razor Pages answers 400 with an empty body, and HTMX 4 swaps an empty answer like any other; only an answer
  made of `<hx-partial>` content alone skips the main swap, unless `swapEmpty` says otherwise (4.0.2 source,
  `#processMainSwap`; [Swap options](https://four.htmx.org/docs#swap-options)). So unless the page stops that swap
  (section 14), the form vanishes without a message, and when a form disappears on save, look for its token first.
- **The form says `novalidate`, so that the server answers every refused save.** Without it the browser checks the
  form's own constraints before a plain post sends it, such as the format of a `type="email"` control, and HTMX 4
  makes the same check before it sends (section 10). The browser's message would stop the form, and the handler's
  answer, with the messages the form is drawn with, would never come.
- **A refused save answers 422 or 409, with the form's partial.** HTMX 4 swaps every status but 204 and 304
  (section 1), so the handler needs no `HX-Retarget` or `HX-Reswap`: 422 Unprocessable Entity when a value must change,
  409 Conflict when the record has moved on since the form was filled. A plain post gets `Page()` with the same status,
  which a browser shows like any page. HTMX raises `htmx:response:error` for each
  ([Events](https://four.htmx.org/reference/events)), and the browser's console lists each one as a resource that
  failed to load; both are expected. `this.Partial(name, this)` hands the page's `ModelState` to the partial
  (ASP.NET Core 10 source, `PageModel.Partial`), so the messages render with no helper.
- **The swapped element holds everything a refused save can change.** That is more than the form: a page header that
  shows the record's name, version and who changed it last belongs inside it too, so that a save refused because the
  record moved on shows the record as it is now. The handler reads the record again before it answers.
- **The cursor goes to the first field to fix.** After a swap HTMX focuses the first element with `autofocus` in the
  new content (4.0.2 source, `#handleAutoFocus`), as a browser does when it loads a page. The framework's tag helpers
  mark an invalid control with the class `input-validation-error`, but write no `aria-invalid`, no
  `aria-describedby` naming the message, and no `autofocus`. A tag helper of the application's own on `input`,
  `select` and `textarea` with `asp-for` can add all three from the view's `ViewData.ModelState`, the dictionary the
  framework's tag helpers read, running after them (theirs run at the order -1000) and giving `autofocus` to the first
  invalid control in the response only. It adds the message's `id` after any `id` already in `aria-describedby`,
  such as a hint's, rather than replacing it. A second, on `span` with `asp-validation-for`, gives each message the
  `id` the control names, built from the field's full name as the framework builds a control's `id`, prefix and index
  included, so that a repeated field's message has its own. An answer that must leave the keyboard alone, such as a
  check made as the user types, tells the first of these tag helpers so before the partial renders (section 13).
- **A required control says `aria-required="true"`, not `required`.** The framework's tag helpers mark a required
  field's control only with `data-val-required` (ASP.NET Core 10 source, `RequiredAttributeAdapter.AddValidation`),
  which a client-side validation script reads and neither a browser nor a screen reader does, so nothing tells a
  screen reader that the field is required. Another tag helper on the same controls, also running after the
  framework's, adds `aria-required="true"` wherever `data-val-required` is. A screen reader announces it as it would
  `required`, but it is no constraint, so it stops nothing, even in a form that left out `novalidate`. It leaves alone
  a hidden input, which is not read; a checkbox, which gets `data-val-required` for a `bool` that always has a value;
  and a radio, since what is required of radios is their group. A view that gave a control its own `aria-required`
  keeps it. A mark after the label, such as an asterisk drawn as generated content, carries empty alternative text,
  `content: " *" / ""`, or a screen reader reads it as part of the control's name. Tried in Edge: the accessibility
  tree named such a control by its label's text alone and said it was required.
- **A save that succeeds answers 204 with `HX-Location`, never a redirect.** `fetch` follows a redirect itself (4.0.2
  source, `#issueRequest` leaves `redirect` at its default), so HTMX would swap whatever the next page returns into the
  form's target. `HX-Location` makes HTMX GET the address and push it
  ([HX-Location](https://four.htmx.org/reference/headers/HX-Location), which asks for a 2xx answer), as a boosted link
  would: into `<body>`, with `HX-Request-Type: full`, so that the next page's handler returns the whole page, and
  setting the title (4.0.2 source, `#handleHeadersAndMaybeReturnEarly`, which reads the header before any swap). The
  status 204 says there is nothing to swap. `HX-Redirect` would reload the whole page instead.

  ```csharp
  private IActionResult ShowProduct(long id)
  {
      if (!HtmxHeaders.IsPartialRequest(this.Request))
      {
          return this.RedirectToPage("./Details", new { id });
      }

      // fetch would follow a redirect itself, and HTMX would swap the next page into the form.
      string url = this.Url.Page("./Details", new { id })
          ?? throw new InvalidOperationException("The product's page has no address.");
      HtmxHeaders.LoadPage(this.Response, url);
      return this.StatusCode(StatusCodes.Status204NoContent);
  }
  ```

  `PageModel` has no `NoContent()`; `StatusCode` gives the same result. The address comes from `Url.Page`, as a
  redirect's would. One taken from the request, such as a return address, is checked with `Url.IsLocalUrl` first:
  `LocalRedirect` makes that check for a redirect, and nothing makes it for a header.
- **A save that another save overtook.** When the form carries the record's version, for optimistic concurrency, and
  the record has moved on, the form comes back with 409 and keeps the values being edited, so no work is lost. Under
  each field whose saved value differs, it shows the saved value, tied to the field by `aria-describedby`; above the
  form, apart from any field's own message, a message names who saved and says that saving again replaces what they
  saved. The form now carries the saved version, so saving again replaces that version and only that one: a save
  that lands in between is refused the same way, because every save is checked against the version it carries. This
  answer keeps the user's work; an application that would rather start again from the saved values, or merge the
  two, answers 409 the same way and draws its own choice. Whichever it draws, remove the posted version from
  `ModelState` before setting the new one on the input model: a tag helper writes the value that was posted ahead of
  the model's.
- **A refused save puts the keyboard where the answer needs it.** A 422 gives it to the first invalid field, as above.
  A 409 marks no field invalid, and `hx-disable` has taken it from the Save button (below), so the answer gives it to
  the message above the form, made focusable with `tabindex="-1"`. When the record was archived after the form was
  shown and the answer draws an alert in place of the form, the alert takes it the same way. Each mark comes from a
  flag the handler sets for that answer alone, so the same partial drawn as the page loads takes the keyboard nowhere
  (Principles); without HTMX the browser follows the same `autofocus` as the page loads.
- **A submit button that is busy.** The form is the request's source, so HTMX marks the form with `htmx-request`
  unless told otherwise. `hx-indicator="find button[type=submit]"` marks the button instead, and
  `hx-disable="find button[type=submit]"` disables it while the request runs, which also stops Enter in a field from
  sending the form again: HTML's implicit submission does nothing when the default button is disabled. `find` is HTMX
  4's selector for the first matching descendant
  ([Extended selectors](https://four.htmx.org/docs#targeting-with-extended-selectors)), and `findAll` for every one. A
  form whose rows have buttons of their own starts with a hidden default button (section 17), which `find` would find:
  there `hx-indicator` names Save by its `id`, and `hx-disable="findAll button[type=submit]"` disables every submit
  button in the form, the hidden one with them. `hx-disable` costs the focus: a
  disabled button loses it, and HTMX can put back only an element that had it (section 8). On a form whose answer
  sets `autofocus` that does not matter. On a one-button form whose answer replaces the button, such as Archive,
  leave `hx-disable` off so that the focus comes back by `id`, and keep a repeat harmless in other ways. A busy style
  keyed on `htmx-request` shows that the request is running, and `pointer-events: none` in it stops a second click,
  but not a second Enter or Space on the focused button: that request joins the form's queue behind the first
  (section 4), and is sent once the first has its answer. That answer has replaced the form and its target by then,
  so the repeat's own answer is thrown away (4.0.2 source, `#issueRequest`, which returns when the target is no
  longer in the page), but the server still gets it. `hx-sync="this:drop"` on the form drops it instead
  (`RequestQueue.admit`). Tried: with Archive's first answer held, a second Enter sent a second Archive once the
  first answered; with `hx-sync="this:drop"`, one only; either way the page showed Restore with the keyboard on it.
  What makes a repeat safe is the server: the action names the state it leads to, so a repeat finds the record
  already there and changes nothing, as an Archive of an archived record does, with no Undo to offer, and an action
  that would do harm twice carries the record's version (section 11). No handler counts on a
  button being disabled. The busy button says `aria-busy="true"` too, from the script in section 4.
- **A button that acts on the record posts to a named handler**, named for what it does. A browser form can only GET
  or POST, so an action such as Archive is a one-button form posting to `?handler=Archive`, answered by
  `OnPostArchiveAsync`, and its opposite, Restore, is a handler of its own beside it.
  `Url.Page("./Details", "Archive", new { id })` writes the address for
  both `action` and `hx-post`, and the handler binds the route's values as the GET handler does. `?handler=Archive` in
  the network panel leads straight to the method (workshop, "Checkpoint: Make It Production-Livable"). HTMX 4's
  `hx-delete` would leave out the form's fields (section 1), and the token with them, so the form posts.
- **Handlers that several pages share can live on a base page model.** Razor Pages finds the handlers an abstract
  base class declares on every page that inherits it, so the tabs of one record, each a page with its own URL, share
  actions such as Archive and Restore, while each posts to its own address and answers with its own content. It is
  one way to share them, the one that needs no wiring; what the handlers do lives in a service either way, so a page
  that cannot inherit calls the service from a handler of its own.
- **A form inside a `<dialog>` posts like any other.** The dialog opens with `commandfor` and `command="show-modal"`,
  which need no script, and its form says `hx-post` as any form does. When the answer replaces the element that holds
  the dialog, the modal dialog leaves the document with it, and nothing is left inert. Without HTMX the post
  redirects, and the next page loads with the dialog shut.

## 8. More than one target

One answer that replaces a page's main content and also puts something elsewhere, such as a toast with Undo in a
region of the layout after an action on the page.

- **One response, two places.** The answer renders the main content first, then the extra content inside
  `<hx-partial hx-target="#toasts" hx-swap="innerHTML">`. HTMX 4 rewrites each `<hx-…>` tag as a
  `<template hx type="…">` before it parses the answer (4.0.2 source, `#makeFragment`), swaps the main content into
  the request's target, then each partial into its own target with its own swap (`#processPartials`). Razor writes
  `<hx-partial>` through unchanged, so no `<template>` needs writing by hand. A partial names its own target and swap,
  so the extra content needs no `id` that matches an element on the page, as an `hx-swap-oob` element would
  ([Multi-target updates](https://four.htmx.org/docs#multi-target-updates)).
- **The page renders the same pieces.** The answer is a partial that holds two partials: the main content, which the
  page renders too, and the toast, which the page renders into the layout's region through a section
  (`@section Toasts`). The region sits empty in the layout, so a live region (`role="status"`) is in place before any
  toast arrives, and screen readers announce each one.
- **Replace the region's content, never add to it.** `hx-swap="innerHTML"` leaves one toast at a time, so the only
  Undo on screen is the one for the last action. That is a choice about what the user sees, not what keeps an Undo
  safe: an Undo is an ordinary action, and its handler checks it like any other.
- **Without HTMX the extra content waits for the redirect.** A plain post answers with `RedirectToPage()`, as section
  7 says, and leaves the toast's message in `TempData`; the page's GET handler reads it there, and a read removes it,
  so refreshing the page does not show it again. Undo is a real form, so it works the same way.
- **The focus survives the swap by `id`.** Before a swap HTMX notes the focused element if it has an `id`, and after
  it focuses the element in the document with that `id` (4.0.2 source, `#insertContent`). Give two buttons that undo
  each other, such as Archive and Restore, one `id` between them, and the keyboard stays on the button that undoes
  what was just done.
- **An Undo that needs more than the record's identifier carries it in its address.** For example, a roll-back's Undo is
  another roll-back, so its address holds the version to go back to and the version it starts from
  (`?handler=RollBack&to=2&version=3`); a POST handler's parameters bind from the query string as they do from a form.
- **The toast outlives the view it was offered from.** It sits in the layout, outside anything a list's paging or
  filter replaces, so Undo can be pressed after the list has moved on. Its address holds the view where the action
  ran (section 9), so its answer draws that view, and the handler names that view's address in an `HX-Replace-Url`
  header. HTMX puts the address in place of the current one, loading nothing and adding nothing to the history
  (4.0.2 source, `#resolveHistoryAction`), so the address bar and the page agree again (Principles). Since the
  address can change, the Undo's target holds everything that carries the list's state, as paging's does (section
  9). An action sent from the page names the address already shown, which changes nothing. Tried in a browser:
  without the header, an Undo pressed after Next drew the first page under the second page's address.

## 9. Actions on a row

An action, such as Archive or Restore, on one row of a paged list, where the list may sit under a header whose own
actions post to the page's address.

- **The row's form posts to the list's own address.** Its `action` and `hx-post` are the list's current URL, its
  state included, with the handler and the row's identifier added (`?after=42&item=43&handler=ArchiveItem`).
  The POST handler binds where the list is from the query string through the same
  `[BindProperty(SupportsGet = true)]` model as the GET handler, reads the same page again, and answers with the
  list's partial (workshop, Lab 4). The identifier rides in the address, not in a hidden field, so the toast's Undo
  (section 8) is an address and nothing more.
- **The URL stays.** `hx-post` pushes nothing, so the address bar keeps the list's URL, which still loads the same
  page. Without HTMX the handler redirects to that URL (section 7), and the toast waits in `TempData` with the target
  its Undo replaces, since that is no longer the page's main content.
- **A form that says `hx-post` is not boosted.** Inside a container with `hx-boost:inherited`, HTMX sets up every
  element that names its own request first, and boosts only the links and forms not yet set up (4.0.2 source,
  `process` and `#maybeBoost`). The row's form keeps the container's inherited swap unless it names its own
  `hx-target`.
- **Whatever carries the URL's state is drawn again when the URL changes.** A form outside the list that posts to the
  page's address, such as Archive in the record's header, carries the list's state too. A Previous or Next that
  replaced only the list would leave that form posting from the old page, so paging replaces the list and the header
  together. An action on a row leaves the URL as it was, but its toast's Undo can be pressed after Next, and its
  answer changes the URL back (section 8), so the action and its Undo replace what paging replaces. Tried in a
  browser: an Undo that replaced only the list drew the first page while the header's forms still posted from the
  second. Choose each target as the smallest element that holds everything the request changes.
- **A row's menu is a popover, and its form posts like any other.** The answer replaces the list, the open popover
  with it, and the menu closes.
- **`autofocus` puts the keyboard back on the row.** The button pressed was inside the menu, and the answer's menu is
  closed, so putting the focus back by `id` would find a hidden button. The answer marks the row's menu button
  `autofocus` instead: after a swap HTMX focuses the first `[autofocus]` in the new content (4.0.2 source,
  `#handleAutoFocus`), and it does so after putting focus back by `id` (`#insertContent`), so the row's button takes
  the focus even when the toast's Undo sent the request.

## 10. A field HTMX enhances

A field with many choices: a select of every choice without HTMX and, with it, a richer field whose picker, a dialog
with a filter box over a list of radio buttons, narrows the choices as you type.

- **The plain control comes first, and HTMX swaps it as the page loads.** The page draws a control that works
  without script, such as a select of every choice, in an element that says `hx-get`, `hx-trigger="load"` and
  `hx-swap="outerHTML"`. HTMX asks for the enhanced field as soon as it processes the page, and the answer replaces
  the plain one, keeping its `id`. Both post the value under the same name, so the handler binds it the same way. The
  load's address carries the value the control holds, since a GET sends nothing from the form around it
  ([Input values](https://four.htmx.org/docs#input-values); 4.0.2 source, `#handleTriggerEvent`).
- **An answer to HTMX can draw the enhanced field at once.** When HTMX sent the request, as for a refused save, it is
  known to be there, so the answer draws the enhanced field straight away and the page makes no second request.
- **A picker with a form of its own sits outside the form it fills.** A form inside another is not HTML, so the
  picker's dialog follows the edit form, and the field inside the edit form keeps the value in a hidden input. The
  picker's form answers with the field, as the main content, and a new dialog in an `<hx-partial>` (section 8); the new
  dialog replaces the open one, which closes it (section 7).
- **`hx-include` of a container sends the named controls inside it**, a radio or a checkbox only when it is checked
  ([hx-include](https://four.htmx.org/reference/attributes/hx-include); for the radio and the checkbox, 4.0.2 source,
  `#collectFormData` and `#addInputValues`). The filter's input sends its own value, and
  `hx-include` naming the list sends the radio that is checked, so the list comes back with it still checked.
- **HTMX 4 checks a form with the browser's own validation before sending it**, unless the form says `novalidate`
  ([Form validation](https://four.htmx.org/docs#form-validation); for `novalidate`, 4.0.2 source,
  `#createRequestContext` and `#collectFormData`). Radios marked `required` stop an empty choice with
  the browser's message, and nothing is sent. That spares a request and proves nothing: the handler still validates
  what it binds, since a request need not come from the browser. The button that sent the form adds its own name and
  value, so `name="choose" value="true"` tells the handler a choice was made, and its answer marks the field's button
  `autofocus` to put the keyboard back there (section 9).
- **Enter in the picker's filter sends the picker's form**, because the filter is one of its fields. By then the list
  has kept up with the typing, so Enter chooses the checked radio, and with none checked the browser asks for one.
- **The picker's filter and Choose share the form's queue.** The filter says `hx-sync="closest form:replace"`, so the
  newest filter replaces one still running, and Choose, the form's own request, waits behind a filter already on its
  way instead of racing it ([hx-sync](https://four.htmx.org/reference/attributes/hx-sync); section 4).

## 11. An action that cannot be undone

An action such as a permanent delete: a confirm dialog when the action is allowed, a dialog that says why when it is
not, and the list afterwards, with a toast.

- **Ask first in a `<dialog>` with its own form, not with `hx-confirm`.** An action that can be undone runs at once
  and offers Undo (section 8); only one that cannot asks first. `hx-confirm` asks with the browser's `confirm()`
  ([hx-confirm](https://four.htmx.org/reference/attributes/hx-confirm)), after a cancelable `htmx:confirm` event,
  and only when HTMX sends the request (4.0.2 source, `#issueRequest`), so without HTMX the form posts unasked. A
  `<dialog>` opened by a `type="button"` with `commandfor` and `command="show-modal"` asks with HTMX and without it,
  and its form posts like any other (section 7); on a browser without invoker commands, section 28 reaches the same
  form through a page. The safe choice says `autofocus`, which a modal dialog focuses as it opens (HTML's
  [dialog focusing steps](https://html.spec.whatwg.org/multipage/interactive-elements.html#dialog-focusing-steps)),
  so a key pressed at once does no harm.
- **A dialog opened from a menu gives the keyboard back to the menu's button.** A modal dialog that closes gives the
  focus back to the element that had it when the dialog opened (HTML's
  [close the dialog](https://html.spec.whatwg.org/multipage/interactive-elements.html#close-the-dialog) steps). But
  opening it hides every open popover the dialog is not inside
  ([`showModal()`](https://html.spec.whatwg.org/multipage/interactive-elements.html#dom-dialog-showmodal)), so a
  button in a row's menu that opens a dialog is out of reach by the time the dialog closes, and Cancel, Escape and a
  request that fails (section 14) leave the keyboard nowhere. The application's script listens for `click` on
  `document`, and when the button pressed says `command="show-modal"` inside a popover, it first focuses the button
  that opens the popover, the one whose `popovertarget` names it. A button's command runs only after the click's
  listeners ([dispatch](https://dom.spec.whatwg.org/#concept-event-dispatch)), so the dialog opens with that button as
  the one to give the keyboard back to. Tried in a browser: Cancel left the focus on the body before, and on the row's
  menu button after.
- **The dialog's form carries the version it shows.** The handler refuses a request from an out-of-date dialog, as it
  refuses a save from an out-of-date form (section 7), so a confirmation never removes a record that has changed
  since it was asked for.
- **The page knows before it asks whether the action is allowed.** When the record cannot go, as when other records
  still name it, the page draws the same button with a different dialog: one that says why and what to do instead,
  closes with `<form method="dialog">`, and posts nothing. The handler checks again when the action is sent, since the
  page may be out of date, and answers a refusal as an action that can be undone answers one, with the page's
  content and a toast that says why (section 8). The answer replaces the element that holds the dialog, which closes
  it (section 7).
- **Success leaves the page, so the toast waits in `TempData`, with HTMX too.** The record's page is gone, so the
  handler answers as a save does (section 7): a redirect without HTMX, and 204 with `HX-Location` naming the list with
  it. Either way it leaves its toast in `TempData`, with no Undo. `HX-Location` makes HTMX GET the list with
  `HX-Request-Type: full` (4.0.2 source, `#handleHeadersAndMaybeReturnEarly`), and that `fetch` sends the
  application's cookies, since `credentials` is `"same-origin"` by default
  ([hx-config](https://four.htmx.org/docs#per-request-configuration-with-hx-config)), the `TempData` cookie among them
  ([TempData](https://learn.microsoft.com/aspnet/core/fundamentals/app-state#tempdata)), so the list's whole page
  shows the toast.
- **The list takes the toast only for its whole page.** A partial answer has no toast region to put it in, so the
  list's GET handler reads `TempData` after it has decided to answer with the page (section 3), and a swap of the
  list's card never spends a toast it cannot show. Leaving a toast and taking it belong in one small class that the
  record's pages and the list share, so the keys are written once.
- **Testing.** A test of the delete that HTMX sent asserts 204, `HX-Location` naming the list, and the message in
  `TempData`; the list's test leaves a message in `TempData` and expects it shown for a request with no HTMX headers
  and for a history restore, and not for a partial one. A page model that reads or writes `TempData` gets a
  `TempDataDictionary` over a stand-in `ITempDataProvider` in its test, as the framework would give it one.

## 12. An action that takes its row out of the list

An action on one row that takes the row out of a paged list, such as a permanent delete from the row's menu after a
confirm dialog (section 11) or an archive from a list of active records only, whose answer draws the list again
without it, and the Undo that puts the row back.

- **Read the page again from the same cursor.** The dialog's form posts to the list's own address, its state
  included, as a row's action does (section 9), and the handler reads the page that address names once the action has
  run. With key-based paging the cursor names a row outside the page, so the page closes up around the gap. Read
  forwards, from `after` or from the start, the rows after the one that left move up and the page fills from the
  next, and only the last page comes back a row short. Read backwards, from `before`, the rows before it move down
  and the page fills from the one before, and a page that reaches the start of the list shows the first page whole
  (section 4). A page left with no row is a cursor that leaves nothing to show, and the list's own rule for one
  decides what is shown, such as its first page, so the answer needs no rule of its own. The workshop goes back a page
  instead (Lab 4), which paging by page number needs and paging by key does not.
- **The target holds every count the row was in.** An action that leaves its row in the list, such as Archive among
  rows that show archived ones, changes the list alone. One that takes the row out also changes any count of the
  list's records shown outside it, such as a count on a tab's label, so its target is the smallest element that holds
  the list and the count (section 9): here the element Previous and Next replace, which holds both.
- **Read the row's place before the action.** Once the row has gone, the page read again does not hold it, so the
  handler reads the page as it was shown first, for the place the keyboard goes back to and, for a delete, the name
  its toast gives. An action that can be undone reads the name from the record instead, after the action, because
  its Undo, sent from the toast, can be for a row that neither page shows.
- **The keyboard goes to the row now in its place.** The row's menu button, where the keyboard was before the menu
  opened, went with the row, so the answer marks `autofocus` on the menu button of the row now at the same place, or
  of the last row when the page is shorter (section 9). When no row is left it marks a heading inside the target,
  made focusable with `tabindex="-1"`: the list's own, or the empty list's when the page's heading is outside the
  target, since HTMX looks for `[autofocus]` only in the new content (below). An action that leaves its row on the
  page, such as an archive in a view that shows archived records too, or a refused one, keeps the keyboard on the
  row's own menu button, wherever the row now is.
- **After Undo, the keyboard goes to the row that came back.** Undo was pressed in the toast, so HTMX first puts the
  keyboard back on the new toast's Undo by `id` (section 8), then moves it to the `[autofocus]` the answer marks
  (section 9): the menu button of the row that came back, which the handler finds on the page read again, whether or
  not the page shown held it. A row can come back on another page, as when the list is sorted by when each record
  last changed and the Undo has just changed it. The answer then marks nothing, and the keyboard stays on the new
  toast's Undo, whose message names the record. Both were tried in a browser.
- **The rows' dialogs come after the table.** After a swap HTMX focuses the first `[autofocus]` in the new content
  only, whether or not it can take the focus (4.0.2 source, `#handleAutoFocus`). Each dialog's safe button says
  `autofocus` (section 11), and a button in a closed dialog cannot take the focus, so a dialog earlier in the content
  than the row's menu button keeps the button from getting it.
- **One dialog for each row, opened from its menu.** The menu's last item is a `type="button"` with `commandfor`
  naming the row's dialog, whose `id`, like the menu's, is built from the row's record. Showing a modal dialog hides
  the open popovers that are not its ancestors (HTML's
  [showModal()](https://html.spec.whatwg.org/multipage/interactive-elements.html#dom-dialog-showmodal) steps), so the
  menu closes as the dialog opens. The dialog's form carries the version the row shows (section 11), so the list's
  rows carry each record's version.
- **Without HTMX** the dialog opens the same way, and its form, or the row's own for an action that can be undone,
  posts. The handler redirects to the list's address, which reads the same page without the row, with the toast
  waiting in `TempData` (section 8); its Undo is a form too, and is redirected the same way.
- **Testing.** A stand-in service that leaves a deleted record out of every page it answers afterwards lets a page
  test see the page read again: the row is gone, the row after it takes the focus, the last row does when the deleted
  row was last, and the heading does when it was the only one. For an action that can be undone, a stand-in whose
  pages hold only the records with the status a request asks for, and that applies each archive or restore it
  answered as done, lets a test see the row leave and come back, and the toast's Undo address keep the view.

## 13. A field checked as you type

One field whose rule needs the server, such as a name no other record may have, checked while the user types, with
the save still the check that counts (workshop, Lab 3).

- **The field posts to a handler of its own.** The input says `hx-post` with the page's own address and a handler
  named for the check, such as `?handler=CheckName`, written with `Url.Page` as any address is. A check changes
  nothing and still posts: the handler binds and validates the form as the save does, what is typed stays out of the
  address and the server's logs, and no cache keeps an answer. An `hx-post` from an element inside a form sends the
  whole form, the antiforgery token among it, with no `hx-include`; a GET or a DELETE sends only the element's own
  value (4.0.2 source, `#handleTriggerEvent`).
- **The handler checks that field alone, and answers 200.** It reads the field's state in `ModelState`: a value that
  fails the field's own rules, such as an empty name, keeps their message and is not looked up; one that passes is
  put to the service, which offers the rule as a question of its own, such as whether another record has the name,
  leaving out the record being edited. Other fields' messages are ignored, since only this field is drawn again. The
  answer is 200 whatever it finds, because the check worked; a 422 would raise `htmx:response:error` and log a failed
  resource at every pause in the typing (section 7). The save's refusal for the same rule takes its message from the
  same place, so the two cannot word it differently.
- **It goes after a pause, and at once when the user leaves the field:**
  `hx-trigger="input changed delay:500ms, change"`. `changed` skips a check of the value already checked, such as
  after a key typed and deleted again.
- **The answer updates the field in place:** `hx-target="closest [data-field]"` and `hx-swap="outerMorph"`. The
  field carries `data-field`, a hook of its own, since a class belongs to the page's look and may change. The field
  is the smallest element that holds everything the check changes: the input's error class, `aria-invalid` and
  `aria-describedby`, and the message. `outerHTML` would replace the input being typed in, and HTMX would put the
  focus and the caret back by `id` (section 8) into an input holding the value as it was sent, so keys typed while
  the check was on its way would be lost. A morph keeps each element and copies the answer's attributes onto it,
  writing the `value` attribute every time but the value itself only into an input that does not have the focus
  (4.0.2 source, `#copyAttributes`). Keeping the message element lets it be a live region too: with
  `aria-live="polite"` a screen reader reads a message that appears or changes in it, while one already in a region
  put in place of another is generally not read
  ([ARIA live regions](https://developer.mozilla.org/docs/Web/Accessibility/ARIA/Guides/Live_regions)).
- **Leaving the field sends one more check, because of that rule.** A check sent before the last keys were typed,
  answering after the user has left the field, would set the value back to what it was sent with. The `change` that
  leaving fires sends the whole value at once, and it replaces the check still on its way (below), whose answer is
  then never swapped. Tried in a browser by holding an answer back (section 6): without `change`, the answer took the
  last keys away, and no check sent them again, since `changed` found the value it left already checked.
- **One queue on the input, so the newest check wins:** `hx-sync="this:replace"`. Each check aborts the one still
  running (section 4). The form's queue would not do. A check that replaces on it would abort a save already running
  when a key is pressed; one that says `abort`, which a save aborts in turn, is also dropped while another check
  runs (4.0.2 source, `RequestQueue.admit`), leaving the message for an older value. Apart, the check and the save
  wait for nothing. A check that answers after a save's answer has redrawn the form lands in the old field, out of
  the page by then, because the target is resolved as the request is made (4.0.2 source, `#createRequestContext`);
  after a save that goes to another page, the same.
- **The answer moves no focus.** HTMX focuses the first `[autofocus]` after a morph as after any swap (4.0.2 source,
  `#insertContent` and `#handleAutoFocus`), and the tag helper that gives it to a refused save's first invalid field
  (section 7) would give it to this one, pulling the keyboard back from wherever the user has gone. The handler marks
  its answer as one that moves no focus, and the tag helper then gives `autofocus` to no control (Principles).
- **One partial draws the field for the page and for the check** (section 3). The form's fields partial renders the
  field's own, and the check answers with that partial and the same model, its check address included, so the morph
  finds every attribute as it was and changes only what the check found.
- **A field that shows what the check cannot know is not checked while it does.** When a refused save shows another
  save's value under the field (section 7), the check's answer could not draw that value, and the morph would take
  it off the page. The form leaves the check off until it is drawn without that value; carrying the value in the form
  for the check to draw is the other way.
- **The check is advice.** Another user can take the name between the check and the save, so the save checks again
  and its refusal is the rule. Without HTMX the save is the only check, and the page lacks nothing it needs.

## 14. An answer the page did not plan for

A request that gets an error the page has no content for, such as a 500 or the 400 a stale antiforgery token gets,
or no answer at all, because the server took too long or the connection was lost.

- **A planned answer has content made for its target.** Every answer a handler means to give is content for the
  request's target, a refused save's 422 or 409 (section 7) and a refused action's 403 (section 25) among them.
  Anything else was not planned: an error status with an empty body, such as `BadRequest()` or the 400 for a missing
  or stale antiforgery token (section 7), and any 5xx, whose body, if it has one, is an error page built for the
  whole window, or in Development the developer exception page. HTMX 4 swaps those like any other answer (section
  1): an empty one empties the target, or with `outerHTML` removes it, and an error page lands inside the target,
  layout and all.
- **A handler answers HTMX with content for the target, a missing record included.** A record's tab that HTMX asks
  for, as by its list's Next, may find the record gone, and the page that says so is a whole page. So the handler
  answers 204 with `HX-Location` naming the tab's address, as a save does (section 7), and HTMX loads that page in
  place of the one shown, where its 404 content is the whole body. Without HTMX it answers the page with 404, as
  before. A unit test asserts the 204 and the address.
- **The application's script stops the swap.** It listens on `document` (section 2). `htmx:before:swap` carries the
  request's context, `ctx`, with the answer's status and text; calling `preventDefault()` returns before anything is
  swapped and before the history is updated (4.0.2 source, `swap`). `htmx:error` covers no answer: HTMX raises it
  with `ctx` when `fetch` fails or its own timeout aborts the request, but not when `hx-sync` replaces one (4.0.2
  source, `#issueRequest` and `#initTimeout`). Then `ctx.response` is missing, and `ctx.request.signal.reason` is
  `"timeout"` when HTMX gave up waiting. An error in an `hx-on` handler raises `htmx:error` too, without `ctx`.

  ```js
  const unplanned = (ctx) => {
    const status = ctx.response?.status ?? 200;
    if (status < 400 || ctx.request.headers["HX-History-Restore-Request"]) return false;
    return status >= 500 || ctx.text.trim() === "";
  };
  document.addEventListener("htmx:before:swap", (event) => {
    if (unplanned(event.detail.ctx)) {
      event.preventDefault();
      fail(event.detail.ctx); // the toast and the keyboard, below
    }
  });
  document.addEventListener("htmx:error", (event) => {
    if (event.detail.ctx) fail(event.detail.ctx);
  });
  ```

  The test cannot tell a handler's 4xx from one with a body that something in front of the application wrote, such
  as a proxy's 413 for an upload that is too large; an application behind one adds that status to the test.
- **Neither `htmx.config.noSwap` nor `hx-status` is enough.** Both set the swap to `none`, and HTMX still runs the
  swap with nothing to put in, history update included (4.0.2 source, `#handleStatusCodes` and `swap`). Tried in a
  browser: with `"5xx"` in `noSwap`, a 503 answering a boosted Next left the list as it was and pushed the next
  page's address. And `hx-status` is one more attribute on every element, where the listener covers every request,
  including an answer from a proxy, which no handler wrote.
- **Back and Forward show the error page.** A history restore has already changed the address, so its answer is
  swapped in as it came, the whole error page, as the browser would show it without HTMX. Its request says
  `HX-History-Restore-Request` (4.0.2 source, `#restoreHistory`).
- **A toast says what happened and what to do.** The script puts one of three toasts in the toast region, replacing
  what it holds (section 8): one for an answer the page did not plan for, one for no answer within the timeout, one
  for no connection. A failed POST may have done its work anyway, as when the 500 comes after the save or the
  timeout after the server finished, so the first two say that it may not have been done and ask for the page to be
  reloaded; the third asks for the connection to be checked. The words belong to the page, not the script: the
  layout writes each toast through the toast's own partial into a `<template>`, and the script copies one out.
  Without script none of this runs, and the browser shows the error page itself.
- **The keyboard stays, so trying again is pressing the same control.** Nothing was swapped, so the focus is still
  on the control that sent the request, unless `hx-disable` turned it off for the request (section 7): a disabled
  button loses the focus to the body, and HTMX turns it on again only after these events' listeners have run (4.0.2
  source, `#issueRequest`). The script waits for that with `setTimeout`, then gives the focus back to the button that
  sent the form, `ctx.sourceEvent.submitter`, if the focus is still on the body: a user who has moved on keeps their
  place.
- **A request from a dialog closes the dialog, as Cancel would.** A modal dialog makes the rest of the page inert and
  its backdrop covers the toast, which could then be neither seen nor announced. Closing it gives the keyboard back
  to whatever opened it (section 11).
- **Tried in a browser** by wrapping `window.fetch` (section 6): an answer of 500 or 503, with an error page and with
  an empty body; a promise that settles only when the request's signal aborts, with `htmx.config.defaultTimeout`
  set to a fraction of a second; and a rejected promise, as `fetch` gives when the server cannot be reached. Then
  for real: a row's form with its antiforgery token changed got a 400 with an empty body, and stopping the server
  lost the connection. Each left the page and its address as they were, with the toast and the keyboard as above.

## 15. A Content Security Policy

A response header that tells the browser what a page may load and run. Razor encodes what a page writes, and
`hx-ignore` fences off what it cannot (Principles); the policy is the second line, so that markup that got in anyway
can neither run a script nor send what the page holds to another site
([Content Security Policy](https://developer.mozilla.org/docs/Web/HTTP/Guides/CSP)).

- **HTMX 4 needs nothing relaxed.** HTMX and the application's own script load from files (section 2), so a policy
  that runs only the scripts that carry the response's nonce, takes stylesheets from the application alone, makes
  HTML from a string only through HTMX's Trusted Types policy, and has neither `'unsafe-inline'` nor
  `'unsafe-eval'`, leaves every pattern in sections 2 to 26 working. The indicator styles HTMX adds come from a
  stylesheet it constructs in script (4.0.2 source, `#initRequestIndicatorCss`), which the browser applied under
  `style-src 'self'`. The policy in full, with a new nonce in each response:

  ```text
  default-src 'none'; script-src 'nonce-{nonce}'; style-src 'self'; img-src 'self'; form-action 'self';
  frame-ancestors 'none'; base-uri 'none'; require-trusted-types-for 'script'; trusted-types htmx default;
  connect-src 'self'
  ```

  `default-src 'none'` refuses whatever no other directive allows. `connect-src` covers HTMX's requests, which it
  sends with `fetch`. `form-action`, `frame-ancestors` and `base-uri` do not fall back to `default-src`, so each is
  written out: forms post only to the application, no other site shows its pages in a frame, and no `<base>` element
  changes where relative addresses lead.
- **Scripts are named by a nonce, not by `'self'`.** `script-src 'self'` runs any file the application's own address
  serves as a script, such as a file a user uploaded. A nonce runs only the scripts the page names: each response
  gets 128 random bits of its own, which the header names as `'nonce-…'` and the layout writes on each of its
  `<script>` tags as `nonce`, so a script that got in without it never runs. The browser empties the attribute as
  the page loads, so no script can read the nonce to hand it on. A page HTMX loads, by Back, Forward or a boosted
  link, needs no new nonce: HTMX drops the answer's `<head>`, where the scripts are (section 2), so the page keeps
  the scripts it first loaded. A page with a nonce is not output-cached: an output cache answers with the response
  it stored, its policy header included, so every request it answers gets the same nonce for as long as the page is
  cached, and a nonce that does not change is no secret. Tried: the second request for a cached page got the first
  one's nonce, in the header and on the scripts alike.
- **No `'strict-dynamic'`.** It trusts every script that a trusted script creates, and HTMX creates one for each
  `<script>` in an answer it swaps in (4.0.2 source, `#processScripts`), so under it any script in an answer runs.
  Tried: under a nonce with `'strict-dynamic'`, a script in an answer that HTMX gave its text ran, and nothing was
  reported; under the nonce alone the policy refused it (`script-src-elem`).
- **Trusted Types send every string of HTML through HTMX's policy.** `require-trusted-types-for 'script'` makes the
  browser refuse a string written where it becomes HTML or script, such as `innerHTML` or a parser, unless a Trusted
  Types policy made it, and `trusted-types htmx default` lets the page make two policies, by those names
  ([Trusted Types](https://developer.mozilla.org/docs/Web/API/Trusted_Types_API)). HTMX 4 parses every answer
  through a policy's `createHTML` (4.0.2 source, `#parseHTML`) and gives each script in an answer its text through
  its `createScript` (`#processScripts`); with no policy given, it hands the string on as it is, which the browser
  refuses, so every swap fails. It copies each script's other attributes as strings, with `setAttribute`, and a
  script's `src` is a script address, which the browser hands to the policy named `default`, or refuses, failing the
  whole swap. An extension gives HTMX its policy, and makes the default one, from a file the layout loads after HTMX
  and before anything is swapped:

  ```js
  if (window.trustedTypes && window.htmx) {
    const policy = trustedTypes.createPolicy("htmx", {
      createHTML: (html) => html,
      createScript: () => "",
    });
    trustedTypes.createPolicy("default", { createScriptURL: () => "" });
    htmx.registerExtension("trusted-types", { init: (api) => api.initSecurity(policy) });
  }
  ```

  `createHTML` passes the answer on: it is the application's own, whose text Razor encoded, and the policy is what
  makes HTMX the only way in for HTML. `createScript` gives a script no text, and the default policy gives a script
  from a file an empty address, which the browser never asks for, so a script in an answer never runs, under any
  policy. The default policy makes script addresses and nothing else, so a string that would become HTML or script
  text still has no way in but HTMX's. Neither throws: HTMX parses an answer before it raises `htmx:before:swap`
  (4.0.2 source, `swap`), so a throw would fail an error page that holds a script before section 14's listener
  could stop it. A browser without Trusted Types enforces neither the directives nor the policies. Tried: with the
  extension's file answered empty, every browser test that uses HTMX failed, no swap taking place; with it, every
  one passed with no violation. Without the default policy, a boosted link whose answer held a script from a file
  failed its swap (`TrustedScriptURL`) and showed section 14's toast; with it, the page loaded, the script came in
  with an empty `src` and its file was never asked for.
- **Nothing in the markup is code.** No `<script>` without `src`, no `onclick` or other handler attribute, no
  `<style>` element and no `style` attribute: a look goes in a class in a stylesheet, and behavior in the
  application's script, listening on `document` (section 2). A `<template>` that the script copies out (section 14)
  is markup, and needs nothing.
- **A style set from script is taken off before a swap replaces its element.** Script may set `element.style`, which
  the policy allows. But HTMX writes an element's `class`, `style`, `width` and `height` onto the one with the same id
  that replaces it, with `setAttribute`, for transitions (4.0.2 source, `#Qe` in the minified file), and the policy
  refuses that `style`. On `htmx:before:swap`, remove the attribute from an element the swap will replace. Read it with
  `hasAttribute` first: Chromium writes a style set from script to the attribute only when it is read, and removing one
  not yet written leaves an empty `style` that HTMX copies all the same. Tried: a toast region raised by script was
  reported on the next boosted link, and no longer once its style was taken off this way.
- **No page uses what HTMX compiles from a string.** HTMX 4 builds a function from an attribute's text for `hx-on`, a
  trigger filter such as `click[shiftKey]`, a `js:` value in `hx-vals`, `hx-headers` or `hx-confirm`, and a `js:`
  request address (4.0.2 source, `#executeJavaScript` and the methods that call it). Each needs `'unsafe-eval'`, which
  would let a script that got in compile more, and Trusted Types refuse each too. Under the policy each throws an
  `EvalError`, so its handler never runs and its request is never sent; what they would do belongs in the
  application's script. Tried from the page's own code, as a timer runs it: both `Function` and the async function
  constructor threw, and an `hx-on` handler never ran. Code that the browser's developer tools run is not held to
  the policy, so a test of it starts the code from the page.
- **A script in an answer never runs.** HTMX creates each `<script>` in swapped content again, so that it runs (4.0.2
  source, `#processScripts`): Trusted Types' policies give it no text and no address, and the nonce refuses it
  anyway. Leave
  `htmx.config.inlineScriptNonce` unset: HTMX gives that nonce to every script in every answer, so it would run any
  script that got into one. A script that part of a page needs goes in the layout's `<head>` (section 2).
- **One middleware sends the header with every answer.** It runs before the rest of the pipeline, so a static file's
  answer and the production error page carry the policy too. It makes the response's nonce and keeps it in the
  request's items, where the layout reads it for its scripts. The developer exception page clears the response's
  headers before it writes itself (ASP.NET Core source, `DeveloperExceptionPageMiddlewareImpl` and
  `HttpResponse.Clear`), so it keeps its own inline script and styles. The directives are constants beside it:

  ```cs
  public static IApplicationBuilder UseContentSecurityPolicy(
      this IApplicationBuilder application, IHostEnvironment environment)
  {
      bool development = environment.IsDevelopment();
      return application.Use((context, next) =>
      {
          string nonce = RandomNumberGenerator.GetHexString(32, lowercase: true);
          context.Items[NonceKey] = nonce;
          context.Response.Headers.ContentSecurityPolicy = PolicyFor(nonce, development);
          return next(context);
      });
  }
  ```

  `Program` calls it after `UseHttpsRedirection`, and a unit test runs a pipeline built with it and reads the header.
- **Development adds hot reload, and nothing else.** Hot reload, from `dotnet watch` or the IDE, adds a script to each
  page that talks to it over a WebSocket on another port of the same machine, such as `ws://localhost:65088`, and
  `'self'` covers no other port. The SDK adds that script without a nonce, so Development's `script-src` names it by
  its path, `http://localhost:*/_framework/aspnetcore-browser-refresh.js` and the same for `https`, and its
  `connect-src` adds `ws://localhost:*` and `wss://localhost:*`. Every other rule holds there, so a violation shows
  in the browser's console while the page is being built, not after it ships. Tried with `dotnet watch`: the script
  loaded, a changed stylesheet reached the page before a boosted link and after it, and a Razor change reloaded the
  page, with no violation; again with the default policy (Trusted Types, above). The script draws its own notice of
  changes applied with `innerHTML`, which Trusted Types refuse; a Razor change reloads the page instead, so it did
  not show. `dotnet watch` writes its script into a page the browser asks for itself, not into an answer HTMX
  fetches. Visual Studio writes scripts into those answers too: run from Visual Studio 18 without the default policy,
  every boosted link failed its swap, with Browser Link on (`TrustedScriptURL`) and with it off. Browser Link, when
  it is on, writes a `<script src="/_vs/browserLink" async>` of its own into each page, with no nonce, which the
  policy refuses; leave it off, since hot reload does what it would.
- **An existing application tries the policy first.** `Content-Security-Policy-Report-Only`, with the same value,
  enforces nothing and reports each violation, which lists what to fix before the real header is sent
  ([Report-Only](https://developer.mozilla.org/docs/Web/HTTP/Reference/Headers/Content-Security-Policy-Report-Only)).
- **Tried in a browser**, Chromium 156, under the policy, with the console and a `securitypolicyviolation` listener
  open: a list's filter, Next, Back, an archive and its Undo, a refused save's 422 and a save's `HX-Location`, a field
  checked as you type and a field enhanced as the page loads, with no violation. A deliberate `style` attribute and
  `<style>` element were refused, a trigger filter threw, and an inline script in a swapped answer did not run. Under
  the nonce and Trusted Types, a list's filter, Next, a boosted link and Back again raised no violation, and every
  browser test (section 6) runs under the policy and checks the console; one swaps in an answer that holds a script
  and finds the script there with no text.

## 16. Every link boosted

`hx-boost:inherited="true"` on the layout's `<body>` loads every page of the application in place: HTMX fetches the
page a link or form leads to and swaps its body into this one. Nothing else in the markup has to change, and without
HTMX the attribute does nothing.

- **What HTMX boosts.** A link to the same origin that opens in the same tab, downloads nothing and does not point to
  `#`, and a form that does not say `method="dialog"` (4.0.2 source, `#shouldBoost`). So a skip link to `#main`, a
  `mailto:` link, a link to another site and one that opens a new tab stay as they are. A form that says `hx-post` is
  never boosted, since HTMX sets it up before it boosts anything, and it keeps its own target (section 7).
- **What a boosted link does.** It sends `HX-Request: true`, `HX-Request-Type: full` and `HX-Boosted: true`, swaps
  the answer's body into `<body>`, takes its `<title>`, drops the rest of its `<head>` (section 2), scrolls to the top
  and pushes the URL; after a redirect it pushes the address it ended at (4.0.2 source, `#createCoreHeaders`,
  `#issueRequest`, `swap` and `#resolveHistoryAction`). The handler in section 3 already answers a `full` request
  with the whole page.
- **Every page puts the keyboard on its heading when HTMX loaded it.** HTMX moves the keyboard nowhere after a boosted
  link, so nothing would tell a screen reader that a new page had arrived. Each page model's GET handler sets a flag
  when HTMX sent the request, and the page's `<h1 tabindex="-1">` says `autofocus` from it, as the lists already do
  after Previous and Next (section 4). Only GET sets it, so a refused save, which draws the form and its heading
  again, still puts the keyboard on the field to fix (section 7). The page that says a record was not found does it
  too, so its partial takes the flag beside the identifier. A page with no handlers of its own, such as a home page,
  gets a page model for this one flag. A unit test for each page model covers a boosted link, Back and the browser on
  its own.
- **Back and Forward count as HTMX's requests.** HTMX 4.0.2 sends them without `HX-Request` (section 5), so the flag
  asks for either header. Tried in a browser: before it did, Back left the keyboard on the body.
- **A link inside a part with its own target says where it goes.** A list's card sets `hx-target:inherited` and
  `hx-swap:inherited` for its filter, sort and paging (section 4), so a link in it to another page, such as a row's
  name, would swap that page into the card. It says `hx-target="body" hx-swap="innerHTML"` and loads the whole page
  as the layout's links do. `hx-boost="false"` would also stop it, but loads the page without HTMX.
- **A boosted link scrolls its target's top into view, even when the target is only a part of the page.** A swap that
  says no `show` gets `show:top` when a boosted link or form sent the request (4.0.2 source). That is right for
  a new page, and for the pager under a list, whose next rows start at the top. It is wrong where the user carries on
  from the place pressed, such as a link far down a card that opens a side panel, and the panel's close link: the page
  jumps behind the panel. There the swap says `show:none`, in the part's `hx-swap:inherited` or on the link. A link's
  own `hx-swap` replaces the inherited one, so it says it again: `outerHTML swap:200ms show:none`. A link with an
  `hx-get` of its own is not boosted and scrolls nothing. Tried in a browser: with the window at 343px, opening a panel
  took it to 84px, and `show:none` left it at 343px.
- **An address the application doesn't have** answers 404 with no body, an answer the page did not plan for: a
  boosted link to one keeps the page and shows section 14's toast, where the browser on its own would show its own
  error page. Tried with a link to `/no-such-page`. The application's own links never lead to one.
- **What the body held starts again on each page.** A toast on screen goes with the old body, and state the
  application's script keeps in it, such as a side nav switched to its narrow rail, returns to its default, as when
  the browser loads a page itself. The script keeps its listeners, which are on `document` (section 2).
- **Tried in a browser**, Chromium 156: the home page, both lists, a record's tabs, a row's name, a contact, Edit and
  Cancel, New organization, New contact from a Contacts tab, the brand link, a breadcrumb and the side nav, each in
  the same window with its address, title, current nav item and the keyboard on its heading; Back and Forward the
  same; a save's `HX-Location` and a delete's, with its toast; a refused save, with the keyboard on its field; a
  boosted link to a record that has gone, which drew the not-found page with 404; and the skip link, the link that
  opens a new tab and `mailto:` left alone. No Content Security Policy violation (section 15).

## 17. Rows added to and removed from a form

Several values of one kind that the user writes, such as a person's telephone numbers: a row for each, with its own
Remove button, and an Add button after the rows, all inside the form that saves them.

- **Every row's field has the same name.** `name="Input.PhoneNumbers"` on each binds to a `string?[]` in the rows'
  order, with no index numbers, and a row left empty binds as `null`, which the save leaves out. One validation
  attribute checks the list, how many and each value, so its message belongs to the whole field: it goes after the
  rows and is named in the fieldset's `aria-describedby`, and each wrong row is marked `aria-invalid` and names it
  too. The rows have no `asp-for`, so the first wrong one claims the response's one `autofocus` through the same flag
  the tag helper that marks invalid controls sets (section 7).
- **Add and Remove post the form to handlers of their own, which save nothing.** Each is a submit button with
  `formaction` naming its handler, such as `?handler=AddPhoneNumber`, and `formnovalidate`; Remove's button names its
  row with `name` and `value`, its position. The handler clears the messages model binding left, changes the rows and
  draws the form again: with HTMX the field's partial alone, without it the whole page, as it was posted. So the server
  keeps everything about the rows. Add goes once the field holds the most it may, Remove is drawn only beside two rows
  or more, and the partial marks `autofocus` on the new row, or on the row now in the removed one's place.
- **Inside a form that says `hx-post`, each button needs its own `hx-post`.** HTMX reads a submitter's `formaction`
  only for a boosted form (4.0.2 source, `#determineMethodAndAction`), so in a form that says `hx-post` a plain
  submit button sends the form to that address: to Save. With its own `hx-post`, the button sends the whole form, its
  own name and value included (`#collectFormData`), and HTMX cancels the click's submit (`#shouldCancel`). Its
  `hx-target` is the field and its `hx-swap` is `outerHTML`.
- **The form starts with a hidden default button, so that Enter saves.** Enter in a field such as a text box presses
  the form's default button, its first submit button in tree order (HTML,
  [implicit submission](https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#implicit-submission)),
  and in a form with rows that is a row's Remove or the Add after the rows: Enter removes the first row, or adds one,
  and saves nothing. A `<button type="submit" hidden></button>` as the form's first child is the default button
  instead. Without HTMX it posts to the form's `action`; with HTMX it is the submitter of a submit that HTMX sends to
  the form's `hx-post`. Being `hidden`, it is not drawn, not in the tab order and not in the accessibility tree. Since
  `find button[type=submit]` now finds it, the form's `hx-indicator` names Save by its `id`, and
  `hx-disable="findAll button[type=submit]"` turns off every submit button while the save runs, so a second Enter
  sends nothing (section 7). A save that passes and draws the form again gives the keyboard to Save or a field by
  `autofocus`, since the row Enter was pressed in has no `id` for HTMX to put it back on.
- **The field is drawn again, not a row appended.** The workshop (Lab 5) appends a row the server renders with
  `hx-swap="beforeend"` and removes a row by removing its element. That leaves the rows' count, their positions and
  the keyboard to script on the page, and removing a row too, since a Content Security Policy rules out `hx-on`
  (section 15). Drawing the field again keeps all of that on the server, in one partial that both answers draw
  (Principles), at the cost of posting the form for each change, which is the round trip the page makes without HTMX
  anyway.
- **Without HTMX the page comes back at the handler's address**, such as `…/edit?handler=AddPhoneNumber`, so a refresh
  there asks to post the form again, which adds or removes a row and saves nothing. The form still saves to its own
  address.
- **Tried in a browser**, Chromium 156. With HTMX: Add put the keyboard in the new row and kept what had been typed,
  Remove put it in the row that took the removed one's place, Add went at the most the field may hold, a save with a
  wrong number answered 422 with only that row marked and the keyboard in it, and a save kept the rows' order and left
  out the empty ones. Without HTMX's script, Add and Remove posted natively and the whole page came back with the same
  rows and the same `autofocus`. Integration tests post Add with HTMX and without it, and save numbers in a new order
  through the whole application (section 6). In Edge 158, Enter in a field pressed the first Remove until the form
  started with the hidden button; then it saved, with HTMX, without its script and with script off, and with the save
  held back every submit button was disabled, Save alone said `aria-busy`, and a second Enter sent nothing. Rows that
  hold several fields: section 22.

## 18. A form with a file

A form that sends a file, such as a document with its title.

- **The form says `enctype="multipart/form-data"`, and HTMX sends it as it is.** A file needs that encoding without
  HTMX anyway. HTMX 4 sends the form's `FormData` unchanged when the form, or the element's `hx-encoding`, says
  multipart, and URL-encodes it otherwise, which would drop the file (4.0.2 source, `#handleTriggerEvent`). The
  handler binds the file as an `IFormFile` on the bound input, and `[Required]` refuses an input left empty, which a
  browser sends as an empty part. The antiforgery token goes as one more part.
- **Check the file by its content, then its size.** Its name and the type the browser claims are the sender's to
  choose; the first bytes its format fixes are not, such as `%PDF-` or PNG's eight. The handler checks both against
  the field's own rules and says what is wrong under the field, with 422.
- **Cap the request well above the file's limit.** `[RequestSizeLimit]` on the page model refuses a larger body before
  the handler runs, and the server stops reading it, so the browser gets no answer at all: section 14's toast says the
  connection was lost, and without HTMX the browser shows its own error. Tried in a browser: with the cap at twice the
  file's limit, a file a little over the cap lost the connection, and at ten times, a 3 MB file got the field's own
  message. So the cap goes where only a file nobody meant to send reaches it.
- **A refused form keeps the chosen file with `hx-preserve`.** No page can put a file into a file input it draws, so
  a form drawn again has lost the file. When the save was refused for something else and the file was fine, the
  answer's file input says `hx-preserve`, and HTMX moves the input already on the page, file and all, into the answer
  in place of the new one, finding it by its `id` (4.0.2 source, `#handlePreservedElements` and
  `#restorePreservedElements`). When the file itself was wrong, the answer leaves the attribute off, and the new
  input, empty and marked, replaces it. Without HTMX the whole page comes back without the file, so the field says to
  choose it again, in a hint its input names in `aria-describedby`.
- **HTMX 4.0.2 reports no upload progress, so the application's script sends the form.** HTMX sends with `fetch`,
  which raises no upload progress events, and has no event of its own for it
  ([File Upload](https://four.htmx.org/patterns/file-upload)). But it sends each request through `ctx.fetch`, the
  browser's `fetch` unless a listener of `htmx:before:request` has put another there (4.0.2 source, `#issueRequest`).
  So the application's script, listening for that event on `document`, gives a form that holds a progress bar a
  function that sends the same request with `XMLHttpRequest`, whose `upload` raises `progress`. It resolves with a
  `Response` built from the status, the headers and the text, its `url` the address the request ended at, and it
  rejects with a `TypeError` when the connection fails and with an `AbortError` when the request's `signal` aborts,
  as HTMX's timeout does, so section 14's toasts tell the same failures apart. HTMX does everything else as before:
  the headers, the queue, the timeout, the busy button (section 7) and the swap.
- **The bar is hidden until the upload starts.** A `<progress>` with its `<label>` sits in a container that says
  `hidden`, with no class, since a class that sets `display` would show it anyway. The script shows it as it sends,
  and hides it again when the request fails; an answer that replaces the form draws it hidden again. Without script,
  or without HTMX, it never shows, and the browser reports the upload itself. The toast says when the file arrived.
- **A long upload meets HTMX's timeout.** HTMX gives a request up after 60 seconds (section 1), however much of the
  file has gone. A form whose uploads may take longer gives its request a timeout of its own, such as
  `hx-config="timeout:5m"`, which sets the request's `timeout` (4.0.2 source, `#createRequestContext` and
  `#initTimeout`).
  Tried, with HTMX's timeout set to a second and the answer held for two and a half: the upload was given up, with
  section 14's toast for no answer in time and the bar hidden again; with `hx-config="timeout:5s"` on the form, the
  file arrived.
- **A file received answers as a save does.** Without HTMX it is a redirect back to the page, with a toast in
  TempData; with HTMX it is the form, empty again, its first field taking the keyboard, and the toast in an
  `<hx-partial>` (section 8).
- **Tried in a browser**, Chromium 156. With HTMX: a form refused for its title kept the same file input, file and
  all, and put the keyboard on the title; a text file named `.png` and a 1.5 MB file were refused under the field,
  the input emptied and marked; a 12 MB file, over the cap, lost the connection. Without HTMX's script, a refused
  form came back asking for the file again, and a received one redirected with its toast. With the application's
  script sending the form, a refused one and a received one answered as before, and a 12 MB file lost the connection
  once about 2% of it had gone, with section 14's toast and the bar hidden again. Integration tests post a file as
  multipart, with a title and without one, and a browser test sends a 600 KB file over a connection slowed to 300 KB
  a second and finds the bar between none and all of the file; with HTMX's own `fetch`, it never moved (section 6).

## 19. A job that reports its progress by polling

A job that takes a while, started from a page that shows how far it has got and stops asking once it has finished.

- **The job has an address, which loads its progress on its own.** Starting it answers with that address: without
  HTMX a redirect to it, so that a refresh starts nothing; with HTMX the job's card and `HX-Push-Url` with the
  address, so Back leaves the job for the page it started from. The address holds the view (Principles), and a
  number no job has answers 404, with the card saying so.
- **While the job runs, its card polls its own address.** The card says `hx-get` with the job's address,
  `hx-trigger="every 1s"` and `hx-swap="outerHTML"`, and the handler that draws the page answers HTMX's poll with the
  card alone (section 3). HTMX runs the trigger on a timer, which stops by itself once the element leaves the page,
  and clears it when a swap replaces the element (4.0.2 source, `#onTrigger` and `#cleanup`). So the card for a
  finished job, drawn without those three attributes, stops the polling: no request went out after it (workshop,
  Lab 5).
- **The poll that finds the job finished brings a toast** in an `<hx-partial>` for the toast region (section 8),
  which is how a screen reader hears that it has finished: the progress text is not a live region, which would speak
  every second. `aria-busy` on the card shows a busy state while the job runs.
- **A poll moves no keyboard.** Nothing in the card says `autofocus`, since nobody asked for that answer (Principles),
  and the link in it keeps its `id`, which HTMX gives the focus back to after the swap (section 8).
- **Without HTMX the card has a link to the job's address**, which loads the page as the job stands then. With HTMX
  the same link is boosted, and loads it in place.
- **Tried in a browser**, Chromium 156: Start pushed the job's address and the card counted up each second; at the
  end it lost its trigger and busy state, its toast came once, and no poll went out after. Back brought the earlier
  job's finished card, with the keyboard on the page's heading (section 16). Without HTMX's script, Start redirected
  to the job's address. Unit tests run the job against a fake clock, and integration tests start one and poll it
  through the whole application (section 6).

## 20. More rows with Load more

A list that grows ten rows at a time under a Load more button, in place of paging, with every row it has shown kept.

- **The address holds how many rows show.** `?shown=20` loads the page with twenty rows on its own (Principles), read
  in one query from the first. The count has a ceiling, here a hundred, the most one read may hold; there the footer
  says where the rest are, since a list that keeps growing soon becomes too long to use.
- **Without HTMX, Load more is a link** to the address with ten more, and a fragment that names the first new row
  (`?shown=20#more-11`), which the browser scrolls to.
- **With HTMX it asks for the ten after the last row, by key** (section 4). The link's `hx-get` names the last row's
  record (`?shown=20&after=10216`), its `hx-target` is the table's `tbody` and its `hx-swap` is `beforeend`, and the
  handler that draws the page answers that request with the new rows alone (section 3). HTMX parses an answer that is
  not a whole page inside a `<template>`, so bare `<tr>` elements survive the parse (4.0.2 source, `#makeFragment`).
- **The same answer draws the footer again**, its count and its next link, whose `after` has moved on, in an
  `<hx-partial>` that replaces it (section 8). It names the new address in `HX-Replace-Url`, not `HX-Push-Url`, so Back
  steps over the loads instead of through each one, and Back to the page draws every row it had.
- **A second press while the first is on its way is dropped.** Both would ask for the same ten, and the rows would come
  twice, so the link says `hx-sync="this:drop"`. Tried: a double press added ten rows.
- **The keyboard goes to the first new row.** Its link says `autofocus` in the answer, so the user reads on from where
  the list grew and a screen reader says what arrived; Load more itself goes with the old footer. The footer, and
  whatever follows the list, stay within reach, which a list that grows as it scrolls keeps only by putting nothing
  under the list (section 27).
- **Tried in a browser**, Chromium 156: Load more added ten rows with the keyboard on the first and the address at
  `?shown=20`; a double press added ten; at a hundred the link went and the footer pointed to the paged list; Back from
  another page drew the hundred rows again. Without HTMX's script the link loaded `?shown=20#more-11`, scrolled to the
  eleventh row. Unit tests check the reads it asks for, and an integration test loads ten more through the whole
  application (section 6).

## 21. An element that reloads itself when an answer says something changed

An answer that says what changed, in an event, and an element elsewhere on the page that hears it and loads itself
again, without the answer knowing the element is there.

- **The answer names an event in `HX-Trigger`**, such as `notes-changed`. HTMX raises it once the answer is swapped
  in, in the request's `finally` (4.0.2 source, `#issueRequest` and `#handleTriggerHeader`); a JSON value can give each
  event a detail and an element to be raised on. A refused save raises nothing, since nothing changed.
- **Where HTMX raises it.** On the element that sent the request or, when the swap replaced that element, as an
  answer that replaces its own form does, on the element the answer put in its place (4.0.2 source, `swap`); only
  when neither is on the page, on the document itself (`trigger`). From there the event bubbles to the body and the
  document. Tried in a browser: a form whose answer replaced its card raised the event on the new card, and a listener
  `from:body` heard it as well as one `from:document`. `from:document` hears the last case too, so the listener uses
  it. A `from:` selector that holds a space needs single quotes in HTMX 4 (section 1); `document` and `body` do not.
- **The listener asks for itself.** It says `hx-get` with the page's own address,
  `hx-trigger="notes-changed from:document"` and `hx-swap="outerHTML"`, and the handler that draws the page answers
  that request with the element alone (section 3). Its answer says no `autofocus`: a reload nobody asked for moves no
  keyboard (Principles).
- **It costs a second request.** Section 8's `<hx-partial>` brings the other part in the first answer, which is the
  better choice when the answer knows what to draw. An event suits an element that reloads itself for reasons of its
  own, such as a list other people change too, or several elements that each listen, so that the answer need not know
  any of them. Tried: one note written made one reload. The workshop shows a message after a save this way (Lab 3).
- **Without HTMX** the form posts, and the redirect back draws the page with the element as it is then.
- **Tried in a browser**, Chromium 156: a note written with HTMX came back as the empty form with the keyboard in its
  field, the answer said `HX-Trigger: notes-changed`, and the list asked for itself once and showed the note; a
  refused note answered 422 and the list did not move; without HTMX's script the redirect drew the note. Unit tests
  check the event and the list's answer, and an integration test writes a note and asks for the list through the whole
  application (section 6).

## 22. Rows that hold several fields

Section 17's rows when each holds several fields that belong together, such as an order's lines, each a product and
a quantity.

- **Each field's name holds its row's position.** `asp-for="Input.Lines[i].Quantity"` inside a `for` loop writes
  `name="Input.Lines[1].Quantity"` and an `id` to match, and model binding reads the rows into an array of the row's
  type, in order. The tag helpers work as they do for any field: the validation attributes on the row's type, a wrong
  field marked, its message with an `id` of its own that the field names, and `autofocus` on the first wrong field
  (section 7). A row's fields sit side by side, so the messages go under the rows, each saying which row it is for.
  For a number field the input tag helper also writes a hidden `__Invariant` field naming it, so that the number is
  read in the invariant culture; it was written right after its field, so it goes with its row.
- **Binding stops at the first gap.** Positions are read from 0 up, and a missing one ends the array: rows posted at 0
  and 2 bind as one row. Drawing the field again after every Add and Remove (section 17) numbers the rows afresh each
  time, so a removal from the middle leaves no gap, and nothing on the page renumbers anything. ASP.NET Core also
  reads a hidden `Input.Lines.index` field for each row, whose value becomes the key in that row's names, such as
  `Input.Lines[a].Product`, so that rows removed in the page leave keys with gaps that still bind; a field drawn again
  does not need it. Tried: rows posted at 0 and 2 bound as one, and rows keyed `a` and `c` as two.
- **Clear ModelState before the rows are drawn again.** A tag helper writes the value ModelState holds for the field's
  name ahead of the model's, and ModelState holds what was posted, by name. After the middle of three rows is
  removed, the row now at position 1 would be drawn with what the removed row posted at position 1, so the wrong row
  seems to go. `ModelState.Clear()` at the start of Add and Remove forgets the posted values along with the messages
  (section 17), and every row is drawn from the model. Tried: without it, the second row came back with the removed
  row's product and quantity.
- **Add, Remove and the save work as in section 17**: buttons with `formaction` and their own `hx-post`, Remove
  naming its row's position with `name` and `value`, the field's partial alone for HTMX and the whole page without it,
  and `autofocus` on the first field of the new row, or of the row now in the removed one's place. A refused save
  answers 422 with every wrong field marked. The form starts with section 17's hidden default button, so that Enter
  in a row's field saves.
- **A field that offers a list checks the posted value against it.** A `<select>` offers only its options, but a post
  can name anything, so the handler refuses a value the list does not hold, at that row's field, such as
  `ModelState.AddModelError("Input.Lines[1].Product", …)`.
- **Tried in a browser**, Chromium 156. With HTMX: Add put the keyboard in the new row and kept what had been chosen;
  removing the middle of three rows left two, the second holding the third's values and the keyboard; Add went at the
  most rows; a save with one quantity out of range and one product not chosen answered 422 with those two fields
  marked, both messages under the rows, and the keyboard in the first; a save that succeeded drew a new form of one
  row with its toast. Without HTMX's script, Add, Remove and a refused save came back as the whole page with the same
  rows and `autofocus`, and a save that succeeded redirected with its toast. No Content Security Policy violation
  (section 15). Unit tests check each handler, and integration tests remove a row and post a gap through the whole
  application (section 6).

## 23. A request with no form around it

An element whose POST has no form around it, so that no form brings the antiforgery token, which Razor Pages checks
on every POST handler, refusing a request without it with 400.

- **Give it a form first.** What a person does to change something works without HTMX only from a form, and the form
  brings the token (section 7): a one-button form around a lone button, as row actions have (section 9). A field
  inside a form needs nothing more either: a POST from it sends the whole form (section 13).
- **Where a form cannot go around the fields, the `form` attribute ties them to one.** HTML has no place for a form
  between a table row and its cells: Chromium's parser leaves a form written around a row's cells empty, the cells
  outside it. So the row's form goes in its last cell, around its Save button, and the field in another cell names
  it, such as `form="row-7-form"`. The field then belongs to that form wherever it is: the browser posts it with the
  form, and Enter in it submits the form. HTMX takes a request's form from the element as the browser does,
  `elt.form || elt.closest("form")`, and sends `new FormData(form)`, which holds every field the form owns, the token
  among them (4.0.2 source, `#handleTriggerEvent` and `#collectFormData`); a field that sends a request of its own
  sends its form the same way. Every row's field can share a name, since only the form whose Save was pressed posts,
  and the answer is the row alone (`hx-target="closest tr"`), which HTMX parses inside a `<template>` (section 20).
  The row's form leaves `hx-disable` off, so that the keyboard comes back to Save by its `id` (section 7); a second
  Save sends the same values again, which changes nothing.
- **A request no form could send carries the token in a header.** That is a request no person sends from a form, one
  HTMX sends on a trigger such as `revealed`, `every` or `load`. ASP.NET Core's antiforgery check also reads the token
  from a header, `RequestVerificationToken` unless the application names another (`AntiforgeryTokenSet.HeaderName`).
  `hx-headers:inherited` on an element sends its headers with every request from inside it, and its value is JSON
  naming that header and the token `IAntiforgery.GetAndStoreTokens` gives
  ([CSRF prevention](https://four.htmx.org/docs#csrf-prevention)). HTMX reads a JSON value as it is; a `js:` value
  would run as script, which the Content Security Policy refuses (section 15).
- **The header goes on a container in the page's content, not on `<body>`.** The reference suggests `<html>` or
  `<body>`, but a boosted page (section 16) swaps the body's content and keeps the body element's own attributes as
  the first page drew them: HTMX strips a whole-page answer's `<body>` unless the swap is `outerHTML` on the body
  itself (4.0.2 source, `#insertContent`). A token there would stay the first page's for as long as the tab is open,
  still sent once it no longer matches, as after a sign-in changes the user. A container in the content is drawn
  with the page and with every answer that draws it, so its token is current, and only pages that need one ask the
  antiforgery service for it.
- **Such a request answers with what it changed and no more.** A notice that marks itself seen as it scrolls into
  view says `hx-post`, `hx-trigger="revealed"` and `hx-swap="none"`, and the answer is 204. Its New chip stays until
  the list is drawn again, so a notice does not change while it is being read, and nothing moves the keyboard.
  `revealed` watches the element with an `IntersectionObserver`, and disconnects it after the first time the element
  is in view (4.0.2 source, `#onTrigger`), so each notice sends one request.
- **Without HTMX such a request never happens**, so what it does is something the page can go without, or that a
  form does too, such as a Mark all as seen button.
- **Tried in a browser.** The table, in Chromium 156: Save sent the field from its cell with the row's form, the
  answer was the row and a toast, and the keyboard came back to Save; Enter in a field sent its row's form and left
  the keyboard in the field; a value out of range answered 422 with only that row marked and the keyboard in its
  field; with `hx-disable` on Save the keyboard was lost after a save. Without HTMX's script the browser posted the
  field with its row's form and redirected with the toast, and a refused value came back as the whole page with only
  its row marked. The notices, in headless Edge 157 at 800 by 600, since a browser pane that was not on screen ran no
  `IntersectionObserver` at all: the ten notices in view sent one request each as the page loaded, scrolling down
  sent one for each of the other six, and scrolling back sent none; each answered 204, and the list drawn again
  showed them seen. A post without the header got 400. Without HTMX's script no notice marked itself, and Mark all
  as seen posted and redirected. No Content Security Policy violation (section 15). Unit tests check the handlers
  and the header's value, and integration tests post a row's field with its form and a notice with the list's header
  and without it through the whole application (section 6).

## 24. A request whose sign-in has expired

A request from a page whose sign-in has ended since the page was drawn, or was signed out in another tab, which the
cookie sign-in's challenge answers.

- **A redirect puts the sign-in page inside the page.** Cookie authentication answers a request with no signed-in
  user by redirecting it to the sign-in page (`CookieAuthenticationEvents.OnRedirectToLogin`). `fetch` follows a
  redirect itself (section 7), so HTMX gets the sign-in page as the answer, with 200, and swaps it into the
  request's target. A sign-in page on another site, as an identity provider's is, would fail the `fetch` instead,
  since it is another origin's. Tried: with the event's own default, the whole sign-in page, the application's
  header and side navigation included, was drawn inside the card that asked, and the tab took the sign-in page's
  title while the address stayed the same.
- **For HTMX the event answers 204 and `HX-Redirect`** naming the sign-in page, which HTMX loads with a full reload,
  as the browser follows a link (4.0.2 source, `#handleHeadersAndMaybeReturnEarly`). HTMX 4.0.2 reads the header
  before it looks at the status, so a 401 would do as well, but the reference asks for a 2xx with it, and HTMX
  never sees the headers of a 3xx, which `fetch` follows
  ([HX-Redirect](https://four.htmx.org/reference/headers/HX-Redirect)). A reload, not `HX-Location`'s boosted load,
  because the sign-in is outside the application's own flow and may be another site's. The sign-in's redirect to its
  access-denied page takes the same answer (section 26).
- **The event asks whether HTMX sent the request, not which kind it is.** A boosted link's request, which asks for a
  whole page, gets the same answer. For it alone a redirect would serve, since HTMX pushes the address its `fetch`
  ended at (4.0.2 source, `#resolveHistoryAction`), but not for a sign-in on another site. So does Back's, which
  says `HX-History-Restore-Request` without `HX-Request` (section 5). The browser on its own gets the redirect.
- **The address to come back to is the page the user was on.** The cookie sign-in names the request's own address
  as `ReturnUrl`, and for a part of a page that is the part's address, or a POST handler's, which the browser would
  then load as a page. For a request for part of a page, the event takes the page's address from `HX-Current-URL`,
  which HTMX sends with every request (4.0.2 source, `#createCoreHeaders`), keeping only its path and query. For a
  whole page it keeps the request's own address, since `HX-Current-URL` is then the page being left. The header is
  the sender's to write, so the sign-in goes back only to a local address (`Url.IsLocalUrl`, then `LocalRedirect`
  or `HX-Location`), which refuses another site's address and a protocol-relative one (`//…`).
- **What the page held is lost.** The sign-in loads a new page, so a form's values not yet saved go with the old
  one, and nothing in the answer can keep them. A sign-in that slides, as a cookie's does unless
  `SlidingExpiration` is turned off, lasts while someone is using the page, which makes that rarer.
- **Tried in a browser**, Chromium 156, with a cookie sign-in of thirty seconds that does not slide, and a card whose
  link, Check again, says `hx-get`: signed in, Check again drew the card; after thirty seconds it answered 204 with
  `HX-Redirect`, and the browser loaded the sign-in page with the page as the address to come back to; signing in
  went back there, by `HX-Location` with HTMX and a redirect without it. A boosted link with no sign-in, and Back
  after the sign-in had expired, went to the sign-in page the same way. Without HTMX's script, Check again after
  the sign-in had expired was redirected to the sign-in page. Unit tests check the event's answer to each kind of
  request, and integration tests run the redirect, the HTMX answer and the sign-in's return address through the
  whole application (section 6).

## 25. An action the user may no longer take

An action a page offered when it was drawn, such as Publish on a list's row, sent after the user's permission to take
it was withdrawn, as an administrator does on another page.

- **The page offers only what its user may do.** Before it draws the action it asks the policy the action's handler
  asks, through `IAuthorizationService.AuthorizeAsync(User, policyName)`, and the handler asks it again before it
  acts. The policy's requirement is met by an authorization handler that reads the permission where the application
  keeps it, on every request, rather than from a claim the sign-in wrote once, so a permission withdrawn after the
  page was drawn refuses the page's next request. A page that hides what its user may not do meets the refusal only
  then, or from a request nobody sent from it.
- **The handler refuses the action itself, not with `Forbid()`.** `Forbid()`, as ASP.NET Core's resource-based
  authorization examples use it, hands the request to the sign-in, whose answer is made for a whole window. A cookie
  sign-in redirects it to its access-denied page (`CookieAuthenticationEvents.OnRedirectToAccessDenied`), the
  redirect section 24 met with sign-in, which HTMX would draw inside the target; a scheme that keeps
  `AuthenticationHandler`'s own answer gives 403 with nothing in it, which section 14's script stops. Either way the
  page stays as it was drawn, still offering what was refused. Tried: with `Forbid()` in the refusal's place, under a
  scheme of the second kind, section 14's toast said the action may not have been done and asked for a reload, and
  the list still offered Publish.
- **The refusal is 403, with the target drawn as the user may now use it.** It is content for the request's target,
  as a refused save's 422 is (sections 7 and 14): the target without what the user may no longer do, saying so, and
  a toast that says why (section 8). HTMX 4 swaps a 4xx like any other answer (section 1). The target is the smallest
  element that holds everything a refusal changes, which is every place the page offers what was withdrawn, such as
  the whole list rather than the row; a form names one target for all its answers, so the action's own answer draws
  that element too.
- **Without HTMX the answer is the whole page with 403**, drawn the same way, with the toast in the layout's region,
  as a refused save's 422 is, rather than a redirect, so that the status says what happened. A reload offers to post
  the form again, which is refused again.
- **The keyboard goes to the target's heading.** The button pressed is not in the answer, so HTMX finds nothing to
  give the focus back to by `id` (section 8); the answer marks `autofocus` on the target's heading, made focusable
  with `tabindex="-1"`, as section 12 does when no row is left, and HTMX focuses it (section 9). Without HTMX the same
  `autofocus` takes the keyboard as the page loads. An action that runs keeps the keyboard where it was: a row's
  Publish and Unpublish share an `id` (section 8).
- **Tried in a browser**, Chromium 156, with a list of three rows, each with Publish or Unpublish behind a policy
  that reads the permission on every request, and a page in a second tab that withdraws it: Publish then answered
  403, the list came back without its buttons and saying the user may not publish, the toast said why, the keyboard
  was on the list's heading, and nothing was published. With the permission, Publish answered the list with the row's
  Unpublish, which kept the keyboard. Without HTMX's script the browser posted the form and got the whole page with
  403, drawn the same way with the toast. Browser tests in Edge, with script on and off, check the toast, the buttons
  and the keyboard, which with script off the heading took as the page loaded (section 6). Unit tests check the
  handlers' answers against an authorization service that meets the policy or does not, and the requirement's
  handler; integration tests withdraw the permission and post Publish through the whole application, with HTMX and
  without it.

## 26. A page the user may not see

A request for a page whose policy the signed-in user does not meet: a link to it, or a request for part of it from
the page as it was drawn while the user still met the policy, as before they signed in again as someone else in
another tab.

- **The refusal is the sign-in's.** `[Authorize(Policy = …)]` on the page model is checked before any handler runs. A
  request with no signed-in user goes to the sign-in's challenge (section 24), and a user who does not meet the
  policy to its forbid. A policy that names its sign-in (`AuthorizationPolicyBuilder.AddAuthenticationSchemes`) has
  that sign-in give both answers, rather than the application's default scheme. A cookie sign-in answers the forbid
  by redirecting to its access-denied page (`CookieAuthenticationOptions.AccessDeniedPath`), with the request's own
  address as `ReturnUrl`, through `CookieAuthenticationEvents.OnRedirectToAccessDenied`.
- **That redirect meets section 24's problem, and takes its answer.** For HTMX the event answers 204 and
  `HX-Redirect` naming the access-denied page, which HTMX loads with a reload, with the return address chosen as for
  sign-in: the page `HX-Current-URL` names for a request for part of a page, and the page asked for for a whole one.
  The two events share one answer and differ only in the page they name. Tried: with the event's own default, a
  card's Check again on a page the user could no longer see got the access-denied page with 200, and HTMX drew it
  whole inside the card, its layout included, while the tab took its title and the address stayed the page's.
- **Where the line falls with section 25.** A page the user may still see, whose action they may no longer take,
  refuses the action in its handler and keeps the user on the page. A page they may not see at all has nothing to
  keep them on, so the access-denied page in its place is the answer, and the page needs nothing in its handler.
- **The access-denied page offers the way back.** It passes `ReturnUrl` on to the sign-in page, which goes back
  there only when the address is local (section 24), so signing in as someone who may see the page leads back to it.
- **Tried in a browser**, Chromium 156, with a page whose policy asks for a claim that one of a sign-in form's two
  buttons gives: signed in with the claim, the page showed; signed in again without it in a second tab, the page's
  Check again answered 204 with `HX-Redirect`, the browser loaded the access-denied page with the page as the address
  to come back to, and signing in again with the claim went back there. A boosted link to the page went to the
  access-denied page the same way, coming back to the page it asked for. A browser test in Edge follows Check again to
  the access-denied page with HTMX, and with script off by the redirect (section 6). Unit tests check both events'
  answers, the policy and the page's attribute, and integration tests run the challenge, the redirect and the HTMX
  answer through the whole application.

## 27. A list that grows as it scrolls

A list like section 20's that also loads its next rows as its last row comes into view, with Load more still there.

- **The last row asks for the next rows as it comes into view.** It says `hx-get` with the next ten's address,
  `hx-trigger="revealed"`, `hx-target` the table's `tbody` and `hx-swap="beforeend"`. HTMX watches it with an
  `IntersectionObserver` and stops after the first time it is in view (4.0.2 source, `#onTrigger`), so each last row
  asks once, and the answer's own last row asks for the ten after. An earlier last row keeps its attributes and asks
  nothing more; a list drawn whole, by its address or by Back, gives its last row alone the request. A window that
  holds more rows than a load brings has the new last row in view at once, so the list grows until it fills the
  window.
- **Load more and the last row share one queue.** Both would ask for the same ten, so both say
  `hx-sync="#more-rows:drop"`, naming the table's body, whose queue drops a request while another is on its way. A
  selector in `hx-sync` may name any element (4.0.2 source, `#getRequestQueue`).
- **A load the user did not ask for moves no keyboard.** The last row's request says so in its address
  (`&scrolled=true`), which the handler reads to leave `autofocus` off the new rows; the address it names in
  `HX-Replace-Url` leaves the marker out. The new rows come after the last row, so a keyboard on its link, which
  brings it into view, goes on into them with Tab. Load more keeps its `id` in the answer, so a keyboard on it stays
  there (section 8). Load more pressed still puts the keyboard on the first new row (section 20).
- **A status line says what came.** A `role="status"` element sits empty in the page, outside anything a load
  replaces, and a load the last row sent writes into it through an `<hx-partial>` with `innerHTML` (section 8), such
  as "Organizations 11 to 20 added; 20 of 946 shown.", which a screen reader says without the keyboard moving. A
  pressed load writes nothing there: the row that takes the keyboard says it.
- **Nothing follows the list.** Anything under it would move further away with each load, out of reach until the
  list stopped growing, and a link that skipped down to it would bring the last row into view and grow the list in
  front of it. So the count and Load more go above the list, and the card ends with it; where a design system puts
  them under a list, the page departs from it out loud (Principles). The ceiling on how many rows show (section 20)
  still ends the growth, and the count then says where the rest are.
- **Without HTMX** nothing loads as the list scrolls, and Load more is the link section 20 describes.
- **Tried in a browser**, headless Edge at 800 by 600, through browser tests (section 6): scrolling the tenth row into
  view added rows 11 to 20 after it, left the keyboard where it was, wrote the status line and replaced the address
  with `?shown=20`; the keyboard on the tenth row's link went on to the eleventh with Tab; scrolling on stopped at a
  hundred rows, the last asking for no more. With a scrolled load made to take the keyboard, both keyboard tests
  failed. In Chromium 156, Load more pressed put the keyboard on row 11; row 20, then in view, grew the list to 30
  with the keyboard still on row 11 and the status line saying so. Unit tests check the two kinds of load, and
  integration tests check which rows ask for more and what each kind of load answers.

## 28. An action behind a dialog, on any browser

The confirm dialog of section 11 or 12 on a browser without invoker commands, which current browsers have all had
only since December 2025, where a repository must reach such browsers too.

- **The opener is a link to a page that asks the same question.** A link works on every browser, with script or
  without it. It leads to the action's confirmation page, which the server draws: the dialog's question as a page of
  its own, with a form that posts to the same handler and Cancel as a link back. The handler answers that form as it
  answers any request not sent to swap part of the page: a redirect back, with the toast waiting in `TempData`
  (section 8). Boosted, HTMX follows the redirect and draws the list as the page.
- **The dialog's button waits in a `<template>` beside the link.** It is the `type="button"` with `commandfor` and
  `command="show-modal"` that section 11 draws, with the link's `id` and classes, so that one taking the other's
  place moves nothing on the screen. A template's content is inert markup (section 14): the page never holds both
  openers live, and a browser that cannot use the button never meets it.
- **The application's script draws the line.** Only script can tell whether the browser has invoker commands:
  `"commandForElement" in HTMLButtonElement.prototype`. Where it does, the script puts each button in its link's
  place, as the page loads and after each swap (`htmx:after:swap`), which brings links again; when the link had the
  keyboard, as after a delete whose answer marks the next row's opener `autofocus` (section 12), the button takes
  it. Everywhere else the link stays. So the dialog needs script and invoker commands both, and the page neither;
  either way the question is asked before anything is done, so an action that cannot be undone is never taken
  unasked, on any browser.
- **A confirmation page for something already gone says so**, with 404 and a link back, as when the list was left
  open in another tab; a delete posted for it says so in its toast.
- **A repository that supports only browsers with invoker commands needs none of this**, and says so in its README
  (Principles). The link is for one that must reach older browsers, or wants the action within reach with script
  off on any browser.
- **Tried in a browser**, Chromium 156: the links became buttons as the page loaded; Delete opened its dialog with
  the keyboard on Cancel, Cancel gave the keyboard back to Delete, and Delete permanently took the row out with the
  keyboard on the next row's Delete, the button the script had put in place; a file's confirmation page posted to
  the same Delete, and HTMX drew the list it was redirected to, with its toast; a file already gone got the page
  saying so, with 404. In headless Edge, through browser tests (section 6): with invoker commands the dialog asked;
  with the property the script looks for taken away before the page's scripts ran, as in a browser from before
  December 2025, and with script off, Delete stayed a link, and the confirmation page asked and deleted. Unit tests
  check the handlers and the confirmation page, and integration tests check the markup and run the page's form
  through the whole application.

## 29. A form in a dialog, at the form's own address

A form short enough for a dialog over the page it is opened from, such as one more record on a calendar, which is a page
of its own without HTMX.

- **The link leads to the form's page, and HTMX asks for the same address.** `href` and `hx-get` name one address, and
  the handler answers by `HX-Request-Type` (section 3): the whole page, or a partial that is the `<dialog>` around the
  same fields. The link swaps the `innerHTML` of an empty element kept for it on the page, and pushes no address, since
  the page behind the dialog is still the page. Opened in a new tab, or without script, the link gives the form's page.
- **The application's script opens the dialog**, as it arrives with an answer, which no markup can do as a modal: on
  `htmx:after:swap` it calls `showModal()` on each dialog that carries a mark, a `data-` attribute, and takes the mark
  away. Without that, a dialog the user has closed, still in the page, would open again at the next swap. `showModal()`
  gives the keyboard to the field with `autofocus`, and closing gives it back to the link.
- **A refused save replaces the fields alone.** The form posts with the fields' element as its target, and 422 or 409
  answers with that element (section 7). The dialog, its title and its buttons are outside it, so the dialog stays open,
  and the handler need not know whether a dialog or the page sent the form: the same answer fits both.
- **A save that succeeds loads the next page** by `HX-Location`, with the toast waiting in `TempData` (sections 7
  and 8). The new body has no dialog in it, so nothing has to close it. The page to go back to is in the form's own
  address: the link that opened it carried the view, so the list or calendar comes back as it was.
- **A link outside the part that is swapped takes the view from inside it.** A list's New button is in the page's
  header, which a sort or a filter does not draw again, so a view written into the link would soon be an old one. The
  list's part holds its view in hidden inputs, the page of the list included, and the link sends them (`hx-include`).
  Its `href` carries the view the page was loaded with, which without script is always the one shown.
- **A form opened from several pages names the one to go back to.** Where more than one page opens the same form, such
  as a calendar and a record's tab that shows the same calendar, the link adds which it was to the view it carries, as
  an identifier under a name of its own, never as an address, which anyone could change to lead elsewhere. The handler
  turns it into a page of the application. A link in the toast leads to that page only while it still shows what was
  saved: an event given to another record has left the first one's tab.
- **A partial that pages in several folders draw** names each page from the root, as `/Calendar/Edit`, and each partial
  by its file, as `_Line.cshtml`: Razor Pages reads `./Edit`, and looks for a partial named without its extension, from
  the folder of the page being answered, not of the partial.
- **One press may change one field.** A button in the form that only redraws a part of it, such as another month in a
  date's calendar, posts the form as every button does, and the answer names its own target with `HX-Retarget` and its
  own swap with `HX-Reswap`. Without HTMX the same press redraws the whole page's form with what was typed. It checks
  nothing, so its answer carries no messages.
- **The view's values and the form's fields share one request.** A post's address has the view in its query string, and
  model binding falls back from a missing form field to the query string. Give each bound property of the form a `Name`,
  so that its values are read only under that prefix; otherwise the view's `month` fills a form's `Month`.
- **Enter saves**, by the hidden first submit button of section 17, when any button in the fields comes before Save.
- **A smaller form for one part of the record** is another address and another page model, with the same dialog around
  other fields. It reads the rest from the saved record as it posts, so it changes only its own part, and still names
  the version it was filled from.
- **A delete that can be undone needs no dialog.** It is a form of one button with the version, whose answer also loads
  the next page, since the record's own page or panel is gone. The toast's Undo is a form too, and its address keeps the
  view, so that the record comes back where it was. HTMX sends either as a partial request, as it does any form whose
  target is not the body, and `hx-swap="none"` says that nothing is swapped where the button is.
- **A link in a toast** leads to what was saved when the view that comes back may not show it, as another month or a
  filter does. It is better than changing the view the user had chosen.
- **Tried in a browser**, headless Edge, through browser tests (section 6): the dialog opened with the keyboard in the
  title; another month left the calendar's popover open inside the dialog; a refused save left the dialog open with the
  keyboard on the first field to correct; Escape gave the keyboard back to the link, and the dialog stayed closed when
  the page behind was swapped next; a save closed it, and its toast's link showed the record. With script off, the same
  links and forms worked as pages.

## 30. Still open

Nothing is open now. A pattern not yet built and tried goes here, with what is known about it, and none of it is a
rule until it is built.

## References

- **The HTMX 4 site**: the [docs](https://four.htmx.org/docs), the [reference](https://four.htmx.org/reference),
  [What's new in htmx 4](https://four.htmx.org/docs/whats-new-in-htmx-4) and the
  [patterns](https://four.htmx.org/patterns), under the Zero-Clause BSD license. The site is built from the `four`
  branch of [bigskysoftware/htmx](https://github.com/bigskysoftware/htmx/tree/four), which runs ahead of any release,
  and some pages still describe HTMX 2: the [quirks](https://four.htmx.org/docs/quirks) page says error responses are
  not swapped and names config keys that 4 renamed. When the site and the pinned file disagree, the pinned file wins.
  The pinned release's unminified source is `https://unpkg.com/htmx.org@4.0.2/dist/htmx.js`, and npm does not let a
  published version change; citations in this skill to "4.0.2 source" name a method in that file, so anyone can read
  what each one read. Another version's is at the same address with its own number.
- **Chris Woodruff's [htmx Razor Pages workshop](https://github.com/cwoodruff/htmx-razor-workshop)**, MIT. Good on the
  Razor Pages side, and sections 3, 6 to 9, 13, 14, 17, 19 and 21 take several ideas from it, each credited by chapter:
  a comment that states each partial's contract, what each request gets back, handlers named for what they do, a row
  action that draws the list again, checking a field as you type, form rows added by the server, polling the server
  stops, and what to look for in the network panel. It is written for htmx 1.9.12, and some of its central code does not
  carry over to 4. Its `IsHtmx()` tests `HX-Request`, which HTMX 4 also sends when it wants the whole page, as for a
  boosted link (section 3). It answers errors with 200 and `HX-Retarget`, because htmx 1 would not swap a 4xx (section
  7). Its scripts load at the end of `<body>` (section 2), and its `Fragment()` helper repeats what `PageModel.Partial`
  already does. Take the Razor Pages shape from it and the HTMX details from this skill.

Everything here is in our own words; no text or code is copied from either source.
