<img src="https://flagcdn.com/w20/gb.png" width="20" alt="GB"> English · [<img src="https://flagcdn.com/w20/fr.png" width="20" alt="FR"> Français](GLOSSARY.fr.md)

# Glossary — Emoji Selector

Words used in the code, the documentation, the workfiles and the conversation, with one meaning
each.

| Term | Meaning |
|---|---|
| Emoji (*émoji*) | One pictograph the app offers, inserted as its Unicode character sequence — a skin tone or a gender variant included |
| Search box (*zone de recherche*) | The text field at the top of the window where **keywords** are typed to filter the emojis |
| Keyword (*mot-clé*) | A word an emoji is found by in the search box — its name or one of its tags, in English or in French |
| Synonym (*synonyme*) | A word of a group of equivalent words (`car, auto, voiture, bagnole`): typed in the search box, whole or its start from 2 letters (`bag`), it also finds the emojis holding a word of its group, in a *Synonyms* section after those found by their own **keywords**; the details panel lists an emoji's synonyms on a line of their own. A group may also hold single symbols (`'`, `` ` ``): the same character for the search, each finding the other's emojis among the real results. The groups are kept in `synonyms.json` next to the exe, which the user may edit |
| Near mode (*mode near*) | A search box text starting with `n:` or `near:`: the grid is not filtered, the **selection** jumps to the best match of the rest of the text, its neighbours around it — F3 / Shift+F3 to the next / previous match |
| Character (*caractère*) | The text an emoji shows, as one types it — `1` for 1️⃣, `?` for ❓, `OK` for 🆗: typed in the search box, it finds the emoji first; listed by hand in the app, and shown among its tags |
| Category (*catégorie*) | A group of emojis by theme (Smileys & People, Animals & Nature, Food & Drink…), browsed without typing: one tab and one section of the grid each |
| Previous window (*fenêtre précédente*) | The window of another app that was in front before the app's window — the one a clicked emoji is inserted into |
| Selection (*sélection*) | The one emoji of the grid framed in the accent colour, moved by the keyboard and by the mouse — the one Enter inserts |
| Shortcut (*raccourci*) | Win+; or Win+., the global keyboard shortcut showing the window from any app — in place of Windows' own emoji panel while the app runs |
| Text cursor (*curseur de texte*) | The blinking insertion point of the previous window, where typed text goes — Win+; shows the window just under it |
| Custom tab (*onglet personnalisé*) | The second tab, a heart, right after *Frequently used*: it holds every **custom group** |
| Custom group (*groupe personnalisé*) | A list of emojis the user keeps at hand: created and named by the user, filled by right click, ordered as the user wants; one section of the custom tab each, kept in `custom-groups.json` next to the exe |
| Special character (*caractère spécial*) | A character hard to type on a keyboard that the tab after the flags offers — ©, «, —, É, €, ±: drawn like text, inserted like an emoji and counted like one among the **frequent** ones; listed in `special-characters.json` next to the exe, which the user may edit — not an emoji's **character** |
| Sub-category (*sous-catégorie*) | A group of a **category**'s emojis — an Emojibase subgroup (*Smiling*, *Hand signs*) for the emojis, a **family** for the special characters —, shown as a row starting with its name, its emojis to its right, when its checkbox is on |
| Family (*famille*) | A group of **special characters** by use — Legal, Currencies…: the **sub-categories** of the special characters' tab |
| Alias (*alias*) | A short text standing for a **special character** or a **snippet** in the search box, easy to type: `<<` for «, `"` for every quotation mark, `tm` for ™, `cs` for ```` ```cs ```` — typed whole, it finds the character first |
| Snippet (*snippet*) | A short text awkward to type, one character or several — ```` ```cs ````, `` ` ``, `=>` —, on one line: drawn like a **special character**, as many cells wide as its text needs; inserted, searched and counted like one. Each belongs to a **snippet group** |
| Snippet group (*groupe de snippets*) | A named list of **snippets**, one tab each after the special characters' — *Developer* by default —, hidden or shown again from the gear's menu or its *Hide group*; kept in `snippet-groups.json` next to the exe, which the user may edit |
| Emoji data (*données des émojis*) | Emojibase's files the emoji list, the emojis' names and their keywords come from: in the `emoji-data` folder next to the exe, written from the copy the exe carries, replaced by *Check for emoji updates…* |
| Frequent (*fréquent*) | An emoji or a **special character** counted by its uses — each use adds 1 to its counter, kept in `usage.json` next to the exe; the most used are shown in the first tab, *Frequently used*, and come first in the search results — among the exact matches, then among the others |
| Details panel (*panneau de détails*) | The band at the bottom of the window showing the **selection** large, with its names and tags in English and in French, its emoticon, and a button copying it to the clipboard |
| Acrylic (*Acrylic*) | Windows' blurred background, the one of the Win+; panel: the windows behind the app's seen blurred through it, under a light veil. A choice of *Window opacity*, in place of a percentage |
| Highlight (*surlignage*) | The colour behind the characters of the details panel's names, tags and emoticons that the search box's text matches — fluorescent yellow by default |
| Zoom (*zoom*) | The size of the emojis — the grid's and the details panel's large one —, 70 % to 400 % of their default size; the texts, the tabs and the window keep theirs. Set by *Emoji zoom* in the settings menu or Ctrl+wheel over the grid |
| Skin tone (*teinte de peau*) | The colour of a person, hand or body part emoji: none — the yellow emoji — or one of Unicode's five, light to dark; a two-person emoji has one per person. Each emoji is shown, inserted and copied in its own tone when it has one, else in the **default tone** |
| Default tone (*teinte par défaut*) | The **skin tone** of every emoji that has none of its own — both persons of a two-person one —, picked from the details panel's tone swatch |
| Startup shortcut (*raccourci de démarrage*) | The `Emoji Selector.lnk` shortcut in the user's Startup folder that *Start with Windows* writes: Windows runs it at sign-in, the app starting hidden in the notification area — not the **shortcut** Win+; |
| Tray icon (*icône de notification*) | The icon the app shows in the notification area, as long as it runs; it shows the emoji the user chose, 🙂 by default — not the **app icon** |
| Flag image (*image de drapeau*) | A Twemoji picture drawing a flag Windows' emoji font cannot — a country flag, England's, Scotland's, Wales' —: carried by the exe, the ones a later Twemoji version changed or added downloaded by *Check for emoji updates…* to the `flag-images` folder next to the exe |
| App icon (*icône de l'application*) | The 🙂 of the exe — in the File Explorer, the startup shortcut, the Task Manager — and of the window: Fluent Emoji's design, fixed, whatever emoji the **tray icon** shows |
