# Snippet Groups

> Working document — named groups of texts hard to type (```` ```cs ````, ```` ``` ````, `` ` ``…), each its own
> tab, kept in a JSON file the user edits, each one hideable; a default *Developer* group.
> This file is the source of truth for the planned work until implemented,
> then the log of every adjustment made to it afterwards.

---

## Overview

The special characters' tab (`special-characters.json`, its families as sub-categories) offers single characters hard
to type. The user wants the same for **named groups of texts** — a "snippet" being any short text, one character or
several (```` ```cs ````) —:

- **One tab per group**, after the special characters' tab, in the file's order.
- **A JSON file next to the exe, the user's to edit** (`snippet-groups.json`), with an embedded default holding one
  group, *Developer*.
- **Each group hideable** from the settings menu, saved in `settings.json`.
- **Wide cells**: a snippet longer than a cell spans as many cells as its text needs, drawn at the special
  characters' size.

A snippet behaves like a special character everywhere else: inserted, searched, counted among the frequent ones, put
in a custom group, copied, shown in the details panel.

Relevant components (from the exploration):

| Area | Where | Note |
|---|---|---|
| Loading | `Data/SpecialCharacters.cs` (`Load`, `Parse`, `CreateCharacter`) | The model: missing → written from the default; invalid → kept, default in memory, warning |
| Tabs ↔ sections | `UI/MainForm.cs` (`CreateTabs`, `TabOf`, `SectionOf`, `FirstSpecialSection`, `SpecialSectionCount`, `ShownSpecialSections`) | Written for **exactly one** trailing special section: `TabOf` maps every section at or after it to one tab |
| Search | `MainForm.OnSearchTextChanged`, near mode's `SelectNearMatch` | Special sections searched before the catalog; `SelectNearMatch` scans `specialCategory` only |
| Lookup by text | `MainForm.emojisByText`, `offered` | First wins: the catalog, then the special characters |
| Layout | `UI/EmojiGridLayout.cs` | Every cell `CellSize` wide: index → (row, column) arithmetic in ~8 methods |
| Drawing | `UI/EmojiGrid.OnPaint`, `Drawing/EmojiBitmapCache.cs` | The cache and its atlas are square-only |
| Reset | `Data/AppReset.cs` | One row per file the app writes |
| Settings | `Data/SettingsFile.cs` | One key per setting |

---

## Snippet Groups File

- **`snippet-groups.json`, next to the exe** (`Data/SnippetGroups.cs`, `SnippetGroups.FileName`), **the user's to
  edit**. Shape, camelCase, the texts as themselves, comments and trailing commas read:

  ```json
  {
    "groups": [
      {
        "name": "Developer",
        "icon": "E943",
        "snippets": [
          { "text": "```cs", "name": "C# code block", "frenchName": "bloc de code C#", "aliases": ["cs"] }
        ]
      }
    ]
  }
  ```

  - `name` — the tab's tooltip and the section's header; also the key of its visibility (see *Hiding* below).
  - `icon` — the tab glyph (see *Tabs* below).
  - `snippets` — a **flat list**, no families: each one like a special character's entry, `text` (any text on **one
    line**), `name`, `frenchName`, `aliases`.
- **Its default** is embedded (`Data/SnippetGroups.json`, `EmbeddedResource`): one group, *Developer* (see *Developer
  Group* below).
- **At launch** (`SnippetGroups.Load`), exactly as `special-characters.json`:

  | The file | Does |
  |---|---|
  | Missing | Written from the embedded default (`.tmp` then a replace), then used — so an existing install gets *Developer* too |
  | Valid | Used as it is — **never rewritten** |
  | Invalid — not JSON, or no `groups` list | **Kept as it is**; the embedded default used in memory; a **warning** on the window's first show (`MainForm.InvalidSpecialText`, after the special characters' and the synonyms' ones) |
  | Unreadable, or a folder that cannot be written | The embedded default in memory — never an error |

- **Lenient inside a valid file**: a snippet without `text`, or whose text holds a line break (`\r`, `\n`), is left
  out; a text given twice — in the same group or
  another — keeps its first entry; a group without a name, or without any snippet, has no tab; missing names and
  aliases are empty.
- An edit is read at the **next launch**; `Open app folder` finds the file. `Reset all settings…` deletes it and its
  `.tmp` (`AppReset` rows): the default comes back at the restart.

---

## Tabs

- **One tab per shown group**, after the special characters' tab — the last ones —, in the file's order;
  one section each, its header the group's name. The window's minimum width counts them (`CategoryTabStrip`
  already adds a fixed width per tab).
- **The glyph**: `icon`, a Segoe Fluent Icons code point in hex (`E943`, *Code*) — the tab glyphs are monochrome,
  drawn with GDI. Missing, not hex, or out of the icon fonts' private use area (`E000`–`F8FF`) → a default glyph
  (`SnippetGroups.DefaultIcon`, `E943` too).
- **Mapping** (`MainForm`): the single special section becomes a run of *text sections* — the special characters'
  one (when shown) then each shown group's — every one with its own tab: `TabOf` / `SectionOf` map them 1:1,
  `FirstSpecialSection` starts the run, `SnippetSectionCount` counts the shown groups. `SelectNearMatch` scans every
  text section.

---

## Hiding

- **`Show snippet groups ▸`**, in a new settings-menu section *snippet groups* right after *special characters*:
  every group of the file, **checked while shown**; a click hides it or shows it again, no confirmation. Greyed while
  the file has no group. Icon: a `MenuIcons` constant of its own (✂️).
- **Saved** in `settings.json` as `hiddenSnippetGroups`, an array of group names (`SettingsFile.ReadHiddenSnippetGroups`
  / `WriteHiddenSnippetGroups`); missing or unreadable → every group shown. A name the file no longer has stays in the
  list and is ignored — a group renamed in the file comes back shown.
- **Hidden**: its tab leaves the strip, its section the grid **and the search results**; its snippets' counters keep
  counting, and a custom group or the frequent section still shows them (as a hidden special characters' tab does).
- A toggle replaces the text sections (`EmojiGrid.ReplaceCategories`) and the tabs (`UpdateTabs`), then
  `AfterSectionsReplaced`, as `SetShowSpecial` does.
- **"…" button** at the right end of a group's section header (`EmojiCategory.HasMenu`, as the custom groups'): one
  item, `Hide group` (🙈, the `MenuIcons` constant of both `Hide …`), no confirmation — the same setting as the
  settings menu's item. Never in search mode. Shown again from `Show snippet groups ▸` only.

---

## Snippets

A snippet is an `Emoji` with `IsText` and `IsSnippet` set, created as a special character is
(`SpecialCharacters.CreateText`, shared):

- **Search**: its names' words and aliases are keywords; an alias holding a symbol is a symbol keyword; every alias —
  and the text itself when it holds a symbol (```` ```cs ````) — is a character key. The shown groups are searched
  **after the special characters, before the catalog**.
- **Inserted bare**, as written in the file, through `SendInput` / `KEYEVENTF_UNICODE` like any emoji — Enter, click,
  Ctrl+Enter, Ctrl+click. One line only: no line break is ever typed, so no chat app sends a message.
- **Counted** by the frequent tab, keyed by its text; first in the search once used.
- **Custom groups**: `emojisByText` holds the snippets after the special characters — a text the catalog or the
  special characters already have stays theirs.
- **No `Use as tray icon`** (`IsText`). **Copy button** copies the text; its tooltip the first code point.
- **Details panel**: names, aliases and synonyms rows as for a special character. Its large view stays the
  **square**: a text wider than 95 % of it is shrunk to fit (`EmojiRenderer.RenderSnippet`, GDI+), the panel's
  height unchanged.

---

## Wide Cells

- **Span**: a text item whose drawn width — Segoe UI at `TextFontScale` of the emoji size, plus a cell's margin
  around an emoji (`CellSize − EmojiSize`) — exceeds a cell takes `ceil(width / CellSize)` cells, at least 1, at most the section's column count (a narrow window clamps
  it; the text then ends with an ellipsis).
- **Layout** (`UI/EmojiGridLayout.cs`): a new `Section.Spans` (null for an all-square section, so the emoji sections
  keep their arithmetic). Rows are **packed** by cumulative span — a row break before an item that does not fit —,
  `Breaks` still starting the sub-categories' rows. Each row keeps its items' x offsets:
  - `CellBounds`, `HitTest`, `Insertion` read the offsets;
  - `Below` / `Above` go to the item of the next / previous row whose x range holds the current cell's **centre**;
  - `MaxRows` (frequent section) counts the items packed into its rows, not `MaxRows × Columns`.
- **Drawn directly** in `EmojiGrid.OnPaint`, not through the bitmap cache: every snippet is plain monochrome text,
  `Glass.DrawText` / `TextRenderer` with a Segoe UI font in pixels at `TextFontScale` × the zoomed emoji size,
  centred, raised by `TextRaiseScale` — matching the special characters' look. No green cell, no atlas change, no
  `FormatVersion` bump; the snippets are left out of the pre-render list (`offered`).
- **Applies wherever a snippet shows**: its group's section, the search results, the frequent section, a custom group.
  The special characters keep their square cells and the cache. The selection frame, hover and reorder bar follow the
  wide cell.

---

## Developer Group

The embedded default's one group, **`Developer`**: texts awkward on an AZERTY keyboard (dead keys, AltGr), in this
order — the code blocks ```` ```cs ````, ```` ```js ````, ```` ```ts ````, ```` ```xml ```` first, as asked:

| Text | Name | Aliases |
|---|---|---|
| ```` ```cs ```` | C# code block | `cs`, `csharp` |
| ```` ```js ```` | JavaScript code block | `js`, `javascript` |
| ```` ```ts ```` | TypeScript code block | `ts`, `typescript` |
| ```` ```xml ```` | XML code block | `xml`, `html` |
| ```` ``` ```` | code block | ```` ``` ````, `code` |
| `` ` `` | backtick | `` ` ``, `backtick`, `grave` |
| ```` ```json ```` | JSON code block | `json` |
| ```` ```bash ```` | Bash code block | `bash`, `sh` |
| ```` ```powershell ```` | PowerShell code block | `powershell`, `ps` |
| ```` ```sql ```` | SQL code block | `sql` |
| `~` | tilde | `~`, `tilde` |
| `\|` | vertical bar | `\|`, `pipe` |
| `\` | backslash | `\`, `backslash` |
| `{}` | braces | `{}`, `{`, `braces` |
| `[]` | brackets | `[]`, `[`, `brackets` |
| `=>` | arrow | `=>`, `lambda` |
| `->` | thin arrow | `->` |
| `!=` | not equal | `!=` |
| `&&` | logical and | `&&`, `and` |
| `\|\|` | logical or | `\|\|`, `or` |
| `??` | null-coalescing | `??` |

---

## Docs

- **RULES.md**: a *Snippet Groups* section (file, tabs, hiding, wide cells), the settings menu's sections list and its
  table, `settings.json`'s keys, *Reset All Settings*' list, *Icons*' list.
- **GLOSSARY.md / GLOSSARY.fr.md**: *Snippet* (*snippet*), *Snippet group* (*groupe de snippets*).
- **README.md / README.fr.md**: the feature, in step.

---

## Test Impact

The repository has **no test project** (`src/EmojiSelector/EmojiSelector.csproj` only): nothing to create or update.
The behaviours below are checked by reflection on the dll of a **copy** of the build folder, as RULES.md describes.

| Behaviour to pin | Check | Create / Update |
|---|---|---|
| `SnippetGroups.Parse`: groups, snippets, lenient cases (no text, duplicate text, empty group), invalid file → error | Reflection on a copy | Create |
| `SnippetGroups.Load`: missing → written from the default; valid → never rewritten; invalid → kept, default, error | Reflection on a copy | Create |
| Icon: hex code point read, missing / invalid → default glyph | Reflection on a copy | Create |
| `SettingsFile` `hiddenSnippetGroups` read / write, missing → none hidden | Reflection on a copy | Create |
| `EmojiGridLayout` with spans: packing, clamp to the columns, `CellBounds` / `HitTest` agree, `Below` / `Above` by centre, `MaxRows` | Reflection on a copy | Create |
| `EmojiSearch.Find` finds a snippet by alias and by its text (```` ```cs ````), after the special characters | Reflection on a copy | Create |
| `AppReset` deletes `snippet-groups.json` and its `.tmp` | Reflection on a copy | Create |
| The Developer tab, a hidden group, wide cells in the group and in the search results | Window captures (`PrintWindow`) | Create |

---

## Open Questions

- [x] ~~**Default group's name**: `Développeur`, as asked — in an app whose UI is English only —, or `Developer`?~~
      → `Developer`, renamable in the file
- [x] ~~**Group content**: a flat list of snippets per group, or families inside a group shown as sub-categories?~~
      → A flat list
- [x] ~~**Developer content**: the proposed list — kept, trimmed, extended? And the straight apostrophe?~~ → The list,
      no apostrophe; the code blocks ```` ```cs ```` first, then ```` ```js ````, ```` ```ts ````, ```` ```xml ```` (two
      added), then the rest
- [x] ~~**Multi-line snippets**: allowed, or one line only?~~ → One line only: a text holding a line break is left out
- [x] ~~**Tab glyph**: a Segoe Fluent Icons code point, the group's first letter, or a colour emoji?~~ → A Segoe
      Fluent Icons code point in the JSON (`"icon": "E943"`), a default glyph when missing or invalid
- [x] ~~**Placement of the tabs**: after the special characters' tab, or before it?~~ → After it, last
- [x] ~~**Details panel**: a long snippet's large view — shrunk, or the left column widened?~~ → Shrunk to fit the
      square
- [x] ~~**"…" button** on a group's header with `Hide group`?~~ → Yes, on top of the settings menu

---

## Design Iterations

Chronological log of design refinements, of the choices the implementation run
took on its own — flagged `🧭 Implementation choices` — and of every adjustment
requested afterwards — flagged `⚙️ Post-implementation`. One entry per request,
in the order the requests were made.

### Iteration 1 — 2026-11-16

Initial design from the request and the scoping answers (Q&A 1–4): one tab per group, after the special characters';
`snippet-groups.json` handled like `special-characters.json`; visibility from the settings menu, saved in
`settings.json` by group name; wide cells spanning several cells, drawn directly rather than through the bitmap
cache (the exploration rated the layout change **medium**: ~8 methods of `EmojiGridLayout` move from index arithmetic
to per-row offsets). Eight open questions front-loaded.

### Iteration 2 — 2026-11-17

Answers to Q&A 5–8: the default group is named `Developer`; a group is a flat list (no families); the Developer list
is kept without the straight apostrophe, its code blocks reordered — ```` ```cs ```` first, then ```` ```js ```` and
```` ```ts ```` (added), ```` ```xml ```` —, the bare ```` ``` ```` and `` ` `` after them; snippets are one line only, a
text holding a line break left out of the file.

### Iteration 3 — 2026-11-17

Answers to Q&A 9–12: the tab glyph is a Segoe Fluent Icons code point given in the file, `E943` by default; the
groups' tabs come last, after the special characters'; the details panel shrinks a long snippet into its square;
a group's header gets a "…" button holding `Hide group`. No open question left.

### Iteration 4 — 2026-11-17 — ✅ Implemented

The user gave the go in plain words ("code it, I'll look at the end"), without the scope / place questions: taken as
**code, checks and documentation**, in a **worktree** (`.claude/worktrees/snippet-groups`, branch
`feature/snippet-groups`) — other sessions may share the main checkout.

### Iteration 5 — 2026-11-17 — 🧭 Implementation choices

No rule broken. Choices the frozen design did not state:

- **Shared builder**: `SpecialCharacters.CreateCharacter` became a thin call to an internal `CreateText(text, name,
  frenchName, aliases)`, which `SnippetGroups.Parse` uses, then sets `IsSnippet` — a new `Emoji` flag next to `IsText`.
- **Icon**: accepted only in the icon fonts' private use area (`E000`–`F8FF`); anything else gets `E943`, as a code
  point outside it would draw from another font or as a box.
- **Default aliases**: `c#` added to ```` ```cs ````, `antislash` to `\` — the French word.
- **Text colour**: `SystemColors.ControlText` in the grid (the special characters' cache bakes black); black in the
  details panel, like them.
- **Insertion** (reorder in a custom group): the nearest gap of the row, the right one on a tie — the rounding the
  square layout had.
- **Tab mapping**: `MainForm.SpecialTab` and `TabOf`'s special clause removed — from the catalog on, one tab per
  section, the generic formula holds for the special characters and the groups alike.
- **Captioned cell** (frequent section): a snippet at the top of the cell, its count under it, as an emoji.
- **`hiddenSnippetGroups`** written sorted (ordinal), so the file does not churn with the click order.

Checks: no test project — 47 reflection checks on a copy of the build folder (parse, load, icon, hidden groups,
layout with spans, search, reset), all passing; two window captures (`n:cs`, `code`) and a hide / show round trip
by reflection (12 → 11 → 12 tabs, the hidden group out of the search).

---

## Implementation Log

Which delivery steps are done, and in which iteration. A step that does not apply
says so rather than staying blank.

| Step | Iteration | Date | Notes |
|---|---|---|---|
| Code | 4, 5 | 2026-11-17 | Data, grid layout and drawing, MainForm wiring — three commits |
| Unit tests | 5 | 2026-11-17 | No test project: 47 reflection checks on a copy of the build folder, all passing; two captures |
| README | 5 | 2026-11-17 | English and French, with the glossaries |
| RULES.md / GLOSSARY | 5 | 2026-11-17 | *Snippet Groups* section, settings menu, `settings.json`, reset, icons |

---

## Q&A Log

Questions asked by the agent during design, with user responses.

| # | Question | Answer | Date |
|---|---|---|---|
| 1 | Where do the named groups live: a new tab with its own file, one tab per group, or families of `special-characters.json`? | One tab per group | 2026-11-16 |
| 2 | Show / hide a group: settings menu + `settings.json`, the JSON only, or both? | Settings menu + `settings.json` | 2026-11-16 |
| 3 | A long text like ```` ```cs ````: wider cell, shrunk into the square, or truncated? | Wider cell | 2026-11-16 |
| 4 | Straightforward or tricky / long subject? | Straightforward | 2026-11-16 |
| 5 | Default group's name: `Développeur` or `Developer`? | `Developer` | 2026-11-17 |
| 6 | Group content: flat list, or families as sub-categories? | Flat list | 2026-11-17 |
| 7 | Developer content: the proposed list, and the straight apostrophe? | The list, no apostrophe — "with cs first, then js, ts, xml" | 2026-11-17 |
| 8 | Multi-line snippets allowed, or one line only? | One line only | 2026-11-17 |
| 9 | Tab glyph: Segoe Fluent code point, first letter, or colour emoji? | Segoe Fluent code point | 2026-11-17 |
| 10 | Tabs after the special characters' tab, or before it? | After, last | 2026-11-17 |
| 11 | Details panel's large view of a long snippet: shrunk or widened? | Shrunk into the square | 2026-11-17 |
| 12 | A "…" button with `Hide group` on the group's header? | Yes | 2026-11-17 |

---

*Last updated: 2026-11-17*
