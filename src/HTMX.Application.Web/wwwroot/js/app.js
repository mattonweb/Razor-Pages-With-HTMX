// The script the application keeps. What HTMX marks busy says so to assistive technology, as it shows it to the eye.
// The menu button switches the side nav between its full width and an icon rail, which it keeps, and Escape closes the
// full nav where it fills a narrow window, a toast goes when Dismiss is pressed or when it has faded out and rises
// above a bar it would cover, a dialog opened from a menu gives the keyboard back to the menu's button, a menu's item
// is pressed by its key while the menu is open, a dialog's button takes the place of the link that stands in for it
// where the browser can use it, a request HTMX sends that fails says so in a toast, a form that sends a file shows how
// much of it has gone, Escape hides a tooltip, a range slider's value shows as it moves, a countdown counts down, a
// one-time code field sends its form once it is full, the page takes the mode the theme controller chose, a calendar's
// days are one stop for Tab, moved along by the arrow keys, and a code sample's Copy copies its lines. Every listener
// is on the document, or on the window for its size, and the observer watches the whole document, rather than an
// element, because when the back button restores a page, HTMX swaps in a new body and with it new elements.
(() => {
  // HTMX loads before this script. When it has not, say so on the root, so that the brand's CSS shows the Apply
  // buttons that a form HTMX would otherwise send as you go needs without it.
  if (typeof window.htmx === "undefined") {
    document.documentElement.dataset.htmx = "absent";
  }

  // While a request runs, HTMX puts the class htmx-request on the element hx-indicator names, or else on the element
  // that sent it, which draws the busy bar, a busy button's spinner and a grid's faded rows, but sets nothing that
  // assistive technology reads. So the element says aria-busy="true" for as long as it holds the class, as the brand
  // asks of whatever waits for a request. The observer follows the class itself, which HTMX keeps while any request
  // that marked the element runs, as when hx-sync's replace aborts one request for the next. An element a view drew
  // busy, such as a running job's card, keeps its own aria-busy: the script takes away only what it set.
  const requestClass = window.htmx?.config.requestClass;
  const markedBusy = new WeakSet();
  const sayWhetherBusy = (element) => {
    const busy = element.classList.contains(requestClass);
    if (busy && !element.hasAttribute("aria-busy")) {
      element.setAttribute("aria-busy", "true");
      markedBusy.add(element);
    } else if (!busy && markedBusy.delete(element)) {
      element.removeAttribute("aria-busy");
    }
  };

  if (requestClass) {
    new MutationObserver((changes) => {
      for (const change of changes) {
        sayWhetherBusy(change.target);
      }
    }).observe(document.documentElement, { subtree: true, attributeFilter: ["class"] });
  }

  // The menu button switches the side nav between full and a rail. In a window at least Tailwind's lg wide, 64rem, as
  // app.css has it, the choice is kept in a cookie, from which the server draws the next page's nav (NavCookie.cs):
  // rail is kept for a year, and full, which such a window has anyway, takes the cookie away. In a narrower one the
  // full nav fills the window over the page until a link closes it, so nothing is kept there.
  const narrow = window.matchMedia("(width < 64rem)");
  const keepNav = (value, seconds) => {
    document.cookie = `nav=${value}; Path=/; Max-Age=${seconds}; SameSite=Lax; Secure`;
  };

  const toggleSelector = "[data-action='toggle-nav']";
  const navIsFull = () => document.getElementById("app-nav").offsetWidth > 100;
  const describeButton = () =>
    document.querySelector(toggleSelector)?.setAttribute("aria-expanded", String(navIsFull()));

  document.addEventListener("click", (event) => {
    const button = event.target.closest(toggleSelector);
    if (!button) {
      return;
    }

    const isRail = !navIsFull();
    document.getElementById("app-shell").dataset.nav = isRail ? "full" : "rail";
    button.setAttribute("aria-expanded", String(isRail));
    if (!narrow.matches) {
      keepNav(isRail ? "" : "rail", isRail ? 0 : 365 * 24 * 60 * 60);
    }
  });
  document.addEventListener("DOMContentLoaded", describeButton);
  document.addEventListener("htmx:after:swap", describeButton);

  // In a narrow window the full nav hides the page, so Escape closes it as the menu button does, and gives the keyboard
  // to the button when it was in the nav. A link needs nothing here: its page comes with a new nav.
  document.addEventListener("keydown", (event) => {
    const button = document.querySelector(toggleSelector);
    if (event.key !== "Escape" || !button || !narrow.matches || !navIsFull()) {
      return;
    }

    const inNav = document.getElementById("app-nav").contains(document.activeElement);
    button.click();
    if (inNav) {
      button.focus();
    }
  });

  // The stylesheet fades a toast out after 8 seconds, and pauses while the pointer or the keyboard is on it; once it
  // has faded, or Dismiss is pressed, the toast is removed, so that nothing invisible stays in the page. A toast is
  // marked data-toast, and it has faded when an animation of its own ends with it hidden, so neither the classes that
  // style it nor the name of that animation matter here.
  document.addEventListener("click", (event) => {
    event.target.closest("[data-action='dismiss-toast']")?.closest("[data-toast]")?.remove();
  });
  document.addEventListener("animationend", (event) => {
    if (event.target.matches("[data-toast]") && getComputedStyle(event.target).visibility === "hidden") {
      event.target.remove();
    }
  });

  // A code sample's Copy, marked data-action="copy-code", writes the sample's lines to the clipboard, each without its
  // prompt, so that a command copied runs as it is, and says so for two seconds in the sample's status, which a
  // screen reader reads. A sample that is a field, such as a link to share, holds a control marked data-code-value in
  // place of lines, whose value it writes. A copy the browser refuses, as on a page that is not served securely, says
  // that instead.
  const copiedFor = new WeakMap();
  document.addEventListener("click", async (event) => {
    const sample = event.target.closest("[data-action='copy-code']")?.closest("[data-code-sample]");
    if (!sample) {
      return;
    }

    // A page's example is a sample too, of its own code, and may hold others: only what is this sample's own counts.
    const own = (selector) =>
      [...sample.querySelectorAll(selector)].filter((part) => part.closest("[data-code-sample]") === sample);
    const text = own("[data-code-value]")[0]?.value ?? own("[data-code-line]").map((line) => {
      const copy = line.cloneNode(true);
      copy.querySelector("[data-prompt]")?.remove();
      return copy.textContent;
    }).join("\n");
    const status = own("[role='status']")[0];
    try {
      await navigator.clipboard.writeText(text);
      status.textContent = "Copied";
    } catch {
      status.textContent = "Could not copy";
    }

    clearTimeout(copiedFor.get(status));
    copiedFor.set(status, setTimeout(() => { status.textContent = ""; }, 2000));
  });

  // The stylesheet shows a tooltip while its holder, marked data-tooltip, is under the pointer or holds the keyboard's
  // focus. Escape hides the one showing without moving the keyboard, by marking its holder data-tooltip-hidden, and
  // the mark goes once the pointer or the keyboard has left the holder, so the tooltip shows again when it comes back.
  document.addEventListener("keydown", (event) => {
    if (event.key !== "Escape") {
      return;
    }

    for (const holder of document.querySelectorAll("[data-tooltip]")) {
      if (holder.matches(":hover, :has(:focus-visible)")) {
        holder.setAttribute("data-tooltip-hidden", "");
      }
    }
  });
  const leaveTooltip = (event) => {
    const holder = event.target.closest?.("[data-tooltip-hidden]");
    if (holder && !holder.contains(event.relatedTarget)) {
      holder.removeAttribute("data-tooltip-hidden");
    }
  };
  document.addEventListener("pointerout", leaveTooltip);
  document.addEventListener("focusout", leaveTooltip);

  // A range slider's value shows in the <output> that names the slider in its for attribute, and a slider with
  // data-range-text, such as "{0} people", says its value that way, to the eye and by aria-valuetext. Both are kept
  // in step as the thumb moves; without script they show the value the page was drawn with.
  document.addEventListener("input", (event) => {
    const slider = event.target;
    if (!(slider instanceof HTMLInputElement) || slider.type !== "range" || !slider.id) {
      return;
    }

    const template = slider.dataset.rangeText;
    const text = template ? template.replace("{0}", slider.value) : slider.value;
    if (template) {
      slider.setAttribute("aria-valuetext", text);
    }

    for (const output of document.querySelectorAll(`output[for~="${CSS.escape(slider.id)}"]`)) {
      output.textContent = text;
    }
  });

  // The theme controller's answer says the mode chosen in its form's data-theme-choice, and the root element takes it
  // once HTMX has swapped the answer in, since HTMX swaps elements and not the root's attributes. For system the
  // stylesheet pins no mode, so the page follows the operating system. The layout writes the same attribute as it
  // draws a page, so this only changes the page already open.
  document.addEventListener("htmx:after:swap", () => {
    const choice = document.getElementById("theme-controller")?.dataset.themeChoice;
    if (choice) {
      document.documentElement.dataset.theme = choice;
    }
  });

  // A one-time code field, an input with data-otp-field, sends its form once it holds as many digits as it takes,
  // typed or pasted, as Verify would: HTMX sends the form when it hears the submit, and without HTMX the browser
  // does. A trigger filter on the form could say the same, but HTMX compiles a filter from the attribute's text,
  // which the page's security policy refuses.
  document.addEventListener("input", (event) => {
    const field = event.target;
    if (!(field instanceof HTMLInputElement) || !field.hasAttribute("data-otp-field")) {
      return;
    }

    if (field.value.length === field.maxLength && /^[0-9]+$/.test(field.value)) {
      field.form?.requestSubmit();
    }
  });

  // A calendar's days, the links or a form's buttons in a table marked data-calendar-days, are one stop for Tab, as the
  // brand asks: only the day chosen, else today, else the first day that can be chosen, stays in the tab order, and the
  // arrow keys move a day or a week to another day that can be chosen, stopping where there is none. Without script
  // every day is in the tab order. Each day carries its date in data-date, so the day a week on is found by its date.
  const daysOf = (table) => [...table.querySelectorAll("[data-date]")];
  const giveTabStops = () => {
    for (const table of document.querySelectorAll("[data-calendar-days]")) {
      const days = daysOf(table);
      const home = days.find((day) => day.getAttribute("aria-current") === "date")
        ?? days.find((day) => day.hasAttribute("data-today")) ?? days[0];
      for (const day of days) {
        day.tabIndex = day === home ? 0 : -1;
      }
    }
  };
  document.addEventListener("DOMContentLoaded", giveTabStops);
  document.addEventListener("htmx:after:swap", giveTabStops);

  const calendarSteps = { ArrowLeft: -1, ArrowRight: 1, ArrowUp: -7, ArrowDown: 7 };
  document.addEventListener("keydown", (event) => {
    const step = calendarSteps[event.key];
    const day = event.target.closest?.("[data-calendar-days] [data-date]");
    if (!step || !day || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) {
      return;
    }

    event.preventDefault();
    const date = new Date(`${day.dataset.date}T00:00:00Z`);
    date.setUTCDate(date.getUTCDate() + step);
    const target = day.closest("[data-calendar-days]")
      .querySelector(`[data-date="${date.toISOString().slice(0, 10)}"]`);
    if (target) {
      day.tabIndex = -1;
      target.tabIndex = 0;
      target.focus();
    }
  });

  // A countdown, an element with data-countdown-seconds, counts down from the seconds the page drew it with, measured
  // on this page's own clock from when it first saw the element, so that the device's time of day does not matter
  // and one swapped in later starts from its own. At zero it stops and raises countdown-ended, once, which bubbles to
  // whatever asks the server what happens now.
  const clockOf = (seconds) =>
    `${String(Math.floor(seconds / 60)).padStart(2, "0")}:${String(seconds % 60).padStart(2, "0")}`;

  const tickCountdowns = () => {
    const now = performance.now();
    for (const countdown of document.querySelectorAll("[data-countdown-seconds]:not([data-countdown-ended])")) {
      countdown.dataset.countdownStart ??= String(now);
      const gone = Math.floor((now - Number(countdown.dataset.countdownStart)) / 1000);
      const left = Math.max(0, Number(countdown.dataset.countdownSeconds) - gone);
      const shown = clockOf(left);
      if (countdown.textContent !== shown) {
        countdown.textContent = shown;
      }

      if (left === 0) {
        countdown.dataset.countdownEnded = "";
        countdown.dispatchEvent(new CustomEvent("countdown-ended", { bubbles: true }));
      }
    }
  };

  setInterval(tickCountdowns, 250);

  // A toast never covers a bar of actions at the bottom of the window, which is marked data-bottom-bar, as the form
  // action bar is. The toast region sits 24px above the window's bottom, so a bar stuck 16px above it would be under
  // the toasts, and with it the button just pressed. While the region holds a toast and would cover such a bar, it
  // rises to sit above the bar, as far from it as its toasts are from each other, and comes back down once it would
  // not. It is placed as a toast arrives, which starts the toast's rise, and as the page scrolls or the window
  // changes size. Without script the toasts stay where they are.
  const placeToasts = () => {
    const region = document.getElementById("toasts");
    region.style.removeProperty("bottom");
    if (!region.querySelector("[data-toast]")) {
      return;
    }

    const toasts = region.getBoundingClientRect();
    const covered = [...document.querySelectorAll("[data-bottom-bar]")]
      .map((bar) => bar.getBoundingClientRect())
      .filter((bar) => bar.top < toasts.bottom && bar.bottom > toasts.top
        && bar.left < toasts.right && bar.right > toasts.left);
    if (covered.length === 0) {
      return;
    }

    const barTop = Math.min(...covered.map((bar) => bar.top));
    const gap = parseFloat(getComputedStyle(region).rowGap);
    region.style.bottom = `${document.documentElement.clientHeight - barTop + gap}px`;
  };
  document.addEventListener("animationstart", (event) => {
    if (event.target.matches("[data-toast]")) {
      placeToasts();
    }
  });
  document.addEventListener("scroll", placeToasts, { passive: true });
  window.addEventListener("resize", placeToasts);

  // A dialog gives the keyboard back, when it closes, to whatever had it when it opened. A button in a row's menu that
  // opens a dialog would leave it nowhere: the menu closes as the dialog opens, and takes that button out of reach. So
  // the keyboard moves to the button that opens the menu first, while the click is still being handled and before
  // the dialog opens, and Cancel, Escape and a request that fails all bring it back there.
  document.addEventListener("click", (event) => {
    const menu = event.target.closest("[command='show-modal']")?.closest("[popover]");
    if (menu) {
      document.querySelector(`[popovertarget="${CSS.escape(menu.id)}"]`)?.focus();
    }
  });

  // A menu's item can name a key in aria-keyshortcuts, a letter alone, which presses it while its menu is open and
  // at no other time, so the key gets in the way of nothing else: not typing, nor the browser's own keys.
  document.addEventListener("keydown", (event) => {
    const typing = event.target.closest?.("input, select, textarea");
    if (typing || event.altKey || event.ctrlKey || event.metaKey || event.repeat || event.key.length !== 1) {
      return;
    }

    const item = [...document.querySelectorAll(":popover-open [aria-keyshortcuts]")]
      .find((candidate) => candidate.getAttribute("aria-keyshortcuts").toLowerCase() === event.key.toLowerCase());
    if (item) {
      event.preventDefault();
      item.click();
    }
  });

  // A link marked data-dialog-link leads to a page that asks what a dialog would ask, which any browser can show. The
  // <template> after it holds the button that opens the dialog itself with commandfor, which only a browser with
  // invoker commands can use. In such a browser the button takes the link's place, as the page loads and after each
  // swap, which brings links again; the keyboard, if it was on the link, moves to the button. Elsewhere, and without
  // script, the link stays.
  const hasInvokerCommands = "commandForElement" in HTMLButtonElement.prototype;
  const openDialogsInPlace = () => {
    if (!hasInvokerCommands) {
      return;
    }

    for (const link of document.querySelectorAll("a[data-dialog-link]")) {
      const template = link.nextElementSibling;
      if (template instanceof HTMLTemplateElement) {
        const button = template.content.firstElementChild.cloneNode(true);
        const focused = document.activeElement === link;
        link.replaceWith(button);
        if (focused) {
          button.focus();
        }
      }
    }
  };
  document.addEventListener("DOMContentLoaded", openDialogsInPlace);
  document.addEventListener("htmx:after:swap", openDialogsInPlace);

  // A side panel, a dialog marked data-side-panel, is not modal: the page beside it stays usable, and the server draws
  // it open. Its close link, marked data-side-panel-close, leads to the page without it. Escape, or a click outside
  // the panel on nothing that acts by itself, presses that link, unless a modal dialog or a popover is open, which
  // Escape and the click close first. Whichever closes it, the keyboard goes first to the link that opened it, named
  // by the panel's data-opened-by, so that HTMX puts it back there in the content it swaps in. Without script the
  // close link alone closes it, loading the page.
  const sidePanel = () => document.querySelector("[data-side-panel]");
  const somethingOnTop = () => document.querySelector("dialog:modal, :popover-open") !== null;
  const giveBackKeyboard = (panel) =>
    document.getElementById(panel.dataset.openedBy)?.focus({ preventScroll: true });
  const closeSidePanel = (panel) => {
    giveBackKeyboard(panel);
    panel.querySelector("[data-side-panel-close]")?.click();
  };

  document.addEventListener("click", (event) => {
    const panel = sidePanel();
    if (!panel) {
      return;
    }

    if (event.target.closest("[data-side-panel-close]")) {
      giveBackKeyboard(panel);
      return;
    }

    const acts = event.target.closest("a, button, input, select, textarea, label, summary, [tabindex], [popover]");
    if (panel.contains(event.target) || acts || somethingOnTop()) {
      return;
    }

    closeSidePanel(panel);
  });
  document.addEventListener("keydown", (event) => {
    const panel = sidePanel();
    if (event.key !== "Escape" || event.defaultPrevented || !panel || somethingOnTop()) {
      return;
    }

    closeSidePanel(panel);
  });

  // A bulk bar, marked data-bulk-bar, shows while a row's box in its form is checked, which the stylesheet decides,
  // and leads with how many are, which only script can count: its data-bulk-count says so as a box changes, as the
  // page loads or comes back from the browser's cache, and after each swap. Clear is the form's reset button, which
  // unchecks every box with no script, but hides the bar it is in, so the keyboard goes to the first row's box.
  const boxes = (form) => form.querySelectorAll("tbody input[type='checkbox']");
  const countChecked = (form) => {
    const checked = [...boxes(form)].filter((box) => box.checked).length;
    for (const count of form.querySelectorAll("[data-bulk-count]")) {
      count.textContent = `${checked} selected`;
    }
  };
  const countEveryBar = () => {
    for (const bar of document.querySelectorAll("[data-bulk-bar]")) {
      const form = bar.closest("form");
      if (form) {
        countChecked(form);
      }
    }
  };

  document.addEventListener("change", (event) => {
    const form = event.target.closest?.("form");
    if (form?.querySelector("[data-bulk-bar]")) {
      countChecked(form);
    }
  });
  document.addEventListener("reset", (event) => {
    const form = event.target;
    if (!form.querySelector?.("[data-bulk-bar]")) {
      return;
    }

    // The form's boxes are unchecked only once the reset event is over.
    setTimeout(() => {
      countChecked(form);
      boxes(form)[0]?.focus();
    });
  });
  document.addEventListener("DOMContentLoaded", countEveryBar);
  document.addEventListener("htmx:after:swap", countEveryBar);
  window.addEventListener("pageshow", countEveryBar);

  // An answer the page planned for has content made for the request's target, with whatever status the handler chose,
  // such as 422 for a form to correct. An error status with no content, such as the 400 a stale antiforgery token
  // gets, and any 5xx are not planned for: HTMX 4 would swap them in like any other, emptying the target or putting a
  // whole error page inside it. Back and Forward are the exception: the address has already changed, so the error
  // page they get is shown, as the browser would show it without HTMX.
  const unplanned = (ctx) => {
    const status = ctx.response?.status ?? 200;
    if (status < 400 || ctx.request.headers["HX-History-Restore-Request"]) {
      return false;
    }

    return status >= 500 || ctx.text.trim() === "";
  };

  // What went wrong, by the template the layout holds for it: an answer the page did not plan for, no answer within
  // HTMX's timeout, or no answer at all, because the connection was lost.
  const failure = (ctx) => {
    if (ctx.response) {
      return "answer";
    }

    return ctx.request.signal.reason === "timeout" ? "timeout" : "connection";
  };

  // A request that fails changes nothing on the page. The toast region says what happened, and the keyboard goes
  // back where it was. A dialog the request came from closes, as Cancel would close it, because a modal dialog keeps
  // the toast out of sight and out of reach of a screen reader. A button that hx-disable turned off lost the focus,
  // so it gets it back once HTMX turns it on again, after this event, unless the user has moved on.
  const fail = (ctx) => {
    ctx.sourceElement.closest("dialog[open]")?.close();
    const toast = document.getElementById(`request-failed-${failure(ctx)}`);
    document.getElementById("toasts").replaceChildren(toast.content.cloneNode(true));
    const control = ctx.sourceEvent?.submitter ?? ctx.sourceElement;
    setTimeout(() => {
      if (document.activeElement === document.body && control.isConnected && !control.closest("dialog")) {
        control.focus();
      }
    });
  };

  // Cancelling the swap stops the history update too, which a boosted link would otherwise make: neither
  // htmx.config.noSwap nor hx-status does, since HTMX still runs the swap, with nothing to swap in.
  document.addEventListener("htmx:before:swap", (event) => {
    if (unplanned(event.detail.ctx)) {
      event.preventDefault();
      fail(event.detail.ctx);
    }
  });

  // HTMX raises htmx:error with the request's context when the request fails, and without one for an error in an
  // hx-on handler, which is not a request's.
  document.addEventListener("htmx:error", (event) => {
    if (event.detail.ctx) {
      fail(event.detail.ctx);
    }
  });

  // A form that sends a file says how much of it has gone, which HTMX 4 cannot: it sends with fetch, which reports
  // nothing of an upload. HTMX sends each request through ctx.fetch, the browser's fetch unless a listener of
  // htmx:before:request has put another there (4.0.2 source, #issueRequest). For a form that holds an element marked
  // data-upload-progress, around a <progress> and the amount its label gives, marked data-upload-amount, the request
  // goes by XMLHttpRequest instead, whose upload reports its progress, and the script fills in both as it does. HTMX
  // gets a Response, as fetch would give it: rejected with a TypeError when the connection fails, and with an
  // AbortError when HTMX gives the request up, as at its timeout. HTMX does everything else as before: the headers,
  // the queue, the timeout, the busy button and the swap. The element is hidden until the upload starts, so without
  // script or without HTMX it never shows, and the browser reports the upload itself.
  const statusesWithoutBody = [101, 204, 205, 304];

  const responseOf = (xhr) => {
    const headers = new Headers();
    for (const line of xhr.getAllResponseHeaders().split("\r\n")) {
      const colon = line.indexOf(":");
      if (colon > 0) {
        headers.append(line.slice(0, colon), line.slice(colon + 1).trim());
      }
    }

    const body = statusesWithoutBody.includes(xhr.status) ? null : xhr.responseText;
    const response = new Response(body, { status: xhr.status, statusText: xhr.statusText, headers });
    Object.defineProperty(response, "url", { value: xhr.responseURL });
    return response;
  };

  // The amount is a percentage in the page's language, as "42%".
  const percent = new Intl.NumberFormat(document.documentElement.lang || undefined, { style: "percent" });

  const showSent = (shown, fraction) => {
    shown.querySelector("progress").value = fraction;
    const amount = shown.querySelector("[data-upload-amount]");
    if (amount) {
      amount.textContent = percent.format(fraction);
    }
  };

  const sendWithProgress = (url, request, shown) => new Promise((resolve, reject) => {
    const givenUp = () => new DOMException("The request was given up.", "AbortError");
    if (request.signal.aborted) {
      reject(givenUp());
      return;
    }

    const xhr = new XMLHttpRequest();
    xhr.open(request.method, url);
    for (const [name, value] of Object.entries(request.headers)) {
      xhr.setRequestHeader(name, value);
    }

    xhr.upload.addEventListener("progress", (event) => {
      if (event.lengthComputable) {
        showSent(shown, event.loaded / event.total);
      }
    });
    xhr.addEventListener("load", () => resolve(responseOf(xhr)));
    xhr.addEventListener("error", () => reject(new TypeError("The connection failed.")));
    xhr.addEventListener("abort", () => reject(givenUp()));
    request.signal.addEventListener("abort", () => xhr.abort(), { once: true });
    xhr.send(request.body);
  });

  const uploadProgressOf = (ctx) =>
    ctx.sourceElement.closest("form")?.querySelector("[data-upload-progress]");

  document.addEventListener("htmx:before:request", (event) => {
    const { ctx } = event.detail;
    const shown = uploadProgressOf(ctx);
    if (!shown?.querySelector("progress") || !(ctx.request.body instanceof FormData)) {
      return;
    }

    showSent(shown, 0);
    shown.hidden = false;
    ctx.fetch = (url, request) => sendWithProgress(url, request, shown);
  });

  // The answer replaces the form, its progress with it; a request that failed leaves the form, so it hides again.
  document.addEventListener("htmx:finally:request", (event) => {
    const shown = uploadProgressOf(event.detail.ctx);
    if (shown) {
      shown.hidden = true;
    }
  });
})();
