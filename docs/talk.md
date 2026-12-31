# The talk: Razor Pages with HTMX, beside an SPA

Notes for showing this application to an audience: a route through it, what to click, what to point at, and what to
say. It is 20 minutes and questions, for .NET developers who know single-page applications (SPAs).

**The claim:** most applications that manage records can be as interactive as an SPA while the server draws every page,
with no JSON API, no client-side router or store, and no Node in the build.

It is a claim about a kind of application, not about SPAs. Say so at the start, and say again at the end when an SPA is
the better choice. An audience that hears the limits believes the rest.

| Minutes | Stop | The point |
|---|---|---|
| 0–2 | [Home](#1-home-2-minutes) | What the claim is, and what is not here |
| 2–6 | [A list](#2-a-list-4-minutes) | The address is the state |
| 6–8 | [Archive and Undo](#3-archive-and-undo-2-minutes) | One answer changes several places |
| 8–12 | [A form](#4-a-form-4-minutes) | The rules are written once |
| 12–15 | [Script off](#5-script-off-3-minutes) | HTMX is a layer, not a foundation |
| 15–17 | [A sign-in that expires](#6-a-sign-in-that-expires-2-minutes) | One event instead of an interceptor |
| 17–20 | [What it costs](#7-what-it-costs-3-minutes) | The figures, and when to choose an SPA |

Short of time, leave out stop 6, then the second half of stop 4. Never leave out stop 5: it is what an audience
remembers.

## Before the talk

Publish a Release copy and run that. `dotnet run` sends the scripts and the stylesheet uncompressed, and in Development
the pages too, so the Network panel would show many times the sizes these notes give.

```bash
dotnet publish src/HTMX.Application.Web --configuration Release --output artifacts/talk
```

```bash
cd artifacts/talk
```

```bash
dotnet HTMX.Application.Web.dll --urls http://localhost:5049
```

- **Restart it just before you start.** The data is in memory, so a restart puts back whatever a rehearsal changed.
- **It needs no network** once it is published: every script, style and picture comes from the application.
- **In Edge**, open <http://localhost:5049> and the developer tools, on the **Network** panel, filtered to
  **Fetch/XHR**, which leaves only the requests HTMX sends. Turn off **Preserve log**, so that a page the browser loads
  itself starts the list again.
- **In the editor**, open the files the stops name, in the order of the stops, in a large font.
- **Rehearse the menu commands** that turn JavaScript off and on: in the developer tools, Ctrl+Shift+P, then
  "Disable JavaScript". It holds only while the developer tools are open.

## 1. Home (2 minutes)

Open `/`.

**Say:** This is an ordinary application: organizations, their contacts, a calendar of appointments with them, and the
users who manage them. A thousand organizations, all invented. It is Razor Pages, and the server draws all of it. There
is no API behind it that returns JSON.

**Do:** Press **Organizations** in the card. The Network panel shows one request, for the whole page, about 7 KB.

**Point at:** the page did not reload. The link is an ordinary link. One attribute on the `body` makes HTMX fetch the
page and swap it in.

**Show the code:** `Pages/Shared/_Layout.cshtml`, the `body` element: `hx-boost:inherited="true"`.

## 2. A list (4 minutes)

On `/organizations`.

**Do:** Type `freight` in the filter box. The list narrows as you type, to 28.

**Point at:**
- the address bar, which now says `filter=freight`;
- the request: about 5 KB of HTML. Open its **Response** and show that it is the table, not data.

**Do:** Press the **Contacts** header, and the rows change order. Press **Back**: the order before it returns, with
`freight` still in the box. Press **F5**: nothing changes.

**Say:** In an SPA the filter and the sort are state in the browser, and somebody writes the code that copies them into
the address and reads them back. Here the address is the only place they are. Back, reload and a bookmark work because
there is nothing to keep in step.

**Show the code:**
- `Pages/Organizations/_OrganizationList.cshtml`, the filter's `form`: `hx-get`, a trigger that waits 300 ms after the
  last key and sends at once on Enter, and `hx-push-url`. The element around it holds the target, for everything in the card.
- `Pages/Organizations/Index.cshtml.cs`, `OnGetAsync`: it reads the list once, then returns the partial if HTMX asked
  for a part, or the page if not. Both draw the same partial, so the two cannot disagree.

## 3. Archive and Undo (2 minutes)

On the list, still filtered by `freight`. Sort by name again if it is not.

**Do:** Open the menu at the end of the first row, Blueprint Freight, and press **Archive**.

**Point at:** four things changed: the row left, **Active** went from 28 to 27, **Archived** went from 2 to 3, and a
toast says so. The panel shows one request.

**Do:** Press **Undo** in the toast. It fades after eight seconds, and waits while the pointer is on it, so put the
pointer there before you talk.

**Say:** After a save, an SPA updates its own copy of the data or fetches it again, and everything that reads the copy
draws itself. Here the answer to the action is the part of the page it changed, already drawn. The browser has no copy
that can be out of date.

**Show the code:** `Pages/Organizations/_OrganizationListChanged.cshtml`. It is two partials: the list and the toast.

## 4. A form (4 minutes)

Open `/contacts/10017`, Emerson Exemplar. Open the edit page, `/contacts/10017/edit`, in a **second tab** and leave it
there. In the first tab, press **Edit**.

**Do**, in the first tab:
1. Press **Add a phone number**. A row appears with the keyboard in it. Type a number.
2. Press **Change** beside the organization, and type `mill`. The picker searches the server as you type. Press
   **Cancel**: the first Escape would only empty the search box.
3. Empty the name and press **Save changes**. The form comes back with "Enter a name." and the keyboard in that field,
   and the phone number is still there.

**Point at:** the refused save's status, 422. It is an error status, and HTMX swaps its answer in like any other. The
console logs it as a failed resource, which is the browser's own habit.

**Say:** The rules are attributes on one C# class, and the server checks them. There is no second copy in TypeScript. An
SPA can share its rules when its server runs the same language, and with .NET behind it, it usually writes them twice.

**Do:** Type a new name, `Terry Talk`, and save. Now go to the **second tab**, change the job title, and save.

**Point at:** the message, and "Saved as Terry Talk" under the name. The second tab was out of date, the server
noticed, and nothing was lost: what you typed is still in the form, with what was saved beside it. The status is 409.

**Say:** This has nothing to do with HTMX, and that is the point. It is a version number in a hidden field and a rule in
a C# service.

**Show the code:** `Pages/Contacts/ContactInput.cs` for the rules, then `Pages/Contacts/_PhoneNumberField.cshtml` for
the rows: **Add** is a submit button that posts the form to another handler.

## 5. Script off (3 minutes)

**Do:** In the developer tools, run "Disable JavaScript". Open `/organizations` again, so that the page starts without
it. Then do stops 2 and 3 again:
1. Type `freight`. Nothing happens, and there is an **Apply** button that was not there before. Press it, or Enter.
2. Archive the first row. The toast is there, and **Undo** works.

Then open `/contacts/10018/edit`. The organization is now a plain select. **Add a phone number** still adds a row.

**Say:** Nobody here is arguing for users who turn script off. This is a test of what the application is built on. The
script that did not load, the extension that broke it, the first second on a slow phone: each of those is this page, and
this page works. It is also why the tests are simple: most of them ask for a page and read the HTML.

**Point at:** the menu opened, too, with no script. It is the browser's own popover. The Network panel, filtered to
Fetch/XHR, stays empty: these are pages the browser loads itself.

**Do:** Run "Enable JavaScript", and reload. Forgetting this spoils the next stop.

## 6. A sign-in that expires (2 minutes)

Open `/components/app-shell` and scroll to **The server's time**, near the end.

**Do:** Press **Check the time**. It needs a sign-in, so the sign-in page opens. Press **Sign in**, scroll down again,
and press **Check the time**. The sign-in lasts 30 seconds. Talk until the time the page gives has passed, then press
**Check again**: the sign-in page opens, and it will lead back here.

**Say, while you wait:** Only a part of the page was asked for, so a redirect would have put the whole sign-in page
inside that part. Every SPA has code for this: an interceptor around each request that catches a 401 and tells the
router. Here it is one event on the server, for every page.

**Show the code:** `Authentication/HtmxCookieEvents.cs`, `SendTo`: a redirect for a browser, and for HTMX a 204 with the
address in a header.

## 7. What it costs (3 minutes)

Open `/comparison` and go to **What this application sends**.

**Say, from the table:**
- The first visit is 64.3 KB in 10 requests, 27 KB of it script. With script off it is 34.5 KB.
- A filter or a sort sends just under 5 KB, against about 7 KB for the whole page. Moving to another page saves nothing.
- So HTMX is here for how the page behaves, not to send less. No SPA was measured, so do not claim that one sends more.

**Then the costs**, from the last card. Read them out, and do not soften them:
- Every interaction is a request, so a slow connection shows in all of them.
- The answers fit these pages alone. A phone application would need an API.
- HTMX's attributes are text that no compiler checks. The browser tests are there for that.
- It is not free of script. This application has about 1,000 lines of its own, comments included.

**Then when to choose an SPA**: work offline, a drawing tool or an editor, many people editing one thing at once, or an
API that has to exist anyway.

**End with:** Before you choose, ask what your users do between saves. If the answer is that they fill in a form and
read a list, you may not need a second application in the browser to do it.

## Questions to expect

**How does it perform with many users?** It has not been load tested, so do not guess. The server does more work for
each answer than it would for JSON, since it draws the HTML. The list reads one page of rows by key, not by counting
past the ones before it, so a late page should cost about what the first one does.

**What about a slow connection?** It shows. The page marks what is waiting, and a newer request replaces an older one,
so answers never land out of order. But the wait is the wait. If your users are often on such a connection and work
between saves, that is a reason for an SPA.

**Why not Blazor?** It is a good question with no comparison here to answer it. The difference in kind is that Blazor
gives you components with state, on the server over an open connection or in the browser over a runtime it downloads.
Here there is no state between requests. Someone who wants C# components that react should look at Blazor.

**Can the two be mixed?** Yes, by page: a page that needs an SPA can be one, and the rest need not be. This application
has no such page to show.

**Is HTML from the server safe to swap in?** Razor encodes what it writes, as on any page. This application also sends a
Content Security Policy with a nonce and Trusted Types, and a browser test checks that a script in an answer never runs.

**How do you test it?** Mostly without a browser: a request, an answer, and assertions about the HTML. What markup
cannot show, such as where the keyboard goes, is tested in Edge with Playwright.

**Where does component state go, such as an open menu?** To the browser where it has an element for it (`popover`,
`dialog`, `details`), to the address when it should survive a reload, and to a cookie for a choice such as the theme.

**Do I need all these components?** No. `/components` has 86 so that nobody can say a starter kit has something this
approach cannot do. Each page ends with how it uses HTMX, and many say that it needs none.

**HTMX 2 or 4?** This is 4.0.2, pinned. Some habits from version 2 break: attributes reach an element's children only
when they say `:inherited`, and an error's answer is swapped in.

## If something goes wrong

- **A page looks changed by a rehearsal:** stop the application and start it again.
- **Undo faded before you pressed it:** open **Archived** and restore the row from its menu. The point is the same.
- **The second tab saved with no conflict:** it was opened after the first tab's save, or reloaded. Open the history of
  the contact, `/contacts/10017/history`, and show what each save changed instead.
- **Nothing happens when you type in a filter:** script is still off.
