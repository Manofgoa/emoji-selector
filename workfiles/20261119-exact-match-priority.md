# Exact Match Priority

> Working document — exact matches before the "contains" ones in the search results, the use order inside each group.
> This file is the source of truth for the planned work until implemented,
> then the log of every adjustment made to it afterwards.

---

## Overview

Typing `é` today gives 😂, À, ✅… before É (screenshot of 2026-11-18): since
[20261109-search-frequency-ranking.md](20261109-search-frequency-ranking.md), every **used** emoji comes before every
unused one **whatever its match** (RULES.md § Search Box, *Used first*). `é` folds to `e`, which is **inside** almost
every keyword word (*grav**e***, *majuscul**e***, *l**e**tter*): every used emoji is a result, and comes first.

The user's request: an **exact** match weighs more than the use. The results split into two groups:

1. **Exact** — every typed word matched exactly.
2. **The others** — a word start, or a word merely containing it.

Inside each group, the used ones first, in the use order, then the unused ones ranked by their match — the order of
20261109, applied per group. `c` → © and Ç (both exact) ordered by use, then *clin d'œil* and the rest.

Component: `Data/EmojiSearch.cs` (`Find`) alone; the docs describing the order (RULES.md, README, GLOSSARY, English and
French).

---

## Exact Group

- **Exact** = the match's tier is `Character` or `Exact` (`EmojiSearch` tiers, best first: `Character`, `Exact`,
  `Start`, `Inside`):
  - `Character`: one of the emoji's **character keys** typed whole — its characters, emoticons, a special character's or a
    snippet's aliases (`c` → ©, alias `c`);
  - `Exact`: a **whole keyword word** — of its names or tags, in English or French, or a whole symbol keyword
    (`c` → Ç, *Latin capital letter **c** with cedilla*; `é` → É, *Latin capital letter **e** with acute* — a letter
    is no character key, its name's whole word makes it exact).
- **Not exact**: `Start` (`c` → *clin d'œil*, `caca` → *cacahuète*) and `Inside` (`é` → *grave*).
- A **synonym match** counts as `Exact` today (an alternative equal to a whole keyword word, `SynonymMatch`): the
  `Synonyms` section follows the same split with no extra rule — its exact ones first, then the others, each group by use
  (user's answer: same rule).
- **Several typed words**: exact only when **every** typed word matches exactly — the worst tier decides, as the ranking
  already does (`chat noi` → the other group until *noir* is typed whole).

## Order

`EmojiSearch.Find` sorts today by: use order (used first, the most used first, unused last) → worst tier → lowest
coverage → name matches; the catalog order for ties (stable sort).

New order — one key in front:

| Key | Order |
|---|---|
| 1. Group | Exact (worst tier ≤ `Exact`) before the others |
| 2. Use | The used first, most used first (`useOrder`); the unused share the last place |
| 3. Tier | `Character` → `Exact` → `Start` → `Inside` |
| 4. Coverage | Highest first |
| 5. Name matches | Most first |

- Examples:
  - `é` → the exact ones (É, È, Ê, Ë, é… — character key or whole word `e`), used first, then 😂, À, ✅… (inside), used
    first.
  - `c` → © (character key) and Ç (whole word) by use; ¢ (alias `c`) among them; then *clin d'œil* (start) and the
    "contains" ones.
- **Near mode** unchanged: `Find` gets no `useOrder` there, and the tier already puts the exact ones first.
- **Two lists**: `Direct` and `ViaSynonyms` are cut from the same sorted list, so both get the new order.

## Docs

- RULES.md § Search Box: *Used first* and *Ranking* — the use orders each group, no longer the whole list.
- README.md / README.fr.md § Search box: "whatever their match" becomes "among the exact matches, then among the others".
- GLOSSARY.md / GLOSSARY.fr.md, *Frequent*: "come first in the search results" → among the results of the same group.

---

## Test Impact

No test project in the app (as for 20261109): the behaviour is checked by reflection on a copy of the build
(`EmojiSearch.Find` with a use order).

| Behaviour to pin | Test file | Create / Update |
|---|---|---|
| An unused exact match comes before a used "contains" one (`é`: É unused before 😂 used) | Reflection check, `EmojiSearch.Find` | — (no test project) |
| Inside the exact group, the used first (`c`: Ç used before ©) | Reflection check | — |
| A used word-start match comes after an unused exact one (`c`: *clin d'œil* used after © unused) | Reflection check | — |
| Inside the other group, the used first, then by tier | Reflection check | — |
| The `Synonyms` list follows the same split | Reflection check (`bag`) | — |
| Near mode unchanged (`n:c` → ©) | Reflection check, no use order | — |

---

## Open Questions

- [x] ~~What is an exact match?~~ → The character key typed whole, or a whole keyword word (`Character` or `Exact`
  tier); a word start and a word containing it are not.
- [x] ~~Order inside the exact group?~~ → The used first, by use; then by tier (`c` → © and Ç by use, then *clin d'œil*).
- [x] ~~Does the `Synonyms` section follow the same split?~~ → Yes, same rule.
- [x] ~~Several typed words: is the result exact only when **every** word matches exactly (the worst tier, as the ranking
  already does), or when **one** does?~~ → Every word: the worst tier decides.

---

## Design Iterations

Chronological log of design refinements, of the choices the implementation run
took on its own — flagged `🧭 Implementation choices` — and of every adjustment
requested afterwards — flagged `⚙️ Post-implementation`. One entry per request,
in the order the requests were made.

### Iteration 1 — 2026-11-19

Initial design from the user's request (`é`: the used emojis matching only by "contains" come before É) and the scoping
batch: an exact group (`Character` or `Exact` tier) before the others, the use order inside each group, the `Synonyms`
section alike. The exploration was one direct pass (the user judged the subject simple): the change is one sort key in
front of `EmojiSearch.Find`'s order.

### Iteration 2 — 2026-11-19

Several typed words: a result is exact only when every typed word matches exactly — the worst tier, as the ranking
already reads it. Every open question resolved.

### Iteration 3 — 2026-11-19 — ✅ Implemented

Go given: code, checks and documentation, in a worktree (`feature/exact-match-priority`).

### Iteration 4 — 2026-11-19 — 🧭 Implementation choices

No divergent choice: the code is the frozen design — one key in front of `EmojiSearch.Find`'s sort
(`WorstTier <= Exact`). Noted while checking, inside the design:

- `é` unused → **€** first: its alias `e` is a character key (`Character` tier), before the letters E (`Exact`). Used
  ones (Ê) still lead the group.
- `c` → the exact group also holds ¢ (alias `c`), ℃, ©️ and a few emojis with a whole word `c` in a keyword (🤷, 🍊);
  😉 used comes right after them, first of the others.

Checks, by reflection on a copy of the build (`EmojiSearch.Find`, the real emoji data, special characters and synonyms):

| Text, used | First results |
|---|---|
| `é`, 😂 À ✅ used | € É È Ê Œ œ Æ æ 📧… — 😂 À ✅ no longer lead |
| `é`, + Ê used | Ê € É È… |
| `c`, Ç used | Ç © ¢ ℃… |
| `c`, none used | © ¢ Ç ℃… |
| `c`, 😉 © used | © ¢ Ç ℃ 🤷 🍊 ©️ **😉** 💿️… |
| `chat noi` / `chat noir` | 🐈‍⬛ |
| `bag`, 🚗 used | Synonyms: 🚗 first |
| `c`, no use order (near mode) | © ¢ Ç… |

---

## Implementation Log

Which delivery steps are done, and in which iteration. A step that does not apply
says so rather than staying blank.

| Step | Iteration | Date | Notes |
|---|---|---|---|
| Code | 4 | 2026-11-19 | `EmojiSearch.Find`: the exact group first |
| Unit tests | 4 | 2026-11-19 | No test project — reflection checks, see Iteration 4 |
| README | 4 | 2026-11-19 | README, GLOSSARY (English and French), RULES.md § Search Box |

---

## Q&A Log

Questions asked by the agent during design, with user responses.

| # | Question | Answer | Date |
|---|---|---|---|
| 1 | What is an exact match, coming before the used emojis? | The character key or a whole keyword word | 2026-11-18 |
| 2 | Order inside the exact group? | Asked why "used first": for `c`, © and Ç both exact — the use decides between them; then the others like *clin d'œil* | 2026-11-19 |
| 3 | Does the `Synonyms` section follow the same split? | Yes, same rule | 2026-11-18 |
| 4 | Depth of the exploration? | Straightforward | 2026-11-18 |
| 5 | Several typed words: exact when every word is exact, or one? | Every word exact | 2026-11-19 |

---

*Last updated: 2026-11-19*
