// The script of the form fields that need some, beside app.js, which is the rest of the application's. A number
// field's buttons step its number, a password field's button shows the password, and a drop zone lists the files it
// holds, which stay on the user's device until the form is sent. As in app.js, every listener is on the document,
// because HTMX swaps in new elements, and each field is found by its data- attributes, never by a class.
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

  // The fields as they are when the page loads, when the browser brings it back with what was typed and chosen, and
  // after each swap: a morph keeps a file input and its files, but takes the rows, which the server did not draw.
  const readFields = () => {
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
