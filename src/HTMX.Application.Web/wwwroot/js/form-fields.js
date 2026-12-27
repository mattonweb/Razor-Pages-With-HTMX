// The script of the form fields that need some, beside app.js, for the pages, and htmx-requests.js, for the requests
// HTMX sends. A number field's buttons step its number, a password field's button shows the password, a drop zone lists
// the files it holds, which stay on the user's device until the form is sent, a combo box opens the suggestions the
// server sends it, a tree's checkboxes follow one another, a reorder list's rows are dragged by their handles, and the
// two thumbs of a range slider keep their order. As in app.js, every listener is on the document, because HTMX swaps in
// new elements, and each field is found by its data- attributes, never by a class.
(() => {
  // A number field's buttons. A press steps the input as its own arrow keys do, which keeps to its min, max and step,
  // and raises input and change, so that a form that listens for the user's own change hears this one. The button that
  // would pass a limit says aria-disabled, not disabled, so that it keeps the keyboard when a press reaches the limit.
  const stepsOf = (input) =>
    input.closest("[data-number-field]")?.querySelectorAll("[data-action='step-number']") ?? [];

  const canStep = (input, step) => {
    const value = input.valueAsNumber;
    const limit = step < 0 ? input.min : input.max;
    return Number.isNaN(value) || limit === "" || (step < 0 ? value > Number(limit) : value < Number(limit));
  };

  const markLimits = (input) => {
    for (const button of stepsOf(input)) {
      if (canStep(input, Number(button.dataset.step))) {
        button.removeAttribute("aria-disabled");
      } else {
        button.setAttribute("aria-disabled", "true");
      }
    }
  };

  document.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action='step-number']");
    const input = button?.closest("[data-number-field]")?.querySelector("input[type='number']");
    if (!input || button.getAttribute("aria-disabled") === "true") {
      return;
    }

    if (Number(button.dataset.step) < 0) {
      input.stepDown();
    } else {
      input.stepUp();
    }

    input.dispatchEvent(new Event("input", { bubbles: true }));
    input.dispatchEvent(new Event("change", { bubbles: true }));
  });
  document.addEventListener("input", (event) => markLimits(event.target));

  // A range slider with two thumbs is two sliders over one track. A thumb stops at the other, the line between them
  // follows, and the lower one lies on top past the middle of the scale, so that two thumbs at the highest value can be
  // parted. The listener captures the input, so that the value is put right before app.js shows it and HTMX sends it.
  const placeOf = (slider) =>
    `${(slider.valueAsNumber - slider.min) * 100 / (slider.max - slider.min)}%`;

  document.addEventListener("input", (event) => {
    const pair = event.target.closest?.("[data-range-pair]");
    if (!pair) {
      return;
    }

    const [from, to] = pair.querySelectorAll("input");
    if (event.target === from) {
      from.value = Math.min(from.valueAsNumber, to.valueAsNumber);
    } else {
      to.value = Math.max(from.valueAsNumber, to.valueAsNumber);
    }

    const line = pair.querySelector("line");
    line.setAttribute("x1", placeOf(from));
    line.setAttribute("x2", placeOf(to));
    from.dataset.raised = String(from.valueAsNumber * 2 > Number(from.min) + Number(from.max));
  }, { capture: true });

  // A password field's button shows the password by making its input a text one, and says so in aria-pressed. The
  // password is hidden again before its form is sent, so that the browser offers to save it and never keeps it among
  // the text it fills in elsewhere. The listener captures the submit, to be there before HTMX.
  const showPassword = (field, shown) => {
    const input = field.querySelector("input");
    input.type = shown ? "text" : "password";
    field.querySelector("[data-action='show-password']").setAttribute("aria-pressed", String(shown));
  };

  document.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action='show-password']");
    if (button) {
      showPassword(button.closest("[data-password-field]"), button.getAttribute("aria-pressed") !== "true");
    }
  });
  document.addEventListener("submit", (event) => {
    for (const field of event.target.querySelectorAll("[data-password-field]")) {
      showPassword(field, false);
    }
  }, { capture: true });

  // A drop zone's files. A file input holds only the files of its last choice or drop, so the script keeps them all and
  // puts them back in the input together, which is then what the form sends, with HTMX and without it. The rows are
  // made from the zone's <template>, so the server draws how one looks. Nothing leaves the device before the form does.
  const filesOf = new WeakMap();
  const zoneOf = (element) => element.closest?.("[data-drop-zone]");
  const inputOf = (zone) => zone.querySelector("input[type='file']");
  const sameFile = (one, other) =>
    one.name === other.name && one.size === other.size && one.lastModified === other.lastModified;

  // A size in the page's language, such as "640 KB" or "1.2 MB".
  const language = document.documentElement.lang || undefined;
  const figures = new Intl.NumberFormat(language, { maximumFractionDigits: 1 });
  const sizeOf = (bytes) => {
    const amount = Math.ceil(bytes / 1024);
    return amount < 1024 ? `${figures.format(amount)} KB` : `${figures.format(bytes / 1024 / 1024)} MB`;
  };

  // The picture is drawn on a canvas from the file itself, cut to a square, since the page's security policy shows no
  // image but the application's own. A file that is no picture, or one the browser cannot read, keeps its icon.
  const drawPicture = async (file, canvas) => {
    if (!file.type.startsWith("image/")) {
      return;
    }

    try {
      const picture = await createImageBitmap(file);
      const side = Math.min(picture.width, picture.height);
      canvas.getContext("2d").drawImage(
        picture, (picture.width - side) / 2, (picture.height - side) / 2, side, side,
        0, 0, canvas.width, canvas.height);
      picture.close();
      canvas.hidden = false;
      canvas.nextElementSibling.setAttribute("hidden", "");
    } catch {
      // The icon stays.
    }
  };

  const rowOf = (zone, file) => {
    const row = zone.querySelector("[data-drop-row]").content.firstElementChild.cloneNode(true);
    row.querySelector("[data-drop-name]").textContent = file.name;
    row.querySelector("[data-drop-size]").textContent = sizeOf(file.size);
    row.querySelector("[data-action='remove-file']").setAttribute("aria-label", `Remove ${file.name}`);
    drawPicture(file, row.querySelector("canvas"));
    return row;
  };

  const showFiles = (zone) => {
    const files = [...inputOf(zone).files];
    zone.querySelector("[data-drop-list]").replaceChildren(...files.map((file) => rowOf(zone, file)));
    const total = files.reduce((sum, file) => sum + file.size, 0);
    const count = files.length === 1 ? "1 file" : `${files.length} files`;
    zone.querySelector("[data-drop-count]").textContent = files.length === 0 ? "" : `${count}, ${sizeOf(total)}`;
  };

  const holdFiles = (zone, files) => {
    const transfer = new DataTransfer();
    for (const file of files) {
      transfer.items.add(file);
    }

    const input = inputOf(zone);
    input.files = transfer.files;
    filesOf.set(input, files);
    showFiles(zone);
  };

  document.addEventListener("change", (event) => {
    const zone = zoneOf(event.target);
    if (!zone || event.target !== inputOf(zone)) {
      return;
    }

    const held = filesOf.get(event.target) ?? [];
    const added = [...event.target.files].filter((file) => !held.some((other) => sameFile(file, other)));
    holdFiles(zone, [...held, ...added]);
  });

  // Remove gives the keyboard to the next file's Remove, else the one before, else the area.
  document.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action='remove-file']");
    if (!button) {
      return;
    }

    const zone = zoneOf(button);
    const position = [...zone.querySelectorAll("[data-action='remove-file']")].indexOf(button);
    holdFiles(zone, [...inputOf(zone).files].filter((file, index) => index !== position));
    const left = zone.querySelectorAll("[data-action='remove-file']");
    (left[Math.min(position, left.length - 1)] ?? inputOf(zone)).focus();
  });

  // The area says while files are over it that it takes them. The input covers the area, so it is what they enter.
  const markDropping = (event) => {
    const zone = zoneOf(event.target);
    if (zone && event.target === inputOf(zone)) {
      zone.toggleAttribute("data-dropping", event.type === "dragenter");
    }
  };
  for (const name of ["dragenter", "dragleave", "drop"]) {
    document.addEventListener(name, markDropping);
  }

  // A combo box: a text input under which HTMX puts the suggestions the server draws. The script opens and closes them,
  // moves through them with the arrow keys while the focus stays in the input, and fills the input with the one chosen.
  // It gives the input its combobox role, and shows the button that lists everything, only where HTMX is there to ask
  // for suggestions, since without them the field is a text input.
  const comboOf = (element) => element?.closest?.("[data-combo]");
  const comboInput = (combo) => combo.querySelector("input[type='text']");
  const suggestionsOf = (combo) => combo.querySelector("[data-combo-suggestions]");
  const optionsOf = (combo) => [...combo.querySelectorAll("[role='option']")];
  const activeOption = (combo) => combo.querySelector("[role='option'][aria-selected='true']");
  const isOpen = (combo) => suggestionsOf(combo)?.hidden === false;

  // The combo boxes waiting for suggestions, each with what to do once they come: move to the first, to the last, or
  // to none. One that was closed, or whose suggestion was chosen, waits no more, so a late answer never opens it.
  const waiting = new Map();

  const activate = (combo, option) => {
    for (const other of optionsOf(combo)) {
      other.setAttribute("aria-selected", String(other === option));
    }

    if (option) {
      comboInput(combo).setAttribute("aria-activedescendant", option.id);
      option.scrollIntoView({ block: "nearest" });
    } else {
      comboInput(combo).removeAttribute("aria-activedescendant");
    }
  };

  const closeSuggestions = (combo) => {
    waiting.delete(combo);
    if (isOpen(combo)) {
      suggestionsOf(combo).hidden = true;
      comboInput(combo).setAttribute("aria-expanded", "false");
      comboInput(combo).removeAttribute("aria-controls");
      activate(combo, null);
    }
  };

  const openSuggestions = (combo) => {
    const list = combo.querySelector("[role='listbox']");
    suggestionsOf(combo).hidden = false;
    comboInput(combo).setAttribute("aria-expanded", String(list !== null));
    if (list) {
      comboInput(combo).setAttribute("aria-controls", list.id);
    } else {
      comboInput(combo).removeAttribute("aria-controls");
    }

    const position = waiting.get(combo);
    activate(combo, position === null ? null : optionsOf(combo).at(position) ?? null);
    waiting.delete(combo);
  };

  // The input's hx-trigger listens for this event, beside what is typed.
  const askForSuggestions = (combo, position) => {
    waiting.set(combo, position);
    comboInput(combo).dispatchEvent(new Event("suggest"));
  };

  const chooseOption = (combo, option) => {
    const input = comboInput(combo);
    input.value = option.dataset.name;
    combo.querySelector("[data-combo-id]").value = option.dataset.value;
    closeSuggestions(combo);
    input.dispatchEvent(new Event("change", { bubbles: true }));
    if (combo.hasAttribute("data-combo-adds")) {
      input.form.requestSubmit();
    }
  };

  document.addEventListener("input", (event) => {
    const combo = comboOf(event.target);
    if (combo) {
      waiting.set(combo, null);
    }
  });
  document.addEventListener("htmx:after:swap", (event) => {
    const combo = comboOf(event.target);
    if (combo && waiting.has(combo) && document.activeElement === comboInput(combo)) {
      openSuggestions(combo);
    }
  });

  const moveInSuggestions = (combo, step) => {
    if (!isOpen(combo)) {
      askForSuggestions(combo, step > 0 ? 0 : -1);
      return;
    }

    const options = optionsOf(combo);
    const position = options.indexOf(activeOption(combo));
    const next = position < 0 && step < 0 ? options.length - 1 : position + step;
    activate(combo, options[(next + options.length) % options.length] ?? null);
  };

  // Enter chooses only when the arrow keys are on a suggestion; otherwise it sends the form, as in any text input.
  const comboKeys = {
    ArrowDown: (combo) => moveInSuggestions(combo, 1),
    ArrowUp: (combo) => moveInSuggestions(combo, -1),
    Enter: (combo) => chooseOption(combo, activeOption(combo)),
    Escape: closeSuggestions,
  };
  document.addEventListener("keydown", (event) => {
    const combo = comboOf(event.target);
    const act = comboKeys[event.key];
    if (!combo || !act || event.isComposing || event.altKey || event.target.getAttribute("role") !== "combobox"
        || (event.key === "Enter" && !activeOption(combo)) || (event.key === "Escape" && !isOpen(combo))) {
      return;
    }

    event.preventDefault();
    act(combo);
  });

  // A press on a suggestion, or on the panel's scroll bar, leaves the focus in the input.
  document.addEventListener("mousedown", (event) => {
    if (event.target.closest?.("[data-combo-suggestions]")) {
      event.preventDefault();
    }
  });
  document.addEventListener("click", (event) => {
    const combo = comboOf(event.target);
    const option = event.target.closest?.("[data-combo] [role='option']");
    if (option) {
      chooseOption(combo, option);
    } else if (event.target.closest?.("[data-action='show-suggestions']")) {
      const wasOpen = isOpen(combo);
      comboInput(combo).focus();
      if (wasOpen) {
        closeSuggestions(combo);
      } else {
        askForSuggestions(combo, null);
      }
    }
  });
  document.addEventListener("focusout", (event) => {
    const combo = comboOf(event.target);
    if (combo && !combo.contains(event.relatedTarget)) {
      closeSuggestions(combo);
    }
  });

  const readyCombo = (combo) => {
    const input = comboInput(combo);
    if (input.getAttribute("role") === "combobox") {
      return;
    }

    input.setAttribute("role", "combobox");
    input.setAttribute("aria-autocomplete", "list");
    input.setAttribute("aria-expanded", "false");
    combo.querySelector("[data-action='show-suggestions']")?.removeAttribute("hidden");
  };

  // A tree's checkboxes. A branch's checks every one in it, and shows a dash while only some of those are checked. A
  // branch's box has no name, so the form sends only what the leaves say.
  const boxesIn = (branch) => [...branch.querySelectorAll("[data-tree-choice] > input")].slice(1);
  const branchesAround = (box) => {
    const branches = [];
    for (let branch = box.closest("[data-tree-choice]").parentElement.closest("[data-tree-choice]"); branch;
      branch = branch.parentElement.closest("[data-tree-choice]")) {
      branches.push(branch);
    }

    return branches;
  };

  const markBranch = (branch) => {
    const leaves = boxesIn(branch).filter((box) => box.name !== "");
    const checked = leaves.filter((box) => box.checked).length;
    const own = branch.querySelector("input");
    own.checked = leaves.length > 0 && checked === leaves.length;
    own.indeterminate = checked > 0 && checked < leaves.length;
  };

  document.addEventListener("change", (event) => {
    const row = event.target.parentElement?.closest("[data-tree-choice]");
    if (!row || event.target !== row.querySelector("input")) {
      return;
    }

    for (const box of row.querySelectorAll("[data-tree-choice] > input")) {
      box.checked = event.target.checked;
      box.indeterminate = false;
    }

    branchesAround(event.target).forEach(markBranch);
  });

  // A reorder list. Its rows are in a form, each with a hidden input that holds its id, so the order they stand in is
  // the order the form sends. A row is dragged by its handle: as the pointer passes the middle of a neighbor, the
  // neighbor goes to the other side of it. The neighbor moves rather than the row, which would lose the pointer it has
  // captured. Dropping the row sends the form; Escape, or a drag the browser takes over, puts the rows back.
  let drag = null;
  const middleOf = (row) => {
    const box = row.getBoundingClientRect();
    return box.top + box.height / 2;
  };

  const endDrag = (isKept) => {
    const { row, list, before, form } = drag;
    drag = null;
    row.removeAttribute("data-dragging");
    if (!isKept) {
      list.replaceChildren(...before);
    } else if ([...list.children].some((child, index) => child !== before[index])) {
      form.querySelector("[data-reorder-moved]").value = row.querySelector("[data-reorder-id]").value;
      unsaved.set(form, () => list.replaceChildren(...before));
      form.requestSubmit();
    }
  };

  document.addEventListener("pointerdown", (event) => {
    const handle = event.target.closest?.("[data-reorder-handle]");
    if (!handle || event.button !== 0 || !event.isPrimary) {
      return;
    }

    event.preventDefault();
    handle.setPointerCapture(event.pointerId);
    const row = handle.closest("li");
    const list = row.parentElement;
    drag = { row, list, before: [...list.children], form: row.closest("form") };
    row.toggleAttribute("data-dragging", true);
  });
  document.addEventListener("pointermove", (event) => {
    if (!drag) {
      return;
    }

    const { row } = drag;
    while (row.nextElementSibling && event.clientY > middleOf(row.nextElementSibling)) {
      row.before(row.nextElementSibling);
    }

    while (row.previousElementSibling && event.clientY < middleOf(row.previousElementSibling)) {
      row.after(row.previousElementSibling);
    }
  });
  document.addEventListener("pointerup", () => drag && endDrag(true));
  document.addEventListener("pointercancel", () => drag && endDrag(false));
  document.addEventListener("keydown", (event) => {
    if (drag && event.key === "Escape") {
      event.preventDefault();
      endDrag(false);
    }
  });

  // The answer replaces the form with the order that was saved. A form still on the page once its request is over was
  // not answered, so its rows go back to the order the server knows; htmx-requests.js says in a toast
  // that the request failed.
  const unsaved = new Map();
  document.addEventListener("htmx:finally:request", () => {
    for (const [form, putBack] of unsaved) {
      if (form.isConnected) {
        putBack();
      }
    }

    unsaved.clear();
  });

  // The fields as they are when the page loads, when the browser brings it back with what was typed and chosen, and
  // after each swap: a morph keeps a file input and its files, but takes the rows, which the server did not draw.
  const readFields = () => {
    if (window.htmx) {
      document.querySelectorAll("[data-combo]").forEach(readyCombo);
    }

    document.querySelectorAll("[data-tree-choice]:has(details)").forEach(markBranch);
    for (const input of document.querySelectorAll("[data-number-field] input[type='number']:enabled")) {
      markLimits(input);
    }

    for (const zone of document.querySelectorAll("[data-drop-zone]")) {
      const files = [...inputOf(zone).files];
      filesOf.set(inputOf(zone), files);
      if (zone.querySelectorAll("[data-action='remove-file']").length !== files.length) {
        showFiles(zone);
      }
    }
  };
  document.addEventListener("DOMContentLoaded", readFields);
  document.addEventListener("htmx:after:swap", readFields);
  window.addEventListener("pageshow", readFields);
})();
