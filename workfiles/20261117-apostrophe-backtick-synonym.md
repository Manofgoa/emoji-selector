# Apostrophe as a Backtick Synonym

> Working document — typing `'` in the search box finds the backtick snippets (```` ```cs ````, ```` ``` ````, `` ` ``…).
> This file is the source of truth for the planned work until implemented,
> then the log of every adjustment made to it afterwards.

---

## Overview

The backtick `` ` `` is awkward to type on an AZERTY keyboard (AltGr+7, a dead key), the very reason the *Developer*
snippet group exists — yet finding its snippets means typing a backtick, or an alias (`cs`, `backtick`). The apostrophe
`'` sits under the finger: it should simply be **a synonym of the backtick** in the search box, so `'` finds every
snippet holding one.

Components: `Data/SearchSynonyms.cs` and `Data/Synonyms.json` (symbol groups), `Data/EmojiSearch.cs` (matching and
highlight), the snippets' search keywords (`Data/SnippetGroups.cs` / `SpecialCharacters.CreateText`); RULES.md and the
READMEs describe it.

---

## Search

### Mechanism — symbol groups in `synonyms.json`

The equivalence lives in **`synonyms.json`**, the user's to edit, as a group of its own: `["'", "`"]`, added to the
embedded default (`Data/Synonyms.json`).

Today the file cannot hold it: an entry is one word **once normalized** (letters and digits), so `'` normalizes to
nothing and is left out; and a typed word holding a symbol never expands (`EmojiSearch.AlternativesOf`). Both change:

- **A symbol entry**: an entry that is **one character, neither a letter, a digit nor a space** (after trimming and
  folding — `’` reads as `'`) is kept as a **symbol** (`SearchSynonyms.SymbolOf`). The symbols of a group are
  equivalent among themselves — two at least —, its words among themselves, as today; a group may hold either or both.
  Any other entry holding a symbol (`:)`, `<<`, `d'or`) is still left out: one character for one keeps the highlight's
  positions right.
- **Classes**: groups sharing a symbol are joined into one class (`SearchSynonyms.SymbolClasses`) — `["'", "`"]` and
  `["`", "´"]` make `'`, `` ` ``, `´` one character —; the class's **first** symbol in the file is the one the others
  are read as.
- **A character equivalence, not a word synonym**: every symbol of a class is read as the class's **first** symbol
  (`SearchSynonyms.Canonical`), on **both sides** of the search — the typed word, and an emoji's character keys and
  symbol keywords (`SearchSynonyms.KeysOf`, cached per emoji) —, and in the details panel's highlight (`MatchSpans`'s
  folded text). It extends `Fold` with the
  user's groups, the way `Fold` already reads `’` as `'` (that one stays in the code). So:
  - `'` and `` ` `` are **the same character** for the search, both ways (*Symmetry* below);
  - their finds are **direct matches**, ranked by the existing keys in the `Search results` section — not the
    `Synonyms` section, whose finds come after every direct one: `'` would list every catalog emoji holding an
    apostrophe — many French tags, *médaille d’or*… — before the first code block.
- **Whatever the snippets file**: a snippet or special character the user added follows. But an **existing**
  `synonyms.json` is never rewritten (*Synonyms*, as `special-characters.json`), and the rule holds: it lacks the new
  group until the user adds it by hand or runs `Reset all settings…`. The README says so.
- **The details panel's synonyms row** lists the symbol equivalents too: an emoji with a **character key that is a
  group's symbol** (an alias or its text, typed whole — `` ` ``'s `` ` ``, `‘` and `’`'s `'`) gets the group's other
  symbols, after its word synonyms, in the file's order: `` ` `` → `≈ '`, `‘` / `’` → `` ≈ ` ``. A symbol only
  **inside** a keyword (*o’clock*, ```` ```cs ````) adds nothing: every clock would show `` ≈ ` ``.
  (`SearchSynonyms.SynonymsOf`.)
- The word synonyms are unchanged: the trigger (2 letters, a start), the whole-word match, the `Synonyms` section.

### A snippet's text among its symbol keywords

Today a snippet's text is only a **character key**, matched when typed whole (`SpecialCharacters.CreateText`,
`ownKey`); its symbol keywords come from its names and aliases (```` ```cs ````'s: `c#`) — so `` ` `` does not find
```` ```cs ````. **Every snippet's text** joins its **symbol keywords** too: its words holding a symbol, split at spaces
(`EmojiSearch.SymbolWords`), as **name** keywords, before its own — the text is the snippet itself
(`SnippetGroups.CreateSnippet`).

- A typed part of a snippet then finds it, as a part of a name does: `'` or `` ` `` → every code block; `=` → `=>`
  `!=`; `-` or `>` → `->` (`=>` too for `>`); `&` → `&&`; `|` → `||` (`|` itself first, its character key); `?` →
  `??`.
- **Snippets only** (`SnippetGroups`, not `CreateText`'s special characters): a special character is one character,
  its text a character key already.
- Typed whole, the text still ranks the snippet first (its character key, unchanged).

### What `'` finds — with the embedded data

| Tier | Found | Why |
|---|---|---|
| Character, typed whole | `‹` `›` `‘` `’` `′` (special characters, alias `'`), then `` ` `` (snippet, alias and text `` ` ``) | Character keys read as `'`; special characters searched before the snippets |
| Start of a word | `″` (alias `''`), ```` ``` ````, then ```` ```cs ```` ```` ```js ```` ```` ```ts ```` ```` ```xml ```` ```` ```sql ```` ```` ```json ```` ```` ```bash ```` ```` ```powershell ```` | Their text a symbol keyword, read as `'''`, `'''cs`…, starting with `'`; the most of the word covered first |
| Anywhere | The catalog's emojis whose names or tags hold an apostrophe (🕐 *one o’clock*, 🥇 *médaille d’or*…) | Unchanged |

The used ones come first, as for any search (*Search Box* § *Ranking*). The order is the existing ranking's — no
exception for the snippets.

### Symmetry

A synonym goes **both ways**, as agreed — every symbol of a group read as its first: typing `` ` `` finds what `'` finds — `‘`, `’`, the clocks' *o’clock* — next to the backtick
snippets. The accented capitals' aliases follow too: `e'` finds È (alias ``e` ``).

---

## Documentation

- **RULES.md** § *Search Box* § *Synonyms*: the symbol entries and groups, read as one character on both sides, direct
  matches; the default's `'` / `` ` `` group; § *Snippet Groups*: the
  text among the symbol keywords, a typed part finding the snippet, `'` finding the backtick snippets.
- **README.md / README.fr.md**, *Snippet groups*: a snippet is also found by a part of its text (`=` finds `=>`);
  *Synonyms*: a group may also hold single symbols, read as the same character, the exe's list making `'` stand for the
  backtick — `'` finds every code block —, the `≈` line, one symbol per entry, and an older `synonyms.json` lacking the
  group (add it by hand, or reset).
- **GLOSSARY.md / GLOSSARY.fr.md**, *Synonym*: a group may also hold single symbols (`'`, `` ` ``), the same character
  for the search.

---

## Test Impact

The repository has **no test project** (`src/EmojiSelector/EmojiSelector.csproj` only): nothing to create or update.
The behaviours below are checked by reflection on the dll of a **copy** of the build folder, as RULES.md describes.

| Behaviour to pin | Check | Create / Update |
|---|---|---|
| `SearchSynonyms.Parse`: a one-symbol entry kept as a symbol; `:)`, `<<`, `d'or` left out; a symbol group under two symbols left out; a mixed group keeps both its words and its symbols | Reflection on a copy | Create |
| The embedded `Synonyms.json` holds the `'` / `` ` `` group | Reflection on a copy | Create |
| `SearchSynonyms.SynonymsOf`: `` ` `` → `'`, `’` → `` ` ``; a clock (*o’clock*) and ```` ```cs ```` get no symbol | Reflection on a copy | Create |
| The details panel's row on the `` ` `` snippet: `≈ '` | Window capture (`PrintWindow`) | Create |
| `EmojiSearch.Find` with `SearchSynonyms.Empty`: `'` and `` ` `` stay distinct, as today | Reflection on a copy | Create |
| `EmojiSearch.Find` with `'`: `‘` `’` then `` ` `` then ```` ``` ```` then the code blocks, before the catalog | Reflection on a copy | Create |
| `EmojiSearch.Find` with `=`: `=>` and `!=` found; with `>`: `->` and `=>` | Reflection on a copy | Create |
| `SnippetGroups.Parse`: a snippet's symbol keywords hold its text's symbol words, as names; a special character's unchanged | Reflection on a copy | Create |
| `EmojiSearch.Find` with `` ` ``: the same results as `'` | Reflection on a copy | Create |
| `EmojiSearch.Find` with ```` ``` ```` and ```` ```cs ````: unchanged — the code blocks, ```` ```cs ```` first | Reflection on a copy | Create |
| `EmojiSearch.MatchSpans` with `'` on a text holding backticks: the backticks highlighted | Reflection on a copy | Create |

---

## Open Questions

- [x] ~~Code blocks with a language: should `'` (and `` ` ``) find ```` ```cs ```` ```` ```js ````…?~~ → Yes: every
  snippet's text joins its symbol keywords (`=` finds `=>` `!=` too)
- [x] ~~Symmetry: typing `` ` `` also finds the apostrophes — accepted, or one way only?~~ → Both ways
- [x] ~~Order: `‘` `’`, then `` ` ``, then the code blocks, then the catalog's apostrophes — fine?~~ → Yes, the existing
  ranking's order
- [x] ~~Where does the `'` ⇔ `` ` `` equivalence live?~~ → In `synonyms.json`
- [x] ~~Symbol groups' finds: direct matches, or the `Synonyms` section?~~ → Direct matches (a character equivalence)
- [x] ~~The user's existing `synonyms.json`: leave it, or add the group once?~~ → Leave it: the rule holds — the group
  added by hand, or `Reset all settings…`
- [x] ~~The details panel's synonyms row: symbol equivalents too?~~ → Yes

---

## Design Iterations

Chronological log of design refinements, of the choices the implementation run
took on its own — flagged `🧭 Implementation choices` — and of every adjustment
requested afterwards — flagged `⚙️ Post-implementation`. One entry per request,
in the order the requests were made.

### Iteration 1 — 2026-11-17

Request: "`'` should show the ```` ``` ```` groups"; the user then settled the mechanism — `'` simply an alias / synonym
of `` ` ``. The other scoping questions (which snippets, order, depth) went unanswered: the synonym answers the first —
every snippet holding a backtick —, the order is the one the existing ranking gives, listed as an open question; the
exploration was a single direct pass (one question, one file).

Design: the backtick folded into the apostrophe in `EmojiSearch.Fold`, next to `’` — both sides of the search, the
highlight included, whatever the user's files. Found while writing it: `` ` `` itself does not find ```` ```cs ````
today (a snippet's text is matched typed whole only), so the fold alone does not reach the code blocks with a
language — open question.

### Iteration 2 — 2026-11-17

Open questions answered: every snippet's text joins its symbol keywords (as names), so a typed part finds it — `'` /
`` ` `` every code block, `=` `=>` and `!=`; the fold goes both ways; the order is the existing ranking's. No open
question left.

### Iteration 3 — 2026-11-17

The user asked whether the mapping would live in `Synonyms.json`, then chose it over `Fold`. The design moves there:
one-symbol entries and symbol groups in `synonyms.json`, the default holding `["'", "`"]`; proposed as a character
equivalence on both sides of the search (direct matches), not a word synonym. Three new open questions: the section of
the finds, the existing user file, the details panel's row.

### Iteration 4 — 2026-11-17

Answered: the symbol groups' finds are direct matches; the user's existing `synonyms.json` is left alone (the rule
holds); the details panel's synonyms row lists the symbol equivalents too — for a character key that is a group's
symbol, not a symbol inside a keyword. No open question left.

### Iteration 5 — 2026-11-17 — ✅ Implemented

Go given: code, unit tests (reflection checks — no test project) and documentation, in a worktree on
`feature/apostrophe-backtick-synonym`. The scope is the design sections above, frozen.

### Iteration 6 — 2026-11-17 — 🧭 Implementation choices

No rule broken. Choices the design did not state:

- **Classes**: symbol groups sharing a symbol are joined into one class (union-find, `SearchSynonyms.SymbolClasses`), the
  class's first symbol in the file the one the others are read as — an equivalence of characters is transitive by
  nature, unlike the word synonyms' alternatives.
- **A symbol entry is one UTF-16 character**: a symbol outside the BMP (an emoji) is not a symbol entry — the
  highlight's one-for-one mapping works per `char`.
- **Keys cached per emoji** (`SearchSynonyms.KeysOf`, a `ConditionalWeakTable`, like `SynonymsOf`): the emoji's own lists
  when there is no symbol group, so `SearchSynonyms.Empty` searches exactly as before. `GroupCount` keeps counting the
  word groups; `SymbolClassCount` is new.
- **A snippet's text keywords come before its own symbol keywords**, distinct by word: ```` ``` ````, also an alias, is
  then a name keyword.
- **What `'` finds with the embedded data** is wider than the design's table said: `‹ › ′` carry the alias `'` too, and
  `″` (alias `''`) starts with it — they come before `` ` `` / the code blocks, as the existing ranking puts them. The
  table is corrected.
- **Commits**: the details panel's row (`SynonymsOf`) lives in `SearchSynonyms` and went in the symbol groups' commit,
  not one of its own.
- **Checks**: 29 reflection checks on a copy of the build folder, all passing; two captures (`PrintWindow`) — `'` in
  the box (`‹ › ‘ ’ ′`, `` ` ``, `″`, the code blocks, then the catalog) and `backtick` (the `≈ '` row). The copy had no
  cache yet: the green cells are the pre-render not done.

---

## Implementation Log

Which delivery steps are done, and in which iteration. A step that does not apply
says so rather than staying blank.

| Step | Iteration | Date | Notes |
|---|---|---|---|
| Code | 6 | 2026-11-17 | Symbol groups (with the details panel's row), then the snippets' text keywords — two commits |
| Unit tests | 6 | 2026-11-17 | No test project: 29 reflection checks on a copy of the build folder, all passing; two captures |
| README | 6 | 2026-11-17 | English and French, with the glossaries |
| RULES.md | 6 | 2026-11-17 | *Synonyms* (symbol entries, symbol groups, the row), *Snippet Groups* |

---

## Q&A Log

Questions asked by the agent during design, with user responses.

| # | Question | Answer | Date |
|---|---|---|---|
| 1 | Scoping batch: which snippets `'` finds, mechanism, order against `‘` `’`, depth | Not answered as such — "`'` should simply be an alias / synonym of `` ` ``" | 2026-11-17 |
| 2 | Open questions: code blocks with a language, symmetry, order | Every snippet's text a symbol keyword; both ways; the existing order | 2026-11-17 |
| 3 | Would the `'` ⇔ `` ` `` mapping live in `Synonyms.json`? (user) — Answered: no in the current design (entries are letters and digits only, a typed symbol never expands, synonym finds go to their own section); asked: in `Fold` or a symbol equivalence in `synonyms.json`? | In `synonyms.json` | 2026-11-17 |
| 4 | Symbol groups: direct matches or the `Synonyms` section; existing `synonyms.json`; details panel's row | Direct matches; leave the file; yes, the row lists them | 2026-11-17 |
| 5 | Go: scope (No / Code / Code, tests and docs) and where (current checkout / worktree) | Code, tests and docs — in a worktree | 2026-11-17 |

---

*Last updated: 2026-11-17*
