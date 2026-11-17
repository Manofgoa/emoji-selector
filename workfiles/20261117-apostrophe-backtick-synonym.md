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

Components: `Data/EmojiSearch.cs` (`Fold`) only; RULES.md and the READMEs describe it.

---

## Search

### Mechanism — the backtick folded into the apostrophe

`EmojiSearch.Fold` already reads the typographic apostrophe `’` as a straight one `'`. It reads the **backtick** `` ` ``
(`U+0060`) as `'` too.

`Fold` is the one normalization of both sides of a search — the typed text and an emoji's character keys, symbol
keywords and the details panel's highlight (`MatchSpans`, through `MappedText(raw, Fold)`) — so the change is one
`Replace` and needs nothing else:

- **Whatever the file**: a snippet or special character the user added to `snippet-groups.json` /
  `special-characters.json` follows, and the existing files — never rewritten — need no edit. No alias is added to the
  embedded defaults.
- **One character for one**: the replacement keeps the text's length, so `MappedText`'s positions stay right and the
  highlight falls on the backticks as written.
- The synonyms (`synonyms.json`) are untouched: they hold letters and digits only, and a typed word holding a symbol
  never expands.

### What `'` finds — with the embedded data

With the fold alone, `'` finds exactly what `` ` `` finds today, plus the apostrophes:

| Tier | Found | Why |
|---|---|---|
| Character, typed whole | `‘` `’` (special characters, alias `'`), then `` ` `` (snippet, alias and text `` ` ``) | Character keys folded to `'`; special characters searched before the snippets |
| Start of a word | ```` ``` ```` | Its alias ```` ``` ```` is a symbol keyword, folded to `'''` |
| Anywhere | The catalog's emojis whose names or tags hold an apostrophe (🕐 *one o’clock*, 🥇 *médaille d’or*…) | Unchanged |

The used ones come first, as for any search (*Search Box* § *Ranking*).

**The code blocks with a language** (```` ```cs ````, ```` ```js ````…) are **not** found — by `'` nor, today, by
`` ` ``: a snippet's text is only a **character key**, matched when typed whole (`SpecialCharacters.CreateText`,
`ownKey`); its symbol keywords come from its names and aliases (```` ```cs ````'s: `c#`). Reaching them is an open
question (see below): the snippet's text made one of its **symbol keywords** too, so a typed part of it finds it —
`'` or `` ` `` → every code block, at the start-of-word tier; but also `=` → `=>` `!=`, `|` → `||`, `?` → `??`, and
the special characters alike if extended to them.

### Symmetry

A synonym goes both ways: typing `` ` `` finds what `'` finds — `‘`, `’`, the clocks' *o’clock* — next to the backtick
snippets. The accented capitals' aliases follow too: `e'` finds È (alias ``e` ``).

---

## Documentation

- **RULES.md** § *Search Box*, *Symbols*: "`’` read as `'`" → "`’` and `` ` `` read as `'`"; § *Snippet Groups*: one
  line saying `'` finds the backtick snippets.
- **README.md / README.fr.md**, *Snippet groups*: one sentence — `'` finds every snippet holding a backtick
  (```` ```cs ````, `` ` ``), the backtick being awkward to type.
- GLOSSARY: no new term.

---

## Test Impact

The repository has **no test project** (`src/EmojiSelector/EmojiSelector.csproj` only): nothing to create or update.
The behaviours below are checked by reflection on the dll of a **copy** of the build folder, as RULES.md describes.

| Behaviour to pin | Check | Create / Update |
|---|---|---|
| `EmojiSearch.Fold`: `` ` `` → `'`, `’` → `'`, length kept | Reflection on a copy | Create |
| `EmojiSearch.Find` with `'`: `‘` `’` then `` ` `` then ```` ``` ```` (and the code blocks, per the open question), before the catalog | Reflection on a copy | Create |
| `EmojiSearch.Find` with `` ` ``: the same results as `'` | Reflection on a copy | Create |
| `EmojiSearch.Find` with ```` ``` ```` and ```` ```cs ````: unchanged — the code blocks, ```` ```cs ```` first | Reflection on a copy | Create |
| `EmojiSearch.MatchSpans` with `'` on a text holding backticks: the backticks highlighted | Reflection on a copy | Create |

---

## Open Questions

- [ ] Code blocks with a language: should `'` (and `` ` ``) find ```` ```cs ```` ```` ```js ````…? That needs a
  snippet's text to be one of its symbol keywords — for every snippet (`=` would find `=>` `!=`), for the snippets
  holding a backtick only, or not at all (`'` finds `` ` `` and ```` ``` ```` only)?
- [ ] Symmetry: typing `` ` `` also finds the apostrophes (`‘`, `’`, the clocks' *o’clock*) — accepted, or should the
  equivalence go one way only (`'` → `` ` ``)?
- [ ] Order: `'` gives `‘` `’` first, then `` ` ``, then the code blocks, then the catalog's apostrophes — fine, or
  should the backtick snippets come before `‘` `’`?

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

---

## Implementation Log

Which delivery steps are done, and in which iteration. A step that does not apply
says so rather than staying blank.

| Step | Iteration | Date | Notes |
|---|---|---|---|
| Code | | | |
| Unit tests | | | No test project: reflection checks on a copy of the build folder |
| README | | | |
| RULES.md | | | |

---

## Q&A Log

Questions asked by the agent during design, with user responses.

| # | Question | Answer | Date |
|---|---|---|---|
| 1 | Scoping batch: which snippets `'` finds, mechanism, order against `‘` `’`, depth | Not answered as such — "`'` should simply be an alias / synonym of `` ` ``" | 2026-11-17 |
| 2 | Open questions: code blocks with a language, symmetry, order | | 2026-11-17 |

---

*Last updated: 2026-11-17*
