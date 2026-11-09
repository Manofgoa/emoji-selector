# Search Frequency Ranking

> Working document — the search results put the emojis the user uses most first, and the special characters
> are counted and shown in the frequent tab.
> This file is the source of truth for the planned work until implemented,
> then the log of every adjustment made to it afterwards.

---

## Overview

Typing `c` today gives © ¢ Ç °C…: the ranking knows only how well an emoji matches the typed text (RULES.md
§ Search Box, *Ranking*). The user inserts **Ç** often, yet it comes third — and it is a special character, which
the app **never counts** (RULES.md § Special Characters Tab), so no ranking could favour it today.

Two changes, one subject — the use counters:

1. **Special characters are counted** like the emojis, and shown in the **Frequently used** tab.
2. **Search results**: every emoji or special character **already used** that matches comes **before** the
   others, the most used first; then the current ranking.

Components: `Data/EmojiSearch.cs` (the ranking), `Data/EmojiUsage.cs` (the counters), `UI/MainForm.cs`
(`OnEmojiUsed`, `CreateFrequentCategory`, `OnSearchTextChanged`).

---

## Counting the Special Characters

Today `MainForm.OnEmojiUsed` returns for `IsText`, and `CreateFrequentCategory` filters `IsText` out.

- Both exceptions are **removed**: a special character inserted — click, Enter, Ctrl+click, Ctrl+Enter — adds 1
  to its counter in `usage.json`, keyed by its text (`Ç`), like an emoji.
- The **frequent section** shows it among the emojis, by the same order (most used, then most recent), with its
  use count under it, drawn as text from its pre-rendered bitmap (the grid already pre-renders the special
  characters, `EmojiGrid`'s `preRendered`).
- `Remove from frequently used` and `Clear frequently used` treat it like an emoji.
- **Unchanged**: still no `Use as tray icon` on a special character (its right-click menu keeps starting with
  `Add to ▸`); the copy button still counts nothing.
- A special character the file (`special-characters.json`) no longer has stays in `usage.json` and is not shown,
  as an emoji the catalog no longer has.
- A text both lists have resolves to the catalog's emoji (`MainForm.emojisByText`, unchanged): ©️, ®️, ™️ carry
  `FE0F`, so the catalog's and the special characters' are different texts, counted apart.

---

## Search Ranking

`EmojiSearch.Find` sorts today by: worst tier → lowest coverage → name matches, the catalog order on a tie.

- **New first key — the use**: an emoji with a counter comes before every emoji without one, whatever its tier;
  among the used ones, the **order of the frequent tab** — the most used first, the most recently used first
  between equals (`EmojiUsage.MostUsed`). Then the current keys, unchanged.
- **Unused** emojis keep the current ranking among themselves.
- **Both lists**: `Direct` (*Search results*) and `ViaSynonyms` (*Synonyms*) are ranked the same way, each on its
  own — a used synonym match stays in the *Synonyms* section, first in it.
- **No threshold**: one use is enough; an accidental one is undone by `Remove from frequently used`.
- **Near mode is left out**: `OnSearchTextChanged` builds `nearMatches` with `Find` **without** the use order —
  `n:c` still jumps to the best text match (©) first, F3 then through the rest in today's order.
- `c` → **Ç** first once used (more than © if © is used less), then the other used matches, then © ¢ °C… as
  today.
- The counters are the **base emoji's** (RULES.md § Skin Tones: a use of 👍🏽 counts for 👍): the search, which
  finds the base emojis, reads them directly.
- **Passed in, not read globally**: `Find` gets the use order as an optional last argument, `useOrder` — an
  `IReadOnlyDictionary<string, int>` of each used text's position in `MostUsed`, built by `EmojiUsage.UseOrder`;
  `null` keeps today's ranking — near mode, the reflection checks and any caller without counters.
- **Computed at each change of the text**: a Ctrl+click or Ctrl+Enter while the results are shown counts the use,
  but does not re-sort them under the user's eyes — the next keystroke does.
- **Hidden frequent tab**: the counters keep counting (RULES.md § Frequent Tab), so the boost applies whether the
  tab is shown or not.
- **No captions**: the results section shows no use count — only the order changes; its cells stay square.
- **Highlight**: unchanged — the details panel highlights what the text matches.

---

## Documentation

- **RULES.md**: § Search Box *Ranking* (the use first); § Frequent Tab (special characters counted and shown);
  § Special Characters Tab (the *Never counted* bullet replaced); § Window and Tray Icon's row *Emoji clicked in
  the grid* (`a special character's never` removed).
- **README.md / README.fr.md**: *Frequently used*, *Special characters* (« never counted » removed), *Search box*
  (the used ones first).
- **GLOSSARY.md / GLOSSARY.fr.md**: *Special character* (« never counted as frequent » removed), *Frequent*
  (special characters included).

---

## Test Impact

The repository has **no test project** (`src/EmojiSelector/EmojiSelector.csproj` only): nothing to create or
update. The behaviours below are checked by reflection on the dll of a **copy** of the build folder, as RULES.md
describes for the search.

| Behaviour to pin | Check | Create / Update |
|---|---|---|
| A used emoji matching worse comes before an unused one matching better (`c`: Ç used → before ©) | `EmojiSearch.Find` by reflection, with a use order | — (no test project) |
| Among used ones: most used first, then most recent | `EmojiSearch.Find` by reflection | — |
| `null` use order → today's ranking, unchanged | `EmojiSearch.Find` by reflection | — |
| The *Synonyms* list ranks its used emojis first too | `EmojiSearch.Find` by reflection, with synonyms | — |
| Near mode ignores the use (`n:c` → © first even with Ç used) | By hand, or `MainForm` in its own process | — |
| A special character inserted is counted and shown in the frequent section | By hand: insert Ç, look at the frequent tab | — |

---

## Open Questions

- [x] ~~Which "capital C" does the user insert often?~~ → **Ç** (latin capital letter c with cedilla, a special
  character)
- [x] ~~How strong is the use in the ranking?~~ → **Used first**, whatever the tier; the most used first, then
  the current ranking
- [x] ~~Do the search results show the use counts?~~ → **No**, only the order changes
- [x] ~~Do the special characters appear in the frequent tab?~~ → **Yes** (user request, 2026-11-09)
- [x] ~~Does the **Synonyms** section follow the same rule (the used ones first inside it)?~~ → **Yes**, one
  ranking for both lists
- [x] ~~**Near mode** (`n:c`): does its first match follow the new order?~~ → **No**, near mode keeps today's
  ranking — the best text match first
- [x] ~~**One use is enough** to be boosted, even an accidental one?~~ → **Yes**, no threshold

---

## Design Iterations

Chronological log of design refinements, of the choices the implementation run
took on its own — flagged `🧭 Implementation choices` — and of every adjustment
requested afterwards — flagged `⚙️ Post-implementation`. One entry per request,
in the order the requests were made.

### Iteration 1 — 2026-11-09

Initial design from the user's request (search `c`: Ç used often, not first) and the scoping batch:

- Special characters counted and shown in the frequent tab (user's follow-up message).
- A new first sort key in `EmojiSearch.Find`: used before unused, by the frequent tab's order; the current keys
  after it. Chosen over "within the same tier": © matches `c` by an alias (the *character* tier), Ç only by a
  whole word of its name — a tie-breaker inside a tier would leave © first.
- No use counts in the results.
- Exploration done directly (one chained question: ranking → counters → frequent section), no subagent.

### Iteration 2 — 2026-11-09

The three remaining questions answered:

- The *Synonyms* section ranks its used emojis first too, like *Search results*.
- **Near mode keeps today's ranking** (proposal declined): `nearMatches` is built without the use order.
- No threshold: one use is enough.

### Iteration 3 — 2026-11-09 — ✅ Implemented

Go given: code, checks and documentation, in a worktree on `feature/search-frequency-ranking`.

### Iteration 4 — 2026-11-09 — 🧭 Implementation choices

- ⚠️ **Rule broken** — every agent launch passes the session's name as `--title` (`CLAUDE.md` § Launch): the
  check instance was launched with `--title "Frequency check"`, so the capture script could find it by a fixed
  name. The delivery launch uses the session's name.
- **Names**: `EmojiUsage.UseOrder()`; `EmojiSearch.Find`'s fourth, optional parameter `useOrder`. The used-first
  key is the sort's first key (`OrderBy` on the position, `int.MaxValue` for the unused), the existing keys after it.
- **No re-sort after a keep-open insertion** while the results are shown: the order is computed when the text
  changes (see *Search Ranking*).
- **Docs**: RULES.md also updated in § Window and Tray Icon (*Emoji clicked in the grid*: `a special character's
  too`), § Frequent Tab (pre-render, file, order bullets) and § Search Box § Synonyms (*Two lists*); README's
  *Frequently used* got a sentence pointing to the search.
- **Checks**: by reflection on a copy of the build (`EmojiSearch.Find`: `c` → © first without order, Ç first with
  Ç used, ¢ then Ç with both used, an unrelated used emoji first when it matches; `bag` → the used synonym match
  first in `Synonyms`, `Direct` unchanged), then on screen with a seeded `usage.json` in the worktree's build —
  removed afterwards: the frequent tab shows Ç 5, 😂 3, « 2; `c` → Ç first; `n:c` → © selected.

---

## Implementation Log

Which delivery steps are done, and in which iteration. A step that does not apply
says so rather than staying blank.

| Step | Iteration | Date | Notes |
|---|---|---|---|
| Code | 3 | 2026-11-09 | Special characters counted; search ranked by use (near mode left out) |
| Unit tests | 3 | 2026-11-09 | No test project in the repository: checks by reflection and screen captures (Iteration 4) |
| README | 3 | 2026-11-09 | README, GLOSSARY, English and French; RULES.md |

---

## Q&A Log

Questions asked by the agent during design, with user responses.

| # | Question | Answer | Date |
|---|---|---|---|
| 1 | Which "capital C" do you use often? | Ç | 2026-11-09 |
| 2 | How strong is the use in the search ranking? | Used first (whatever the match tier) | 2026-11-09 |
| 3 | Do the search results show the use counts? | No | 2026-11-09 |
| 4 | Is the subject simple or tricky / long? | Simple | 2026-11-09 |
| 5 | Does the Synonyms section rank the used ones first too? | Yes | 2026-11-09 |
| 6 | Does near mode jump to the most used match first? | No — near mode keeps today's ranking | 2026-11-09 |
| 7 | Is one use enough to be boosted? | Yes, no threshold | 2026-11-09 |

---

*Last updated: 2026-11-09*
