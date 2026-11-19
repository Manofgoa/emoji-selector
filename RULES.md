# Agent Rules — Emoji Selector

Rules every change to this app follows. Vocabulary: see [GLOSSARY.md](GLOSSARY.md).

## Command-Line Arguments

What the exe accepts, parsed in `Program.Main`:

| Argument | Does |
|---|---|
| `--title <text>` (`MainForm.TitleArgument`) | The **second title**: the window reads `Emoji Selector — <text>` |
| `--background` (`MainForm.BackgroundArgument`) | Starts **hidden** in the notification area, the window shown by Win+; or the tray icon (see *Start with Windows*) |
| Anything else | Ignored |

- `--title` takes the **next argument** as its value, unless that one is an option itself; a value
  missing or blank is ignored (the plain title), it is trimmed, and given twice the last one wins.
- The second title is the window's `Text`, shown in the **tray icon's tooltip** — the window has no
  title bar, no taskbar button, no Alt+Tab entry (see *Frame*) — and read by scripts as the process's
  `MainWindowTitle`. It is **not persisted**.
- It exists for the agents: every launch by Claude Code passes the session's name in it (see
  `CLAUDE.md` § Launch), so instances running side by side tell which implementation they test.

## Window and Tray Icon

The app is resident: it lives in the notification area as long as it runs (`UI/TrayIcon.cs`).

| Action | Does |
|---|---|
| Close cross ✕ right of the tabs, Alt+F4 (`CloseReason.UserClosing`) | Hides the window to the tray — the app keeps running |
| Drag area — the empty band between the last tab and the settings button | Moves the window; right click → Windows' system menu |
| Settings button ⚙ left of the close cross → `Show frequently used` | Checked while the frequent tab is shown: a click hides it or shows it again (see *Frequent Tab* below) |
| Settings button ⚙ → `Clear frequently used` | After a confirmation, every use counter reset (see *Frequent Tab* below) |
| Settings button ⚙ → `New group…` | Asks for a name, then creates a **custom group**, last, and scrolls to it (see *Custom Tab* below) |
| Settings button ⚙ → `Show groups ▸` | Every custom group, checked while shown: a click hides it or shows it again (see *Custom Tab* below) |
| Settings button ⚙ → `Show emoji sub-categories` | Checked while the emoji categories show their sub-categories — off by default: a click shows or hides them (see *Sub-Categories* below) |
| Settings button ⚙ → `Show special characters` | Checked while the special characters' tab is shown: a click hides it or shows it again (see *Special Characters Tab* below) |
| Settings button ⚙ → `Show special character sub-categories` | Checked while the special characters show their families as sub-categories — on by default: a click shows or hides them (see *Sub-Categories* below) |
| Settings button ⚙ → `Show snippet groups ▸` | Every snippet group of the file, checked while shown: a click hides it or shows it again (see *Snippet Groups* below) |
| Settings button ⚙ → `Show French names` | Checked while the details panel shows its French row: a click hides it or shows it again (see *Details Panel* below) |
| Settings button ⚙ → `Highlight color…` | Windows' colour dialog: the colour highlighting the search's matches in the details panel (see *Details Panel* below) |
| Settings button ⚙ → `Emoji zoom` | A numeric box with its arrows, `70%` … `400%`: each change zooms the emojis at once and is saved; the menu stays open (see *Emoji Zoom* below) |
| Ctrl+wheel over the grid | One notch, one zoom step up (away from the user) or down, the emoji under the mouse kept in place; the grid does not scroll (see *Emoji Zoom* below) |
| Settings button ⚙ → `Always show skin tone` | Checked while the details panel's tone swatch shows whatever the selection: a click turns it off — the swatch only on an emoji with variants — or on again (see *Skin Tones* below); the window stays |
| Settings button ⚙ → `Reset window size` | Back to the **default size** right away, the top-left corner kept — moved only as far as needed to stay inside the working area —, and the saved size removed (see *Size* and *Corner* below); the window stays |
| Settings button ⚙ → `Window opacity ▸` | `100%`, `98%`, `96%`, `94%`, `92%`, then `Acrylic` — Windows' blurred background —, the one in use checked: a click applies it to the whole window at once and saves it (see *Opacity* and *Acrylic* below); the window stays |
| Settings button ⚙ → `Acrylic veil ▸` | `10%` … `90%`, the one in use checked, greyed while `Acrylic` is off: the strength of the white veil over the blur, applied at once and saved (see *Acrylic* below); the window stays |
| Settings button ⚙ → `Open app folder` | Opens the exe's folder in the File Explorer, the exe selected; the window stays |
| Settings button ⚙ → `Start with Windows` | Checked while Windows starts this exe at sign-in: a click writes or deletes the **startup shortcut** (see *Start with Windows* below); the window stays |
| Settings button ⚙ → `Check for emoji updates…` | The latest Emojibase and Twemoji versions online; the newer ones offered, downloaded, then a restart offered (see *Emoji Data* and *Flag Images* below) |
| Settings button ⚙ → `Reset all settings…` | After a confirmation, every file the app wrote deleted, then a restart (see *Reset All Settings* below) |
| Tray icon, left click | Hidden → shown in the **corner** of the mouse's monitor (see *Corner* below); covered by another window → brought to the front, not moved; already in front → hidden |
| Tray icon, right click → `Exit` | Ends the app |
| Win+; or Win+. — or an app's "Emoji — Windows+Period" menu entry that sends it | Hidden or covered → shown **under the text cursor** of the previous window and brought to the front; already in front → hidden, the previous window getting the foreground back (see *Shortcut* below) |
| Emoji clicked in the grid — not one of the group in reorder mode | Inserted into the **previous window**, then the window hides to the tray (see *Insertion* below); its use counted (see *Frequent Tab* below) — a special character's too |
| Emoji Ctrl+clicked in the grid — Ctrl alone, not one of the group in reorder mode | Inserted into the previous window, the window **kept open** (see *Keep-Open Insertion* below) |
| Emoji right-clicked in the grid — or the Menu key / Shift+F10 on the grid's selection | Its menu: `Use as tray icon` (never on a special character, see *Special Characters Tab* below), `Skin tone ▸` on an emoji with variants (see *Skin Tones* below), then `Add to ▸` the custom groups, `Remove` in a group (see *Custom Tab* below), `Remove from frequently used` in the frequent section (see *Frequent Tab* below) |
| Enter, in the search box or the grid | Inserts the **selection**, like a click on it (see *Keyboard* below) — never an emoji of the group in reorder mode |
| Ctrl+Enter, in the search box or the grid | Inserts the selection like Enter, the window **kept open** (see *Keep-Open Insertion* below) |
| Esc, in the search box or the grid | Ends the reorder mode; otherwise clears the box; already empty → hides the window to the tray |
| Any other close reason — Windows shutting down, the Task Manager, a `WM_CLOSE` sent by another process | Ends the app, never blocked |

- The tray icon shows the **emoji the user chose**, 🙂 by default (`TrayIcon.DefaultEmoji`): using an
  emoji never changes it. **`Use as tray icon`**, first in an emoji's right-click menu in any section — a
  special character's aside —,
  a separator after it, **checked** on the emoji the icon shows: a click shows it at once and saves
  it as `trayEmoji` in `settings.json` (see *Size* below) — the default 🙂 included, there is no
  reset; the window stays. Reloaded at launch; an emoji the catalog does not have shows 🙂, its key
  left as it is until the next choice.
- `Use as tray icon` takes the emoji **as shown**, in its skin tone (see *Skin Tones*): 👍🏽 stays
  👍🏽 when the tone changes later. Checked while the icon is the emoji's shown text; at launch, a
  variant of a catalog emoji is reloaded like the emoji itself.
- The **app icon** — the exe's and the window's — is a 🙂 too, but **fixed**: Fluent Emoji's design
  (`AppIcon/app.ico`, [CONTRIBUTING.md § App icon](CONTRIBUTING.md#app-icon)), the exe's
  `ApplicationIcon` and `MainForm.Icon`, read from the embedded `.ico` with every size (Windows picks
  the small and the large one). `Use as tray icon` never changes it.
- Emojis are drawn **in colour** by `Drawing/EmojiRenderer.cs` (Direct2D + DirectWrite): GDI and
  GDI+ draw Segoe UI Emoji in monochrome. A flag Segoe cannot draw comes from its flag image (see
  *Flag Images* below) — in the grid, the details panel and the tray icon alike.
- The tooltip is the window's title, second title included.
- An agent checking the close button from a script sends `WM_SYSCOMMAND` / `SC_CLOSE`: a plain
  `WM_CLOSE` counts as the Task Manager and ends the app.

### Frame

- **No title bar**, like the Win+; panel. `MainForm` answers `WM_NCCALCSIZE` with the default client
  area, its top put back to the window's top: the caption becomes client area, while the left, right
  and bottom resize borders, the shadow and the rounded corners stay Windows' own. Never
  `FormBorderStyle.None`, which loses all three.
- **A tool window**, like the Win+; panel: `MainForm.CreateParams` adds `WS_EX_TOOLWINDOW` and takes
  out `WS_EX_APPWINDOW` — no taskbar button, no Alt+Tab nor Task View entry. Never `ShowInTaskbar =
  false`: WinForms makes the form owned by a hidden window for it — an owned window stays in Alt+Tab,
  and `Process.MainWindowHandle` skips it, which the agents' survival check by `MainWindowTitle` needs.
- Windows 11 gives a tool window a menu's **small corner radius**: `OnHandleCreated` asks
  `DWMWCP_ROUND` (`DWMWA_WINDOW_CORNER_PREFERENCE`), the corners of an app window. Windows 10 refuses
  it, and has no rounded corners anyway.
- The **top resize border** went with the caption: `WM_NCHITTEST` answers `HTTOP` (`HTTOPLEFT` /
  `HTTOPRIGHT` at the corners) on the top band of the client area, as thick as a side border
  (`UI/WindowFrame.cs`). The **drag area** answers `HTCAPTION`: Windows moves the window, snaps it
  to the sides of the screen, opens its system menu.
- A child control under those points — the search bar on top, the tab strip's drag area — answers
  `HTTRANSPARENT`, so the hit test reaches the window: Windows asks the control under the mouse first.
- **Never minimized nor maximized**: `MinimizeBox` and `MaximizeBox` are off, so Windows refuses
  Win+Up, Win+Down, the drag-to-top snap and the double-click on the drag area.
- The close cross and the settings button belong to the tab strip (`UI/CategoryTabStrip.cs`) and
  are never greyed by a search. The cross turns Windows red on hover; the settings button's menu is a
  `ContextMenuStrip` shown under it, owned by `MainForm`.
- The settings menu has **eight sections**, one per feature, in the window's order, separated by
  lines and **untitled** (`MainForm.CreateSettingsMenu`): *frequently used* (`Show frequently used`,
  `Clear frequently used`), *custom groups* (`New group…`, `Show groups ▸`), *emoji categories* (`Show
  emoji sub-categories`), *special characters* (`Show special characters`, `Show special character
  sub-categories`), *snippet groups* (`Show snippet groups ▸`), *details panel* (`Show
  French names`, `Highlight color…`, `Emoji zoom`, `Always show skin tone`), *window* (`Reset window size`, `Window opacity ▸`, `Acrylic veil ▸`), *app* (`Open app folder`,
  `Start with Windows`, `Check for emoji updates…`, `Reset all settings…`). A new item joins the section of its feature; the labels say their
  subject on their own.
- A **colour item** shows the colour in use as its image (`MainForm.SetSwatch`): a rounded square of
  16 logical pixels, outlined in `SystemColors.ControlDark`, drawn again at each opening of the menu
  — so it follows the colour and the monitor's DPI.

### Size

- **Default size**, measured in emojis: **16 columns** wide, and high enough for a section's header
  then **8 full rows** when that section is scrolled to the top (`MainForm.DefaultColumns` /
  `DefaultRows`). Computed in `MainForm.OnLoad`, before the window is placed, from the grid's metrics
  at the window's DPI (`EmojiGrid.SizeFor`) and the heights of the search bar, the tab strip and the
  details panel (`EmojiDetailsPanel.HeightFor`) — never a hard-coded pixel size. Always **at 100 %**,
  whatever the emoji zoom (see *Emoji Zoom*): the default size does not follow it.
- The window is sized through **`MainForm.SetClientArea`**, never the `ClientSize` setter: that one
  counts a caption, which is client area here (see *Frame*) — the window would come out a caption too
  tall. The borders are read from the window itself (`GetWindowRect` / `GetClientRect`).
- **Remembered size**: when the user **finishes a resize** (`OnResizeEnd`), the client size is saved
  in **`settings.json` next to the exe**, in logical pixels (96 DPI), and reloaded at the next launch
  in place of the default. Not at exit: Windows shutting down or the Task Manager may end the app
  without running its code. A move, or a drag to a monitor of another scale, saves nothing.
- `settings.json` is the app's **shared settings file** (`Data/SettingsFile.cs`): `{ "windowWidth":
  …, "windowHeight": …, "trayEmoji": …, "showFrequent": …, "showSpecial": …, "showEmojiSubcategories": …, "showSpecialSubcategories": …, "hiddenSnippetGroups": […], "showFrench": …, "highlightColor": …, "opacity": …,
  "acrylicVeil": …, "skinTone": …, "alwaysShowSkinTone": …, "emojiZoom": … }`;
  a write keeps the keys it does not
  know. Written through `settings.json.new` then a replace, the emojis as themselves
  (`EmojiUsage.ReadableEmojis`).
- **The size only**: the position is never saved — placed in the corner at launch (see *Corner*
  below), Win+; places it anyway.
- Missing, unreadable or invalid file, a folder that cannot be written → the default size, never an
  error. A size larger than the working area of the monitor is reduced to fit it; `MinimumSize` wins
  over a smaller one.
- An agent checking a resize from a script sends `WM_ENTERSIZEMOVE`, a `SetWindowPos`, then
  `WM_EXITSIZEMOVE`: `OnResizeEnd` runs as after a drag, the mouse untouched.

### Corner

- **When**: the launch, and the tray icon's click — or a later launch (see *Start with Windows*) — on
  a **hidden** window, put its visible frame in the **corner** of the working area of the monitor
  holding the **mouse pointer**, next to its notification area, `WindowPlacement.CornerMargin` (12
  logical pixels) from both edges, like Windows' own flyouts (`MainForm.PlaceInCorner`,
  `WindowPlacement.PlaceInCorner`).
- **Which corner** — the notification area ends the taskbar, so the corner follows its edge, read
  from the monitor itself: the side where the working area is shorter than the bounds, the widest gap
  when several are (`WindowPlacement.TaskbarEdge`).

  | Taskbar | Corner |
  |---|---|
  | Bottom, right, or none seen (auto-hidden, not on that monitor) | Bottom right |
  | Top | Top right |
  | Left | Bottom left |

- A frame larger than the working area keeps its top-left corner in it.
- **Not moved**: a covered window the tray icon brings to the front; a window the user moved, until
  its next hidden → shown. Win+; places it under the text cursor (see *Shortcut*).
- **Placed twice**, like Win+;: before the show, so it does not appear at its old place, and after,
  once its frame can be read — `OnShown` for the launch. Windows applies the DPI of a monitor of
  another scale **after** that second placement: `OnDpiChanged` places it again while the window is
  where `PlaceInCorner` put it (`inCorner`, cleared by a user move or resize, Win+; and `Reset window
  size`).
- **`Reset window size`** keeps the top-left corner, then moves the frame up / left only as far as
  needed to stay inside the working area of its monitor (`WindowPlacement.KeepInside`): grown from the
  corner, the default size would leave it.
- An agent checking a tray click from a script cannot reach the icon (hidden in the overflow, no UI
  Automation): it **posts** the icon's callback message, `WM_USER + 1024` with `WM_LBUTTONDOWN` then
  `WM_LBUTTONUP` as `lParam`, to the app's hidden `NotifyIcon` window. Such a click gives no
  foreground right: the window shows without being in front. The script runs **Per-Monitor V2 aware**
  (`SetThreadDpiAwarenessContext(-4)`): PowerShell is system aware, and sees the coordinates of the
  monitors of another scale converted.

### Opacity

- **`Window opacity ▸`**, in the settings menu's *window* section after `Reset window size`: `100%`,
  `98%`, `96%`, `94%`, `92%` (`MainForm.OpacityPercents`), then a separator and `Acrylic` (see *Acrylic*
  below), the one in use checked at each opening of the menu. A click applies it at once
  (`MainForm.SetOpacity`) and saves it; no confirmation.
- **`Form.Opacity`**: below 100 %, a layered window (`WS_EX_LAYERED`, `LWA_ALPHA`) — the whole window
  fades, search bar, tabs, grid and details panel, **always**: in front or not. The frame stays
  Windows' own (see *Frame*). The menus and dialogs are windows of their own: they stay opaque.
- Set in the constructor, before the handle exists: a `--background` launch shows the window at its
  opacity from the first show.
- **Saved** as `opacity` in `settings.json`, the percentage (`SettingsFile.ReadOpacity` /
  `WriteOpacity`) — or `"acrylic"` (see *Acrylic*). Missing, or neither an integer nor `"acrylic"` → 100 %. An integer that is not one of the five
  (written by hand) → the **nearest**, a tie to the more opaque (`MainForm.NearestOpacity`): `97` →
  98 %, `90` → 92 %, `120` → 100 % — the key left as it is until the next choice.
- `Reset window size` leaves it alone; `Reset all settings…` brings it back to 100 %.
- An agent checking the opacity from a script cannot click the settings button: it writes `opacity`
  in the build's `settings.json`, launches the exe and reads `GetLayeredWindowAttributes` (no
  `WS_EX_LAYERED` → 100 %).

### Acrylic

- **`Acrylic`**, last in `Window opacity ▸`, after a separator: Windows' Acrylic backdrop — the windows
  behind seen blurred, like the Win+; panel — under the whole window, **in place of** an opacity, never
  with one: a layered window has no backdrop, so `Form.Opacity` is 1 meanwhile. Checked while in use, no
  percentage checked then; a percentage leaves it (`MainForm.SetAcrylic` / `SetOpacity`, then
  `ApplyBackdrop`).
- **Saved** in the same `opacity` key: `"acrylic"` in place of the percentage
  (`SettingsFile.ReadAcrylic` / `WriteAcrylic`) — one setting, so never both. A build without Acrylic
  reads no integer there → 100 %.
- **Windows' own effect** (`UI/Glass.cs`, `Glass.Apply`): `DWMWA_SYSTEMBACKDROP_TYPE` =
  `DWMSBT_TRANSIENTWINDOW`, the frame extended over the whole client area
  (`DwmExtendFrameIntoClientArea`, margins −1). Windows 11 22H2 or later; elsewhere — or with the
  transparency effects off, in energy saver — Windows draws a plain background in its place.
- **Extended again** after the first show (`OnShown`: `Glass.Apply`, then `SWP_FRAMECHANGED`) and on every
  `WM_ACTIVATE`, as Microsoft's custom frame sample does. Extended only before the first show, a band
  above the search box kept a plain colour on the backdrop until a change of DPI — a move to a monitor
  of another scale — made Windows compute the frame again.
- **No caption style** while it is on (`CreateParams` takes `WS_CAPTION` out, `UpdateStyles`): with the
  frame extended, DWM would draw the caption's buttons in the window's top-right corner. The resize
  borders, the shadow, the rounded corners and the system menu stay (see *Frame*).
- **Drawing on it**: DWM blends each pixel with the blur by its alpha, and GDI writes an alpha of 0 —
  its black turns transparent. While their `Glass` is set, the custom-drawn controls (the search bar,
  the tab strip, the grid, the details panel) paint into a premultiplied 32-bit buffer with GDI+, over
  a white veil keeping the text readable whatever is behind (`Glass.VeilPercent`, see *Veil* below), then
  copy it, alpha included (`Glass.Paint`); their `OnPaintBackground` paints nothing.
  - Text goes through `Glass.DrawText` — `TextRenderer` off the backdrop, GDI+'s `DrawString` on it
    (grey-scale anti-aliasing, no ClearType) —, and the details panel measures its words with
    `Glass.MeasureWidth` there, so the spaces between them stay even.
  - `SystemColors.GrayText` is drawn darker on it (`Glass.GrayText`, `#3C3C3C`): the system grey is
    unreadable on the blur.
- **Native controls** — the search box, its ✕, the grid's scroll bar — cannot draw with alpha: they
  are made **layered children** (`Glass.SetOpaque`), which DWM composes at one alpha for the whole
  control. The scroll bar is opaque; the search box and its ✕ are faded whole, field and text, to
  `MainForm.SearchBoxAlpha` (`0xB0`, 69 %): opaque, the white field stood out as a bar across the top of
  the window. Windows
  honours `WS_EX_LAYERED` on a child window only for an app declaring Windows 8 or later:
  `app.manifest` declares Windows 10 (`supportedOS`). A control without a handle yet — the ✕, hidden at
  launch — is set once it is created.
- **Veil**: `Acrylic veil ▸`, in the settings menu's *window* section after `Window opacity ▸`:
  `10%` … `90%` (`MainForm.VeilPercents`), the one in use checked, greyed while `Acrylic` is off. A click
  sets `Glass.VeilPercent` and draws the window again at once (`MainForm.SetAcrylicVeil`); no
  confirmation. Saved as `acrylicVeil` in `settings.json`, the percentage (`SettingsFile.ReadAcrylicVeil` /
  `WriteAcrylicVeil`); missing or not an integer → 40 % (`Glass.DefaultVeilPercent`), another integer
  → the nearest offered, the key left as it is. White only: the texts are dark, a dark veil would need
  light ones.
- `Reset all settings…` brings it back to 100 %, the veil to 40 %.
- An agent checking it from a script writes `"opacity": "acrylic"` in the build's `settings.json` and
  launches the exe. It captures the screen (`CopyFromScreen`) **only while the window is in front**
  (`GetForegroundWindow`): the capture takes whatever is on screen there, the user's own windows
  included. `PrintWindow` never shows the backdrop, and with `PW_RENDERFULLCONTENT` lays two renderings
  on top of each other — never used to judge the text.

### Text Size

- **10 points**, a point above Windows' 9: `ApplicationDefaultFont` in the `.csproj`, applied by
  `ApplicationConfiguration.Initialize` to every control's font, the search box's included — the texts
  read too small on a 4K screen.
- The use counts and the emoticons stay 0.75 point smaller than the text (`EmojiGrid.CaptionFontShrink`,
  `EmojiDetailsPanel.EmoticonFontShrink`). The icon glyphs — tabs, ⚙, ✕, copy — keep their sizes in
  pixels.

### Emoji Zoom

The **zoom** scales the emojis only — the grid's cells and emojis, the details panel's large emoji —,
never the texts, the tabs, the headers, the sub-category labels, the use counts nor the window (origin:
`workfiles/20261105-emoji-zoom.md`).

- **Range**: `70%` to `400%` by steps of 10 (`MainForm.MinZoom`, `MaxZoom`, `ZoomStep`), `100%` by
  default. **Saved** as `emojiZoom` in `settings.json` at each change (`SettingsFile.ReadEmojiZoom` /
  `WriteEmojiZoom`); missing or not an integer → 100 %; another integer → the nearest step in the range,
  a tie toward 100 % (`MainForm.NearestZoom`: `85` → 90, `450` → 400), the key left as it is.
  `Reset all settings…` brings it back to 100 %; `Reset window size` leaves it alone.
- **`Emoji zoom`**, in the settings menu's *details panel* section right after `Highlight color…`: a
  `ToolStripControlHost` holding the label and a `UI/PercentUpDown.cs` box (`130%`). Its arrows, the
  arrow keys and the wheel in it apply each step at once; a typed value applies on Enter or when the
  box loses the focus, taken to the nearest step. Clicking in it leaves the menu open. It shows the zoom
  in use at each opening of the menu. It keeps the **selection** in view.
- **Ctrl+wheel over the grid** (`EmojiGrid.OnMouseWheel` → `ZoomRequested` → `MainForm.SetEmojiZoom`):
  one whole notch, one step — a high-resolution wheel's deltas accumulated —; the grid does not scroll.
  The **emoji under the mouse** keeps its vertical place on screen, as far as the scroll allows — the
  columns reflow, so it may move sideways; over no emoji, the point of the content under the mouse.
- **Sizes**: a logical size at the DPI, times the zoom, rounded (`EmojiGrid.Zoomed`): the cell
  (`LogicalCellSize` 40) and the emoji (`LogicalEmojiSize` 28); a captioned cell keeps its top margin
  and caption band, its emoji zoomed. The details panel's emoji (48) likewise: the panel's height
  follows, taking its room from the grid. The default window size is computed at 100 %.
- **The zoom's value**: on every change — the box or Ctrl+wheel, even at an end of the range — the
  details panel shows `130%` under the tone swatch — at its place while the swatch does not show —,
  for **2 sliding seconds** after the last change (`EmojiDetailsPanel.ShowZoom`). Its line is always
  kept in the panel's height. The grid and the panel are **painted at once** after each change
  (`Update`): Windows paints only once no message waits, and a Ctrl+wheel brings one per notch.
- **Rendering** (`Drawing/EmojiBitmapCache.cs`): a zoom change is a new emoji size, like a DPI change
  (see *Categories and Insertion*). Each size's atlas is kept in `cache\`: a zoom level visited reloads
  at once. While the new size is not ready, the previous size's bitmaps stand in, stretched — of the
  previous runs, the one holding the most bitmaps, released once the new run has finished.
- **On demand**: a size whose bitmaps, every emoji's, would exceed `CompleteMaxBytes` (100 MB — about
  82 px: 300 % at 100 % scaling, 200 % at 150 %) is not pre-rendered: a background thread renders the
  emojis `EmojiGrid.RequestVisibleBitmaps` asks for at each paint — the cells in view, then the next
  screen, then the previous one —, starting over as soon as the list changes; bitmaps beyond
  `OnDemandMaxBytes` (150 MB) not asked for any more are freed on the UI thread. No atlas is written.
  The 100 % size stands in, complete — pre-rendered when no complete run is at hand.
- An agent checking it cannot click the settings button nor send Ctrl+wheel from a script (Ctrl is read
  from the keyboard's state): it writes `emojiZoom` in the build's `settings.json` and captures the
  window, or runs `MainForm` **in its own process** — `pwsh -Sta` (PowerShell 7 on .NET 10), the dll of a
  **copy** of the build folder loaded after `AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", <copy>)`,
  `ApplicationConfiguration.Initialize` called — and calls `SetEmojiZoom` by reflection, capturing with
  `PrintWindow`.

## Start with Windows

**`Start with Windows`**, in the settings menu's *app* section after `Open app folder`, has Windows
launch the app at sign-in, hidden in the notification area. Off by default.

- **The startup shortcut** (`Data/StartupShortcut.cs`): `Emoji Selector.lnk` in the user's Startup
  folder (`Environment.SpecialFolder.Startup`) — the running exe, `--background`, the exe's folder as
  working folder, the exe's icon. Written and read through `IShellLinkW` / `IPersistFile`, declared by
  hand (`Data/ShellLinkInterop.cs`): no new dependency.
- **The shortcut is the setting**: nothing in `settings.json`. The item's check mark is read each time
  the menu opens; it is **checked** only while the shortcut exists, its target is **this exe** (the
  full path, case ignored) and the Task Manager has not disabled it — *Startup apps* → *Disable* keeps
  the shortcut and writes a value `Emoji Selector.lnk` under
  `HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\StartupFolder`, a
  binary whose first byte is **odd** while disabled. Missing or unreadable → enabled.
- Unchecked → a click writes the shortcut to this exe — replacing one to another exe — and deletes the
  Task Manager's value; checked → a click deletes both. No confirmation. A failure → `Could not change
  the startup shortcut`, a warning, nothing else changed.
- **Never touched unasked**: no check, no repair, no rewrite at launch.
- **`--background`**: `MainForm.SetVisibleCore` skips `Application.Run`'s show — the tray icon, the hook,
  the pre-render and the data run as on a normal launch, the window's handle is not even created. The
  first show — Win+;, Win+. or the tray icon — runs `OnLoad` then: sized, centred, and placed again
  under the text cursor by Win+; (`MainForm.showAnchor`).

### Single Instance

- **One instance per exe** (`SingleInstance.cs`): a mutex `Local\EmojiSelector-<key>`, the key a hash of
  the exe's full path, upper-cased — taken in `Program.Main` before anything is loaded. Two builds in
  two folders (a worktree's next to `main`'s) still run side by side; the same exe twice does not.
- **A later launch** of the same exe exits at once: without `--background` it first sets the event
  `Local\EmojiSelector-<key>-show` — the first instance's window is shown and brought to the front, as
  the tray icon's click does it (`MainForm.ShowOrBringToFront`: a hidden one in the corner, see
  *Corner*), never hidden — after `AllowSetForegroundWindow(ASFW_ANY)`; with
  `--background` (a sign-in while the app runs) it exits silently. Its arguments, `--title` included,
  are ignored.
- The first instance waits for the event on a thread of its own, the show posted to the UI thread.
- The **restart** after an emoji update releases the mutex and the event before starting the exe
  again (`MainForm.Restart`): `Application.Restart` would be found by the old instance, and would pass
  `--background` along.
- A mutex or an event that cannot be created → the app runs without the single instance, never an
  error.
- An agent's check instance of an exe takes the single instance: the delivery launch of the same exe
  would only show that instance's window. The check instance is ended first.
- An agent checking the startup shortcut cannot click the settings button from a script: the
  shortcut is checked by calling `StartupShortcut` by reflection on the built dll — the shortcut then
  targets the host (`pwsh.exe`), and is deleted at the end.

## Shortcut

- **Win+;** and **Win+.**, the same shortcut, are caught by a **low-level keyboard hook**
  (`Input/ShortcutHook.cs`): Windows owns both, `RegisterHotKey` cannot have them. The hook swallows
  the `;` or `.` key-down and key-up while a Windows key is held, so Windows never sees the shortcut —
  and its own panel answers both again as soon as the app ends.
- The `;` key is the one typing `;` in the keyboard layout of the window in front (`VkKeyScanEx`),
  with the modifiers that layout needs for it: `VK_OEM_1` on QWERTY, the `; .` key on AZERTY.
- The `.` key is **`VK_OEM_PERIOD` whatever the layout**, Shift up — the key Windows answers Win+. on.
  On AZERTY it is the `; .` key unshifted, Win+; itself; Win+Shift+`; .` is not the shortcut.
- Ctrl or Alt held → not the shortcut, for either key.
- **Menus**: an app's "Emoji — Windows+Period" entry opens the app when it **injects** Win+. —
  Chromium does (Chrome, Edge, Electron apps): `VK_LWIN` then `VK_OEM_PERIOD` with `SendInput`, the
  Windows key released first. An app calling `CoreInputView.TryShow` sends no key: no hook can see
  it, Windows' panel opens.
- The hook runs on **its own thread**, with its own message loop, and does nothing but recognise the
  keys and post `Pressed` to the UI thread: every key typed in any app waits on the hook, and Windows
  silently removes one too slow to answer (`LowLevelHooksTimeout`). Never on the UI thread.
- Swallowing `;` or `.` leaves the Windows key going down then up with nothing between — Windows opens the
  Start menu. The hook injects a **dummy key** right away (`0xE8`, unassigned), marked in
  `dwExtraInfo` so it lets it through; being the last app to send input also lets the app take the
  foreground.
- **During an insertion** (see *Insertion* and *Keep-Open Insertion*), from `SwallowKeys` to
  `StopSwallowing` — 1.5 seconds at most (`MaxSwallowMilliseconds`) —, the hook swallows every
  physical key-down **but the modifiers**: the previous window has the keyboard, and a key typed
  quickly would land there before the emoji — after it too, a quick second Ctrl+Enter or Enter's
  auto-repeat, when the window stays open. Those keys are lost. A key-up is swallowed only when its key-down was:
  one whose key-down went through must reach Windows, or the key would stay down.
- **Placement**: `Input/CaretLocator.cs` looks for the text cursor of the previous window — the
  Win32 caret, the MSAA caret, the UI Automation caret range, the UI Automation focused element (of
  that window's app only) — else takes the mouse pointer. The sources asking the other app run off
  the UI thread, **200 ms** in all. `UI/WindowPlacement.cs` puts the visible frame under the found
  rectangle, above it when there is no room, inside the monitor's working area. The tray icon's
  click places it in the corner instead (see *Window and Tray Icon* § *Corner*).
- UI Automation and MSAA are declared by hand (`Input/AccessibilityInterop.cs`), like Direct2D: no
  new dependency.
- An agent checking Win+; or Win+. from a script sends it with `SendInput` — injected keys go
  through the hook: the Windows key, then the layout's `;` key or `VK_OEM_PERIOD`. The `;` key depends
  on the layout of the window in front: a check of another layout activates it there
  (`ActivateKeyboardLayout`, `KLF_SETFORPROCESS`) once that window is in front — the layout may be
  global, and comes back as soon as the window loses the front — and restores the user's at the end.

## Categories and Insertion

- **Categories** come from `Data/EmojiCatalog.cs` only — the frequent, custom, special characters' and snippet groups' tabs aside (see *Frequent Tab*, *Custom Tab*, *Special Characters Tab*, *Snippet Groups*): seven tabs in the Win+; order, then
  **Flags** (a flag, `E7C1`) — the special characters' tab after it —, the Emojibase data of `emoji-data\` next to the exe (see *Emoji
  Data* below). Left out: components. The skin-tone variants are no emojis of their own: each one is kept on its
  emoji (`Emoji.Variants`, see *Skin Tones*). An emoji newer than the system font is kept (a box).
- The grid and the tab strip are **custom-drawn** (`UI/EmojiGrid.cs`, `UI/CategoryTabStrip.cs`);
  where things sit is computed by `UI/EmojiGridLayout.cs` alone. The tab glyphs are monochrome
  (Segoe Fluent Icons, Segoe MDL2 Assets on Windows 10) and drawn with GDI.
- **The grid never renders an emoji on the UI thread.** `Drawing/EmojiBitmapCache.cs` pre-renders
  every emoji at launch, on a background thread with its own `EmojiRenderer`, in grid order, then
  every skin-tone variant (see *Skin Tones*); a cell whose emoji is not ready yet is filled with
  **fluorescent green**, on purpose. A DPI change or a zoom change (see *Emoji Zoom*) starts a new
  pre-render at the new size; meanwhile, the **previous size's bitmaps stand in**, stretched — green
  only where no size has the emoji yet.
- The pre-rendered emojis are saved in **`cache\` next to the exe** — one `emojis-{size}.png` atlas
  and its `emojis-{size}.key` per emoji size — and reloaded at the next launch while the key still
  matches (size, Segoe UI Emoji's file, the emoji list, the renderer's parameters, the flag images in
  use — `flags=<Twemoji version>;<downloaded image count>`). A change to the
  rendering that the key does not see **bumps `EmojiBitmapCache.FormatVersion`**. A folder that
  cannot be written is not an error: the emojis are rendered again at every launch.
- One `EmojiRenderer` per thread, each with its own **isolated** DirectWrite factory: the shared
  one cannot cross threads.
- **Insertion** (`Input/`): the previous window is tracked by `ForegroundTracker` — the taskbar and
  the notification area are skipped, since a click on the tray icon goes through them. It is brought
  back to the foreground **before** the window hides (only the foreground app may hand it over),
  then the emoji is typed with `SendInput` / `KEYEVENTF_UNICODE` — never through the clipboard —, in
  its skin tone (see *Skin Tones*).
- **Typed once the previous window is ready** (`MainForm.TypeWhenReady`), never right after its
  activation: `SetForegroundWindow` only queues it, and a Chromium app hands the keyboard focus on to
  its page later still — characters typed before that are dropped (the Claude desktop app's prompt
  box). A timer checks every `TypingPollInterval` (10 ms) that the window is in front and its thread
  has a focused window (`EmojiInserter.IsReady`), then waits `TypingSettleDelay` (100 ms) more; after
  `TypingTimeout` (1 s) from the activation the emoji is typed anyway. The UI thread is never blocked.
  The hook swallows the keys from the activation to the typing (see *Shortcut*). The window shown
  again meanwhile — the tray icon — types nothing: the emoji would land in it. An insertion started
  while another one is under way is **ignored**.
  A Ctrl key held is released before the characters and pressed again after them, in the same call
  (`EmojiInserter.Type`): the window sees plain characters, never a Ctrl shortcut. Every injected key
  carries `ShortcutHook.InjectedMarker`.

### Keep-Open Insertion

**Ctrl+Enter** and **Ctrl+click** — Ctrl alone — insert the emoji as Enter and a click do, its use
counted, but the window **stays open** (`MainForm.InsertKeepingOpen`): several emojis in a row, or the
same one several times, without reopening it.

- **Sequence**: the window made topmost (`HWND_TOPMOST`, no activation), so the previous window
  brought to the front never covers it; the hook swallowing (see *Shortcut*); the previous window
  activated, the emoji typed once it is ready (see *Insertion*); then, `KeepOpenHandBackDelay` (50 ms)
  later — `SendInput` is
  asynchronous, the characters must reach the previous window first —, `HandForegroundBack`: the
  foreground taken back (`TakeForeground`), the topmost band left (`HWND_NOTOPMOST`), the hook stops
  swallowing.
- **Kept**: the keyboard where it was (search box or grid: the activation restores the focused
  control), the selection on the emoji, the search text. No show, so no `OnVisibleChanged` reset.
- The previous window stays the target: `ForegroundTracker` skips the app's own windows.
- One started while the typing or the hand-back is pending is **ignored**. No previous window → nothing typed, the
  window stays, the use counted.
- The frequent section is rebuilt **at once**, the selection kept on its emoji (see *Frequent Tab*).
- An agent cannot check it with posted messages: Ctrl is read from the keyboard's state. Real input
  (`SendInput`) goes to whatever window is in front — another session's instance, which hooks Win+.
  too, or the user's own apps, where Ctrl+Enter may send a message: on a desktop in use, it is checked
  by hand.

## Emoji Data

The **emoji data** — the list, the names, the keywords — is Emojibase's, read at launch from
**`emoji-data\` next to the exe** (`Data/EmojiDataFolder.cs`), not from `cache\`: that folder is
disposable. The embedded copy (`Data/Emojibase/`, [CONTRIBUTING.md § Emoji data](CONTRIBUTING.md#emoji-data))
recreates it.

- **A set of five files**, always written together: `compact.en.json` (the list, English keywords),
  `compact.fr.json` (French keywords, joined by hexcode), `subgroups.json` (the sub-categories, see
  *Sub-Categories*), `LICENSE` (Emojibase's, MIT) and
  `version.txt` (the set's Emojibase version, `major.minor.patch`). Each one written through
  `<name>.tmp` then a replace, `version.txt` last.
- **At launch** (`EmojiDataFolder.Load`, in place of the embedded resources):

  | The folder | Does |
  |---|---|
  | Missing, or a file of the set missing | The whole set written from the embedded copy, then used |
  | A JSON not parsing into a non-empty entry list (the English one with emojis in the eight tabs), a `version.txt` not a version | Rewritten from the embedded copy, then used |
  | Valid, older than the embedded copy (the exe was updated) | Rewritten from the embedded copy, then used |
  | Valid, same version or newer | Used as it is |
  | Cannot be written | The embedded copy used in memory — never an error |

- "Valid" is checked by **parsing** (`EmojiDataFolder.Parse`): the parsed set is the one used, the
  files are read once. `EmojiCatalog` keeps the parsing of an entry and the building of the
  categories; an emoji given twice keeps its first entry.
- **A new list** changes the pre-render cache's key (the emoji list is in it): rendered again, no
  `FormatVersion` bump. Counters, custom groups and the tray emoji are kept by the emoji's text: an
  emoji the new list no longer has stays in their files and is not shown.
- **`Check for emoji updates…`**, in the settings menu's *app* section, after `Start with Windows`
  (`MainForm.CheckEmojiUpdatesAsync`, `Data/EmojiDataUpdate.cs`, `Data/FlagImagesUpdate.cs`): the
  app's **only network access**, on that click only — no check at launch, no setting. It checks the
  emoji data and the flag images (see *Flag Images* below). The item is greyed while it runs; one
  `HttpClient`, 15 s timeout.
  1. The latest versions, together: `https://registry.npmjs.org/emojibase-data/latest`'s `version`
     (never a pre-release), and Twemoji's from jsDelivr (see *Flag Images*).
  2. Neither newer than the version in use — or the one already downloaded this run → `Emoji data is up
     to date (Emojibase …, Twemoji flags …)`. A network, HTTP or parse failure of either →
     `Could not check for emoji updates`, a warning.
  3. Either newer → **one** question, a line per newer source (`The emoji list, names and keywords:
     Emojibase … is available (in use: …)`, `The flag images: Twemoji … is available (in use: …)`),
     then `Update now?`, Yes / No, *Yes* the default.
  4. Yes → the emoji data first: `en/compact.json`, `fr/compact.json`, `en/data.json`, `en/messages.json`,
     `fr/messages.json` and `LICENSE` from `https://cdn.jsdelivr.net/npm/emojibase-data@<version>/`,
     `subgroups.json` derived from the three middle ones (`EmojiSubgroups.Derive`), parsed like the folder (any newer
     major accepted when it parses), then written as a set. Any failure → `Could not update the emoji
     data`, the folder left as it was. Then the flag images — when Twemoji is newer, or when the emoji
     data was just written: its new flags get their images. Any failure → `Could not update the flag
     images`, the folder left as it was. Each source on its own: a failure of one does not undo the
     other.
  5. Something written → `Updated to … Restart now to use it?`, Yes / No, *Yes* the default: Yes → the exe started again
     (`MainForm.Restart`), the same arguments, `--title` included, `--background` left out — the
     single instance released first (see *Start with Windows*); No → used at the next launch. A
     failed restart → `Could not restart the app`, a warning, the app kept running.
- An agent checking the update cannot click the settings button from a script (custom-drawn, no
  accessibility): the network and the validation are checked by calling `EmojiDataUpdate` and
  `EmojiDataFolder.Parse` by reflection on the built dll.

## Flag Images

Segoe UI Emoji has **no flag glyphs**: it draws a country flag as two letters, a subdivision flag
(England, Scotland, Wales) as a bare 🏴. Those flags are drawn from **flag images**, Twemoji's SVGs
(CC-BY 4.0, [CONTRIBUTING.md § Flag images](CONTRIBUTING.md#flag-images)), by
`Drawing/FlagImages.cs`. The other flags of the tab — 🏁 🚩 🎌 🏴 🏳️ 🏳️‍🌈 🏳️‍⚧️ 🏴‍☠️ — are Segoe's, as any
emoji.

- **Which ones** (`FlagImages.NeedsImage`): an emoji holding a regional indicator (`U+1F1E6`–`U+1F1FF`)
  or a tag character (`U+E0020`–`U+E007F`). Its image is named as Twemoji names it: the code points in
  lowercase hex, joined by `-`, `FE0F` left out (`FlagImages.FileNameOf`: `1f1eb-1f1f7.svg`).
- **Drawn** at the top of `EmojiRenderer.Render`, by Direct2D's SVG renderer
  (`ID2D1DeviceContext5`, queried from the WIC render target; Windows 10 1703+), over the whole square
  — Twemoji's view box is square. One seam: the grid's pre-render, the details panel's 48 px and the
  tray icon get it alike. No image, or an image Direct2D cannot draw → Segoe (two letters), never an
  error. A flag is an emoji like any other: inserted, copied, searched, counted, put in a group or in
  the tray by its text.
- **Two layers**, read once, on first use:

  | Layer | Holds |
  |---|---|
  | **`flag-images\` next to the exe** (`FlagImages.FolderName`) | Only the images a later Twemoji version **changed or added**, with its `version.txt` and `LICENSE-GRAPHICS` — written by `Check for emoji updates…`, never from the embedded copy |
  | **Embedded** (`Drawing/Twemoji/`) | Every flag the embedded emoji data needs, at the exe's Twemoji version |

  | The folder | Does |
  |---|---|
  | Missing, or its `version.txt` missing or not a version | The embedded images only |
  | Older than the embedded images (the exe was updated) | Ignored, and deleted |
  | Same version or newer | Its images first, the embedded ones for the rest |
  | An image that cannot be read | Left out: the embedded one is used |

- **The update's flag pass** (`FlagImagesUpdate`):
  1. Twemoji's latest version: `https://data.jsdelivr.com/v1/packages/gh/jdecked/twemoji/resolved?specifier=latest`.
  2. The version's file listing, `…/twemoji@<version>?structure=flat`: each file's SHA-256 in base64.
  3. The flags to cover are those of the emoji list **in use after the update** that need an image;
     only those whose published hash differs from the embedded image, or that the exe lacks, are
     downloaded — from `https://cdn.jsdelivr.net/gh/jdecked/twemoji@<version>/assets/svg/` — each
     checked against its hash. A flag the version does not publish keeps its image, or Segoe.
  4. Written as a set (`FlagImages.Write`): `flag-images.new\` first, `version.txt` last, then put in
     place of `flag-images\`. At the embedded version with nothing to add, nothing is written.
- An agent checking the flag images cannot click the settings button: `FlagImages`, `FlagImagesUpdate`
  and `EmojiRenderer` are called by reflection on the dll of a **copy** of the build folder, after
  `AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", <copy>)`, one process per step — the images are
  read once per process.

## Reset All Settings

**`Reset all settings…`**, last in the settings menu, in its *app* section after `Check for emoji
updates…` (`MainForm.ResetAllSettings`, `Data/AppReset.cs`), puts the app back to its first launch.
Always enabled.

- **Confirmation**: Yes / No, **No the default**, the warning icon, listing what is lost — the custom
  groups, the counters, the window size and opacity, the emoji zoom, the tray emoji and the details panel's settings, the
  skin tones, the special characters' list (back to the default one), the snippet groups (back to the default ones, every one shown), the search synonyms (back to the default list), Start with Windows, the downloaded emoji data (back to the **embedded** version, named:
  `EmojiDataFolder.EmbeddedVersion`), the downloaded flag images (back to the embedded Twemoji version,
  `FlagImages.EmbeddedVersion`), the image cache — and saying the app restarts.
- **What is deleted** (`AppReset.DeleteAll`), next to the exe: `settings.json`, `usage.json`,
  `custom-groups.json`, `skin-tones.json`, `special-characters.json`, `snippet-groups.json`, `synonyms.json` and their temporary files (`TemporaryFileName`), the whole
  `cache\`, `emoji-data\`, `flag-images\` and `flag-images.new\` folders; in the Startup folder, the
  **startup shortcut** and the Task Manager's value —
  **only when the shortcut targets this exe**, disabled or not (`StartupShortcut.DisableForThisExe`): a
  shortcut to another copy of the app is left alone. Nothing else, never the exe's folder itself.
- **Each name comes from its owner's constant** (`FileName`, `TemporaryFileName`, `FolderName`,
  `NewFolderName`): a
  new file the app writes next to the exe gets its row in `AppReset`, or the reset leaves it behind.
- **Order**:
  1. The disk cache stops being written (`EmojiGrid.StopCacheWriting` → `EmojiBitmapCache.StopWriting`),
     waiting for a write under way: the pre-render would put an atlas back. The bitmaps stay shown.
  2. Every item deleted, each one attempted even when another failed; a missing one is not an error.
     Any failure → `Some files could not be deleted:`, one line per item with its reason, a warning —
     then the restart anyway.
  3. The restart (`MainForm.Restart`), as after an emoji update; no question. A failed restart →
     `The settings were reset. Start the app again to finish.`, a warning, then the app **exits**:
     kept running, it would write its old settings back from memory on the next action.
- An agent checking the reset cannot click the settings button: the deletion is checked by calling
  `AppReset` by reflection on the dll of a **copy** of the build folder, never the user's own, after
  `AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", <copy>)` — without it the host's folder is the
  one emptied. The startup shortcut then targets the host (`pwsh.exe`), and is deleted at the end.

## Frequent Tab

The first tab, **Frequently used** (a star, `E734`), lists the emojis and special characters used most
(origin of the special characters and of the search's order: `workfiles/20261109-search-frequency-ranking.md`) — while shown (see
*Hidden* below). It is one more `EmojiCategory` at the head of the list `MainForm` gives the tab strip
and the grid, built from the counters (`MainForm.CreateFrequentCategory`), not from the catalog.

- **Counters**: `Data/EmojiUsage.cs` alone. Every call of `MainForm.OnEmojiUsed` adds 1 to the
  emoji's count and sets its last use — every way of inserting goes through it. A **special
  character** is counted like an emoji, keyed by its text (see *Special Characters Tab*).
- **The search reads them**: the used emojis come first in the search results (see *Search Box* §
  *Ranking*), whether the tab is shown or not.
- **`usage.json`**, next to the exe (`AppContext.BaseDirectory`), **not** in `cache\`: that folder is
  disposable, the counters are not. A JSON object keyed by the emoji's text, `{ "count", "lastUsed" }`
  (UTC) each. Read once at launch — missing or invalid → no counter, not an error. Written after
  each change, through `usage.json.tmp` then a replace. A folder that cannot be written is not an
  error: the counters live in memory until the app ends.
- The emojis are written **as themselves**, not as `\uXXXX` escapes: System.Text.Json escapes every
  character beyond the BMP even with the relaxed encoder, so the escaped surrogate pairs are turned
  back after serializing (`EmojiUsage.ReadableEmojis`).
- An emoji of the file the catalog no longer has — a special character `special-characters.json` no longer
  has — stays in the file and is not shown.
- **Order**: the most used first; equal counts → the most recently used first (`EmojiUsage.MostUsed`;
  `EmojiUsage.UseOrder` gives each text its place, for the search). Emojis and special characters mixed.
- **Limit**: **3 rows** (`MainForm.FrequentRows`), however many emojis they hold at the current
  width — `EmojiGridLayout` cuts a section to `MaxRows × Columns`, computed again at every resize.
- **Use count** under each emoji of the section, in its cell (`EmojiCategory.Captions`): grey text,
  the emoji at the top of the cell; `999+` beyond 999. The other sections show none.
- **Taller cells**: a captioned section's cells are rectangles — as wide as the others, so the
  columns line up and the limit stays `3 × Columns`, taller to hold the count
  (`EmojiGridLayout.Section.RowHeight`).
- **Selection** (see *Keyboard*): its frame follows the cell — a rectangle around the emoji and its
  count. Replacing the section (`EmojiGrid.ReplaceCategory`, after a use, a removal or *Clear*) keeps
  it on its emoji: wherever that one moved in the section, on its cell in another section — the view
  then moving with the section's change of height, so the emoji keeps its place on screen (under the
  mouse for a repeated Ctrl+click). Gone from the section, it goes back to the first emoji in view.
- **Empty**: the tab stays, the section reads `No emoji used yet` (`EmojiCategory.EmptyText`, one row
  kept for it — the mechanism `No emoji found` uses too).
- **Every show** scrolls the grid to the top, on the first section — this one while shown
  (`OnVisibleChanged`).
- The **search box** searches the catalog's categories and the special characters' only: the frequent
  section would give each of its emojis twice.
- The grid pre-renders the catalog's emojis and the special characters only (`EmojiGrid`'s `emojis`
  argument): the frequent section reuses their bitmaps — a special character drawn as text —, and the
  disk cache's key never changes with the counters.
- **Clear frequently used**, in the settings menu: a Yes / No confirmation, *No* the default, then
  every counter reset and `usage.json` rewritten empty. Greyed while there is no counter.
- **Remove from frequently used**, in the emoji's right-click menu (see *Custom Tab*), on the
  frequent section only — never in search mode, whose results are the grid's first section too
  (`MainForm.IsFrequentSection`). No confirmation: the emoji's counter is **forgotten**
  (`EmojiUsage.Remove`) and `usage.json` written; the next emoji moves up into the section, which
  reads `No emoji used yet` once empty. Used again, the emoji starts over at 1.
- **Hidden**: `Show frequently used` in the settings menu, checked while shown, and `Hide frequently
  used` in the section's **"…" button** — the same setting, saved as `showFrequent` in
  `settings.json` (`SettingsFile.ReadShowFrequent`; missing or unreadable → shown). No confirmation:
  nothing is lost.
  - Hidden, the tab leaves the strip and the section the grid; the counters **keep counting**, and
    *Clear frequently used* stays usable. Shown again, the section is up to date and first.
  - A toggle rebuilds the frequent and custom sections and the tabs (`MainForm.RebuildSections`,
    `CategoryTabStrip.ReplaceTabs`): the grid back at the top on its first emoji — unless a search is
    shown — and the window's `MinimumSize` following the tab count, one tab narrower while hidden.

## Custom Tab

The **Custom** tab (a heart, `EB51`), right after the frequent one, holds the user's **custom
groups**: one section each, under the group's name. While there is no group, it holds one `Custom`
section reading `Create a group from ⚙ → New group…`; while every group is hidden, the tab is gone.

- **One tab, several sections**: the tab strip lists the frequent tab and the custom one while
  shown, then the catalog's (`CategoryTabStrip.ReplaceTabs` when one comes or goes), while the grid's
  custom sections come and go (`EmojiGrid.ReplaceCategories`). `MainForm.TabOf` / `SectionOf` map one
  to the other, `GroupOf` / `SectionOfGroup` a section to its group: a click on the tab scrolls to the first group, and the tab is
  active while any group's section is at the top. A change to the groups keeps the view where it was
  when it is below them (it moves with their change of height).
- **Groups**: `Data/CustomGroups.cs` alone. **`custom-groups.json`**, next to the exe, like
  `usage.json`: a JSON array of `{ "name", "emojis", "hidden" }` (`hidden` written only when set),
  the groups and their emojis in the user's order, the emojis as their text
  (`EmojiUsage.ReadableEmojis`). Read once at launch — missing or invalid → no group; a group without
  a name or an emoji list is left out. Written after each
  change, through `custom-groups.json.tmp` then a replace; a folder that cannot be written keeps the
  groups in memory until the app ends.
- The emojis are the **catalog's texts**, `FE0F` included (`👍️`, `✅️`): a file written by hand
  without it does not match, and the emoji is not shown. An emoji the catalog no longer has stays in
  the file and is not shown. An emoji is at most once in a group, and may be in several groups.
- **New group…** (settings menu): `UI/GroupNameDialog.cs` asks for the name — trimmed, *OK* greyed
  while blank, duplicates allowed, no length limit. The group comes last; the grid scrolls to it
  unless a search is shown.
- **Right click** on an emoji, in any section — search results included: after `Use as tray icon`
  (see *Window and Tray Icon*), `Add to ▸` lists every
  group, the ones holding the emoji **checked**; a click adds it at the end of the group, or takes
  it out when checked. Greyed while there is no group. In a group's section, `Remove` takes it out
  of that group; in the frequent section, `Remove from frequently used` (see *Frequent Tab*). The
  menus are built for one show (`MainForm.ShowOnce`); `MainForm.ShowEmojiMenu` alone builds the
  emoji's, from the mouse and the keyboard alike (see *Keyboard*).
- **"…" button**, at the right end of a section's header when its `EmojiCategory.HasMenu` is set —
  the groups' and the frequent section's (see *Frequent Tab*); the header's name ends before it. A
  group's menu (`MainForm.CreateGroupMenu`): `Rename…`, `Reorder` (greyed under two emojis shown),
  `Move up` / `Move down` (swap with the nearest **shown** group — a hidden one in between keeps its
  place —, greyed at the ends, the group kept in view), `Hide group`, `Delete group` — a Yes / No
  confirmation, *No* the default, when the group holds emojis; an empty one is deleted right away.
- **Hidden group**: `Hide group` in its menu, no confirmation; `Show groups ▸` in the settings menu
  lists every group, checked while shown, a click hiding it or showing it again — greyed while there
  is no group. The flag is saved **with the group** (`CustomGroups.SetHidden`), so a rename keeps it.
  A hidden group has no section, but stays in `Add to ▸`; the custom tab leaves once every group is
  hidden. A toggle goes through `MainForm.RebuildSections`, like the frequent tab's.
- **Reorder mode** (`EmojiGrid.StartReorder`), one section at a time: its "…" becomes `Done`, in the
  accent colour. A press on one of its emojis then a move beyond `SystemInformation.DragSize` drags
  it: hover and selection stay still, a bar in the accent colour shows the gap it goes in
  (`EmojiGridLayout.Insertion`), the release drops it (`EmojiMoved`) and the file is written at once.
  A click or Enter on its emojis inserts nothing; the other sections insert as usual. It ends on
  `Done`, Esc, the window hiding, a search, and a group being moved or deleted.
- The **search box** searches the catalog's categories and the special characters' only: a group would
  give its emojis twice.
- The grid pre-renders the catalog's emojis and the special characters only: the groups reuse their
  bitmaps.

## Special Characters Tab

The tab after the flags, **Special characters** (*Characters*, `E8C1`), offers the characters hard to type on a
keyboard — ©, «, —, É, €, ±… —, in **one section** whose sub-categories are the file's **families**
(see *Sub-Categories*) (origin:
`workfiles/20261022-special-characters-tab.md`). They are inserted, searched, copied and added to the
custom groups like the emojis.

- **`special-characters.json`, next to the exe** (`Data/SpecialCharacters.cs`), **the user's to
  edit**: `{ "families": [ { "name", "characters": [ { "character", "name", "frenchName", "aliases"
  } ] } ] }`, camelCase, the characters as themselves; comments and trailing commas are read. A
  family's `name` is its sub-category's label; `character` is any text, usually one character.
- **Its default** is embedded in the exe (`Data/SpecialCharacters.json`, `EmbeddedResource`):
  five families, one word each since they are the sub-categories' labels — *Legal*, *Punctuation*,
  *Accents*, *Currencies*, *Maths* —, 76 characters.
- **At launch** (`SpecialCharacters.Load`):

  | The file | Does |
  |---|---|
  | Missing | Written from the embedded default (`.tmp` then a replace), then used |
  | Valid | Used as it is — **never rewritten**, even when the exe ships a newer default: the user's edits win |
  | Invalid — not JSON, or no `families` list | **Kept as it is**; the embedded default used in memory; a **warning** on the window's first show |
  | Unreadable, or a folder that cannot be written | The embedded default used in memory — never an error |

- **The warning** (`MainForm.InvalidSpecialText`): `special-characters.json is not valid:` the
  `JsonException`'s message, its line included, `The default list is used until it is fixed.`, OK,
  the warning icon — once, posted from `OnShown` on the window's first show (a `--background` launch:
  its first Win+;), never before a window exists.
- **Lenient inside a valid file**: an entry without its `character` is left out, a character given
  twice keeps its first entry, missing names and aliases are empty, a family without a character has
  no sub-category; no character at all → no tab.
- An edit is read at the **next launch**; `Open app folder` finds the file. `Reset all settings…`
  deletes it: the default comes back at the restart (see *Reset All Settings*).
- **One tab**, after the catalog's eight — the snippet groups' after it (see *Snippet Groups*) —, over
  **one section**, `Special characters` (`MainForm.SpecialHeader`; `SpecialCharacters.Load` builds it,
  `MainForm.TabOf` / `SectionOf`, `FirstSpecialSection`). The window's minimum width counts it.
- **Hidden**: `Show special characters`, in the settings menu's *special characters* section, checked
  while shown, no confirmation, saved as `showSpecial` in `settings.json`
  (`SettingsFile.ReadShowSpecial`; missing or unreadable → shown). Hidden, the tab leaves the strip and
  its section the grid **and the search results** (`MainForm.SetShowSpecial`).
- **A special character is an `Emoji`** with `IsText` set (`SpecialCharacters.CreateCharacter`):
  - `Name` / `FrenchName` its names, capitalized; `EnglishTags` / `FrenchTags` its **aliases**, so the
    details panel shows them in both rows; `Hexcode` computed from its text (`U+00A9` in the copy
    button's tooltip).
  - **Search**: its names' words and its aliases are keywords (`EmojiCatalog.Keywords`); an alias
    holding a symbol is a symbol keyword (`<<`, `"`, `(c)`); **every alias** — and the character
    itself when it holds a symbol — is a character key: typed whole, it ranks the character first,
    like an emoji's characters. `<<` → «; `"` → « » “ ” „ ″; `tm` → ™; `1/2` → ½.
  - The search runs over the special characters **before** the catalog (`MainForm.OnSearchTextChanged`):
    a tie gives the text form first — `tm` gives ™ before the emoji ™️.
- **Inserted bare**, as written in the file — no `FE0E`: the catalog's ©️ ®️ ™️ carry `FE0F`, so they
  are other texts. Click, Enter, Ctrl+click and Ctrl+Enter insert it, the copy button copies it.
- **Counted** by the frequent tab like an emoji (`MainForm.OnEmojiUsed`), shown in its section among
  the emojis, its use count under it — so the search puts it first once used (see *Search Box* §
  *Ranking*); **no `Use as tray icon`** — its right-click menu starts with `Add to ▸`.
- **Custom groups**: `MainForm.emojisByText` holds the special characters after the catalog's emojis
  — a text the catalog has stays the catalog's emoji —, so a group shows them.
- **Drawn as text** (`EmojiRenderer.Render` with `asText`): monochrome, black, `Segoe UI`
  (`EmojiRenderer.TextFontFamily`) at `TextFontScale` (0.8) of the square, raised by
  `TextRaiseScale` — Segoe UI Emoji would draw © ® ™ in colour and take the rest from fallback fonts.
  The grid pre-renders them with the emojis, marked in the cache's key (`text:`), its `text=` line
  holding the font and scales (`EmojiBitmapCache.FormatVersion` 2); the details panel draws its large
  one the same way.
- An agent checking them from a script cannot click the tab (custom-drawn): it checks
  `SpecialCharacters.Load` and `EmojiSearch.Find` by reflection on the dll of a **copy** of the build
  folder (`APP_CONTEXT_BASE_DIRECTORY`, see *Reset All Settings*), and sees the tab by typing a search
  into the box (`WM_SETTEXT`) and capturing the window (`PrintWindow`).

## Snippet Groups

**Snippet groups** are named lists of **snippets** — short texts awkward to type, one character or several
(```` ```cs ````, `` ` ``, `=>`) —, one tab each after the special characters' (origin:
`workfiles/20261116-snippet-groups.md`). A snippet behaves like a special character, its drawing aside.

- **`snippet-groups.json`, next to the exe** (`Data/SnippetGroups.cs`), **the user's to edit**: `{ "groups": [ {
  "name", "icon", "snippets": [ { "text", "name", "frenchName", "aliases" } ] } ] }`, camelCase, the texts as
  themselves; comments and trailing commas are read. A group is a **flat list**, no families.
  - `name`: its tab's tooltip, its section's header and the key of its visibility.
  - `icon`: its tab glyph, a code point of Segoe Fluent Icons in hex, in the private use area (`E000`–`F8FF`);
    missing or otherwise → `SnippetGroups.DefaultIcon`, `E943` (*Code*).
- **Its default** is embedded (`Data/SnippetGroups.json`, `EmbeddedResource`): one group, **`Developer`** — the code
  blocks ```` ```cs ````, ```` ```js ````, ```` ```ts ````, ```` ```xml ```` first, then ```` ``` ````, `` ` ``,
  ```` ```json ````, ```` ```bash ````, ```` ```powershell ````, ```` ```sql ````, `~`, `|`, `\`, `{}`, `[]`, `=>`, `->`,
  `!=`, `&&`, `||`, `??` —, 21 snippets.
- **At launch** (`SnippetGroups.Load`), exactly as `special-characters.json` (see *Special Characters Tab*): missing →
  written from the default, then used — an existing install gets *Developer* too —; valid → used as it is, **never
  rewritten**; invalid — not JSON, or no `groups` list — → **kept as it is**, the default used in memory, a
  **warning** on the window's first show (`MainForm.InvalidSpecialText`, after the special characters' and the
  synonyms'); unreadable, or a folder that cannot be written → the default in memory, never an error.
- **Lenient inside a valid file**: a snippet without `text`, or whose text holds a line break, is left out — a
  snippet is **one line**: no line break is ever typed, so no chat app sends a message —; a text given twice, in its
  group or another, keeps its first entry; a group without a name, or left without a snippet, has no tab.
- An edit is read at the **next launch**; `Open app folder` finds the file. `Reset all settings…` deletes it and its
  `.tmp`: the default comes back at the restart.
- **One tab and one section per shown group**, after the special characters', in the file's order
  (`MainForm.ShownSnippetSections`, `FirstSnippetSection`); from the catalog on, every tab has one section, so
  `TabOf` / `SectionOf` map them 1:1. The window's minimum width counts the tabs.
- **Hidden** — no confirmation, the same setting both ways:
  - `Show snippet groups ▸`, the settings menu's *snippet groups* section (✂️, `MenuIcons.SnippetGroups`): every
    group, checked while shown; greyed while the file has none (`MainForm.FillShowSnippetGroups`).
  - `Hide group` in the **"…" button** of a group's header (`EmojiCategory.HasMenu`, 🙈), never in search mode
    (`MainForm.SnippetGroupOf`).
  - Saved as `hiddenSnippetGroups` in `settings.json`, the names (`SettingsFile.ReadHiddenSnippetGroups` /
    `WriteHiddenSnippetGroups`); missing or unreadable → every group shown. A name the file no longer has is ignored —
    a group renamed in the file comes back shown.
  - Hidden, its tab leaves the strip and its section the grid **and the search results**
    (`MainForm.SetSnippetGroupHidden`); its snippets keep counting, and a custom group or the frequent section still
    shows them.
- **A snippet is an `Emoji`** with `IsText` and `IsSnippet` set, built as a special character is
  (`SpecialCharacters.CreateText`): names, aliases as tags, keywords, symbol keywords, character keys — the text
  itself when it holds a symbol, so ```` ```cs ```` typed whole finds it first. Its **text's words holding a symbol**
  are **name symbol keywords** too, before its own (`SnippetGroups.CreateSnippet`; origin:
  `workfiles/20261117-apostrophe-backtick-synonym.md`): a typed part finds it — `=` → `=>` `!=`, `>` → `->` `=>`, `'` or
  `` ` `` → every code block (see *Search Box* § *Synonyms*, symbol groups); a special character's are left as they
  are. Searched **after the special
  characters, before the catalog** (`MainForm.SearchedSections`), near mode included. Inserted bare, counted,
  copied, put in a custom group (`emojisByText`, after the special characters) like a special character; **no `Use as
  tray icon`**.
- **Wide cells** (`UI/EmojiGridLayout.cs`, `Section.Spans`): a snippet takes as many cells as its text needs — its
  width in the snippets' font plus a cell's margin around an emoji (`EmojiGrid.SpansOf`, widths cached per font) —,
  at least 1, at most the section's columns. Rows are **packed**: a new row before an item that does not fit. Each
  item keeps its starting column: `CellBounds`, `HitTest` and `Insertion` read it; `Below` / `Above` go to the item
  of the next row covering the current one's **centre**; `MaxRows` counts the items its packed rows hold. A section
  without a snippet has no spans: one cell each, as before. Wherever a snippet shows — its group, the search results,
  the frequent section, a custom group.
- **Drawn straight** by the grid (`EmojiGrid.PaintSnippet`), never through the bitmap cache — nor pre-rendered, nor
  in the cache's key: `Segoe UI` at `TextFontScale` of the zoomed emoji size, in pixels (`EmojiGrid.SnippetFont`),
  centred, raised by `TextRaiseScale`, single line, an ellipsis when clamped; at the top of a captioned cell, its
  count under it.
- **Details panel**: its large view stays the square — the text shrunk to fit it (`EmojiRenderer.RenderSnippet`,
  GDI+), the panel's height unchanged.
- An agent checking them calls `SnippetGroups`, `SettingsFile`, `EmojiGridLayout`, `EmojiSearch.Find` and `AppReset`
  by reflection on the dll of a **copy** of the build folder (`APP_CONTEXT_BASE_DIRECTORY`), and sees the tab by
  running `MainForm` in its own `pwsh -Sta` process, typing a search (`n:cs`) into the box and capturing the window
  (`PrintWindow`).

## Sub-Categories

A **category** is a tab of the strip; a **sub-category** is a group of its emojis, shown as a **label
at the start of a row, its cells to its right** (origin: `workfiles/20261022-special-characters-tab.md`,
Iterations 11–14).

- **Which**: the catalog's seven categories — Emojibase's **subgroups** (*Smiling*, *Hand signs*,
  *Ground transportation*… 95 used) — and the special characters' one — its **families**. Never the
  frequent section, the custom groups nor the search results.
- **`EmojiCategory.SubCategories`**: each a `SubCategory` — its name and the index of its first emoji,
  running up to the next one's. `EmojiCatalog.Build` starts one at each emoji whose subgroup differs
  from the one before (an emoji `subgroups.json` does not place stays in the one before);
  `SpecialCharacters.Parse` one per family.
- **Two checkboxes** in the settings menu, no confirmation, applied at once — the sections replaced
  (`EmojiGrid.ReplaceCategories`), the grid back at the top unless a search is shown
  (`MainForm.AfterSectionsReplaced`):

  | Item | Section of the menu | Key in `settings.json` | Missing or unreadable |
  |---|---|---|---|
  | `Show emoji sub-categories` | *emoji categories*, between *custom groups* and *special characters* | `showEmojiSubcategories` | **off** |
  | `Show special character sub-categories` | *special characters*, after `Show special characters` | `showSpecialSubcategories` | **on** |

  Off, the category's section is given without them (`MainForm.ShownCatalogSections` /
  `ShownSpecialSections`, `SubCategories = null`): its emojis in one run, as before — the special
  characters every one in the file's order.
- **Shown**: the category's **header stays**; each sub-category starts a **new row**, its label at the
  start of its first row, its cells to the right; one longer than a row continues on the next rows,
  under the cells, the label column empty.
- **The label column** (`EmojiGrid.LabelWidth`, `EmojiGridLayout.Section.LabelWidth`): one width **per
  category** — the widest label of its own sub-categories, measured in the grid's font (cached,
  measured again after a change of font or DPI), plus `LogicalLabelGap` (12) —, so its rows' cells
  line up; another category's may be narrower or wider. At most a **third** of the grid's width, a
  longer label ending with an ellipsis. Labels grey (`SystemColors.GrayText`, darker
  on Acrylic), vertically centred on their first row. A section without sub-categories keeps its cells
  from the left edge, the full width.
- **Layout** (`UI/EmojiGridLayout.cs`): each section has its **rows** — the index of each row's first
  emoji (`Section.Breaks`: the sub-categories' starts) —, its left edge — after its own label column —
  and its column count, fewer in a labelled section; `CellBounds`, `LabelBounds`, `HitTest` (nothing on a label), `CellsIn`, `Below` /
  `Above` (the column index kept, a shorter row giving its last cell) and `Insertion` read them.
- **Emoji subgroups — `subgroups.json`** (`Data/EmojiSubgroups.cs`), a file of the emoji data set (see
  *Emoji Data*): Emojibase's `compact.json` has no subgroup. `{ "subgroups": [ { "key", "name",
  "frenchName" } ], "emojis": { "<hexcode>": <subgroup> } }`, a subgroup's number its index in the list
  — Emojibase's order. **Derived** from Emojibase's `en/data.json` (each emoji's subgroup) and the
  `messages.json` of English and French (the names; the English one shown, capitalized); two subgroups
  sharing an order keep the **last one listed** — Emojibase 17 gives `food-marine` and `food-sweet` both
  46, and its data puts the sweets there. Invalid → the set is invalid: no list, a subgroup without a key
  or a name, a number out of the list.
- The embedded copy is generated by `Data/Emojibase/New-Subgroups.ps1`
  ([CONTRIBUTING.md § Emoji data](CONTRIBUTING.md#emoji-data)); `Check for emoji updates…` derives it
  in the app (`EmojiSubgroups.Derive`). Both give the same file.
- An agent checking them cannot click the settings button: it writes `showEmojiSubcategories` /
  `showSpecialSubcategories` in the build's `settings.json` — restored afterwards —, launches the exe
  and captures the window; `EmojiSubgroups`, `EmojiDataFolder` and `EmojiGridLayout` are checked by
  reflection on the dll of a **copy** of the build folder.

## Search Box

The **search box** sits above the tab strip (`UI/MainForm.cs`); the matching and the ranking live in
`Data/EmojiSearch.cs` alone.

- **Keywords**: an emoji's name and tags, in **English and French at once**, no setting.
  `compact.en.json` is the list; `compact.fr.json`, joined by hexcode, only adds keywords. Both are
  embedded with `WithCulture="false"`: without it the `.en` / `.fr` in their names make MSBuild move
  them to satellite assemblies, out of the exe.
- **Matching**: case and diacritics ignored (`é` → `e`, `œ` → `oe`); the typed text is split at
  spaces, and an emoji is a result when every typed word is **contained** in a word of its keywords.
  The keywords' words are their letters and digits: every other character splits them.
- **Symbols**: a typed word holding a character neither a letter nor a digit (`?`, `:)`, `up!`) is
  looked for, with its symbols, in the emoji's **symbol keywords** (`Emoji.SymbolKeywords`): the
  words of its names and tags, split at spaces, that hold one (`?`, `+`, `up!`, `d’or`), and its
  emoticons — folded by `EmojiSearch.Fold`, the symbols kept, `’` read as `'`. None holds it → its
  letters-and-digits parts are looked for as if typed apart (`d'or` → `d`, `or`), as before symbols
  were searched.
- **Characters** (`Data/EmojiCharacters.cs`): the text an emoji shows, as typed — `1` for 1️⃣, `?`
  for ❓, `=` for 🟰, `OK` for 🆗, `月` for 🈷️. **One list written by hand**, keyed by the emoji's
  text without `FE0F`: Unicode's compatibility form gives only a few, and Emojibase lacks some
  (`=`, `$`). The catalog adds them to the emoji's tags, in both languages (see *Details Panel*).
- **Exact first** (origin: `workfiles/20261119-exact-match-priority.md`): the **exact** matches — every typed word
  matched by a character key or a whole keyword word (the `Character` or `Exact` tier below) — come before the
  **others** — a word start, a word containing it —, used or not. `é` → the letters E (whole word `e`) and € (alias
  `e`) before 😂 used, whose keywords only contain an `e`. Several typed words: exact only when every one is
  (`chat noi` → the others until *noir* is typed whole).
- **Used first**, inside each group: every emoji or special character that has a counter (see *Frequent Tab*)
  comes before every one without, in the frequent tab's order — the most used first, the most
  recently used between equals (`EmojiSearch.Find`'s `useOrder`, from `EmojiUsage.UseOrder`). One use is
  enough; `Remove from frequently used` takes it back. `c` → Ç first once used, though © matches better — both are
  exact; 😉 used (*clin d'œil*, a word start) comes after every exact one.
  The results show no use count. **Not in near mode** (see *Near Mode* below).
- **Ranking** — the unused ones of each group, and the used ones between equals —, in tiers: one of the emoji's **characters or emoticons**, typed whole (`Character`) →
  the whole word → its start → anywhere else; then the share of the word covered; then a name before
  a tag. Several typed words: the worst tier, then the lowest coverage, then the most name matches.
  Ties keep the catalog order. `caca` → 💩 before 🥜 *cacahuète*; `1` → 1️⃣ first, `:)` → 🙂 first.
  An emoji found through a **synonym** goes to a `Synonyms` section after them (see *Synonyms* below).
- **Every show** clears the box and focuses it (`OnVisibleChanged`), and brings the grid back to the
  top on its first emoji (see *Keyboard*). The placeholder is the native
  cue banner shown while focused (`EM_SETCUEBANNER`): `PlaceholderText` hides on focus, and the box
  always has it.
- **Search mode** (non-blank text, not near mode — see *Near Mode* below): the tab strip is `Greyed` (clicks ignored), the grid shows one
  `Search results` section (`No emoji found` when empty), then a `Synonyms` one while synonyms found some (see
  *Synonyms* below), and raises no `ActiveCategoryChanged`. No custom group's menu entry there: `MainForm.GroupOf` is
  null in search mode.
  Emptying the box while the window stays open brings the categories back at their previous scroll
  position; a show brings them back at the top.
- The ✕ next to the box is exactly as high as it: showing it must not move the tabs.
- An agent checking the search from a script sends `WM_SETTEXT` / `WM_KEYDOWN` to the box itself,
  never global keystrokes (`SendKeys`, `SendInput`): the window may not be in front, and the keys
  would land in another app.

### Near Mode

A text starting with **`n:`** or **`near:`** selects without filtering (origin:
`workfiles/20261105-near-mode.md`): `n:chien`, then ← / → to the other animals.

- **The prefix** (`EmojiSearch.NearTerm`): case ignored, the spaces before it and after the colon
  ignored; the **term** is the rest, trimmed. Any other text is a normal search. `MainForm.IsNearMode`
  / `IsFiltering` tell the two apart — every "is a search shown" test reads `IsFiltering`.
- **The grid stays in the category view**: no `Search results` section, the tab strip not greyed, its
  active tab following the scroll. The details panel highlights the term, the prefix left out.
- **The matches** (`MainForm.nearMatches`): the term searched as a normal search — same sections
  (special characters while shown, then the catalog), same ranking — **without** the used-first order
  (`Find` given no `useOrder`): `n:c` jumps to ©, the best match, even with Ç used. On every change of the text the
  selection goes to the **first** one (`MainForm.SelectNearMatch`), on its cell in the catalog's or the
  special characters' section — never a copy in the frequent section or a group —, its row brought to
  the **middle of the viewport**, clamped at the grid's ends (`EmojiGrid.SelectCentered`).
- **No match**, or an empty term (`n:`): the selection stays where it is, the grid does not move.
  Emptying the box from near mode leaves it there too — the categories were already shown.
- **F3 / Shift+F3** (`MainForm.StepNearMatch`): the next / previous match, **wrapping around**, from
  the box and the grid alike, counted from the last match jumped to — the arrows moving the selection
  away do not reset it. Outside near mode they do nothing.
- **Keys**: the box hands every navigation key to the grid at the first press, as an empty box does
  (see *Keyboard*). A character typed in the grid goes back to the box: the term changes, the
  selection jumps to its new first match.
- A section change while in near mode — sections rebuilt, sub-categories toggled — finds the match
  again where it now is.

### Synonyms

**Groups of equivalent words** widen the search (origin: `workfiles/20261106-search-synonyms.md`): a typed word
starting a word of a group also looks for the words of that group — `bag` and `bagnole` find 🚗 through `car`, `mdr`
😂 through `laugh` —, in a section of their own.

- **`synonyms.json`, next to the exe** (`Data/SearchSynonyms.cs`), **the user's to edit**: `{ "groups": [ ["car",
  "auto", "voiture", "bagnole"], … ] }`, a group an array of words, English and French mixed — the keywords are both
  at once —, or of **symbols** (see *Symbol groups* below). Comments and trailing commas are read.
- **Its default** is embedded (`Data/Synonyms.json`, `EmbeddedResource`): 83 groups of everyday words Emojibase lacks
  or spreads over other emojis — familiar French and English, feelings, abbreviations (`mdr`, `thx`, `bagnole`, `osef`)
  —, then one symbol group, `["'", "`"]`: the apostrophe for the backtick, awkward to type on AZERTY.
- **At launch** (`SearchSynonyms.Load`), exactly as `special-characters.json` (see *Special Characters Tab*): missing →
  written from the default (`.tmp` then a replace), then used; valid → used as it is, **never rewritten**; invalid —
  not JSON, or no `groups` list — → **kept as it is**, the default used in memory, a **warning** on the window's first
  show (`MainForm.InvalidSpecialText`, the file's name in it; after the special characters' when both are invalid, one
  box after the other); unreadable, or a folder that cannot be written → the default in memory, never an error.
- **Lenient inside a valid file**: a group that is not an array, or an entry that is not a string, is left out; an
  entry is **one word** once normalized (`EmojiSearch.Words`: letters and digits, case and diacritics ignored), or
  **one symbol** — one character, neither a letter, a digit nor a space, once trimmed and folded (`’` read as `'`) —:
  an entry giving neither (`pomme de terre`, `:)`, `<<`, `d'or`) is left out; a group keeps its words when it has two at
  least, its symbols likewise — a group may hold both —; a word or a symbol given twice counts once.
  `SearchSynonyms.GroupCount` counts the groups of words, `SymbolClassCount` the classes of symbols.
- **Symbol groups** (`SearchSynonyms.Canonical`; origin: `workfiles/20261117-apostrophe-backtick-synonym.md`): the
  symbols of a group are **one character** for the search — no alternative, no `Synonyms` section. Groups sharing a
  symbol are joined into one class; every symbol of a class is read as its **first** in the file, on **both sides**: the
  typed words (`EmojiSearch.TypedWords`), the emojis' character keys and symbol keywords (`SearchSynonyms.KeysOf`, cached
  per emoji), and the highlight's folded text (`MatchSpans`). So `'` and `` ` `` find each other's emojis as **direct
  matches**, ranked by the usual keys: `'` → `‹ › ‘ ’ ′` (alias `'`), `` ` ``, `″`, ```` ``` ```` then every code block,
  then the catalog's apostrophes (*o’clock*); `` ` `` the same. One character for one: the highlight's positions stay
  right. An existing `synonyms.json` — never rewritten — lacks the default's group until the user adds it or resets.
- An edit is read at the **next launch**; `Open app folder` finds the file. No settings item. `Reset all settings…`
  deletes it: the default comes back at the restart (see *Reset All Settings*).
- **The trigger** (`SearchSynonyms.AlternativesOf`): a typed word **without symbol**, folded, of at least **2 letters**
  (`SearchSynonyms.MinPrefixLength`), that **starts** a word of a group, or equals it — `bag` starts `bagnole`; `b`
  expands nothing. Its **alternatives** are the words of every group holding such a word — `bag` also gets the group of
  `bague` —, not transitive beyond that.
- **Matching** (`EmojiSearch.Find`, given the loaded `SearchSynonyms`): a typed word's own match first — characters,
  symbols, keywords, as above —; **none** → an alternative equal to a **whole keyword word** (`car` never finds
  `cardigan`), counted as a tag's whole word. An emoji is a result when every typed word matches, on its own or through
  a synonym.
- **Two lists** (`SearchResults`): `Direct` — every typed word matched on its own —, then `ViaSynonyms` — a typed word
  matched only through a synonym —; each ranked by the keys above, the exact ones first in each — a synonym counting as
  a whole word —, then the used ones first in each group, an emoji in one list only.
- **Two sections** in search mode (`EmojiGrid.ShowSearchResults`): `Search results`, `No emoji found` when empty —
  **kept** even when synonyms found some —, then **`Synonyms`** (`EmojiGrid.SynonymsHeader`) while it holds an emoji:
  the real results never mix with them — `bag` → 👜 in the results, 🚗 in `Synonyms`. The selection goes to the grid's
  first emoji, the first synonym when the results are empty.
- **Near mode** jumps through both lists, the direct matches first (`SearchResults.All`); the special characters are
  searched with the catalog, their synonym matches in the same section.
- **Highlight** (`EmojiSearch.MatchSpans`, `EmojiDetailsPanel.Synonyms`): the alternatives of each typed word are
  highlighted as **whole words** in the names, tags and emoticons, next to what the typed text matches — `bag` on 🚗
  highlights `car`.
- **The details panel's synonyms row** (see *Details Panel*): the emoji's own synonyms
  (`SearchSynonyms.SynonymsOf`) — the other words of every group holding one of its keyword words, its keyword words left
  out, in the file's order, cached per emoji —, then the **symbols** of every class holding one of its character keys
  that is itself one symbol (an alias or its text, typed whole), its own left out: `` ` `` → `'`, `‘` / `’` → `` ` ``. A
  symbol only inside a keyword (*o’clock*, ```` ```cs ````) adds nothing.
- An agent checking them calls `SearchSynonyms.Parse` / `Load` / `AlternativesOf` / `SynonymsOf`, `EmojiSearch.Find` /
  `MatchSpans` and `AppReset` by reflection on the dll of a **copy** of the build folder (`APP_CONTEXT_BASE_DIRECTORY`,
  see *Reset All Settings*), and sees the sections and the row by typing a search into the box (`WM_SETTEXT`) and
  capturing the window (`PrintWindow`).

## Keyboard

One emoji of the grid is the **selection** (`UI/EmojiGrid.cs`), framed in the accent colour
(`SystemColors.Highlight`). The mouse moving over an emoji selects it; the keyboard moves it. Enter
inserts it, wherever the keyboard is.

The keyboard has **two places**: the search box, focused on every show, and the grid, which gets the
focus only from a navigation key in the box — ↓, ← / → at the text's edge, or any of the grid's while
the box is empty — it is
not selectable, a click never focuses it. `MainForm.ProcessCmdKey`
routes the keys; the target cells are computed by `UI/EmojiGridLayout.cs` alone.

| Focus | Key | Does |
|---|---|---|
| Search box, with text | ← / →, Home / End | The text caret — ← / → at the text's edge aside, next row |
| Search box, with text | ← with the caret at the start of the text, → at its end — no text selected, no modifier | As in the grid, from the selection, and the grid gets the keyboard — even when the selection cannot move; no result → nothing, the keyboard stays in the box |
| Search box, with text | ↓ | As in the grid, from the selection — one row down —, and the grid gets the keyboard — even when the selection cannot move; no result → nothing, the keyboard stays in the box |
| Search box, with text | Page Up / Page Down, Tab / Shift+Tab | Ignored |
| Search box, empty | ← / →, ↑ / ↓, Home / End, Ctrl+Home / Ctrl+End, Page Up / Page Down, Tab / Shift+Tab | As in the grid, from the selection, and the grid gets the keyboard — even when the selection cannot move. ↑ on the grid's first row → nothing, the keyboard stays in the box |
| Search box, near mode (`n:` / `near:`) | ← / →, ↑ / ↓, Home / End, Ctrl+Home / Ctrl+End, Page Up / Page Down, Tab / Shift+Tab | As with an empty box: in the grid, from the selection, and the grid gets the keyboard (see *Search Box* § *Near Mode*) |
| Search box | Menu key, Shift+F10 | The box's own menu (Cut, Copy, Paste…) |
| Grid | ← / → | Previous / next emoji, across rows and categories |
| Grid | ↑ / ↓ | One row up / down, same column, across categories; a shorter row → its last emoji. ↑ on the grid's first row → back to the search box |
| Grid | Home / End | First / last emoji of the selection's category |
| Grid | Ctrl+Home / Ctrl+End | First / last emoji of the grid |
| Grid | Page Up / Page Down | As many rows as the viewport holds, stopping on the first / last row |
| Grid | Tab / Shift+Tab | First emoji of the next / previous category, its header at the top; wraps around. Ignored in search mode |
| Grid | A character, Backspace | Back to the search box, the key typed into it |
| Grid | Menu key, Shift+F10 | The selection's right-click menu, under its cell (scrolled into view first), its first enabled item highlighted (`EmojiGrid.OpenSelectionMenu`) |
| Both | Enter | Inserts the selection (nothing when there is none, or when it is in the group in reorder mode) |
| Both | Ctrl+Enter | As Enter, the window kept open, the keyboard staying where it is (see *Keep-Open Insertion*) |
| Both, near mode | F3 / Shift+F3 | The next / previous match, wrapping around (see *Search Box* § *Near Mode*) |
| Both | Esc | Ends the reorder mode; otherwise clears the box; already empty → hides the window |

- **Empty** means no character at all (`TextLength == 0`): a box holding only spaces is *with text*,
  its caret still has somewhere to go. The empty box's keys are the ones `EmojiGrid.MoveSelection`
  answers (`EmojiGrid.IsNavigationKey`); Enter, Esc and the Menu key / Shift+F10 keep their rows.
- **The text's edge**: the caret at the start (`SelectionStart == 0`) for ←, at the end
  (`SelectionStart == TextLength`) for →, with `SelectionLength == 0`. A selected text first collapses
  as Windows does it — the next press at the edge leaves the box. Shift+← / → and Ctrl+← / → never
  leave it: they edit the text.
- **Where the selection goes**: every show → the grid's first emoji, scrolled to the top; every
  change of the search text → the first result; emptying the box → the first emoji in view; a tab
  click or Tab → the category's first emoji. Anything else leaves it alone.
- A keyboard move scrolls the least that shows the selected cell. **Only a real mouse move selects**:
  Windows also sends `WM_MOUSEMOVE` when the content scrolls or the window appears under a still
  cursor, so `EmojiGrid` compares the cursor's screen position with the last one seen — reset on
  every show.
- **No tooltip** on the grid's emojis: the details panel shows the selection's name, whether the
  mouse or the keyboard moved it.
- An agent checking the keys from a script **posts** `WM_KEYDOWN` to the focused control (`SendMessage`
  skips `ProcessCmdKey`); a window that is not in front has no focus — post it `WM_ACTIVATE` first
  rather than taking the foreground. The check instance also answers Win+;: while it runs, the
  user's Win+; may open it.

## Details Panel

Docked at the bottom of the window, under the grid (`UI/EmojiDetailsPanel.cs`), custom-drawn. It shows
the grid's **selection**: `EmojiGrid.SelectedEmojiChanged` tells `MainForm`, raised whenever the
selected emoji changes — the same cell may hold another emoji once the sections change.

- **Left**: the emoji at 48 logical pixels times the emoji zoom (see *Emoji Zoom*), through the panel's
  own `EmojiRenderer` (the grid's cache renders at the grid's size only); under it its **emoticons** (Emojibase `emoticon`, a string or an
  array), only for the few emojis that have some.
- **Middle**: one **row per language**, a thin line between them — the English row always, the
  French one while `showFrench` (settings menu, `Show French names`; default on). A row: the flag,
  then the name in bold (the French name capitalized like the English one), then **every tag**,
  joined with `, ` and **wrapped** at spaces — never truncated, never an ellipsis. The names of both
  rows line up after the widest flag.
- **Synonyms row**, last, after the same thin line, while the emoji has synonyms (see *Search Box* § *Synonyms*),
  whatever the search and the French row: a `≈` in the flags' column, then the synonyms joined with `, `, **italic**
  grey, wrapped under one another after the names' indent — never at the level of a name or a tag. The search
  highlights the **typed words** there, not their alternatives (they are the row's own words).
- **Characters among the tags**: the emoji's characters (see *Search Box*) end both rows' tags, each
  row skipping one it already holds, case ignored (❓ already has `?`, 🆗 `ok`) — the French row only
  when the French data has the emoji.
- **Flags**: images embedded in the exe (`UI/Flags/`, `us` and `fr`, 1× and `@2x`, the 2× one above
  144 DPI), drawn at 12 logical pixels high with a thin edge — Segoe UI Emoji has no flag glyphs.
  Generated from the public-domain flag designs, never downloaded.
- **Right**: the **copy button**, the copy glyph only (Segoe Fluent Icons `E8C8`). Its tooltip is the
  emoji's **first code point** (`U+1F602`; a sequence shows its first one). A click copies **the
  emoji itself** to the clipboard as text (`Clipboard.SetText`), in its skin tone; the glyph turns into a check mark
  (`E73E`) for about a second. A copy neither hides the window nor counts as a use. A clipboard held
  by another app copies nothing and shows no check mark. Under it, the **tone swatch** (see *Skin
  Tones*).
- The emoji drawn large and copied is its **shown text** (see *Skin Tones*); the names and tags are
  the base emoji's — Emojibase gives the variants none.
- **Height**: fixed, the one the emoji with the **most text** needs at the window's width, French row
  included while shown, synonyms row included (`EmojiDetailsPanel.HeightFor`, over the whole catalog, word widths cached),
  and at least the right column's — the button, then the tone swatch when the catalog has variants or
  `Always show skin tone` is on, then the zoom's line, always kept (see *Emoji Zoom*) — and the emoji's,
  zoomed:
  moving the selection never moves the grid. `MainForm.OnLayout` fits it **before** the docking
  places the controls — set during it, the grid would keep the old space. The window's minimum
  height is 240 logical pixels plus the panel's height.
- **Search highlight**: while the search box holds text, the characters it matches in the names,
  the tags and the emoticons are highlighted in `highlightColor` (settings menu, `Highlight color…`, which shows it as a
  swatch; `#RRGGBB` in `settings.json`; default fluorescent yellow `#FFFF00`), the text keeping its
  colour. Exactly the
  matched characters, every occurrence, matched as the search matches (`EmojiSearch.MatchSpans`:
  accents and case ignored, inside one word). A typed word holding a symbol is highlighted whole
  where the text holds it (`?`, `d’or`), its letters-and-digits parts elsewhere. The **synonyms** of each typed word are
  highlighted too, as whole words (see *Search Box* § *Synonyms*).
- **No selection** (a search with no result): the panel stays, empty, at the same height.
- The panel is not selectable: a click on it leaves the keyboard where it was.

## Skin Tones

The emojis Emojibase gives skin-tone variants (`skins`) — people, hands, body parts: 330 of them — are
shown, inserted and copied in a **skin tone**: their own when they have one, else the **default
tone**. `Data/SkinTone.cs` holds the tones and the resolution, `SkinTones.ShownText` alone.

- **Six tones** (`SkinTone`): `None` — the yellow emoji —, then Unicode's five modifiers
  (`1F3FB`–`1F3FF`): `Light`, `MediumLight`, `Medium`, `MediumDark`, `Dark`. In the files: `none`,
  `light`, `medium-light`, `medium`, `medium-dark`, `dark`. Swatch colours: Fluent Emoji's yellow
  and skin colours (`SkinTones.ColorOf`).
- **Variants** (`Emoji.Variants`, read by `EmojiCatalog`): one per entry of `skins`, its text as
  Emojibase gives it — never composed: 🤝's mixed variants use other code points —, its tones read
  from the modifiers it holds (`SkinTones.TonesOf`): one → the same for both persons, two → first
  then second. A variant with none or more is left out. The variants have no tags: the emoji keeps
  its names and keywords; the search finds the base emojis only, shown in their tone.
- **Two-person emojis** (`Emoji.IsTwoPerson`: a variant with two different tones — 🤝, 🧑‍🤝‍🧑, the
  couples, 19 of them): a tone per person. Unicode has no "one yellow, one toned".
- **The shown text** — what the grid draws (`EmojiGrid.ShownText`), what is inserted, what the
  details panel draws and copies, what `Use as tray icon` takes — is the variant of the emoji's own
  tone, else of the default one (`skinTone`) — for both persons of a two-person emoji; the emoji
  itself for `None`, or when no variant holds the tones.
- **Base text everywhere else**: the counters (`usage.json`), the custom groups
  (`custom-groups.json`) and the own tones are keyed by the emoji's own text — a use of 👍🏽 counts
  for 👍; the menus act on it. Only the tray emoji keeps the toned text (see *Window and Tray Icon*).
- **Pre-render**: every variant is pre-rendered once, after the base emojis (`EmojiGrid`'s list): the
  list, and so the cache's key, never moves with the tones — a tone change is drawn at once
  (`MainForm.OnTonesChanged`: the grid invalidated, the details panel's emoji rendered again).

### Default tone

- **The tone swatch**, in the details panel under the copy button, as large as it: the default tone's
  colour in a circle (yellow for `None`), on the copy button's hover colour while hovered; its tooltip
  `Skin tone: Medium`.
- **When it shows** (origin: `workfiles/20261009-always-show-skin-tone.md`): **whatever the
  selection** while `Always show skin tone` is on — an emoji without variants, no selection at all (a
  search with no result: alone in the empty panel, at its place under the copy button's) —, else only
  while the selection has variants (`EmojiDetailsPanel.AlwaysShowTone`, `ShowsTone`). Shown, it is
  always clickable.
  - **`Always show skin tone`**, a checked item in the settings menu's *details panel* section after
    `Highlight color…`: **on by default**, applied at once, saved as `alwaysShowSkinTone` in
    `settings.json` (`SettingsFile.ReadAlwaysShowSkinTone`; missing or unreadable → on).
  - The panel keeps the swatch's room while the catalog has variants **or** the setting is on — so
    with emoji data holding no variant, the swatch still shows while it is on, and toggling it then
    changes the panel's height (`RequestHeight`); with variants, toggling never moves the grid.
- A click opens a **drop-down menu** under it, its right edge on the swatch's (`MainForm.ShowToneMenu`,
  built for one show, like the settings menu): the six tones — `No tone`, `Light` … `Dark` —, each
  with its swatch (`MainForm.SetSwatch`), the default one checked, the highlighted one previewed (see
  *Preview* below). A choice sets the default tone at
  once and saves it as `skinTone` in `settings.json` (`SettingsFile.ReadSkinTone`; missing or unknown
  → `None`). The panel only raises `ToneSwatchClicked`.
- **One tone for every emoji with variants**: both persons of a two-person emoji take it; a mixed
  pair is an own tone. An emoji with a tone of its own **keeps it** when the default changes.
- The swatch shows the **default** tone, not the selection's own: the emoji drawn large shows the
  tone in use.
- Mouse only: the panel is not selectable; the keyboard reaches an emoji's own tone through its
  right-click menu.

### Own tone

- **`Skin tone ▸`**, in an emoji's right-click menu after `Use as tray icon`, only on an emoji with
  variants, in every section — search results included (`MainForm.CreateSkinToneMenu`). Each tone
  item shows its swatch (`MainForm.SetSwatch`).

  | One-person emoji | Two-person emoji |
  |---|---|
  | `Use default tone` — checked while it has no own tone | `Use default tone` — same |
  | separator | `No tone` — checked while its own tone is `None` |
  | `No tone`, `Light` … `Dark` — its own one checked | separator |
  | | `First person ▸`, `Second person ▸` — the five tones each, its own pair checked |

- A person's tone keeps the other person's **shown** tone, or takes the same one while the emoji is
  shown yellow. No confirmation; the window stays. The highlighted item is previewed (see *Preview*
  below).
- **`skin-tones.json`**, next to the exe (`Data/SkinToneChoices.cs`): a JSON object keyed by the
  emoji's own text, the value a tone (`"medium"`, `"none"`) or a pair (`["light", "dark"]`), the
  emojis as themselves (`EmojiUsage.ReadableEmojis`). Read once at launch — missing or invalid → no
  own tone. Written after each change, through `skin-tones.json.tmp` then a replace; a folder that
  cannot be written keeps the tones in memory. A value that cannot be read, and an emoji the catalog
  no longer has, stay in the file and are ignored.
- An agent checking the tones cannot click the details panel nor the menus from a script
  (custom-drawn): it checks `SkinTones`, `SkinToneChoices`, `SettingsFile` and `EmojiCatalog` by
  reflection on the dll of a **copy** of the build folder (`APP_CONTEXT_BASE_DIRECTORY`, see *Reset
  All Settings*), and sees the swatch by writing `skinTone` in the build's `settings.json`, launching
  the exe, typing a search into the box (`WM_SETTEXT`) and capturing the window (`PrintWindow`).

### Preview

Both skin-tone menus — the tone swatch's and `Skin tone ▸` with its person submenus — **preview** the
tone of the highlighted item, live, before anything is chosen (origin:
`workfiles/20261010-skin-tone-hover-preview.md`).

- **The highlight**: an item becoming its menu's highlighted one — the mouse over it, or the arrow
  keys reaching it (`ToolStripItem.SelectedChanged`, `MainForm.PreviewWhileHighlighted`) — sets the
  preview to the tone a click on it would save: the swatch menu's tone as the default tone; in
  `Skin tone ▸`, that tone or pair as the emoji's own — the pair a person's tone would make, `Use
  default tone` showing the emoji in the default tone. Any other item, or none → the real tones.
- **One preview at a time** (`MainForm.tonePreview`: `DefaultTonePreview` / `OwnTonePreview`, owned
  by its item), read by `MainForm.ShownText` alone: a default-tone preview applies to every emoji
  with variants **without an own tone**, an own-tone preview to its emoji only. An item losing the
  highlight clears it only while it still owns it — the next item may already have set its own.
- **What follows** (`MainForm.SetTonePreview` → `OnTonesChanged`): the grid, the details panel's
  emoji — the selection, the right-clicked emoji for `Skin tone ▸` — and, for the default tone, the
  tone swatch (`EmojiDetailsPanel.DefaultTone`, its tooltip with it). A preview ends the copy
  button's check mark, like any tone change.
- **Never saved**: `skinTone` and `skinToneChoices` keep the real tones; `settings.json` and
  `skin-tones.json` are written by a click only, as before. The menus' check marks, `Use as tray
  icon`, the insertion and the copy read the real tones — none of them runs while a menu is open.
- **The menu closing** clears the preview (`Closed`): without a click — Esc, a click elsewhere, the
  window hiding — the real tones are drawn again; after a click, they already are the clicked one.
- An agent cannot check the preview from a script: the menus open from the custom-drawn grid and
  details panel (see *Own tone* above). It is checked by hand.

## Icons

Every **action and toggle** of every menu shows an icon in front of its text, a **colour emoji** (origin:
`workfiles/20261106-menu-icons.md`, modelled on Image Grid Fusion's), one definition, `UI/MenuIcons.cs`.

- **Which entries**: the actions and toggles of the settings menu, an emoji's right-click menu, the "…" menus of the
  frequent section and of a group, the tray icon's menu — and every submenu naming a subject (`Show groups ▸`,
  `Show snippet groups ▸`, `Window opacity ▸`, `Acrylic veil ▸`, `Add to ▸`, `Skin tone ▸`, `First person ▸` / `Second person ▸`) —, a new one
  included. Never a submenu's **values** (the percentages, `Acrylic`, the group names, `Use default tone`, the tones).
  A **colour item** keeps its swatch (shared RULES.md § Colour Items), the tones theirs.
- **One meaning, one icon**: a `MenuIcons` constant per meaning, shared by every entry showing it — the frequent tab's
  star ⭐ for `Show frequently used`, the custom tab's heart ❤️ for `Show groups ▸` and `Add to ▸`, 🎨 for both skin-tone
  entries, 🗂️ for both sub-category toggles, 🙈 for both `Hide …`, ➖ for both `Remove …`. A new entry takes the
  constant of its meaning, or adds one. **`Use as tray icon`** shows the right-clicked emoji itself, as shown — what
  the tray icon would show.
- **Drawn in colour by Direct2D** (`EmojiRenderer`, flag images included — `Show French names` 🇫🇷): GDI draws Segoe UI
  Emoji in one colour. Rendered at **four times** the icon's side, then scaled down to **16 logical pixels in device
  pixels** (`MenuIcons.Get`) — never a 16 px bitmap stretched —, each (emoji, size) once, kept in memory for the app's
  life, on the UI thread. Nothing written on the disk.
- **Set on an item** with `MenuIcons.Set`: `ImageScaling = None`, a copy of the icon disposed with the item; set again
  with the same emoji and size, nothing changes. A menu built for one show sets its icons when it is built, at the
  window's DPI (`MenuIcons.SizeFor(this)`); the settings menu at each opening, as its swatch, so it follows the
  monitor; the tray icon's menu at each opening, at the small-icon size, as the tray icon itself.
- **A hosted control** (`Emoji zoom`, a `ToolStripControlHost`) has no image: `MenuIcons.SetHostIcon` registers its
  icon, drawn in the image margin, centred on its row, by the menu's renderer `MenuIcons.MenuRenderer` — WinForms'
  default renderer otherwise.
- **Checked toggles**: WinForms' default look — the icon framed in place of the ✓. **Disabled** entries: their icon
  greyed by WinForms.
- An agent checking the icons cannot click the settings button nor the grid: it runs `MainForm` in its own `pwsh -Sta`
  process on a **copy** of the build folder (see *Emoji Zoom*), opens the menus by reflection (`settingsMenu.Show`,
  `EmojiGrid.OpenSelectionMenu`, `ShowSectionMenu`) and draws each one with `DrawToBitmap` — a screen capture shows
  nothing while the session is locked.

## Repository Docs

The repository's docs — the French versions (`README.fr.md`, `GLOSSARY.fr.md`) kept in step with
the English ones, the language line, one place per fact — follow the rules shared by every
mini-app: `../CLAUDE.md` § Repository Docs.
