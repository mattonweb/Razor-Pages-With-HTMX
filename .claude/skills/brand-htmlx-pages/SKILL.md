---
name: brand-htmlx-pages
description: The HTMLX Pages brand for web applications that manage records — how its pages look and how its components behave, whatever framework or styling approach an application uses. Use whenever building, styling or reviewing the user interface of an application that adopts the brand. Covers the design tokens (color with light and dark values, type, space, shape, elevation, sizes, motion), the colors taken from the DevExtreme UI Template Gallery and MudBlazor and the type, radii and breakpoints from Tailwind CSS, the icon sprite, illustrations and the favicon, the contrast rule, forced colors, the conventions every page follows, and a specification of every component, with its parts, measurements, variants, states, accessibility, when to use it and images in light and dark — layout (app shell, avatar, mask, page header, card, tilt card, hero, toolbar, tabs, collapse, accordion, divider, stack, footer), navigation (side nav, breadcrumbs, menu, popover, megamenu, segmented control, pager, steps, dock), data display (grid, chip, indicator, status dot, aura, empty state, list, event calendar, tree view, reorder list, fields, countdown, text rotate, kbd, related-record link, side panel, version badge, timeline, diff, stat, chat bubble, carousel, hover gallery, code sample, browser frame, window frame, phone frame), inputs (field and validation, input group, switch, swap, theme controller, choices, radio group, option cards, rating, range slider, number field, OTP, password field, file input, drop zone, calendar, date field, rows, relation field, combo box, multi-select, filter box, form action bar, floating action button) and feedback (dialog, confirm dialog, preview dialog, skeleton, spinner, busy bar, progress bar, radial progress, bulk bar, alert, toast, tooltip). It holds no stylesheet and names no class; each application builds the components its own way.
version: 3.56.0
visibility: public
---

# HTMLX Pages

HTMLX Pages is a brand for web applications that manage records: how a page looks and how each of its components
behaves. It says nothing about what an application does, and nothing about how one is built. There is no stylesheet
here and no class name. Each component is specified by its parts, its measurements in the brand's tokens, its
variants and states, what it must tell assistive technology, and when to use it, with images in light and dark. An
application builds each one in whatever way it styles its pages, and names it as it likes. The images show what this
brand's own demonstration drew; they illustrate the spec and are not a target an application has to match.

The brand assumes the web platform (HTML elements, ARIA roles and states, CSS custom properties) and nothing above
it.

The layout patterns come from the [DevExtreme UI Template Gallery](https://github.com/DevExpress/devextreme-ui-template-gallery)
(MIT), the component names and color roles from [MudBlazor](https://github.com/MudBlazor/MudBlazor) (MIT), and the
type scale, weights, radii and breakpoints from [Tailwind CSS](https://github.com/tailwindlabs/tailwindcss) (MIT),
under its names and at its values, so that an application styled with it uses them as they are. No code, CSS or
artwork is copied from any of them: the gallery runs on DevExtreme, which has its own commercial license. Everything
here was written for this brand.

## Adopting the brand

- Copy `assets/tokens.css`, `assets/icons.svg` and the three favicon files into the application, unchanged. The
  tokens file sets every token as a CSS custom property on the root element. An application uses the properties
  directly, or maps them into its styling framework's theme under that framework's names, most of which, for
  Tailwind CSS, are the brand's own; the brand's names stay as they are. Nothing links a copy to this folder: a
  later change here reaches an application only when it copies the file again.
- Build each component to its spec. A measurement that has a token is that token; one that has none is the value the
  spec gives.
- An application uses only the components specified here. One the catalog lacks is specified here first, and never
  invented in an application's markup.

## Files

- `assets/tokens.css`: every color, size and font as a custom property. The only place a literal color appears,
  apart from the logo, in the sprite and the favicon files, and a hero's illustration.
- `assets/icons.svg`: the icon sprite, including the logo.
- `assets/favicon.svg`, `assets/favicon.ico` and `assets/apple-touch-icon.png`: the favicon (Foundations).
- `references/images/<family>/<name>-light.png` and `-dark.png`: the images, one for each component and for
  each state that only shows when opened (`menu-open`, `side-panel-open`, `dialog-open` and the confirm dialogs,
  `relation-picker-open`), plus the app shell full and as a rail. The families are `foundations`, `layout`,
  `navigation`, `data-display`, `inputs` and `feedback`.
- `scripts/check_contrast.py`: the WCAG contrast check for every token pair, light and dark:
  `python .claude/skills/brand-htmlx-pages/scripts/check_contrast.py`.

## Foundations

Images: [color](references/images/foundations/color-light.png),
[type](references/images/foundations/type-light.png),
[space and shape](references/images/foundations/space-and-shape-light.png),
[icons](references/images/foundations/icons-light.png), each with a `-dark` twin.

### Color

Pages use tokens only, never a literal color. The roles:

- **Accent**, for anything the user can act on. `--accent` colors links, focus and selection; `--accent-fill`, with
  `-hover` and `-active`, is the face of a primary button and of a checked control, with `--on-accent` text on it;
  `--accent-subtle` fills a selected nav item, row or option.
- **Brand**, violet: the logo, the avatar, version badges and the current version in a timeline, never a button.
  `--brand` is the fill, `--on-brand` the text on it, `--brand-text` violet text, and `--brand-subtle` a pale fill.
- **Neutrals.** `--text`, `--text-muted` for secondary text, `--text-disabled`, `--icon` for icons beside text,
  `--bg` the page behind everything, `--surface` for cards, the header, the nav and anything floating,
  `--surface-hover`, `--border` for dividers and frames, `--border-input` for form-control borders.
- **Inverse**, a toast's colors, reversing the page's: `--inverse`, `--on-inverse` and `--accent-on-inverse`, with
  `--success-on-inverse`, `--warning-on-inverse` and `--danger-on-inverse` for a toast's icon.
- **Tones** for statuses: `success`, `danger`, `warning`, `info` and `neutral`, each a text color (`--success`), a
  subtle fill (`--success-subtle`), a line (`--success-line`) and a strong fill (`--success-fill`), the face of a solid
  design, with `--on-accent` text on it, or `--on-warning` on the warning's, which is too light for white. Danger also
  has `--danger-fill-hover`, for a danger button.
- **Scrim**: `--scrim`, behind a modal dialog.

Every text pair passes WCAG AA (4.5:1) in both modes, and icons, form-control borders and the part of a progress bar
that is done, on its track, pass 3:1. The contrast script checks them; a new color token gets its pairs added to the
script and passes it before anything uses it.

### Light and dark

Each color token is written once, as `light-dark(light, dark)`. The page follows the operating system;
`data-theme="light"` or `"dark"` on the root element pins a mode, as the theme controller does.

### Forced colors

When the operating system forces its own colors, as a Windows contrast theme does, the browser draws the page in the
theme's colors: text and lines in its text and link colors, every background in its window color, and no shadows.
The page lets it, and keeps what a fill or a shadow showed with the theme's own system colors, never one of its own:
- **Focus** keeps its ring, which is an outline (Focus), in `Highlight`. A form control's border no longer changes
  color, so it shows the full ring.
- **Current**: the current link in the side nav, the current segment of a segmented control and the current
  version's badge are `Highlight` behind `HighlightText`. The current tab's bar is `Highlight`, and the other tabs
  have no bar, rather than one in the text color. A tab that cannot be opened is `GrayText`.
- **Busy and progress**: the busy bar's segment and the part of a progress bar or a radial progress that is done
  are `Highlight`, a progress bar's track has a 1px border, and a radial progress's track is `GrayText`. A busy
  button hides its label in `ButtonFace` and turns a `GrayText` ring with a `Highlight` top.
- **Disabled**: a disabled button's text and border are `GrayText`, and so are a disabled switch's border and knob.
- **Edges**: what is drawn by its fill alone (the avatar, a version badge, a tab's count, a toast) has a 1px border in
  the theme's text color, and a chip's dot and a status dot take that color too.
- **Icons** take the color of the text around them.

The browser draws a plate in the window color behind text whose colors it forces, so a part filled with `Highlight`
turns forcing off for itself (`forced-color-adjust: none`), names each of its colors as a system color, and drops
any shadow, which forcing would have taken away.

### Type

The sizes, each with its line height, the weights and the headings' leading are Tailwind CSS's, under its names and
at its values.
- **Families.** `--font-sans` for everything, and `--font-mono` for identifiers, code, numbers shown as values and
  version badges, at 0.93 of the surrounding size (a version badge sets its own). A column of numbers keeps the body
  font, in figures of equal width.
- **Sizes**, each on its own line height: `--text-xs` 12px on 16px (chips, badges, counts, the avatar, nav group
  labels); `--text-sm` 14px on 20px, the body, and also breadcrumbs, table headers, labels, hints, validation
  messages, second lines, the pager and the diff; `--text-base` 16px on 24px (the product name, card and dialog
  titles, h3); `--text-lg` 18px on 28px (h2); `--text-2xl` 24px on 32px (h1, the page title). An h4 is `--text-sm`.
- **Leading.** A heading's is `--leading-tight` (1.25), whatever its size.
- **Weights.** `--font-weight-normal` (400) and `--font-weight-semibold` (600), nothing else. Semibold is for
  headings, labels, buttons, table headers, title links, chips, tabs, the segments of a segmented control, and the
  current link in the side nav.
- **Headings and paragraphs** carry no margins of their own: the container that holds them sets the space between.

### Space, shape and depth

- **Space.** A 4px grid, on Tailwind CSS's spacing scale, whose step N is N times 4px: `--space-1` 4px, `-2` 8px,
  `-3` 12px, `-4` 16px, `-5` 20px, `-6` 24px, `-8` 32px.
- **Radius**, on Tailwind CSS's scale. Controls round to `--radius-sm` (4px); cards, menus, dialogs, alerts, toasts
  and bars to `--radius-lg` (8px); the phone frame's body to `--radius-3xl` (24px); chips, pills, counts and the
  avatar are `--radius-full`.
- **Depth.** A card at rest has `--shadow-card`, and so does the current segment of a segmented control; the header
  and the side nav have no shadow. Anything that floats over the page (a menu, the side panel, a dialog, a toast,
  the bulk bar, the form action bar) has `--shadow-popup`. Lines are 1px of `--border`.

### Sizes and breakpoints

- `--header-height` 56px; `--nav-width` 256px and `--nav-rail-width` 48px; `--control-height` 32px, every button,
  input and select; `--row-height` 44px, a grid row. Each is a step of the spacing scale: 14, 64, 12, 8 and 11.
- **The breakpoints are Tailwind CSS's**, under its names and at its values, in rem: 16px to the rem at the
  browser's default text size, so that a reader who sets a larger one gets the narrower layout sooner. The brand
  uses four of them, and no width of its own.
- **The window breakpoints are `md`, 48rem (768px), and `lg`, 64rem (1024px).** From `lg` the side nav is full;
  below it, a rail, and the main area's padding shrinks. From `md` a form's action bar sticks to the bottom of the
  window; below it, the bar stays after the fields.
- **The card breakpoints are `xl`, 36rem (576px), and `3xl`, 48rem (768px)**, Tailwind's container sizes of those
  names. A component inside a card adapts to the card's width, not the window's: on a card narrower than 576px the
  pager and the hero take their narrow layouts, and a grid of stacked rows stacks them; stats go one to a row there,
  two from 576px and four from 768px.

### Motion

A spinner turns once a second, steadily, as Tailwind CSS's spin does; the busy bar crosses in 1.1s, easing in and out;
the side panel slides in and out over 0.2s, easing out; a switch, a swap's icons, a timeline's chevron, a collapse's
chevron, a tree's chevron, a megamenu's chevron and a floating action button's plus move in 0.15s; a toast rises 8px
as it fades in over 0.2s, easing out, and fades out over 0.3s, easing in; a text rotate's words take turns every 1.5s,
once; a tilt card leans in 0.2s, easing out; an aura's light turns once every 3s, steadily, while the pointer is over
it or the keyboard is in it. When the user asks for reduced motion, transitions stop (the side panel, a switch, a
swap, a chevron, a floating action button's plus, a grid's fading rows), a text rotate shows its last word at once, a
tilt card lies flat, an aura's light stays still, and busy indicators slow down (the spinner to 2s, the busy bar to
3s, a skeleton's fade to 4s) rather than vanish, so the state stays visible.

### Focus

Everything that takes focus shows the focus ring when it has keyboard focus: a 2px `--accent` outline, 2px outside
it, rounded to `--radius-sm`. It is an outline, never a shadow, so that no shadow of a component's own replaces it and
forced colors keep it (Forced colors). A form control (a text input, select, textarea, checkbox or radio) shows its
focus instead with an `--accent` border and a 1px `--accent` outline against it; a switch and a choice pill show the
full ring (Inputs). Focus is never hidden without that replacement.

### Icons

- From the sprite only: line icons on a 24px grid, drawn with no fill and a 1.75 stroke in the text color, round caps
  and joins.
- **Sizes.** 20px; 16px small, for sort arrows, chevrons and related-record links; 18px inside a control (a button,
  a menu item, the filter box); 40px with a 1.5 stroke in an empty state.
- **Accessibility.** An icon beside a label is hidden from assistive technology. An icon alone sits in a button with
  an accessible name.
- **The sprite's names:** `logo`, `menu`, `home`, `users`, `user`, `building`, `palette`, `list`, `external`,
  `chevron-left`, `chevron-right`, `chevron-down`, `arrow-up`, `arrow-down`, `sort`, `search`, `filter`, `plus`,
  `minus`, `more`, `eye`, `eye-off`, `edit`, `archive`, `restore`, `trash`, `copy`, `history`, `x`, `check`,
  `calendar`, `upload`, `file`, `folder`, `grip`, `phone`, `info`, `check-circle`, `alert`, `x-circle`, `inbox`,
  `bell`, `star`, `monitor`, `sun`, `moon`. A missing icon is drawn into the sprite on the same grid as plain strokes,
  never fetched from an icon set.

### Illustrations

A small drawing that stands for a thing in a list of things to choose from, such as a component on a page that lists
them, where an icon would say too little. It is a schematic of the thing itself, not a scene. An application draws its
own; the brand gives the rule and no files.
- **Size**: drawn on a grid 192 wide and 112 high and shown at that size, centered in a panel of `--bg` with a bottom
  `--border`, as wide as its card and at its top. It is never scaled, and its 1px lines stand on half pixels, so that
  they stay sharp.
- **Drawing**: what the thing shows, in the shape its own spec gives it: surfaces are `--surface` with a 1px
  `--neutral-line` or, for a control or what floats, `--border-input`; words are bars with round ends, a title's 6px in
  `--border-input` and text's 4px in `--neutral-line`.
- **Color**: tokens only, so that it follows the page's mode. The part the thing is about has the accent, or the
  violet or a tone where the thing itself has one, and the rest is gray.
- **Forced colors**: the browser leaves a drawing's colors alone, so the page gives the tokens the theme's own: surfaces
  `Canvas`, titles `CanvasText`, text and frames `GrayText`, and what had a color `Highlight`, with
  `HighlightText` on it. The violet's pale fill is `GrayText` with `Canvas` on it, so that a filled badge still stands
  out from it.
- **Accessibility**: it is decoration, hidden from assistive technology, since the name beside it says what it shows. It
  is never the only way to tell two things apart, never a link of its own, and never moves.

### Favicon

- **The logo, alone.** `favicon.svg` is the sprite's `logo` as a file of its own: the violet square, its corners
  rounded 6px on the 24px grid, and the white `</>`, in fixed colors, so it reads the same on a light tab and a dark
  one. `favicon.ico` holds it at 16, 32 and 48px, and `apple-touch-icon.png` at 180px, the square with no rounded
  corners and no transparency, since the device rounds it. Each is the SVG drawn at that size; the 16px one keeps the
  logo's own stroke, since a thicker one fills the `</>` in.
- **Every page names all three** in its head: the `.ico` first, then the SVG with `type="image/svg+xml"`, then the
  touch icon. A browser that draws an SVG icon takes the SVG; one that does not takes the `.ico`. The `.ico` is also
  served as `/favicon.ico` at the site's root, so a request for it by name never fails.

### Buttons

Images: [light](references/images/foundations/button-light.png), [dark](references/images/foundations/button-dark.png).

- **Measure.** `--control-height` high, 12px of padding at each side, `--radius-sm`, a 1px border, semibold text that
  never wraps, and an 18px icon 8px before the label, or after it when it says where the button leads, as a chevron
  does.
- **Sizes**: medium, as above, is the default. **Small** is 24px high with 8px of padding at each side, `--text-xs`, a
  14px icon 6px from the label and a 12px spinner, for a row or a card too tight for the default. **Large** is 40px high
  with 16px of padding, `--text-base` and a 20px icon, for the one action a landing page or an empty page is about. The
  controls in a row are all one size, and a form's are medium.
- **Full width**: a button may fill a narrow space, such as a card's foot or a phone's width, its label in the middle.
- **Secondary**, the default: a `--surface` face, a `--border-input` border and `--text`; `--surface-hover` under the
  pointer.
- **Primary**: an `--accent-fill` face and border with `--on-accent` text; `--accent-fill-hover` under the pointer,
  `--accent-fill-active` while pressed. One primary button per view.
- **Ghost**: no face and no border, `--icon` text; `--surface-hover` under the pointer. For actions on a row, in a
  toolbar or header, Add and Remove in a form, and Undo in a toast.
- **Danger**: a `--danger-fill` face and border with `--on-accent` text; `--danger-fill-hover` under the pointer.
  Only for an action that cannot be undone; an action that can be undone is never danger.
- **Designs.** Primary and danger are solid, as above, and each has a quieter design for when a solid one would say too
  much. The meaning stays the same.
  - **Soft primary**: an `--accent-subtle` face and border with `--accent` text, its border `--accent` under the
    pointer. For an action worth a look that is not the view's main one, so a view may have several.
  - **Soft danger**: a `--danger-subtle` face and border with `--danger` text, its border `--danger` under the pointer.
  - **Outline danger**: a `--surface` face with a `--danger` border and text, and a `--danger-subtle` face under the
    pointer. Either quiet danger suits a button that only opens the question, or one repeated on every row; the
    button that carries the deletion out is solid.
- **Icon-only**: square, `--control-height` on each side with no padding, and always an accessible name. Usually
  ghost.
- **Disabled**: a `--neutral-subtle` face and border with `--text-disabled` text, and a not-allowed cursor; it does
  not change under the pointer, whatever its variant. A link
  drawn as a button that has nowhere to go is not a link at all: it says `aria-disabled="true"`.
- **Busy**, while the request it sent is running: the button keeps its width, its label goes, and a 16px spinner
  turns in its middle (a 2px ring of `--border` with an `--accent` arc; on a primary button, `--on-accent` at 40%
  with an `--on-accent` arc). It ignores further clicks, and says `aria-busy="true"`.
- **A row of buttons** sits 8px apart and wraps.
- **A button group** joins a few related actions edge to edge, such as Previous and Next: secondary buttons of one size,
  neighbors sharing one border, only the outer corners rounded, and the button under the pointer or with the focus drawn
  above its neighbors so that its border and ring are whole. It has the group role and a name, and does not wrap. Each
  button acts; a choice of one among a few is a segmented control.

### Form controls

- **Text inputs and selects**: `--control-height` high, 12px of padding at each side (8px in a select), a 1px
  `--border-input` border, `--radius-sm`, a `--surface` face and `--text`, in the body font. A textarea is at least
  96px high, with 8px of padding above and below, and resizes up and down only. A placeholder is `--text-muted`.
- **Sizes**: medium, as above, is the default. **Small** is 24px high with 8px of padding at each side and `--text-xs`,
  for a row or a card too tight for the default; **large** is 40px high with 16px of padding and `--text-base`, for a
  page that is about one field. Both match a button's sizes, and the controls in a row are all one size. A form's are
  medium.
- **Checkboxes and radios** are 16px and take `--accent-fill` when checked.
- **Disabled**: a `--neutral-subtle` face, a `--neutral-line` border, `--text-disabled` text and a not-allowed
  cursor. **Read-only**: a
  `--bg` face, so it never looks editable.
- **Invalid**: a `--danger` border, and a 1px `--danger` ring when focused.
- Every control of a size looks the same wherever it appears; a form never restyles one.

### Page

The page is `--bg`, with `--text` in `--font-sans` at `--text-sm`, on its line height. Links are `--accent`. A link
among the words of a paragraph is always underlined, since its color alone does not set it apart from the text around
it: the accent and the muted text are 1.15:1 apart, and some readers cannot tell the two apart at all. A link that
stands on its own, such as a grid's title or a related record's, has no underline until it is under the pointer; a
link drawn as something else (a button, a nav link, a menu item, a tab, a segment, the product name, a sort header)
is never underlined. A skip link to the main content comes first in the page, out of sight until it has focus; then
it shows 8px from the top left corner, on `--surface` at `--radius-sm`, with 8px by 12px of padding.

## Conventions

**State is shown and announced alike.** Every state a component shows is also exposed to assistive technology:
`aria-current="page"` on the current page's link or segment, `aria-sort` on a sorted column, `aria-selected` on the
selected row, `aria-invalid` on an invalid control, `aria-busy` on what is waiting for a request, `aria-expanded` on
what opens something, and `disabled` or `aria-disabled` on what cannot be used.

**Text width.** Paragraph text fills its container: no maximum width and no measure on a paragraph or any other block
of text. A control may stop short (the filter box stops at 360px); text does not.

**No sideways scroll.** Nothing in the main area makes the window scroll sideways, at any window width down to
320px, a narrow phone's and a 1280px window's at 400% zoom. What is too wide for its space scrolls inside its own
frame, as the grid and the diff do, or wraps, as the toolbar, the segmented control and a row of actions do, or stacks,
as a grid of stacked rows does. Text kept for assistive technology alone, such as the hidden header of a grid's actions
column or the record a row's button names for a screen reader, sits inside that frame too, so that it never stands past
the window's edge. A frame that holds nothing the keyboard can reach, such as the diff's, takes the keyboard itself,
named by what it holds, so that the arrow keys can scroll it.

**Without script.** Every component is designed to work as plain HTML: navigation is links, filters and Rows per
page are forms that send with GET, and actions are buttons in forms that post. An application whose pages work
without script shows it in two ways:
- A control that only script makes work (the side nav's menu button, a toast's Dismiss, a grid's select-all box) is
  not on the page when the browser runs no script, so that nothing on the page does nothing when pressed.
- A form that applies itself as the user types or chooses (the filter box, Rows per page) carries an Apply button, a
  secondary submit button, shown only when the page's script cannot apply the form: when the browser runs no script,
  or when the script that applies it failed to load.

**Words.** A filter's placeholder reads "Filter …", never "Search …", which only the header's search says. A value never
set reads "Not set", never a blank or a dash. An archived record says "Archived" in a neutral chip. A link that opens a
new tab says "(opens in a new tab)", out of sight after its label and in its tooltip.

**Sample text.** Text in examples, images and demonstrations is invented and obviously so: names like Pat Example and
Sam Sample, addresses at `example.com`, `example.org` or `example.net`, websites under `.example`.

## Components

Each entry gives what the component is for, its parts and their measurements, its variants and states, what it needs
for accessibility, and when to use it. Most have images that show it in every state.

### Layout

#### App shell

Images: full [light](references/images/layout/app-shell-full-light.png),
[dark](references/images/layout/app-shell-full-dark.png); rail
[light](references/images/layout/app-shell-rail-light.png), [dark](references/images/layout/app-shell-rail-dark.png).

The frame of every page, at least the window's height: a header across the top, the side nav down the left, and the
main content beside it.
- **Header**: `--header-height` high, sticking to the top, `--surface` with a bottom `--border`, 8px of padding at
  each side and 8px between items. At the left, the menu button (ghost, icon-only, `menu`), then the product: the
  28px `logo` and the product's name in `--text-base` semibold `--text`, 8px apart, never underlined. At the right
  end, whatever belongs to the whole application, such as the theme controller, ending with the avatar or the user
  menu.
- **Header search** (optional), for an application whose records are looked up from anywhere: a form that sends with
  GET to the page that lists what it finds, between the product and the header's end, centered in the room there and at
  most 360px wide. It is one field, an input group that starts with the `search` icon, named and with a placeholder that
  says what it searches, such as "Search organizations". Enter sends it; it does not search as the user types. Below
  `md` it has no room, and an icon-only button, `search`, that leads to the same page takes its place.
- **Notices** (optional): an icon-only button, `bell`, with an indicator that counts the notices not yet seen, 20px from
  what follows it. Its name says the count in words, such as "Notices, 3 new". It opens a popover that lists the newest
  few, a new one marked with a dot and the word "New" out of sight, and whose footer marks them all as seen and leads to
  the page that has them all. Marking them takes the count off the button and leaves the popover open.
- **User menu** (optional), in the avatar's place at the end: a round button that holds the avatar and opens a menu,
  whose header gives the user's name and address, and whose items are their own page, their settings and, last in a
  group of its own, Sign out. Its name says who is signed in, such as "Account menu, signed in as Demo User", and the
  avatar in it is decoration.
- **Side nav**: `--nav-width` wide, or `--nav-rail-width` as a rail; it sticks below the header, fills the rest of
  the window's height and scrolls on its own. Full from `lg` and a rail below that; the menu button switches
  between the two and says whether the nav is expanded, and an application may pin either. The menu button needs
  script, so without it the nav stays at its default.
- **Full nav below `lg`**: opened from the rail, the full nav fills the window's width under the header, without
  its right border, rather than leave the main area too narrow for its content. The main area keeps its place under
  it, hidden, and the window does not scroll, until the nav closes: by the menu button; by Escape, which gives the
  keyboard to the menu button when it was in the nav; or by a link, whose page opens with the rail.
- **Main**: 24px of padding at the top and 32px at the sides and bottom; 16px all round below `lg`.

#### Avatar

Images: [light](references/images/layout/avatar-light.png), [dark](references/images/layout/avatar-dark.png).

A person in a circle: their initials, or their picture. Every page has one, the signed-in user's initials at the right
end of the header, named "Signed in as …", or held by the user menu's button (App shell). Others help the eye where
people are what the page is about: beside a name in a conversation or a team, or as a group on a card. A name is always
there too, beside the avatar or as its accessible name; grids, panels and histories show names alone.
- **Initials**: a 32px circle of `--brand-subtle` with one or two letters in `--brand-text`, `--text-xs` semibold
  capitals.
- **Picture**: fills the circle, cropped from its middle. A person with none has their initials, so no avatar is ever an
  empty circle.
- **Sizes**: medium, as above, is the default. **Small** is 24px, for a line of text or a chat; **large** is 48px with
  initials at `--text-lg`, for a card about one person.
- **Group**: a list of avatars in one row, each 4px over the one before it, short of its initials, and ringed 2px in `--surface`, so that each
  circle is whole. Up to four show; the last place then says how many more there are, such as "+3", in `--neutral` on
  `--neutral-subtle`. The group is named by what it is, such as "The Atlas team".
- **Accessibility**: initials are an image named by the person, and a picture's text alternative is their name; "+3" is
  named "3 more people". Where the name is written beside the avatar, the avatar is decoration, so that the name is not
  read twice.
- An avatar is not a control. In forced colors the circle keeps a border.

#### Mask

A picture cut to a shape, such as the application's illustration on a page about it: a hexagon, a diamond, a pentagon,
a five-pointed star, a circle or a squircle, a square whose corners are rounded by two fifths of its width, each as wide
as it is high and touching the picture's four edges.
- **The cut**: the shape clips the picture and whatever sits behind it, a tile of `--accent-subtle` for a picture
  with no background of its own; nothing outside the shape is drawn, a border and a shadow included, so a masked
  picture has neither.
- **Size**: the picture's own, square; the shape scales with it.
- **Accessibility**: the shape only decorates. The picture's text alternative says what it shows, never its shape,
  and nothing is told apart by its shape alone.
- In forced colors the tile behind the picture is dropped and the shape goes with it; the picture stays.
- Use it for a picture that decorates a page; a person's picture is an avatar (Avatar), never cut to another shape,
  and a record is shown by its name, not a picture.

#### Page header

Images: [light](references/images/layout/page-header-light.png), [dark](references/images/layout/page-header-dark.png).

The top of the main area: the breadcrumbs, then the title row, then an optional `--text-muted` line, 8px apart, with
24px below the whole header. The title row holds the h1 at the left and the page's actions at the right, centered on
one another, 12px apart and wrapping; the actions sit 8px apart, the one primary action last. On a page about one
record the title is the record's name with its status chip, and its version badge if it has one, 12px apart; its
muted line says who changed the record last and when.

#### Card

Images: [light](references/images/layout/card-light.png), [dark](references/images/layout/card-dark.png).

The surface every list, form and panel sits on: `--surface`, a 1px `--border`, `--radius-lg` and `--shadow-card`.
- **Header** (optional): the card's title at `--text-base`, an h2, or an h4 on a card within a titled section, and at
  most one action at the right, 12px apart; 12px by 16px of padding and a bottom `--border`.
- **Body**: 16px of padding.
- **Footer** (optional), last: 12px by 16px of padding and a top `--border`, its parts 8px apart, centered on one
  another and wrapping: what the card's actions are, the primary one last, or a line in `--text-muted`, or the line at
  the left and the actions at the right end. A form's actions sit in a form action bar instead.
- **Picture** (optional): above everything else, as wide as the card and 192px high, or beside the rest at the card's
  left, two fifths of its width and all of its height, on a card at least 576px wide; on a narrower one it is above.
  It is cropped from its middle and takes the card's corners. Its text alternative says what it shows, or is empty
  when it only decorates.
- **Tabs in the header** (optional), for a small card with two or three views of one thing: the tabs (Tabs) sit at the
  header's right end, on its bottom line, which is theirs too, and wrap under the title on a narrow card, where they
  start at the left. The card's body is what the current tab shows.
- **Dense** (optional), for many small cards side by side: the header and footer have 8px by 12px of padding, the body
  12px, and the title is `--text-sm`.
- **Tones** (optional), for a card whose state matters more than its neighbors', such as a payment that failed:
  `neutral`, `info`, `success`, `warning` and `danger`, each in one of two designs. **Soft**, the default, has the
  tone's subtle fill and lines in the tone's line color, but the neutral one's fill is `--surface-hover`, on which a
  link can be read; **outline** keeps `--surface` with lines in the tone's text color. The lines are the card's border
  and every line inside it. Text keeps its own colors, and says what the tone means. A state of the whole page is an
  alert (Alert).
- Cards in a column stand 16px apart. A component inside a card adapts to the card's width, at the card breakpoint
  (`xl`, 576px), not to the window's.

#### Tilt card

A card that is one link and leans away from the pointer, such as a link to a part of the application on a page about
it; daisyUI calls it a hover 3D card.
- **Card**: as a card's frame, `--surface`, a 1px `--border` at `--radius-lg` and `--shadow-card`, with 16px of
  padding, its text in `--text` and never underlined; the link's focus ring follows its corners.
- **Tilt**: the card is split into nine zones, three by three, that the pointer moves over unseen. Over an edge or a
  corner the card turns up to 8deg about its middle, so that the side under the pointer sinks away, in an 800px
  perspective, over 0.2s, easing out; over the middle zone, or when the pointer leaves, it lies flat.
- Only a pointer that can hover tilts it: touch, the keyboard and focus never do, and under reduced motion it lies
  flat.
- **Accessibility**: the link's name is the card's text, and the zones are empty, so they add nothing to it. The
  tilt only decorates; the card says the same lying flat.
- In forced colors the card keeps its border, and the tilt with it.
- Use it for a few links on a page about the application; never for a record, a list or a form, whose cards must
  stay still under the reader.

#### Hero

Images: [light](references/images/layout/hero-light.png), [dark](references/images/layout/hero-dark.png).

The opening of a landing page, such as the home page, and nowhere else: never on a list or a record's page; one per
page. In a card, an illustration 180px square beside the text and centered on it, 24px apart, with 24px of padding.
The text is an h2, a `--text-muted` paragraph that says what the application is for, and a row of the page's main
actions, the primary one first, 12px apart with 8px more above the actions. On a card narrower than 576px the
illustration shrinks to 120px and moves above the text, everything aligned left, with 16px of gap and padding. The
illustration is an image with colors of its own, the one place a color that is not a token appears; it must read on
`--surface` in light and dark mode, and it sets no color the page uses. Its alternative text is empty when the
heading already says what it shows, and real when it carries meaning.

#### Toolbar

Images: [light](references/images/layout/toolbar-light.png), [dark](references/images/layout/toolbar-dark.png).

The row at the top of a list's card: a filter box at the left and a segmented control at the right end, 12px apart,
with 12px by 16px of padding and a bottom `--border`. It wraps onto two lines on a narrow card.
- **Actions** (optional), last at the right end, 8px apart: at most two secondary buttons that act on the whole list
  and change no record, such as Columns, which opens a menu of choices, and Export, which downloads the list. What
  creates a record goes in the page header, and what acts on chosen rows in the bulk bar.
- A list too short to need a filter says how many records it holds at the left instead, in `--text-muted`.
- It holds nothing else.

#### Tabs

Images: [light](references/images/layout/tabs-light.png), [dark](references/images/layout/tabs-dark.png).

Links to the sections of one page, each section with its own address, in a navigation landmark with a label.
- The tabs sit 4px apart in a row that wraps, over a bottom `--border`, with 16px below.
- **A tab**: 8px by 12px of padding, `--text-muted` semibold, over a 2px bar that covers the row's border, transparent
  until the tab is current. `--text` under the pointer.
- **Current**, `aria-current="page"`: `--accent` text and an `--accent` bar.
- **Count** (optional), after the label, 8px away: a pill at least 20px wide, 6px of padding at each side,
  `--neutral-subtle` with `--text-muted` `--text-xs` figures of equal width.
- **Icon** (optional), before the label, 8px away: 18px, in the tab's own text color. Either every tab in the row has
  one or none does, and none is an icon alone.
- **Unavailable**: a section the user cannot open now, in `--text-disabled`, with no change under the pointer. It is a
  link that leads nowhere and says `aria-disabled="true"`, and a line near the tabs, or its label, says why. A section
  the user will never have is left out.
- **Vertical**, for more sections than fit in a row, or with long names: the tabs in a column 200px wide, the section
  beside them 24px away. The border is on the column's right, and each tab's bar covers it. In a card narrower than `xl`
  the column is a row over the section again.
- Use tabs to split one page into sections; moving between pages is the side nav's job.

#### Collapse

A section whose body shows only when the user opens it, such as a record's less used details or the answer to a
question: a `details` whose `summary` is its title, which the browser opens and closes with no script.
- **Frame**: `--surface`, a 1px `--border` and `--radius-lg`. Collapses in a column stand 8px apart.
- **Summary**: the title in semibold, after a 16px chevron in `--icon`, 8px before it; 12px by 16px of padding,
  `--surface-hover` under the pointer, and no marker of the browser's own. The chevron turns a quarter right as the
  collapse opens.
- **Body**: under the summary, 16px of padding at the right and bottom and none at the top, starting where the title
  starts, 40px from the frame's left edge.
- **Icon** (optional): a 16px icon in `--icon` before the title, 8px from it, saying what kind of thing the section
  holds. It does not turn.
- **Chevron at the end** (optional): at the summary's right end in place of before the title, for a list of settings or
  questions whose titles should line up with the text above. The body then starts at 16px, or under the title when an
  icon leads it. The collapses in one column all have their chevrons at the same end.
- **Read more**, for a text whose first lines are enough for most readers: the text's beginning, then a summary with no
  frame and no chevron, drawn as a link in `--accent`, "Read more", and the rest of the text 8px under it. Once open the
  summary says "Read less" and stays where it was, so nothing moves from under the pointer. It is for text alone; a
  section with a title of its own is a collapse.
- **Open** is the page's to set for one the user should see first; the user opens and closes the rest.
- The summary holds plain text, not a heading, since a screen reader does not read one there as a heading; it is
  announced as a button that says whether it is expanded, with no ARIA of the page's own.

#### Accordion

Collapses of which at most one is open, such as questions and their answers, read by their titles first: each
`details` has the same `name`, so the browser closes the open one as another opens, with no script.
- **One frame** round them all: `--surface`, a 1px `--border` and `--radius-lg`. The collapses inside lose their own
  frames and stand together, a 1px `--border` line between each and the next.
- A browser that does not know the `name` attribute lets several open at once, which still works.
- Use tabs instead for views the user switches between in one place, and an accordion for sections read top to
  bottom whose titles are worth scanning.

#### Divider

A line that parts two groups of content where the space between them is not enough, such as a form's sign-in options
from its fields, or two groups of buttons in a row. It draws a 1px `--border`, as a border, so that forced colors draw
it too.
- **Horizontal**: the full width of its container, with 16px above and below.
- **Labeled**: a word or two centered on the line, such as "or", in `--text-xs` `--text-muted`, 12px from the line at
  each side. The label is read as text; the lines are decoration. At the **start** instead, with the line after it
  alone, the label names what follows, such as a date in a conversation.
- **Vertical**: between items in a row, the row's height, with no margin of its own: the row's gap spaces it. It may be
  labeled too, its word centered with 8px between it and the line above and below, each at least 16px long; use it only where the row stays a
  row, and a labeled horizontal divider where the row stacks.
- A plain divider is an `hr`, which says it is a separator; a vertical one says its orientation too.
- Use the space between cards, or a card's header, before a divider: a divider is for parting content within one
  surface, never for framing it.

#### Stack

Cards of the same kind laid over each other, where only the top one matters now and the rest wait their turn, such
as tips read one at a time: the top card whole, and under it the edges of the next two, so that the user sees more
are coming without reading them.
- **Top**: a card (Card), as it would stand alone.
- **Edges**: under it, the bottom 8px of the next card, 8px narrower at each side, and under that the bottom 8px of
  the one after, 16px narrower at each side, each `--surface` with a 1px `--border` at its sides and bottom, its
  bottom corners at `--radius-lg`. A third card waiting or more still shows two edges; the last card shows none.
- **Accessibility**: the edges are decoration, hidden from assistive technology; the top card says in words where
  the user is, such as "Tip 2 of 5". Being borders, they stay in forced colors.
- A stack stands 16px from the cards above and below it, as cards do, its edges included.
- Use it to go through a few cards in order; a list the user scans or picks from is a list (List).

#### Footer

The foot of a page that people reach from outside the application, such as a product's front page: what the product
is, and links grouped by what they lead to, so that a reader who has scrolled to the end can go on from there.
- **The footer**: `--surface` with a top `--border`, 24px of padding, and `--text-sm`.
- **Product**: the 28px `logo` and the product's name in `--text-base` semibold, 8px apart, and under them a line
  that says what it is, in `--text-muted`.
- **Groups**: a few lists of links, each under a title in `--text-xs` semibold `--text-muted`, its links 8px apart
  and standing on their own (Page). The product and the groups share the width in columns at least 160px wide, 24px
  apart, as many to a row as fit, so that they stack one under another on a phone.
- **Bottom**: under them, 24px down, a line of small print in `--text-xs` `--text-muted`, such as that the data is
  invented, above a top `--border` with 16px over it; its items wrap, 8px apart.
- **One line**, for a page that needs only its small print and a few links, such as a sign-in page: 16px by 24px of
  padding, and everything in one row in the middle, 8px by 24px apart, wrapping: the product, the links 16px apart in
  one list with no title, and the small print in `--text-xs` `--text-muted`. Its list is one navigation landmark, named
  by a label such as "Footer".
- **Accessibility**: the footer of the page itself is its `contentinfo` landmark, a `footer` outside `main`. Each
  group is a navigation landmark named by its title, which is a heading. A link that leaves the application says so
  (Conventions).
- An application's own pages, which the app shell frames, have no footer: the side nav already holds every way on.

### Navigation

#### Side nav

Images: [light](references/images/navigation/side-nav-light.png),
[dark](references/images/navigation/side-nav-dark.png), full and as a rail.

The application's pages, in a navigation landmark labelled "Main": `--surface` with a right `--border`, 8px of padding
above and below, links 2px apart.
- **A link**: 40px high, 14px of padding at each side (which centers a 20px icon in the 48px rail), its icon in
  `--icon` and its label in `--text` 12px after it, never wrapping; `--surface-hover` under the pointer. Each link has
  a tooltip with its label, for the rail.
- **Current**, `aria-current="page"`: `--accent-subtle`, `--accent` text and icon, semibold, and a 3px `--accent` bar
  along its inner left edge.
- **Group label** (optional), over a group of links: `--text-xs` semibold capitals in `--text-muted`, spaced 0.04em,
  with 16px of padding above, 4px below and 14px at the sides.
- **Count** (optional), at a link's right end, 12px from its label at least: a tab's count (Tabs), for work that waits
  in that place, such as open orders. A word out of sight after the figure says what it counts. It changes as the page
  is drawn, not under the user.
- **Branch** (optional), for a place with pages of its own: a row like a link, with a 16px `chevron-right` at its right
  end that points down while it is open, and under it the branch's links, 36px high, with no icon, their labels in line
  with the branch's. It opens and closes in place, by itself, without a request. The page is drawn with the branch that
  holds the current link open; closed, that branch's own label and icon are in `--accent`, semibold. One level only.
- **Rail**: the labels and group labels leave the screen but stay in the accessibility tree. So do the counts. A branch
  cannot open in the rail, so a plain link to the place's first page, with the branch's icon and its name, takes its
  place.
- **Foot**: links that leave the application, such as to its source repository, pinned to the bottom of the nav under
  a top `--border`, 8px below it. Such a link opens a new tab, leads with the `external` icon, and says it opens a new
  tab (Conventions).

#### Breadcrumbs

Images: [light](references/images/navigation/breadcrumbs-light.png),
[dark](references/images/navigation/breadcrumbs-dark.png).

Where a page sits: an ordered list of links in a navigation landmark labelled "Breadcrumb", in `--text-sm`, 8px apart
and wrapping, with a "/" in `--text-disabled` 8px before each item after the first. The links are `--accent`; the
last item is the current page, as text in `--text` with `aria-current="page"`.
- **Home as an icon** (optional): the first link is the 16px `home` icon, named "Home", with a tooltip that says so.
  An application does it on every page or on none.
- **A long trail**, of more than four items: the first item and the last two stay, and the ones between fold into a menu
  (Menu), opened by a 24px high button with the 16px `more` icon in their place in the list, whose name says how many it
  holds, such as "Show 3 more pages". The menu lists them from the top down. Text that is not a link is never folded.

#### Menu

Images: closed [light](references/images/navigation/menu-light.png), [dark](references/images/navigation/menu-dark.png);
open [light](references/images/navigation/menu-open-light.png), [dark](references/images/navigation/menu-open-dark.png).

A short list of actions on one thing, of places to go or of choices, opened by a button.
- **Placement**: 4px below its button, with its right edge on the button's, as a menu at the right end of a row or a
  header needs; above the button when there is no room below, and with their left edges in line when there is none at
  the left. If it cannot be placed by its button, it shows in the middle of the window.
- **The menu**: at least 180px wide, 4px of padding, `--surface`, a 1px `--border`, `--radius-lg` and
  `--shadow-popup`. Past 320px high it scrolls.
- **An item**, a link or a button: `--control-height` high, the menu's full width, 8px of padding at each side,
  `--radius-sm`, an 18px icon in `--icon` and the label in `--text` on one line, 8px apart, aligned left;
  `--surface-hover` under the pointer. A disabled one is in `--text-disabled`, and its label says why.
- **Header**, when the button does not say whose menu it is: a name, semibold, over a line about it in `--text-xs` and
  `--text-muted`, 4px above and 8px below, and a bottom `--border` with 4px after it.
- **Groups** are separated by a 1px `--border` line with 4px above and below. A group may have a title in semibold
  `--text-xs` and `--text-muted`, which names it to a screen reader too. An action that cannot be undone comes last,
  its label and icon in `--danger`.
- **A choice** is an item whose label holds a checkbox, for any number of a group, or a radio button, for one. The
  menu stays open as it is chosen, and the page follows at once.
- **A key hint**, at an item's right: the key, as a Kbd, that presses the item while the menu is open and at no other
  time, so that it takes no key from the browser or from typing. The item names its key to a screen reader, the hint
  is hidden from one, and it shows only where the key works.
- **A split button** is a button group of two: the usual action, and a button with only the `chevron-down` icon, named
  "More ways to" do it, whose menu holds the others.
- **The button** that opens a menu is usually ghost and icon-only with the `more` icon; its accessible name says whose
  actions they are ("Actions for Pat Example"), and it says whether the menu is open. On a list, each row has its own.
  One with a label ends with `chevron-down`.
- **Closing**: Escape, or a click outside the menu.

#### Popover

A small panel beside the button that opens it, for a few details, links or a short form, such as a filter. The page
around it stays usable.
- **The panel**: 320px wide, never nearer than 16px to the window's sides, `--surface`, a 1px `--border`,
  `--radius-lg` and `--shadow-popup`.
- **Placement**: 4px below its button with their left edges in line, or above, left or right of it, tops in line. It
  takes the opposite side when it does not fit, and one meant for the side goes below when neither side has room. It
  never covers its button. If it cannot be placed by its button, it shows in the middle of the window.
- **Header**, optional: a semibold title and a close button (ghost, icon-only, `x`) at the right, with a bottom
  `--border`.
- **Body**: 16px of padding; it scrolls when the window is short.
- **Footer**, optional: the buttons at the right, 8px apart, 12px by 16px of padding and a top `--border`.
- **Opens** on a press, never as the pointer passes. Escape, the close button or a click outside closes it, and the
  first two leave the keyboard on the button.
- **Accessibility**: a dialog that is not modal, named by its title or a label. The button says whether it is open,
  and Tab goes from the button into it. Details that arrive after it opens are read politely.
- For a label alone use a tooltip, for a list of actions a menu, and for a task that must finish first a dialog.

#### Megamenu

A bar of the application's main places across the top of a page, each a button that opens a panel of links, for an
application whose main navigation runs across the top rather than down a side nav. daisyUI's name is kept.
- **Bar**: a navigation landmark with a name, such as "Components"; `--surface`, a 1px `--border`, `--radius-lg` and
  4px of padding, its buttons in a row 4px apart, wrapping onto more rows when the window is narrow.
- **Button**: `--control-height` high, 12px of padding at each side, its label semibold in `--text-muted`, then a
  16px `chevron-down` in `--icon`, 8px after it; `--text` on `--surface-hover` under the pointer. **Open**: the label
  in `--accent` with a 2px `--accent` line along the button's bottom edge, as a current tab's, and the chevron turned
  half round in 0.15s.
- **Panel**: 4px below the bar and the bar's full width, `--surface`, a 1px `--border`, `--radius-lg`,
  `--shadow-popup` and 16px of padding; no taller than the room below the bar, scrolling on its own beyond that. If it
  cannot be placed by the bar, it shows in the middle of the window, 16px inside its edges.
- **Links**: in columns at least 192px wide, as many as fit, 16px apart, rows 4px apart, so that a narrow window
  stacks them in one. Each is a block with 8px of padding and `--radius-sm`: its name semibold in `--text`, and a
  line about it under the name in `--text-sm` `--text-muted`; `--surface-hover` under the pointer, never underlined.
  The link to the page the user is on says so (`aria-current="page"`), in `--accent-subtle` with its name in
  `--accent`.
- **Opening**: one panel at a time. A button opens its panel and closes any other; pressed again, Escape, or a click
  outside closes it, and Escape gives the keyboard back to the button. Nothing opens under the pointer alone.
- **Accessibility**: each button says whether its panel is open, and the panel follows its button, so Tab goes from
  the button into its links. The panel is a list of links named by its button, not an ARIA menu: Tab, not the arrow
  keys, moves through it. Every place in it can be reached another way too, such as an index page.
- **End** (optional): at the bar's right end, whatever belongs to the whole application, as at the end of the app
  shell's header (App shell): search, notices and the user menu, 8px apart. It wraps below the buttons when there is no
  room.
- In forced colors the open button's line is `Highlight`, and the panel keeps its border.
- Use it once, at the top of the page, for an application of many places in a few groups; never beside a side nav
  that lists the same places, and never for actions on one thing, which a menu holds.

#### Segmented control

Images: [light](references/images/navigation/segmented-control-light.png),
[dark](references/images/navigation/segmented-control-dark.png).

A few mutually exclusive views of the same content, such as a status filter: links in a navigation landmark with a
label.
- **The track**: `--neutral-subtle`, `--radius-sm`, 2px of padding and 2px between segments.
- **A segment**: 28px high, 12px of padding at each side, rounded 3px, `--text-muted` semibold; `--text` under the
  pointer. An optional 18px icon stands 8px before the label, on every segment or on none, and never without the label.
  An optional count follows 8px after the label, in `--text-xs` regular figures of equal width.
- **Current**, `aria-current="page"`: a `--surface` face, `--text` and `--shadow-card`.
- **Narrow**: on a space too narrow for the track, as a list's card is on a phone, the segments wrap onto more lines,
  2px apart, and those on each line share its width, their label and count centered. Every view stays in sight.
- In a toolbar it sits at the right end.

#### Pager

Images: [light](references/images/navigation/pager-light.png), [dark](references/images/navigation/pager-dark.png);
for a list that grows, [light](references/images/navigation/pager-growing-light.png),
[dark](references/images/navigation/pager-growing-dark.png).

The foot of a list's card: a top `--border`, 12px by 16px of padding, `--text-sm`, in three columns 12px apart.
- **Left**, the range shown, in `--text-muted`: "Showing 1–10 of 128".
- **Middle**, Previous and Next, 8px apart. A Previous or Next with nowhere to go is a disabled button that is not a
  link (Buttons).
- **Right**, Rows per page: its `--text-muted` label and a select of 10, 25, 50 and 100 in figures of equal width,
  8px apart, as a form that applies as it changes, with an Apply button for when it cannot (Conventions).
- On a card narrower than 576px the range and Rows per page share the first line and Previous and Next take the
  second, centered.
- **A list that grows**, by Load more rather than by pages, has two parts: on the left how many rows show, of how
  many ("Showing 20 of 946"), and in the middle Load more, a secondary button, with nothing on the right. On a card
  narrower than 576px Load more stays on the first line, at the right. A list that stops short of every record says
  so in Load more's place once it gets there, in `--text-muted`, with a link to where the rest can be seen; on a
  narrow card that takes the second line, centered.
- **Page numbers**, for a list that counts its pages: a list of links between Previous and Next, 4px apart, each at
  least 32px wide and `--control-height` high, `--radius-sm`, in figures of equal width, `--text`, and
  `--surface-hover` under the pointer. The current page's says `aria-current="page"` and is semibold `--accent` on
  `--accent-subtle`; in forced colors it is the theme's highlight. Up to seven pages all show. Of more, seven places
  show, so that nothing moves as the user pages: the first page, the last, the current one with those next to it, and
  "…" in `--text-muted` where pages are left out. The first and last are always there, so there are no First and Last
  buttons. Each link's name says what it is, "Page 5". On a card narrower than 576px the numbers take a line of their
  own under Previous and Next, each at least 24px wide with nothing between them, and Previous and Next show their
  arrows alone, their words kept out of sight. Use
  numbers where a reader goes to a place in the list, such as search results; a list read in order, or one that
  changes as it is read, pages by key, which has no numbers.
- **Compact**, for a small card whose list has one page size: the range at the left and, at the right end on the same
  line at any width, Previous and Next as icon buttons, named "Previous page" and "Next page".
- **At the head.** A list that grows as its last row comes into view has its pager at the head of its card instead,
  between the card's header and the list, with its `--border` below it rather than above, and the card ends with the
  list. Anything under such a list would move away with each load, out of reach until the list stopped growing.

#### Steps

Where the user is in a task done in a few steps, such as a form split into pages: a row of steps, each a 32px circle
over its label, the circles joined by a 2px line that runs between them. The steps share the row's width equally, and
each label is centered under its circle in `--text-sm`.
- **Done**: an `--accent-fill` circle with a `check` icon in `--on-accent`, and the line before it in `--accent-fill`.
  Its label says, out of sight, that the step is done.
- **Current**: a 2px `--accent-fill` circle on `--surface`, its number in `--accent`, the line before it in
  `--accent-fill`, and its label in `--font-weight-semibold`. It says `aria-current="step"`.
- **To come**: a 2px `--border-input` circle, its number and label in `--text-muted`, the line before it `--border`.
- **Error**: a step already left that has something to put right: a 2px `--danger` circle on `--surface` with an `x`
  icon in `--danger`, its label in `--danger`, and the line before it in `--accent-fill`. Its label says, out of sight,
  that the step needs attention.
- **Detail** (optional), a line under each label in `--text-xs` `--text-muted`, 2px below it, such as what the step asks
  for or the answer it was given.
- **Going back**: a done step, or one with an error, may lead back to itself, its label a link, or a button that sends
  the form where the form carries the answers, in the label's own color and underlined under the pointer. A step to come
  is never one: the task's own Next button is the way on. A task that lets the user go back keeps its Back button too.
- **Vertical**, for steps with details, or beside the form in a narrow space: a column of steps, each circle at the left
  with its label and detail 12px to its right, and 24px between steps. The line runs down from each circle to the next,
  4px short of both.
- The steps are an ordered list with a name of its own, such as "Steps".
- In forced colors the circles and the line are drawn as borders, so they stay.
- Use it for a task of three to five steps. For more, or for steps that can be done in any order, use tabs.

#### Dock

The places of an application on a phone, in a bar along the bottom of its screen where the thumb reaches each one:
three to five links, each an icon over a short label, in a navigation landmark with a label of its own.
- **Bar**: as wide as the screen, `--surface` under a top `--border`, 4px of padding; the links share its width
  equally.
- **A link**: at least 56px high, 6px by 4px of padding, its 20px icon in `--icon` over its label, 4px apart and
  centered; the label in `--text-xs` `--text-muted`, on one line, cut short with an ellipsis where its share is too
  narrow and still read whole. A 2px bar along its top, transparent until the link is current; `--surface-hover`
  under the pointer.
- **Current**, `aria-current="page"`: `--accent` icon and label, the label semibold, and an `--accent` bar. In forced
  colors the others lose their bar, its 2px kept as padding, and the current one's is the highlight color.
- Use it for an application's places on a phone-sized screen; on a wider one the side nav does this job, and the
  sections of one page are tabs.

### Data display

#### Grid

Images: [light](references/images/data-display/grid-light.png), [dark](references/images/data-display/grid-dark.png).

A table of records, filling its card's width and scrolling sideways when the card is too narrow, with a caption
(visually hidden if need be) that says what the table holds and how it is sorted.
- **Header cells**: 40px high, 16px of padding at each side, a bottom `--border`, `--text-sm` semibold `--text-muted`,
  aligned left, never wrapping.
- **Body cells**: at least `--row-height`, 8px by 16px of padding, a bottom `--border` (none under the last row),
  centered vertically. A row is `--surface-hover` under the pointer, unless it is selected or checked.
- **Title cell**, the first column after any selection column: a link to the record, semibold, on its own line, then a
  second line in `--text-sm` `--text-muted`.
- **Sort header**: a sortable column's header is a link to the list sorted by it, followed 4px later by a 16px arrow.
  The sorted column says `aria-sort="ascending"` or `"descending"`, is `--text`, and shows its arrow; the others show
  theirs only under the pointer or with keyboard focus; a hidden arrow keeps its space, so nothing moves when it
  shows. The link keeps the header's color, `--text` under the pointer, never underlined. A header that sorts
  does so in every view of the list, even one where every row ties, such as the status in a list of one status, so
  that the headers never behave differently from one view to the next. Every column of a list of records sorts, all but
  its selection and its row actions. In a dialog, whose list has no address to link to, a header is a button that looks
  the same.
- **Numbers**: a column of numbers aligns right, in figures of equal width.
- **Row actions**: the last cell, no wider than its content, aligned right with no padding above or below, holds the
  row's menu button.
- **Archived row**: a row whose record is archived, among rows that are not, is `--text-muted` in every cell but the
  actions, its title link too, with a neutral "Archived" chip; its other links keep their color.
- **Selected row**: the row the side panel shows says `aria-selected="true"` and is `--accent-subtle`.
- **Selection column**: first in each row, no wider than its content, with no padding on its right; a checkbox, or a
  radio in a picker, whose label is the row's title (semibold, the whole title cell), so a click on the name selects
  the row. A checked row is `--accent-subtle`. The header cell holds a select-all checkbox with an accessible name,
  which needs script (Conventions). The bulk bar acts on the selection.
- **Read-only**: for records the user may see but not change, and for reports: no selection column and no row
  actions. The title still links to the record.
- **Row height**: medium, as above, is the default. **Dense**, for many short rows compared at a glance: rows at least
  32px high with 4px of padding above and below, and 32px header cells. **Roomy**, for a few rows with more to read:
  at least 56px, with 12px of padding. A dense grid has no second line under its title. A dense row that holds a
  control is as high as the control needs.
- **Striped** (optional), for a wide row of figures that the eye has to follow: every second row is `--bg` at
  60% over `--surface`, a step short of the fill a row takes under the pointer, which it keeps, as a selected row and
  a checked one keep theirs. The stripe only helps the eye, and says nothing.
- **Totals row** (optional): a footer row under the last record, with a 2px top `--border` and semibold `--text`; its
  first cell is a header that names it, such as "Total". A header cell that names a row among the records, as a
  report's first column does, is regular `--text`. Its figures sum every record in the list, not only those on
  the page, or its name says which.
- **What stays in place**: in a frame that scrolls, the **header** stays at the top, the **first column** at the left,
  or both. They keep an opaque fill, the row's own, so that nothing shows through, and the column has a `--border` on
  its right. A frame that keeps its header has a height of its own, 320px, so that it scrolls and not the window;
  it takes the keyboard, named by what it holds, when nothing in it does (Conventions). Use it where the header or the
  first column is what a figure means, as in a report of months; a list of records pages instead.
- **Choosing columns** (optional): a Columns button in the toolbar opens a menu of checkboxes, one for each column but
  the first, which is always there. The grid follows each choice, and the choices are kept in its address.
- **Export** (optional): a link in the toolbar, "Export CSV", drawn as a secondary button, that downloads every record
  the list's filter lets through, not only the page shown, in the grid's order and with the columns it shows.
- **Busy**: while the list's request runs, its rows fade to half strength over 0.2s; they return at once when it
  ends.
- **Stacked rows**: for a table whose rows are each read on their own rather than compared down a column, such as a
  reference table whose last column is a sentence, which a narrow card would squeeze to a word's width. On a card at
  least `xl` wide it is a grid like any other. On a narrower card each row is a block with 12px by 16px of padding and
  a bottom `--border` (none under the last row): its cells but the last on one line, 16px apart and wrapping as they
  need, and the last cell 4px under them, across the row. The header row is hidden from sight, not removed, and the
  table keeps its table, row, header and cell semantics whatever display its parts take, so that a screen reader still
  names each cell's column; check it in the browser's accessibility tree. A table of records keeps its columns and
  scrolls.

#### Chip

Images: [light](references/images/data-display/chip-light.png), [dark](references/images/data-display/chip-dark.png).

A label for a state or a kind, never a button: 24px high, 10px of padding at each side, `--radius-full`, a 1px border,
`--text-xs` semibold, never wrapping.
- **Dot**: 8px, in the label's color, 6px before it, on a chip that names a state. A chip that names a kind or a value,
  such as a tag or a filter, has none.
- **Icon** (optional): 14px, in the label's color, in the dot's place.
- **Tones** `success`, `danger`, `warning`, `info` and `brand`; neutral is the default.
- **Designs**:
  - **Soft**, the default: the tone's line, subtle fill and text (`--brand-text` on `--brand-subtle`, with a
    `--brand-subtle` line).
  - **Outline**, quieter, for a table with many chips: a `--surface` face, which keeps the text readable on a hovered or
    selected row, with a border and text in the tone's text color.
  - **Solid**, louder, for the few that must be found at a glance: the tone's strong fill and a border of the same
    color, with `--on-accent` text (`--on-warning` on the warning's, `--on-brand` on `--brand`).
- **Sizes**: medium, as above, is the default. **Small** is 20px high with 8px of padding, a 6px dot or a 12px icon 4px
  before the label. **Large** is 28px high with 12px of padding, `--text-sm` and a 16px icon. Chips side by side are one
  size.
- **Remove** (optional), on a medium or large chip that stands for something the user put there: a round 20px button at
  the end, 24px to press, holding a 14px `x` in the label's color, washed with that color at 12% under the pointer. Its
  name says what it removes, "Remove Lead: Pat Example", since a row of them would otherwise all say Remove. The chip
  itself is still no button. Removing what the address holds, such as a filter, is a link; removing what a record holds,
  such as a tag, posts. The keyboard goes to the next chip's Remove.
- In forced colors every design keeps its border.

#### Indicator

A count, a word or a dot pinned to a corner of an icon, an avatar, a button or a card, such as the number of notices not
yet read: the element it marks, inside a holder the size of that element, with the indicator over its corner, its
center 2px inside the corner.
- **Badge**: a count, at least 20px wide and 20px high, 4px of padding at each side, `--radius-full`, `--accent-fill`
  with `--on-accent` `--text-xs` semibold figures of equal width; above 99 it says 99+. A 2px `--surface` border parts
  it from what it marks, and keeps its shape in forced colors. With nothing to count it is not drawn at all.
- **Word**: the badge with 8px of padding at each side, for one short word, such as "New", on something wide enough to
  carry it: a button or a card, never an icon.
- **Dot**: 10px, `--radius-full`, `--danger`, with the same 2px `--surface` border, for a state with no number,
  such as something new.
- **Corner**: the top right, unless something is there already or the corner has a meaning of its own, such as the
  bottom right of an avatar for whether its person is online. The top left, bottom right and bottom left are the others.
  One element carries one indicator. On something round, such as an avatar, the indicator's center is on the circle's
  edge instead, 14.6% of its width inside the corner, so that it touches what it marks.
- **Tones** `accent`, `danger`, `success`, `warning`, `info` and `neutral`: a badge or a word is `accent` unless it says
  otherwise, in the tone's strong fill with `--on-accent`, or `--on-warning` on the warning's; a dot is `danger`, in the
  tone's text color, as a status dot is. In forced colors every tone is the same.
- What the indicator says is in words for a screen reader, beside or inside the element it marks, such as
  "3 notices" or "New", and says what a tone or a dot means; the badge, the word and the dot are hidden from it.
- A count that changes as the page is used is redrawn with the element it marks, never apart from it.
- The indicator hangs past the corner by half its width, so whatever stands beside the element it marks keeps
  20px from it.

#### Status dot

A dot in a tone, beside the words that say what it means, where a chip would be too much, such as "Online" by a name or
a line of a list.
- **Dot**: 8px, `--radius-full`, in the tone's text color, 8px before its words. **Small** is 6px, for small type;
  **large** is 12px, beside a heading.
- **Tones** `success`, `warning`, `danger` and `info`; neutral is the default, for what is off or not known.
- **The words are the state**; the dot only repeats them, so a screen reader skips it. In a place with no room for words,
  such as a narrow column, the dot is there or not there, under a heading that says what it marks, so that its color is
  never the only sign; it takes a name and the image role, and the empty place says so to a screen reader too.
- It does not move. In forced colors every tone is the theme's text color.
- A state that is the point of the row is a chip; a dot on the corner of something is an indicator.

#### Aura

A light that runs around the border of one card or one button, to show where to start on a page, such as the first
of a few links to the parts of the application. daisyUI's name is kept.
- **Ring**: 2px wide, standing 2px outside the element it surrounds, its corners following the element's, 2px
  rounder. The light is `--accent`, fading to nothing over a quarter and an eighth of the way round, so that a
  bright head leads a fading tail; the rest of the ring is empty. At rest the head is at the middle of the top
  edge.
- **Turn**: while the pointer is over the element, or the keyboard is in it, the light turns clockwise once every 3s,
  steadily, and goes back to rest when the pointer and the keyboard leave. It never turns by itself, so nothing
  moves until the user moves to it, and under reduced motion it stays still.
- The element inside keeps its own background, border and shadow; the ring only shows around it.
- **Accessibility**: the aura decorates and says nothing to assistive technology, so what it marks is in words too,
  such as "Start here" on the card. Color alone never carries it.
- In forced colors the ring is not drawn; the element inside keeps its border, and the words say the rest.
- Use it on one element of a group at most, a link or a button the page invites the user to start with; never on a
  record, a warning or a form's fields, where a light that moves would compete with what the user must read.

#### Empty state

Images: [light](references/images/data-display/empty-state-light.png),
[dark](references/images/data-display/empty-state-dark.png).

What a list shows when it has nothing to show, centered, its parts 8px apart, with 32px of padding above and below
and 16px at the sides: one 40px icon in `--text-disabled`, one heading, one sentence in `--text-muted` saying why, and
at most one action, 8px further down, such as clearing a filter that matched nothing. The heading is `--text-base`
semibold at whatever level the page's outline needs: one under the heading above it, the page's or the card's.

#### List

Items that are each read on their own, top to bottom, such as notes, notices or the people on a team, in a card and
filling its width. A list has no columns to compare: when the items are records compared field by field, use a grid.
It is a `ul`, or an `ol` when the order means something, with no bullets or numbers shown.
- **Row**: each item, at least `--row-height`, 12px by 16px of padding, a bottom `--border` (none under the last
  row), its slots 12px apart and centered on one another.
- **Lead** (optional): a 20px icon in `--icon` at the row's start, saying what kind of item it is.
- **Main**: the rest of the row's width. A title on its own line, semibold, a link when the item has a page of its
  own; then an optional second line in `--text-sm` `--text-muted`. Both break anywhere rather than overflow.
- **Actions** (optional): at the row's end, no wider than their content, 8px apart and wrapping: a chip, buttons or
  links drawn as buttons. On a card narrower than `xl` they take a line of their own, 8px under the main slot and
  starting where it starts. The row itself is not a link or a button, so that no control sits inside another.
- **Control** (optional): one switch at the row's end, no wider than itself, which stays on the row's line on any
  card. The title is its label, and turning it takes effect at once, as any switch does.
- **Chosen rows** (optional): a checkbox, or a radio where only one can be chosen, at the row's start in the lead's
  place; the row's title is its label. A checked row is `--accent-subtle`. The controls sit in a named group.
- **Current row** (optional): in a list beside or above the details of one of its items, the row whose details show is
  `--accent-subtle`, and its title link says `aria-current="true"`. In forced colors the row is outlined in the theme's
  highlight.
- A list with no items shows an empty state in its place.

#### Event calendar

What happens on which day, such as a team's appointments: a month of whole weeks with a line for each event, or, where
there is no room for seven columns, the same days as a list. A calendar that chooses a day is a Calendar.
- **Head**: the month and year, an h2 at `--text-lg`, with a line in `--text-muted` after it that says how many events
  the month holds; at the right end, Previous month (`chevron-left`) and Next month (`chevron-right`), icon-only ghost
  buttons, with a secondary Today button between them; 8px apart, wrapping, with 12px by 16px of padding. Each is a
  link to its month. The two arrows' names end with the month they lead to, such as "Next month, January 2027", so
  that a screen reader still on the link hears where it now is. A month that cannot be shown has a disabled arrow.
- **Filters** (optional), under the head: selects and combo boxes at the left and a segmented control at the right
  end, 12px apart and wrapping, with 12px by 16px of padding and a top `--border`. The segmented control is for what
  the tones show, such as the kind. While any filter is set, a ghost Clear filters button ends the row's left part.
- **Weekdays**: the days' short names over the columns, `--text-xs` semibold `--text-muted`, 32px high, starting on
  the day the user's culture starts its week. They are for the eye alone, since each day's own name has its weekday.
- **Days**: an ordered list, named by the month's name, of whole weeks: the last days of the month before and the
  first of the month after fill the first and the last week. On a card at least `xl` wide, seven equal columns with
  1px `--border` lines between the days and above each week, each day at least 120px high with 4px of padding. Its
  number is at the top left, 24px high, `--text-xs`; its lines are 2px apart under it.
- **Today**: its number is `--on-accent` on a round `--accent-fill`, 24px, and its name ends ", today"; in forced
  colors, the theme's highlight.
- **Outside the month**: `--bg`, with the number in `--text-muted`. Its events show as on any day.
- **A line**, one event: 24px high, `--radius-sm`, a 1px border, `--text-xs`, 6px of padding at each side, holding a
  14px icon, the time it starts and its title, 4px apart, the title cut short with an ellipsis. It is a link when the
  event can be opened, and then its border takes the line's text color under the pointer. On a card narrower than `3xl`
  the time is out of sight, though still read out.
- **Tones**, a soft chip's (Chip): `info`, `success`, `warning`, `danger` and `brand`, neutral by default, for what
  kind of event it is. The icon tells the kinds apart without the color, and the line's name says the kind in words,
  with the time it ends and who it is with.
- **Marked**: an event that needs a second look, such as one with an archived record, ends with a 14px icon, `archive`
  for that, and its name says why.
- **Current**: the line whose side panel is open says `aria-current="true"`: its border is `--accent` and its text
  semibold; in forced colors the border is the theme's highlight.
- **At most three lines** a day. A day with more shows its first two, then "+3 more", a link in `--text-xs` semibold
  `--text-muted`, 24px high, to the day's whole list, such as in a side panel. Its name says which day.
- **Add** (optional), where events can be added: a `plus`, an icon-only ghost link 24px square, at each day's top
  right, that starts an event on that day. In the month, a pointer that can hover sees it only over the day, so that a
  month is not full of buttons; it always shows on a touch screen, and once the keyboard is on it. In the list it always
  shows. Its name says the day, such as "New appointment on Monday 28 December". The page's own action, for no day in
  particular, is in the page header.
- **On a record's tab**, where it shows that record's events alone: no filter for the record, and the action that adds
  an event is a ghost button at the right end of the head, after Next month, since the page header holds the record's
  own actions. A record that takes no new events, such as an archived one, has neither that button nor the days' plus;
  its events still open.
- **As a list**, on a card narrower than `xl`: no weekdays, and only the month's own days that hold something, one
  under another, each with a top `--border` and 12px by 16px of padding. The day is written out, such as "Monday 28
  December", semibold, `--accent` when it is today, over all of its lines, 4px apart. A line is at least
  `--control-height` high at `--text-sm`, with its time, and its title wraps. An empty month is the head alone, whose
  line says so.
- **An event over several days** shows on each of them. One that ends at midnight does not reach the next day.
- **Kept by the address**: the month, the filters and what is open, so that Back steps through them.
- **Accessibility**: one list of days, each with its events, in both layouts, so that a screen reader meets the same
  thing in either. Each day is named in full. The lines past the third are there only as a list, and the link that
  stands for them only in the month.
- Use it for events the user plans around. For one record's past, use a timeline; for events compared by a figure or
  sorted, a grid.

#### Tree view

Things inside things, such as folders and files or the pages of a section, each branch opened and closed where it
stands. It is a list of lists, and each branch is a disclosure.
- **A row**: at least `--control-height` high, 8px of padding at each side, `--radius-sm`, `--surface-hover` under the
  pointer. A branch starts with a small `chevron-right`, which turns down as it opens; a leaf leaves the chevron's
  room empty, so that names at one level line up. Then an optional small icon in `--icon`, the name, and an optional
  fact about it at the right in `--text-xs` and `--text-muted`.
- **A level** starts 16px in from the one above, along a 1px `--border` line under the chevron it belongs to.
- **Current**: the link to the page shown is `--accent-subtle` with semibold `--accent` text, and says
  `aria-current="page"`. Its branches are open. In forced colors it is outlined in the theme's highlight.
- **Loaded as it opens**: a branch may ask for what is in it the first time it opens. Until that comes it holds a link
  that shows the same things at an address of their own, for a slow or a failed request and for a page without script.
- **Checkboxes** (optional): one before each row, 12px clear of the level's line, a leaf's name right after its own. A
  branch's checks everything in it, and shows a dash while only some of it is checked. Only what the leaves say is
  sent. A branch's own box needs script, so it is not on the page without it.
- **Keyboard and accessibility**: Tab reaches each branch and link in turn, Enter or Space opens a branch, and it says
  whether it is open. It does not take the tree role, which would promise arrow keys and one Tab stop.
- More than about four levels is hard to follow: give the deeper ones a page of their own. One level is a list.

#### Reorder list

A list (List) whose order the user sets, such as the steps of a day or the fields of a form. It is an `ol`.
- **The handle**: a `grip` icon in `--icon` at the row's start, 24px wide and as high as a control, with a grab
  cursor. A row is dragged by its handle alone, so that its text can still be selected and a finger on it still
  scrolls the page.
- **Move up and Move down**: ghost, icon-only buttons with `arrow-up` and `arrow-down` at the row's end, each named
  for its row. They do everything the drag does, for the keyboard, for a screen reader, and without script. The first
  row's Move up and the last row's Move down are disabled in place (`aria-disabled="true"`), so that they keep the
  keyboard.
- **While dragging**, the row is `--accent-subtle` with `--shadow-popup`, and the others make room at once, with no
  motion. In forced colors it is outlined in the theme's highlight. Escape puts it back.
- **Saved as it is dropped**, or as a button is pressed, and a toast says what moved and where it is now. An order
  that could not be saved goes back to what it was.
- The handle is not on the page without script, and is hidden from a screen reader, which has the buttons.
- For a list ordered by a fact, such as a date, use a grid that sorts.

#### Fields

Images: [light](references/images/data-display/fields-light.png),
[dark](references/images/data-display/fields-dark.png).

Label-over-value pairs, as a description list with each pair grouped, filling as many columns at least 260px wide as
fit (two or three in a card, one in the side panel), 16px between rows and 24px between columns. A wide pair spans
the row.
- **Label**: `--text-sm` `--text-muted`. **Value**: 2px below, breaking anywhere rather than overflowing.
- Email and web addresses are links; another record is a related-record link; a value never set reads "Not set" in
  `--text-muted`; identifiers and numbers are in `--font-mono`.

#### Countdown

The time left until a moment the server set, such as the end of a hold on something the user has not yet confirmed:
minutes and seconds, `01:00`, with a colon and two digits each, in figures of equal width, so that the digits do not
shift as they change.
- **Inline**: semibold, at the size of the text around it.
- **Large**: `--text-2xl` semibold, on its own line, with a `--text-muted` line under it that says what ends and at
  what time of day.
- It counts a second at a time from what the page was drawn with, measured on the page's own clock rather than the
  device's time of day. Without script it shows the time left when the page was drawn, and the time of day it ends.
- **At zero** it stops at `00:00`, and the page asks the server what happens now: the server decides whether the
  moment has passed, and says so in a toast.
- It is a timer to assistive technology, which does not announce every second; the line under it, and the toast at
  the end, say what matters in words.

#### Text rotate

A few words that take turns in one place in a sentence, such as the things a page lets the user do: "Pages that
filter, then sort, then page". The sentence reads whole without them moving.
- **Words**: two to four, each on a line of its own in a box one line high that clips the rest, as wide as the
  widest word, in the sentence's own type. The box sits on the sentence's baseline.
- **Motion**: once, as the page loads, each word showing for 1.5s and the next taking its place at once, with no
  slide; the last word stays. Four words have stopped moving 4.5s in, so the text never moves for more than five
  seconds and needs no pause control.
- **Reduced motion**: the last word shows from the start, and nothing moves.
- **Accessibility**: the turning words are hidden from assistive technology, and a text alternative that reads well
  in the sentence, such as "filter, sort and page", stands in their place, out of sight.
- In forced colors nothing changes: the words are text.
- Use it for a heading or a line that introduces a page about the application; never in a form, a list or a record,
  where a word that changes would change what the user reads.

#### Kbd

A key the user presses, shown as a keycap, such as in help that says which keys an action takes: a `kbd` element.
- **Key**: `--font-mono` `--text-xs` in `--text`, centered, at least 20px wide and 20px high with 6px of padding at
  each side; `--surface`, a 1px `--border` that is 2px at the bottom, and `--radius-sm`.
- **Combination**, keys pressed together: a `kbd` around the keys' own, each key 4px from a `+` in `--text-muted`
  between them, in `--font-sans`.
- A key's text is its name as printed on most keyboards, such as Enter or Shift. An arrow key is drawn as its arrow
  and named in words to a screen reader, such as "Left arrow".
- It sits in a line of text, on the text's baseline, or in a table of keys and what they do.

#### Related-record link

Images: [light](references/images/data-display/related-record-link-light.png),
[dark](references/images/data-display/related-record-link-dark.png).

Another record, always as a link led 4px before by its type's 16px icon: `user` for a person, `users` for a group,
`building` for an organization. A link to an archived record stays a link, in `--text-muted`, followed 8px later by a
neutral "Archived" chip, in a field or a grid cell alike. Its icon sets it apart from the words around it, so even in
a sentence, such as who made the last change, it is underlined only under the pointer (Page).

#### Side panel

Images: closed [light](references/images/data-display/side-panel-light.png),
[dark](references/images/data-display/side-panel-dark.png); open
[light](references/images/data-display/side-panel-open-light.png),
[dark](references/images/data-display/side-panel-open-dark.png).

A quick look at one record without leaving the page. It covers the right edge of the window, full height and 420px
wide (the window's width when that is less), `--surface` with a left `--border` and `--shadow-popup`. It slides in
from the right as it opens, and back out as it closes.
- **Header**: the record's name and its status chip, 8px apart one above the other, and a close button at the top
  right, 12px from them; 16px of padding and a bottom `--border`.
- **Body**: the record's fields, one column, with 16px of padding; it scrolls on its own.
- **Footer**: Open full record, any secondary actions and the one primary action, at the right, 8px apart and wrapping;
  12px by 16px of padding and a top `--border`. A delete that can be undone stands apart from them, at the left: an
  icon-only ghost `trash`.
- **Behavior**: not modal; the page beside it stays usable, and stays where it was scrolled to as the panel opens and
  closes. Escape, the close button or a click outside closes it.
  The row it shows is the grid's selected row. It is named by its heading, and the close button takes focus as it
  opens.
- **Wide**: 576px (`xl`), for a form or a record with long fields.
- **Modal**, for a form: the same panel over a `--scrim`, which a button opens and which ends with Cancel and the one
  primary action. The page behind it cannot be used, and a click outside does not close it, so what was typed is not
  lost to one; Escape, the close button and Cancel do. Focus moves to its first input and returns to the button. A
  refused form stays open, with the keyboard on the first input to mend.
- The link that opens a record's panel is still a link to the record's page, so it works without script.

#### Version badge

Images: [light](references/images/data-display/version-badge-light.png),
[dark](references/images/data-display/version-badge-dark.png).

A version number in the brand violet, "v4": at least 32px wide, 22px high, 6px of padding at each side,
`--radius-sm`, `--brand-subtle` with `--brand-text`, `--font-mono` `--text-xs` semibold, centered. The current
version, the one a record is at now, is filled: `--brand` with `--on-brand`.

#### Timeline

Images: [light](references/images/data-display/timeline-light.png),
[dark](references/images/data-display/timeline-dark.png).

A record's versions, newest first, as an ordered list numbered in reverse, so the newest has the highest number.
- **The line**: each entry is indented 32px; a 2px `--border` line runs down 11px from the left, from the first dot to
  the last. Each entry's dot is 14px, 5px from the left and 14px from the entry's top: `--surface` ringed 2px in
  `--border-input`, or filled with `--brand` for the current version.
- **An entry** opens and closes on its summary row: a 16px chevron in `--icon` that turns a quarter right when open,
  the version badge, what happened, and who and when at the right end in `--text-sm` `--text-muted`, 8px apart down
  and 12px across, wrapping; 8px by 12px of padding, `--radius-sm`, `--surface-hover` under the pointer.
- **Open**, below the summary with 8px by 12px of padding and 20px below: the diff, and the actions on that version
  in a row 8px apart, 12px between the two.
- The current version has no actions, and may start open.
- **An activity log**, for what people did rather than what a record was: a list of events, newest first, under a
  heading for each day in `--text-sm` semibold `--text-muted`, 8px above its events and 16px below the day before. An
  event is indented 36px and stands 16px above the next. In the dot's place is a 24px circle of `--surface`, ringed
  1px in `--border-input`, with a 14px icon in `--icon` that says what kind of event it is; the line runs from the
  first circle to the last of its day. The event says who did what, and when at the right end in `--text-sm`
  `--text-muted`, wrapping under it when there is no room. An event does not open.
- **Show more**, under a log that holds more events: a secondary button that adds the next few, older ones, below those
  there. The first of them takes the keyboard. Once every event shows, the button is gone.

#### Diff

Images: [light](references/images/data-display/diff-light.png), [dark](references/images/data-display/diff-dark.png).

Changed values before and after: a table with the columns Field, Before and After, listing only the fields that
changed, framed by a 1px `--border` at `--radius-lg` that scrolls sideways when narrower than 440px.
- `--text-sm`. Field is 120px wide; Before and After share the rest equally. Every cell has 8px by 12px of padding
  and a bottom `--border` (none under the last row), aligned top, breaking anywhere rather than overflowing.
- The column headers are semibold `--text-muted`; each field's name heads its row, semibold.
- **The old value** is marked as a deletion: `--danger-subtle` behind `--text`, struck through in `--danger`. **The
  new value** is marked as an insertion: `--success-subtle` behind `--text`, not underlined.
- A missing value reads "Not set". The column headers carry the meaning; the colors only reinforce it.
- **Its frame takes the keyboard**, named by the table's caption, since nothing in the table does (No sideways
  scroll).

#### Stat

A few figures that sum something up, such as the head of a dashboard: tiles of a label, a figure and how it changed,
16px apart, one to a row on a card narrower than 576px, two from there and four from 768px, so that four never leave
one alone on a row.
- **A tile**: a 1px `--border` at `--radius-lg`, 16px of padding. Its **label** is `--text-sm` `--text-muted`; its
  **figure**, 4px below, is `--text-2xl` semibold, in figures of equal width; its **change**, 4px below that, is
  `--text-sm` `--text-muted`, after a 16px `arrow-up` or `arrow-down` in `--icon`, or none when nothing changed.
- The change is said in words, such as "Up 9 on last month", so the arrow carries nothing alone, and nothing says
  whether the change is good: a rise in open complaints is no success.
- **Icon** (optional): 20px in `--icon` at the right end of the label's line, saying what kind of thing is counted. It
  is decoration, and either every tile has one or none has.
- **Progress** (optional), for a figure that is on its way to a known total: a progress bar (Progress bar) 12px below
  the figure, named by the tile's label, with the total said in words in the change's place, such as "72% of 500".
- **Action** (optional), last, 12px down: one link to what the figure counts, or one small secondary button. Its name
  says which tile it is in, such as "See the open orders".
- The tiles are a description list: each label is a term and its figure and change are its details.
- A figure that is loading is a skeleton (Skeleton); a figure that is not known reads "Not set".

#### Chat bubble

Messages in a conversation, oldest first, such as the thread between the user and a help desk: the user's own at the
end of the line and everyone else's at its start, so that who wrote what reads at a glance.
- **Thread**: an `ol`, with no numbers shown, its messages 12px apart, in a card's body.
- **Message**: a header, then the bubble 4px under it, both at the message's side of the thread.
- **Header**: the author's name, semibold `--text-xs` in `--text`, then 8px later the time it was sent, `--text-xs`
  `--text-muted`, as a `time` element. The user's own messages are headed "You".
- **Bubble**: as wide as its text, up to 80% of the thread's width, so that the side it stands at shows; 8px by
  12px of padding, `--radius-lg` with the corner nearest its author's side at `--radius-sm`, and a 1px border, so
  that forced colors keep its shape. Others' are `--neutral-subtle` with a `--neutral-line` border; the user's are
  `--accent-subtle` with a `--border` one. Text keeps `--text` and breaks anywhere rather than overflowing.
- **Avatar** (optional): the author's, small (Avatar), at the outer side of the message, 8px from the header and the
  bubble and level with the header. It is decoration, since the header names the author. In one thread every message has
  one or none has.
- **Footer** (optional): 4px under the bubble, in `--text-xs` `--text-muted`: what became of the message, such as "Seen
  at 09:24". Only the last of the user's messages needs one.
- **File** (optional): in the bubble, under any text and 8px from it: a link that downloads the file, with the `file`
  icon, the file's name, and its size after it in `--text-muted`.
- **Composer** (optional): under the thread, parted from it by a `--border` line with 16px of padding: a field
  (Field) whose label names the message, and its control with a primary Send button 8px after it, on one row. Once a
  message is sent the control is empty again and keeps the keyboard, so the next can be written at once.
- **Accessibility**: the thread is a log, a polite live region, so that a message added while the user is on the page
  is read out, the user's own and any answer. Side and color carry nothing alone: the header says who wrote each.
- Use it for a conversation between people, or between the user and a service; notes about a record that nobody
  answers are a list (List) or a timeline (Timeline).

#### Carousel

A few pictures shown one at a time in the same frame, each with its caption, such as a short tour of a product:
Previous and Next step through them in a loop, and a row of dots shows how many there are and goes to any one.
- **Slide**: a picture as wide as the carousel, 16:9 and 256px high at most, `--radius-lg`, with a 1px `--border`, so
  that forced colors keep its frame; and under it, 12px down, its caption: a title in `--text-base` semibold, then a
  line in `--text-muted`, and a link on where the slide leads, if it leads anywhere. A picture drawn from an icon
  centers it at 64px in `--accent` on `--accent-subtle`, and is decoration: the caption says what the slide is.
- **Controls**: under the slide, 16px down, on one row: Previous, the dots and Next, 4px apart. Previous and Next are
  icon-only ghost buttons (Buttons), `chevron-left` named "Previous slide" and `chevron-right` named "Next
  slide", each a link to that slide; Next on the last slide goes to the first, and Previous on the first to the
  last, so neither is ever disabled.
- **Dots**: one link to each slide, a 24px target holding a 10px circle with a 1px `--border-input` border, named by
  the slide's number and title, such as "Slide 2: Contacts". The slide shown is an `--accent-fill` circle with an
  `--accent-fill` border, and says `aria-current="true"`; in forced colors, the theme's highlight. Five dots and the
  two buttons fit beside the rail at 320px.
- **Thumbnails**, in place of the dots, where the pictures are worth seeing small: a link to each slide, 64px wide and
  4:3, `--radius-sm`, 8px apart and wrapping, holding the picture cropped from its middle, inside a 1px `--border-input`
  border. The slide shown's has a 2px `--accent` border, the theme's highlight in forced colors. They are named and
  marked as the dots are, and need more than five slides no more than the dots do.
- **Count** (optional), in place of the dots, where which slide is shown matters more than going to any one: "2 of 5"
  between Previous and Next, in `--text-sm` `--text-muted`, in figures of equal width.
- **Strip**, for a phone or a card where swiping is natural: every slide in one row that scrolls sideways inside the
  carousel, each 85% of its width so that the edge of the next one shows there is more, 12px apart, and each coming to
  rest at the start. The strip takes the keyboard, named by the carousel's heading, so that the arrow keys scroll it;
  it has no controls, needs no script and keeps nothing in the address.
- **Accessibility**: the carousel is a region with a role description of "carousel", named by its heading. The slide
  is a group with a role description of "slide", named by where it is, such as "2 of 5", inside a polite live region
  that stays on the page while the slide in it changes, so that the new slide is read out as the user steps on. The
  controls keep the keyboard, which stays on the one pressed.
- **It never moves by itself**: there is no autoplay, so there is nothing to pause, and nothing moves while the user
  reads.
- **Kept by the address**: the slide shown is in the address, so that it can be shared and Back steps through the
  slides seen.
- Use it for a few pictures, five or so, seen in order or picked at a glance; cards to read one after another are a
  stack (Stack), and pictures to compare belong side by side.

#### Hover gallery

Two to four pictures in one frame, the one shown chosen by where the pointer is across it, such as a preview of the
pages a link leads to; nothing is pressed and nothing moves by itself.
- **Frame**: as a carousel's picture, as wide as its place, 16:9 and 256px high at most, `--radius-lg`, with a 1px
  `--border`, clipping the pictures at its corners. A picture drawn from an icon centers it at 64px in `--accent` on
  `--accent-subtle`.
- **Zones**: the frame is split into one upright strip for each picture, unseen. The pointer over a strip shows its
  picture at once, with no slide or fade; with the pointer off the frame, or no pointer at all, the first shows.
- **Accessibility**: the gallery is one image, named for all its pictures, such as "The tour's first four slides:
  Organizations, Users, History and Components"; the pictures are decoration inside it. Only a pointer shows any
  picture but the first, so every one must be reachable elsewhere, as a link beside the gallery to the pages it
  previews.
- In forced colors the frame keeps its border and each picture its icon.
- Use it to preview a few pictures that a link leads to; pictures to step through are a carousel, and pictures to
  compare belong side by side.

#### Code sample

Code or commands shown as they would be typed, such as the command that starts an application or the attributes a
page explains: lines in a frame under a head that says what they are, with a button that copies them.
- **Frame**: `--bg`, a 1px `--border` at `--radius-lg`.
- **Head**: what the lines are, such as "Terminal" or a file's name, in `--text-xs` semibold `--text-muted`, 4px by
  12px of padding, over a bottom `--border`; at its end a ghost Copy button (Buttons) with the `copy` icon. Once the
  lines are copied, "Copied" shows beside it for two seconds, in `--text-muted`, as a status that a screen reader
  reads; a copy refused says "Could not copy". The button is there only where the page's script can copy
  (Conventions).
- **Lines**: `--font-mono` `--text-sm`, 12px by 16px of padding, each line as typed, its spaces kept and never
  wrapped. Lines wider than the frame scroll sideways inside it, and the frame takes the keyboard, named by the head,
  so that the arrow keys can scroll it (No sideways scroll).
- **Prompt** (optional): before a line, a column 3 characters wide, right-aligned, 12px from the line, in
  `--text-muted`: `$` before a command, nothing before what it prints, or the line's number in a file. It is hidden
  from a screen reader, cannot be selected and is not copied, so what is copied runs as it is.
- **Marked line**: `--accent-subtle` across the frame's whole width, with a 2px `--accent` border at its start, so
  that forced colors keep the mark. The text around the sample says why the line is marked; the mark only points.
- **A value to copy**, such as a link to share: a labeled read-only control (Field) with a secondary Copy button
  joined to its end (Input group), and "Copied" under it as the same status. Copy writes the control's whole value.
  Without script the button is not there, and the value can still be selected.
- Use it for a few lines that someone will read or copy; code to edit is a field, and a change is a diff (Diff).

#### Browser frame

A view shown as a browser would show it, inside a frame with its address above it, such as a screen of a product on
its front page or a view whose address is the point: the address says what the user would type or share to see it.
- **Frame**: `--surface`, a 1px `--border` at `--radius-lg`, `--shadow-card`.
- **Bar**: 8px by 12px of padding, `--bg`, over a bottom `--border`: three 10px circles 6px apart, each a 1px
  `--border-input` ring, then 12px later the address.
- **Address**: in a box that takes the rest of the bar, `--surface`, a 1px `--border` at `--radius-full`, 4px by
  12px of padding, `--text-xs` in `--text-muted`, on one line, cut short with an ellipsis where the bar is too
  narrow. It is text, not a field: nothing in the frame can be typed in.
- **View**: under the bar, whatever the frame shows, with 16px of padding.
- **Accessibility**: the frame is a figure named by its address, such as "localhost:5049/components/carousel?slide=2",
  so that a screen reader says what it is a picture of; the circles are decoration, hidden from it. Its links lead
  where they say, as they would anywhere else on the page.
- Use it to show a view in a page about the application, never around the application's own pages.

#### Window frame

A program's window shown inside a page, such as a console in which a command runs or a desktop program's dialog:
the view under a title bar that names it, as the browser frame shows a page under its address.
- **Frame**: as the browser frame's: `--surface`, a 1px `--border` at `--radius-lg`, `--shadow-card`.
- **Title bar**: 8px by 12px of padding, `--bg`, over a bottom `--border`, in three columns: the three circles of the
  browser frame at the start, the title in the middle, and an empty column as wide as the first, so that the title
  sits in the middle of the frame.
- **Title**: `--text-xs` in `--text-muted`, centered, on one line, cut short with an ellipsis where the bar is too
  narrow. It is text, not a heading: the page's own headings say where the reader is.
- **View**: under the bar, whatever the window shows, with 16px of padding. A console's lines are in the monospace
  face at `--text-sm` and wrap rather than scroll, breaking a long word where they must.
- **Accessibility**: the frame is a figure named by its title, such as "Terminal: dotnet run", so that a screen
  reader says what it is a picture of; the circles are decoration, hidden from it. Nothing in it is a window's
  control: the circles close nothing.
- Use it to show a program other than the application, or the application seen from outside a browser; a page is
  shown in a browser frame, and code to read or copy in a code sample.

#### Phone frame

A view shown as a phone would show it, such as a list of the application as it reflows on a narrow screen: the view
on a screen inside a phone's body, with a caption under it.
- **Body**: as wide as its place, up to 288px, and centered in it: `--bg`, a 1px `--border-input` at `--radius-3xl`,
  8px of padding, `--shadow-card`.
- **Speaker**: centered at the top of the body, 8px above the screen: 48px by 4px, drawn as a `--border-input` line
  at `--radius-full`, so that forced colors keep it.
- **Screen**: at least 400px high, `--surface`, a 1px `--border` at `--radius-lg`, clipping what it shows at its
  corners. What it shows is drawn as the application would draw it at that width.
- **Caption**: under the body, 8px below it, `--text-sm` in `--text-muted`, centered; it says what the screen shows.
- **Accessibility**: the frame is a figure named by its caption, so that a screen reader says what it is a picture
  of; the speaker is decoration, hidden from it. The screen's links lead where they say, as they would anywhere else
  on the page.
- Use it to show how a view looks on a phone in a page about the application; a view at its own address is shown in
  a browser frame, and a program's window in a window frame.

### Inputs

#### Form

Images: [light](references/images/inputs/form-light.png), [dark](references/images/inputs/form-dark.png).

A whole form, as a page shows one: fields in a fields grid on a card, so a value keeps its place between reading and
editing, ending with the form action bar.

#### Field

Images: [light](references/images/inputs/field-light.png), [dark](references/images/inputs/field-dark.png).

One value in a form: the label, the control at the field's full width, an optional hint, then the validation
message, 4px apart.
- **Label**: `--text-sm` semibold `--text`.
- **Hint**: `--text-sm` `--text-muted` under the control, which names it in its description.
- **Required**: the control says it is required, and its label is followed by " *" in `--danger`, for sight alone:
  the star is no part of the control's name, so a screen reader announces the field's name and that it is required,
  never the star.
- **Invalid**: the control says `aria-invalid="true"`, takes the invalid look (Form controls), and names its message
  in its description. The message is `--text-sm` `--danger`, and takes no space when there is none.
- **Summary**: an error that belongs to no single field goes at the top of the form, 16px above it: `--danger-subtle`
  with `--danger` text, a 1px `--danger-line` border, `--radius-lg`, 12px by 16px of padding, a list indented 20px.
  It takes no space when there are no errors.
- **Checked as you type**: the message is a polite live region, so a screen reader reads a message that appears or
  changes while the user is still in the field. Nothing else changes: the control and the message look as in any
  other state.
- **Disabled and read-only**: the control's own states (Form controls).
- **Options in groups**: a select whose options fall into kinds, such as depots by region, puts each kind in a group
  with a name, drawn by the browser and read by a screen reader with the options in it. A group that cannot be chosen
  now is disabled as a whole. Without kinds the user already knows, the options are one list in order.
- **A group of controls**, such as a switch, choices, rows or a relation field, is a fieldset with no frame of its
  own, whose legend names it and looks like a label, 4px above what it names.

#### Input group

A text input or a select joined to what completes it: words that are part of the value, such as `https://`, an icon, a
select that chooses its unit, or the button that acts on it.
- **Joined**: the parts sit edge to edge, sharing one 1px border between each two, with `--radius-sm` at the outer
  corners only. The input takes the room left; every other part is as wide as its content. The part with the focus shows
  its ring over its neighbors. The input is never narrower than 80px: a group with less room, as on a phone, wraps its
  last parts onto a second line.
- **Words**: `--neutral-subtle` with a 1px `--border-input` border and `--text-muted` text, 12px of padding at each side.
  They are not in the label, so the input names them in its description.
- **Icon**: 18px in `--icon`, inside the input at its start or its end, 12px from the edge and 8px from the text. It
  only decorates; the label says what the field is.
- **Button**: secondary, or icon-only with a name (Buttons).
- **Sizes**: the form controls' (Form controls), one for the whole group, its button's too.
- Every part keeps its own states: an invalid input has its border and ring, and a disabled one its face.
- Use words for what is always the same; what the user may choose between is a select.

#### Switch

Images: [light](references/images/inputs/switch-light.png), [dark](references/images/inputs/switch-dark.png).

A yes-or-no value: a checkbox with the switch role, drawn as a track 36px by 20px at `--radius-full`, `--border-input`
when off and `--accent-fill` when on, with a 16px knob in `--on-accent` 2px inside it that slides 16px. Its label text
follows 8px after, and the label, at least `--control-height` high, is the click target. The focus ring goes round
the track. It sits in a fieldset that names the setting.
- **Hint** (optional): `--text-sm` `--text-muted` under the label's text, in line with it. It is outside the label, and
  the switch names it in its description.
- **Disabled**: the track is `--neutral-line` when off and `--text-disabled` when on, so that the knob still says which,
  the label is `--text-disabled`, and the cursor is not-allowed. A hint says why it cannot be changed.
- **A list of settings**: a list (List) with a setting to a row, its name and hint at the left and its switch at the
  right end, for settings that each need a line of explanation. A few plain ones are switches one under the other.

#### Choices

Images: [light](references/images/inputs/choices-light.png), [dark](references/images/inputs/choices-dark.png).

Several values from a short fixed list: a fieldset with its legend and a row of checkboxes drawn as pills, 8px apart
and wrapping. A pill is 28px high, 12px of padding at each side, with a 1px `--border-input` border at `--radius-full`
and its box 6px before the label. Checked: `--accent-subtle` with an `--accent` border and text. The focus ring goes
round the pill, not the box.
- **Stacked**: when a choice needs a hint, or its words are long, the choices are a column instead, 8px apart, each a
  checkbox 8px before its label and its hint (Field) under the label. The hint is in the checkbox's description, not its
  name.
- For one value, use a radio group or a select.

#### Radio group

One value from two to five that are worth seeing at once, such as how an order is delivered: a fieldset whose legend asks
the question, and a radio button for each answer.
- **An answer**: its radio 8px before its label, the label a click target, with an optional hint (Field) under the label,
  in the radio's description. Answers stack 8px apart; short ones with no hint may stand in a row, 16px apart, wrapping.
- **One is chosen from the start** where there is a sensible one; where there is not, none is, and the form says so when
  it is sent without an answer.
- **Keyboard**: the radios share a name, so Tab reaches the group once and the arrow keys move and choose.
- **Disabled**: the label in `--text-disabled`. An answer that cannot be chosen says why in its hint.
- **Required**: the fieldset takes the radiogroup role and says it is required, and its legend is followed by the star
  (Field).
- **Invalid**: the message belongs to the group, after the answers, named in the fieldset's description.
- More than five answers is a select; a view or a filter that changes at once is a segmented control; answers that need a
  sentence or an icon to compare are option cards.

#### Option cards

A few answers worth comparing, such as a plan or a way to pay, each a card around its radio button, or its checkbox when
several may be chosen.
- **Cards** are 12px apart, as many to a row as fit at 220px or wider, and as high as the highest in the row.
- **A card**: `--surface`, a 1px `--border-input` border, `--radius-lg`, 16px of padding, `--surface-hover` under the
  pointer. Its radio or checkbox comes 12px before the label, semibold, with an optional 20px icon in `--icon` at the
  right, and a hint (Field) under the label, in the control's description. The whole card is the click target.
- **Checked**: `--accent-subtle` with an `--accent` border, the radio or check showing it too. The focus ring goes round
  the card. In forced colors the border is the theme's highlight.
- **Disabled**: `--neutral-subtle`, the label in `--text-disabled`; the hint says why.
- They sit in a fieldset whose legend names the choice, and the radio group's rules hold.

#### Swap

An on-or-off state shown by which of two icons a button holds, such as a star that is filled once something is
starred: an icon-only button (Buttons), ghost, whose name stays the same ("Star Data at rest") and which says its
state in `aria-pressed`.
- **Off**: the first icon, in `--icon`. **On**: the second, differing in shape and not only color, such as the star
  filled, in `--warning`.
- **Words** (optional) in place of the icons, on a secondary or ghost button, such as "Follow" and "Unfollow": they say
  what a press does, so the button's name changes with them and it says nothing in `aria-pressed`, which would say the
  state a second time and the other way round. The button is as wide as the longer words, so that nothing beside it
  moves, and the words change at once.
- **Changing**: the icon leaving turns a quarter turn and shrinks to half as it fades, and the one arriving turns in
  from a quarter turn back, both in 0.15s; with reduced motion they change at once.
- **Saved by the server**: pressing it sends the new state, and the button changes when the server answers with the
  state it kept, so it never shows one that was not saved.
- Use it for a state of one thing that the user turns on and off often, beside that thing; a setting in a form is a
  switch.

#### Theme controller

Which mode every page is drawn in, the operating system's, light or dark, chosen once in the header and kept.
- **The control**: a group named "Theme" of three icon-only buttons, `monitor`, `sun` and `moon`, named "System
  theme", "Light theme" and "Dark theme", each name its tooltip too. Each says in `aria-pressed` whether it is the
  choice, and one always is.
- **The track**: as a segmented control's, `--neutral-subtle`, `--radius-sm`, 2px of padding and 2px between buttons.
  A button is 28px square, rounded 3px, its 18px icon in `--text-muted`, and `--text` under the pointer. **Pressed**:
  a `--surface` face, the icon in `--text`, and `--shadow-card`; in forced colors, the theme's highlight.
- **Kept by the server**: pressing a button sends the choice, the server keeps it, and every page after is drawn
  with `data-theme` on its root from the start, so that no page shows the other mode first; for System it pins none.
  The page changes mode when the server answers, as a swap does, and without script the press loads the page again.
- **Narrow**: below `md` the product's name leaves the header, the logo staying as the link home, so that the
  control fits beside the avatar at 320px.
- **As a menu**, where a narrow header has no room for the track: one icon-only button with the icon of the choice,
  named "Theme: Dark" with that name as its tooltip, which opens a menu (Menu) of three choices, "System", "Light" and
  "Dark", each with its icon after its radio button. The menu stays open as the page changes mode behind it. A header
  shows the track or the menu, never both at one width.
- Use it once, in the header. A setting of one record, or one page, is a switch.

#### Rating

A score from one to five, such as how useful something was: a fieldset whose legend asks the question, and a row of
five 24px `star` icons, 4px apart, each the label of a radio button out of sight.
- **Chosen**: the chosen star and every star before it are filled, in `--warning` with its stroke; the stars after it
  are outlines in `--icon`. With none chosen, every star is an outline.
- **Keyboard**: the radios are one group, so Tab reaches the row once and the arrow keys move along it; the focus ring
  goes round the star whose radio has the focus. Each radio is named by its score in words ("4 out of 5").
- **Applies as it changes**, with an Apply button shown only when the page's script cannot apply it (Conventions).
  The answer keeps the stars as chosen and says what was recorded in a polite live region.
- **Shown, not asked**: a score that cannot be changed is the same row of stars in a 20px span with the image role,
  named by the score ("Rated 4 out of 5"), its stars hidden from assistive technology.
- **Half stars**, only in a score shown, which may be an average: the score is rounded to the nearest half, and a half
  star is an outline whose left half is filled. Its name gives the score itself ("Rated 4.4 out of 5"). A score the user
  gives is always whole.
- **Score and count** (optional), beside the stars shown, 8px apart: the score in semibold `--text-sm` figures, hidden
  from assistive technology, which has it from the stars, and how many gave one in `--text-sm` `--text-muted` ("18
  ratings").
- **Clear** (optional), where a rating may be taken back: a small ghost button named "Clear rating", 8px after the
  stars, there only once a star is chosen. It empties the stars, says so in the live region and leaves the keyboard on
  the first star.
- In forced colors the stars keep their shapes, filled and outlined, so the score stays without the color.

#### Range slider

A number chosen by moving along a scale, such as the upper limit of a filter: the browser's own slider, in
`--accent-fill` as its accent color, the full width of its field and 20px high, so that it looks like the platform's
and forced colors draw it.
- **Label row**: the label at the left and, at the right, the value chosen, semibold in figures of equal width, kept in
  step as the thumb moves. Without script it shows the value the page was drawn with.
- **Scale**: the lowest and highest values under the slider's ends, in `--text-xs` `--text-muted`.
- **Marked steps** (optional), in place of the scale, for a slider with few values, about seven at most: under each
  place the thumb can stop, a 4px line in `--border-input` and its value, both centered on the thumb. The slider stops
  nowhere else.
- **From and to** (optional): two thumbs on one track, for a range such as teams of 3 to 12 people. The track is 4px
  high in `--border-input`, `--accent-fill` between the thumbs, each a 16px `--accent-fill` circle with its own focus
  ring. Each is a slider with a name of its own ("Smallest team", "Largest team") in a group the label names, and the
  label row gives both values. One thumb stops at the other and never passes it; where both stand at one end, the one
  that can move is on top. In forced colors the thumbs and the part between them are `Highlight`.
- **Keyboard**: the browser's own, the arrow keys moving a step; the focus ring goes round the slider.
- **Applies as it changes**, a moment after the thumb stops, with an Apply button shown only when the page's script
  cannot apply it (Conventions). What it changes says how much it now shows in a polite live region; the slider
  itself tells assistive technology its value.
- For an exact number, use a field. For a choice among a few named values, use a segmented control or a select.

#### Number field

A small number the user nudges up or down, such as how many seats to book: an input group (Input group) of a minus
button, the number and a plus button.
- **The number** is the browser's own number input, with its least, its most and its step, its figures centered and of
  equal width. The group is as wide as its field, or 192px where the field is wide, and never wraps.
- **Buttons**: secondary, holding the `minus` and `plus` icons, each named by what it does, such as "One seat fewer".
  A press moves the number one step and counts as a change the user made. At the least or the most, the button that
  would pass it says `aria-disabled="true"` and looks disabled, but keeps the keyboard.
- **Keyboard**: Tab reaches the number alone, since its arrow keys do what the buttons do.
- **Without script** the buttons are not shown, and the browser's own arrows are; with it they are not.
- **Out of range**: a number typed outside the limits is kept as typed and is invalid, and the message says the limits.
  It is never changed to the nearest one without a word.
- Use it where a step or two is the usual change. A price, a year or a telephone number is a plain field, and a number
  that need not be exact is a range slider.

#### OTP

A one-time code the user was sent, such as six digits that prove an email address is theirs: one text input drawn as
a row of boxes, a digit to each, in a field (Field) with its label and a hint that says how many digits it takes.
- **One control**: a single input, never one per digit, so that pasting the code, the browser filling it in from a
  message (`autocomplete="one-time-code"`), and a screen reader all meet one field. It asks for the number keyboard
  and takes as many characters as the code has.
- **Boxes**: one per digit, 48px high and each as wide as two digits, half a digit apart, `--surface` with a 1px
  `--border-input` border at `--radius-sm`; the row is as wide as its boxes, not the field's full width. The digits
  are `--font-mono` `--text-2xl` in `--text`, one centered in each box as it is typed. The boxes are decoration;
  their borders keep them in forced colors.
- **Letters** (optional), for a code that has them: the field asks for the ordinary keyboard, shows what is typed in
  capitals, and takes either case. The hint says that the code has letters and digits.
- **A gap in the middle** (optional), for a code sent in two halves, such as "246 810": the boxes of each half stand
  edge to edge, sharing a border, with rounded corners at the half's ends alone, and the halves stand three quarters of
  a digit apart. It is still one input, which holds no space, and a paste with one in it is taken without it.
- **Focus**: every box takes an `--accent` border, and the focus ring goes round the row. **Invalid**: every box
  takes a `--danger` border, and the ring turns `--danger`.
- **Sends itself** once the last digit is in, where the page's script can, with a primary Verify button for when it
  cannot or the user would rather press it. A code refused empties the field, keeps the keyboard there, and says why
  under it; the server decides, and limits how many tries a code gets.
- Use it only for a code the user was sent. A number the user knows, such as an order number, is a field.

#### Password field

A password, typed out of sight, in an input group (Input group) with a button that shows it.
- **Show**: a secondary button holding the `eye` icon, or `eye-off` while the password shows. It is named "Show
  password" either way and says in `aria-pressed` whether it is on. The keyboard stays on it. The password is hidden
  again as the form is sent, and the button is not on the page without script.
- **The browser is told which password it is**, the current one or a new one (`autocomplete`), so that a password
  manager can fill it in or offer one. Pasting is never refused.
- **Strength**, for a new password only, 8px under the input: three bars, 4px high at `--radius-full`, 4px apart and
  sharing the width, on `--neutral-line`, then the strength in a word. Weak fills one bar in `--danger`, fair two in
  `--warning` and strong three in `--success`. The bars are one meter, named "Strength", whose value is the word; in
  forced colors each has a border and a filled one is `Highlight`.
- **Rules**: under the strength, a list with a line for each: a 16px `check` in `--success` where it is met, or an `x`
  in `--icon` where it is not yet, and for a screen reader "Met" or "Not met" before the words. A rule not met yet is no
  error: the field turns invalid only when the form is refused.
- **What makes one strong** is its length and how hard it is to guess, never a set mix of capitals, figures and signs.
  The server decides, and says so as the user types, in a polite live region that reads the word alone. The password
  travels in a request's body, never in an address, and is written nowhere on the way.
- A form asks for a new password once: with Show, typing it twice proves nothing more.

#### File input

A file, or several, chosen from the user's device: the browser's own file input, drawn as the text inputs are (Form
controls), in a field (Field) with its label and a hint that says which kinds of file it takes and how large.
- **Button**: the browser's own, at the control's left edge and as high as the control inside its border: `--surface`
  with its label semibold in `--text`, 12px of padding at each side and a 1px `--border-input` line at its right;
  `--surface-hover` under the pointer. The browser writes its label, in the user's language.
- **Name**: the chosen file's name, or that none is chosen, 12px after the button and 12px from the right edge, in
  `--text`. The browser writes this too, shortens a name too long for the field, and says how many files when there
  are several.
- The whole control opens the browser's file picker, and a file can be dropped on it.
- **Disabled**: as any control, and its button `--neutral-subtle` with `--text-disabled` text, unchanged under the
  pointer. **Invalid**: the control's `--danger` border; the button's line stays as it is.
- **Accessibility**: named by its label and described by its hint, so the limits are heard before a file is chosen.
  The picker offers only the kinds it takes, which is a convenience: the server decides, and a refusal says in the
  field's message which kind or size would be taken.
- **A form that comes back** never makes the user choose a good file twice where it can keep it; where it cannot, the
  field says to choose the file again. While a file is sent, a progress bar in the form says how much has gone.
- Use it for a file the server keeps or reads. For a choice among pictures the application already has, use choices.

#### Drop zone

Several files dropped or chosen together, and listed before they are sent: a file input (File input) drawn as a large
area, in a field (Field) with its label.
- **The area**: the field's full width, `--surface`, a 1px `--border-input` border, `--radius-lg`, 24px of padding, and
  in its middle an `upload` icon in `--icon`, "Choose files or drop them here", its first two words semibold in `--accent`,
  and the hint that says which kinds it takes, how large and how many. The whole area is the browser's own file input,
  out of sight: a click or the keyboard opens the picker, and it takes a drop.
- **Under the pointer** it is `--surface-hover`. **While files are dragged over it**: `--accent-subtle` with an
  `--accent` border. **Focus**: the ring goes round the area. **Invalid**: a `--danger` border, and the message under it. No state
  has a dashed border.
- **The files**: under the area, how many there are and their size in all, in a polite live region, then a list (List)
  with a row for each: a 40px picture of it at `--radius-sm`, or the `file` icon where there is none; its name and,
  under it, its size; and a ghost icon-only Remove with the `x` icon, named by its file. Files chosen later join the
  list, and the same file twice is one.
- **Remove** takes the file out before it is sent. The keyboard goes to the next file's Remove, then to the one before,
  and to the area when none is left.
- **Refused**: the message names the files that are wrong and says what would be taken; the files stay listed, so the
  user removes those and sends the rest.
- **Without script** the browser's own file input shows in the area, drawn as a file input, and names the files itself.
- For one file, use a file input.

#### Calendar

A day chosen from a month laid out in weeks, such as the date of a call back: a month's name between Previous month
and Next month, over a table of its days.
- **Head**: the month and year, `--text-base` semibold, centered and wrapping where it must, between two icon-only
  ghost buttons (Buttons), `chevron-left` named "Previous month" and `chevron-right` named "Next month", each a link
  to that month. A month the user cannot go to has no link: its button is disabled and says `aria-disabled="true"`.
- **Days**: a table named by the month's name, a week to a row, starting on the day the user's culture starts its
  week. Its column headers are the days' short names in `--text-xs` semibold `--text-muted`, each carrying the full
  name for a screen reader. Each column is 36px wide, 252px in all, and the columns share a narrower space equally.
  A cell holds its day, a square 2px inside it, 32px at most, `--radius-sm`, its number centered in figures of equal
  width; a cell before the first of the month or after its last is empty.
- **A day** the user can choose is a link to the month with that day chosen, in `--text`, `--surface-hover` under the
  pointer. Its name is the whole date in words, such as "Tuesday 15 December 2026", the number being hidden from a
  screen reader, which would read it alone.
- **Today**: a 1px `--accent` border, and its name ends ", today".
- **Chosen**: an `--accent-fill` face with `--on-accent` text, `--accent-fill-hover` under the pointer, and it says
  `aria-current="date"`; in forced colors, the theme's highlight.
- **Between**, in a range of days: the first and the last are chosen, their names ending ", first day" and ", last day",
  and each day between them has an `--accent-subtle` face, its name ending ", chosen"; in forced colors, a 1px border in
  the theme's highlight.
- **Unavailable**, such as a day already past: its number in `--text-disabled`, not a link; in forced colors,
  `GrayText`.
- **Keyboard**: without script, Tab visits every day. Where the page's script can, Tab reaches the table once, on the
  chosen day, else today, else the first day that can be chosen, and the arrow keys move a day or a week, staying
  put where that day cannot be chosen.
- **Kept by the address**: the month shown and the day chosen are in the address, so that Back steps through them.
  The page says the day chosen in words beside the calendar, such as the form's value it fills.
- At 320px, in a card beside the rail, the columns are about 30px each, so the calendar never scrolls sideways. Use
  it to choose a day near now; a date the user knows, such as a birthday, is a field.

#### Date field

A day in a form, typed or chosen from a calendar: an input group (Input group) of the browser's own date input and a
button that opens a calendar (Calendar).
- **The input** is written in the user's own order of day, month and year, which the browser knows. Its own calendar
  button is not shown, since the group has one, so that the calendar is the same in every browser and knows which days
  can be chosen.
- **The button**: secondary, holding the `calendar` icon, named "Open the calendar". It says whether the calendar is
  open.
- **The calendar** opens over the page, 4px below the button with their right edges aligned, or above it when there is
  no room: `--surface`, a 1px `--border`, `--radius-lg`, `--shadow-popup`, 12px of padding. It shows the month of the
  day in the input, or this month. Tab goes from the button into it; Escape or a click outside closes it.
- **A day chosen** fills the input and closes the calendar, and the keyboard goes back to the button. Changing the month
  leaves it open, the keyboard on the button pressed and the month's name read out; at the first or the last month that
  button is disabled in place (`aria-disabled="true"`) rather than removed.
- **A range**: a fieldset whose legend names it, with two inputs, each with its own name, and "to" between them, sharing
  one calendar. The first day chosen fills the first input and leaves the calendar open; the second fills the other and
  closes it. A day before the first starts the range again, as does any day once both are chosen.
- **Typed days** are checked like any field's: a day that cannot be chosen, or a last day before the first, is invalid
  and says why.
- A date long past or far off, such as a birthday, is a plain date input with no calendar.

#### Rows

Images: [light](references/images/inputs/rows-light.png), [dark](references/images/inputs/rows-dark.png).

Several values of one kind that the user writes, such as telephone numbers: a fieldset whose legend names them, a list
with a row for each value, 8px apart, then an Add button 4px below the list, at its own width.
- **A row**: its control, filling the row, and its Remove button, 8px apart. Remove is ghost and icon-only with the
  `x` icon, and says which it removes ("Remove phone number 2"); the control's accessible name counts it ("Phone
  number 2"). Every row's control has the same name, so the rows are sent as one list.
- **Add** is ghost with the `plus` icon and names what it adds ("Add a phone number"). It goes once the field holds
  the most it may; Remove shows only when there is more than one row.
- **Invalid**: the message belongs to the whole field, after the list, named in the fieldset's description; each row
  whose value is wrong is invalid and names the message too.
- Use it for values the user types, any number of them up to a limit. For values chosen from a short fixed list, use
  choices.

#### Relation field

Images: [light](references/images/inputs/relation-field-light.png),
[dark](references/images/inputs/relation-field-dark.png); picker
[light](references/images/inputs/relation-picker-open-light.png),
[dark](references/images/inputs/relation-picker-open-dark.png).

Another record as a value, in a fieldset with its legend.
- **The box** looks like a control: at least `--control-height` high, a 1px `--border-input` border, `--radius-sm`,
  `--surface`, 12px of padding at the left. It holds the chosen record as a related-record link, with its id sent as
  the field's value, and at the right end, 8px from the link, a secondary Change button joined to the box: no border
  of its own but a `--border-input` line at its left, square on the left and rounded on the right, filling the box's
  height inside its border. With nothing chosen it holds "Not set" in `--text-muted` and a Choose button.
- **The picker**, which Change and Choose open, is a dialog built from the list components: a filter box and a grid
  whose selection column holds radios. It lists only the records that can be chosen, and every column but the radios'
  sorts. A sort or a filter keeps the record chosen, even while it is not listed.

#### Combo box

A text input that suggests matches as the user types, for one value from a list too long for a select, such as a venue
or a customer.
- **The input** is a form's own text input (Form controls), with a `chevron-down` button inside its right end, 24px
  and ghost, which shows every suggestion. The button is out of the Tab order, since the arrow keys do what it does.
- **The suggestions** open 4px under the input at its width: `--surface`, a 1px `--border`, `--radius-lg` and
  `--shadow-popup`, 4px of padding, scrolling past 280px high. At most eight show; a line in `--text-xs` and
  `--text-muted` under them says how many more match.
- **A suggestion**: at least `--control-height` high, 8px of padding at each side, `--radius-sm`, its name in `--text`
  with an optional second line in `--text-xs` and `--text-muted`, and an optional picture or icon before both. The one
  the arrow keys are on, or the pointer is over, is `--surface-hover`; in forced colors the arrow keys' is outlined in
  the theme's highlight. The one already chosen has a `check` at its right.
- **No match** says so in the suggestions' place, naming what was typed.
- **Keyboard**: the focus stays in the input. Down and Up open the suggestions and move through them, round from the
  last to the first; Enter chooses; Escape closes them and keeps the text. Nothing is chosen by typing or by leaving.
- **Accessibility**: the input has the combobox role, says whether its suggestions are open and names the one the
  arrow keys are on; the suggestions are a listbox named as the field is. How many match is read politely as it
  changes.
- **Sent as text**: what is typed is what counts. Text that names one record chooses it; text that names none, or
  several, is invalid (Field), and the message is followed by the matches as small secondary buttons, one of which
  chooses. So the field works without script, where it is a text input and those buttons.
- For fewer than about ten answers use a select or a radio group. For a record that takes several facts to recognize,
  use a relation field, whose picker is a grid.

#### Multi-select

Several values from a long list, each a tag that can be taken away: a combo box (Combo box) that keeps what it chose.
- **The box** looks like a text input that grows: at least `--control-height` high, a 1px `--border-input` border,
  `--radius-sm`, `--surface`, 4px of padding. It holds the tags, 4px apart and wrapping, then the input, with no
  border of its own, in the room left and never narrower than 128px. The focus shows on the box, as on any form
  control, and an invalid one has the invalid border.
- **A tag** is a neutral chip with no dot (Chip), with an optional small picture and its Remove, named for what it
  removes.
- **Choosing** a suggestion adds its tag and empties the input, which keeps the keyboard, and the suggestions leave
  out what is chosen. Remove gives the keyboard to the next tag's Remove, else the one before, else the input.
- **A line under the box** says what the last press did and how many are chosen, read politely.
- **Without script** an Add button after the box adds what is typed.
- For a short fixed list use choices.

#### Filter box

Images: [light](references/images/inputs/filter-box-light.png), [dark](references/images/inputs/filter-box-dark.png).

A search form that narrows a list as you type: a form with the search role, holding a search input with an accessible
name, and the 18px `filter` icon inside the input, 10px from its left, in `--text-muted`, with 36px of padding at the
input's left to clear it. It grows from 240px and stops at 360px, Apply included. Its placeholder reads "Filter …",
never "Search …", and its icon is `filter`, not `search`. It sends on Enter, and has an Apply button 8px after the
input for when it cannot apply as you type (Conventions). When the list's empty state clears the filter (Empty
state), the keyboard comes to the box, empty again: the action that was pressed goes with the empty state, and the
box is where the user goes on from.

#### Form action bar

Images: [light](references/images/inputs/form-action-bar-light.png),
[dark](references/images/inputs/form-action-bar-dark.png).

The last thing in a form, 16px below the fields, sticking 16px above the bottom of the window while a long form
scrolls: `--surface`, a 1px `--border`, `--radius-lg`, `--shadow-popup`, 12px by 16px of padding, buttons 8px apart
and wrapping. Actions on the whole record sit at the left as ghost buttons; Cancel and the one primary action sit at
the right end.
- **Below `md`** the bar does not stick and stays after the fields: there a bar with actions at its left wraps, to
  three rows in a window 320px wide, and stuck it would take a quarter of the window.
- When the keyboard moves to a control of the form, the window brings it into view clear of the stuck bar and of
  the header, room for one row of the bar below it and for its label above it; the bar's own buttons move
  nothing, since the bar stays where it is while the form scrolls.
- A toast rises above the bar rather than cover it (Toast).

#### Floating action button

The one action a page is most about, kept in reach wherever the page has scrolled, such as adding to the record
shown: a round button fixed at the window's bottom right that opens a short column of actions above it, a speed
dial.
- **The button**: 56px across, `--radius-full`, `--accent-fill` with a 24px `plus` icon in `--on-accent`,
  `--accent-fill-hover` under the pointer, and `--shadow-popup`; 24px from the window's bottom and right edges, 16px
  in a window narrower than 640px, above the page's content. It is named by what it offers, such as "New", and says
  whether the dial is open. In forced colors it is `ButtonText` behind `ButtonFace`, with a 2px border.
- **Open**: its `plus` turns 45° into a cross in 0.15s, at once when the user asks for reduced motion.
- **The dial**: 8px above the button, the actions' right edges in line with the button's, in a column 8px apart,
  the action nearest the button last. Each is a secondary button (Buttons) at `--radius-full` with `--shadow-popup`,
  its icon then its label. If the dial cannot be placed by its button, it shows in the middle of the window.
- **Closing**: Escape, a click outside the dial, or an action; after an action the dial is closed and the keyboard is
  back on the button, as it is after Escape.
- **Room**: the page ends with 80px of space, so that the button never covers its last line, and a toast rises
  above the button rather than cover it (Toast).
- **Accessibility**: the button comes after the page's content in the reading order, and the dial straight after it,
  so that Tab goes from the button into the actions. Each action is named by its label alone.
- Use it for at most one action a page, three to five in its dial, and never on a page whose header or form action
  bar already holds that action: two ways to the same thing in one view only make the user wonder which is right.

### Feedback

An action that can be undone runs at once and says so in a toast with Undo. Only an action that cannot be undone asks
first, in a confirm dialog. A state that lasts is an alert on the page.

#### Dialog

Images: closed [light](references/images/feedback/dialog-light.png), [dark](references/images/feedback/dialog-dark.png);
open [light](references/images/feedback/dialog-open-light.png), [dark](references/images/feedback/dialog-open-dark.png).

A modal dialog, 576px wide (`xl`, Tailwind's container size) and never nearer than 16px to the window's sides, at
most the window's height less 64px: `--surface`, a 1px `--border`, `--radius-lg` and `--shadow-popup`, over a
`--scrim`.
- **Header**: the title, an h2 at `--text-base`, and a close button (ghost, icon-only, `x`) at the right; 12px by
  16px of padding and a bottom `--border`.
- **Body**: 16px of padding; it scrolls on its own.
- **Footer**: the buttons, at the right, 8px apart and wrapping, ending with the one primary action; 12px by 16px of
  padding and a top `--border`.
- **Behavior**: it is named by its title. Focus moves into it as it opens and returns to what opened it as it closes;
  Escape closes it, and the page behind cannot be used.
- **Sizes**: small 384px, for one short field; medium 576px, the default; large 768px (`3xl`), for a list to choose
  from; extra large 1024px, for two things side by side. In a window narrower than `md` the large two fill it, edge to
  edge, with no border and square corners.
- **Stays until answered**: Escape does not close one that needs an answer, and it has no close button. Only when
  there is no safe way out to offer, since Escape is how most people leave a dialog.
- Use it for a short task that must finish before the page goes on, such as a short form or a picker.

#### Confirm dialog

Images: open [light](references/images/feedback/confirm-dialog-open-light.png),
[dark](references/images/feedback/confirm-dialog-open-dark.png); several records
[light](references/images/feedback/confirm-dialog-many-open-light.png),
[dark](references/images/feedback/confirm-dialog-many-open-dark.png); not allowed
[light](references/images/feedback/confirm-dialog-not-allowed-open-light.png),
[dark](references/images/feedback/confirm-dialog-not-allowed-open-dark.png); discarding changes
[light](references/images/feedback/confirm-dialog-discard-open-light.png),
[dark](references/images/feedback/confirm-dialog-discard-open-dark.png); over the page
[light](references/images/feedback/confirm-dialog-over-page-light.png),
[dark](references/images/feedback/confirm-dialog-over-page-dark.png).

Only for an action that cannot be undone: a dialog 420px wide, described by its message.
- **Title**: asks the question and names the record ("Delete Pat Example permanently?").
- **Body**: a 40px circle in the dialog's tone (`--danger-subtle` with a 20px `--danger` icon by default; warning or
  info), aligned to the top of the message beside it, 12px apart; the message's parts 8px apart, and any list
  indented 20px.
- **Footer**: the safe choice first, taking focus as the dialog opens, and the destructive danger button last.
- **Not allowed**: when the action cannot be done at all, the dialog says why and what to do instead, with a warning
  icon, a single primary OK button, and no way to force it.

#### Preview dialog

Images: [light](references/images/feedback/preview-dialog-open-light.png),
[dark](references/images/feedback/preview-dialog-open-dark.png).

Shows the result of a change before it is made: a dialog whose body, its parts 12px apart, says what will happen,
warns in a warning alert about anything that cannot be carried out, and shows the diff from now to the result. What
it previews can be undone, so its button is primary, not danger.

#### Skeleton

Gray shapes where content will be while the server draws it, so the page keeps its layout and shows what is coming:
rows where a list's rows will be, lines where its words will be.
- **Shapes**: `--neutral-subtle`, fading to half strength and back every 2s; in forced colors, `GrayText`. A **line**
  of text is 12px high, centered on the 20px line it stands for, at `--radius-sm`, and the last line of a paragraph
  is shorter; a **circle** is `--radius-full`, the size of the icon or picture it stands for; a **block** is
  `--radius-sm`, the size of the image or chart it stands for.
- **Layout**: the shapes sit in the same rows, padding and widths as the content that replaces them, so that nothing
  moves when it arrives.
- **Ready-made layouts** for the three that come up most, each drawn with the component it stands for, so that its rows,
  lines and padding are that component's own:
  - **List**: three rows unless the page expects another number, each a 20px circle and two lines, 160px and 128px.
  - **Card**: a header with a 160px line, and a body of three lines, the last three fifths as wide; optionally a
    picture's block across the top.
  - **Grid**: a header row and three rows, a 96px line in the header's cells and an 80px one in the others, the first
    column's 128px. The rows keep their full strength, though a busy grid's fade to half.
- **Busy**: the element that holds them says `aria-busy="true"` and names what is loading out of sight; the shapes are
  hidden from assistive technology.
- **Without script** nothing will replace the shapes, so the element also holds a link that loads the page with the
  content drawn, shown only when the page's script cannot fetch it (Conventions).
- When the user asks for reduced motion, the fade slows to 4s rather than stopping, as other busy indicators do.

#### Spinner

A ring that turns while something small is waited for, outside a button: an answer that takes a second or two and lands
in a line or a corner of a card.
- **Ring**: 16px, a 2px ring of `--border` with an `--accent` arc, 8px before its words. **Small** is 12px, in small
  type; **large** is 32px with a 3px ring, alone in the middle of an empty space.
- **Words beside it** say what is waited for, "Checking…", and a screen reader skips the ring. A ring alone takes a name
  and the image role.
- The place the answer will land says `aria-busy="true"` while it waits, and is a live region, so the answer is read when
  it comes.
- It turns once a second, and once every two when the user asks for reduced motion. In forced colors it is a `GrayText`
  ring with a `Highlight` arc.
- A button that sent the request shows its own (Buttons); a card or a list that is waiting runs the busy bar; content
  still loading for the first time shows a skeleton; a task whose progress is known shows the progress bar.

#### Busy bar

Images: [light](references/images/feedback/busy-bar-light.png), [dark](references/images/feedback/busy-bar-dark.png).

A 2px line along the bottom edge of a card's toolbar, over its border, that runs while a request from the card is
running: a segment 30% of the card's width in `--accent` crosses from left to right every 1.1s, and nothing shows when
idle. The card says `aria-busy="true"` while it runs, the grid's rows fade to half strength, and the toolbar stays
usable. A button that sent a request shows its own spinner instead.

#### Progress bar

Images: [light](references/images/feedback/progress-bar-light.png),
[dark](references/images/feedback/progress-bar-dark.png).

How far a task with a known end has got, such as a file being sent or a job's steps: a track 8px high at
`--radius-full`, as wide as the field it sits in, in `--neutral-line`, with the part done in `--accent` from its left,
rounded at its end too.
- **As a field**: its label sits 4px above it, as a field's does, and says what is under way and how far it has got,
  in words or figures ("Sending the file: 42%", "Working: 3 of 10 steps done"), so the bar is never the only way to
  tell.
- **It moves only as the task does**, with no motion of its own. Before anything is done it is the empty track; once
  the task ends, what the task answers takes its place.
- **Accessibility**: it has the progressbar role, named by its label, with its value and its maximum, so a screen
  reader reads how far it has got when asked. It is not a live region, which would speak at every step; what ends the
  task says so, in a toast. In forced colors the track keeps a border and the part done a fill (Forced colors).
- **Tones**: the part done is `--accent` while the task moves, `--success` once it is finished and its bar stays on the
  page, `--warning` while it is held up, and `--danger` once it has stopped short. The label says so in words
  ("Building the report: stopped at 3 of 10 steps"). In forced colors every tone is the same.
- Use it only when how far the task has got is known. A request whose end cannot be measured shows the busy bar, or
  its button's spinner.

#### Radial progress

How far something with a known end has got, as a ring around its figure, where a square fits better than a line,
such as above a checklist it measures: "40%" inside a ring that is two fifths full.
- **Ring**: a circle 80px across, its track a tenth of that (8px) in `--neutral-line`, with the part done in
  `--accent` from the top, clockwise, its ends rounded. At 0 nothing of the part done shows.
- **Figure**: the percentage, centered in the ring, `--text-base` semibold in figures of equal width.
- **Small**: 48px across, its track a tenth of that too, its figure `--text-xs`, which leaves room for "100%".
- **Large**: 128px across, its track a tenth of that too, its figure `--text-2xl`, for the one figure a card is about.
- **Tones**, as the progress bar's: the part done is `--accent` while what it measures moves, `--success` once it is
  finished, `--warning` while it is held up or nearly full, and `--danger` once it has stopped short or has no room
  left. The figure keeps the color of the text, and the words beside the ring say what the tone means. In forced colors
  every tone is the same.
- **It moves only as what it measures does**, with no motion of its own, as the progress bar does.
- **Accessibility**: it has the progressbar role from 0 to 100, with its value, named by the label beside it, and
  says in words what the figure stands for ("2 of 5 tasks done"). It is not a live region. In forced colors the track
  is `GrayText` and the part done `Highlight` (Forced colors).
- A task the user is waiting on, such as a file being sent, shows the progress bar in its field instead.

#### Bulk bar

Images: [light](references/images/feedback/bulk-bar-light.png), [dark](references/images/feedback/bulk-bar-dark.png).

What can be done to the rows checked in a grid's selection column: a labelled region after the grid, in its card,
centered and as wide as its content (at most the card's width less 32px), 12px from what is above and below, sticking
16px above the bottom of the window. `--surface`, a 1px `--border`, `--radius-lg`, `--shadow-popup`, 8px of padding
(16px at the left), its parts 8px apart and wrapping.
- It appears with the first checked row and leads with the count, semibold, in figures of equal width ("2 selected").
- Then Clear, which unchecks every row, and the actions, each sending the checked rows; one that cannot be undone is
  danger and comes last.

#### Alert

Images: [light](references/images/feedback/alert-light.png), [dark](references/images/feedback/alert-dark.png).

A banner between the page header and the content about a state that lasts, 16px above the content: a 1px border,
`--radius-lg`, 12px by 16px of padding, its parts 12px apart and wrapping.
- **Icon** (optional): 20px, first, 1px lower than the text's top. Without one the content starts at the padding.
- **Content**: taking the room (at least 280px before the buttons wrap below it, and always beside the icon), its title
  and text 2px apart, and any list bulleted, indented 20px.
- **Actions** (optional): at most one or two secondary buttons, 8px apart.
- **Dismiss** (optional), for a state the user may put away, such as an announcement: a ghost, icon-only `x` button in
  the top right corner, 6px from both edges, in the color of the alert's text, washed with that color at 12% under
  the pointer. The content keeps clear of it. The server keeps that the alert was put away, so it does not come back
  with the next page, and the keyboard goes to what takes the alert's place. An alert about a state the user must
  deal with has none.
- **Tones** `info`, `success`, `warning` and `danger`; neutral is the default.
- **Designs**:
  - **Soft**, the default: the tone's subtle fill, a border in the tone's line, and the icon in the tone's text color.
    The text keeps `--text`.
  - **Outline**, quieter, for an alert inside a card or beside others: no fill, a border and an icon in the tone's text
    color. The text keeps `--text`.
  - **Solid**, louder, for the one state a page must not let the user miss: the tone's strong fill and a border of the
    same color, its text, icon, links and focus rings in the fill's text color (`--on-accent`, or `--on-warning`). One
    solid alert to a page.
- In forced colors every design keeps its border, and the text says what the fill did.
- A failure that needs attention now has the alert role; the rest have the status role.

#### Toast

Images: [light](references/images/feedback/toast-light.png), [dark](references/images/feedback/toast-dark.png).

A short message about an action that just ran.
- **Where**: toasts appear in one polite live region with the status role, which sits empty in every page until a
  toast arrives. It is fixed 24px above the bottom of the window, centered, never nearer than 16px to the
  window's sides, and stacks its toasts 8px apart. It lets clicks through around its toasts.
- **Clear of the bars**: toasts never cover a bar of actions at the bottom of the window, the form action bar, the bulk
  bar, a side panel's footer or a floating action button, nor with it the button just pressed. While they would, the region rises to sit 8px
  above the bar, and it comes back down once the bar has moved out of its way.
- **A toast**: at least 44px high, `--inverse` with `--on-inverse` text, `--radius-lg`, `--shadow-popup`,
  8px of padding (16px at the left), its parts 12px apart. The message takes the room. Undo, when the action can be
  undone, is a ghost button in `--accent-on-inverse`, washed with `--on-inverse` at 12% under the pointer; like every
  action it works without script (Conventions). In its place, a link in the same look leads to what the action made, when
  the page may not show it, such as "Show it" for a record the filters leave out. Dismiss is ghost and icon-only with the `x` icon in `--on-inverse`,
  washed the same way under the pointer, and needs script (Conventions).
- **Tones**: most toasts have none, since the message says enough. One has a 20px icon before its message, when the
  result is not the one a glance would expect: `check-circle` in `--success-on-inverse` for something waited for that
  has finished, `alert` in `--warning-on-inverse` for something only partly done, something done that deserves a second look, such as
  an appointment at the time of another, or a time that ran out, and `x-circle` in
  `--danger-on-inverse` for something that failed or was refused. The surface stays the same, and the message says it all
  without the icon.
- **Motion**: it rises 8px as it fades in, and fades away by itself after 8 seconds, waiting while the pointer or
  the keyboard is on it.

#### Tooltip

A short label for a control, most often the name of an icon-only button, shown while the pointer or the keyboard is
on it.
- **The tooltip**: `--inverse` with `--on-inverse` text in `--text-xs`, 4px by 8px of padding, `--radius-sm`,
  `--shadow-popup`, as wide as its text up to 240px. It sits 6px above its control, centered, or below, left or
  right of it where there is no room above.
- **Shows** while the pointer is over the control or the tooltip itself, so that the pointer can move onto it, and
  while the control has the keyboard's focus; it goes when both have left. **Escape** hides it without moving the
  keyboard, until the pointer or the keyboard leaves the control and comes back.
- **Accessibility**: it has the tooltip role and an id. The control names it in `aria-labelledby` when it is the
  control's only name, as an icon-only button's, and in `aria-describedby` when it adds to a name the control shows.
  It holds text only, never a link or a button, since nothing in it can be reached.
- In forced colors it keeps a 1px border, since its fill is taken away.
- Nothing hovers on a touch screen, so a tooltip rarely shows there; what it says is still the control's name or
  description to assistive technology. For more than a short phrase, use a popover.
