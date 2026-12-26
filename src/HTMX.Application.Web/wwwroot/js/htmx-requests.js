// What the application adds to the requests HTMX sends, beside app.js, which is what the pages do themselves. What HTMX
// marks busy says so to assistive technology, as it shows it to the eye, a request that fails changes nothing on the
// page and says so in a toast, and a form that sends a file shows how much of it has gone. As in app.js, every listener
// is on the document, and the observer watches the whole of it, because HTMX swaps in new elements. When HTMX has not
// loaded there are no requests, and nothing here runs.
(() => {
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
