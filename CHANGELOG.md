# Changelog

## v0.9.5-beta (10th December 2026)

Ready for FM27 27.2.0, and two fixes from your reports: memory for cloud saves and moved folders, and the language for moved folders.

- **FM27 27.2.0.** SI's update changed six of the files the mod builds on, so 0.9.4's builder left SI's files alone: no blank questions, but none of the mod's own questions, chats and commentary either. The media data is moved onto SI's new files. SI gave text ids to about 90 reply lines that had none; four of them are lines the mod had already rewritten, and the mod's wording stays. Same language, **English (FM27 Media Mod 2)**: nothing new to choose. The plugins needed no change for 27.2.0.
- **Memory with cloud saves and moved folders** (Press Room 0.15.6, Treatment Room 0.6.7, Partnerships 0.3.2). The mod keeps its memory with each save, but only looked for saves in `Documents\Sports Interactive\Football Manager 27\games`. With a cloud save, a save in a subfolder, or FM's folder moved to another drive, the save was never found, so every load started blank: the head of media gone, the Treatment Room and Partnerships with nothing to say. All three now take the save from the game's own record (folder, name and extension).
- **The language with a moved FM folder** (builder 1.0.4). The builder only put the language in `Documents\...\languages` and failed with "Could not find a part of the path" when FM's folder had moved. It now finds FM's folder from the `--user_data_location` launch option, from the folder of a save the game has loaded, or from FM's own record of the last game saved. If it still can't, it builds nothing and keeps SI's files (no blank questions), and `builder.log` says what to do; the `LanguagesFolder` setting still overrides it. The Treatment Room's staff faces come from the same folder.
- Nothing else changes: Tabloid 0.6.10, Media Lab 0.6.2, Team Talk Filter 0.3.1, Core 0.2.5 and Reader 0.2.3 are as in 0.9.4.

## v0.9.4-beta (30th November 2026)

Uninstalling made safe, and everyone brought up to the build I play with: the press and the fans read the news far more carefully.

- **Uninstalling puts SI's files back.** A player removed the plugins but left the builder in place, which kept the game's press files modded, so questions showed blank on the game's own English. The builder (1.0.3) now checks for the mod's plugins (Press Room, Tabloid, Media Lab, Team Talk Filter) first. With none left, it builds nothing, puts SI's own `media.fmf` and `simatch.fmf` back from its backups and moves FM's caches aside; then the builder can be deleted. If the backups are gone, `builder.log` says so and points to Steam's verify. New uninstall steps in INSTALL.md.
- **Stories wait for the right question** (Press Room 0.15.4). Agent news, "word is..." stories, fans' groups and dressing-room lines need a question about the same player or subject, checked against the question as it's shown (the journalist's version, not SI's). A topic-only match is refused when the question names someone else. A follow-up from the same journalist gets no greeting or opener.
- **Online outlets don't have callers.** Digital outlets borrow phone-in versions only with callers and listeners turned into readers, and never one with other radio words (phones, switchboard, on air, studio...).
- **Every keyword checked** (Press Room 0.15.5, Tabloid 0.6.9 and 0.6.10). Every word the press and the fans react to was run against every headline, story line and question in SI's English, and every changed reading was reviewed.
  - The Terraces: "unbeaten", "undefeated", "closing", "won't", "designed" and "resigning" no longer match defeat, win or signing words; "leaves fans purring" and cup exits aren't sales; "encouraging signs" and "no new arrivals" aren't signings; "cup draw" isn't a draw; "look out for" and "knocked out" aren't injuries; "no complaints" isn't unrest; a win still to be played isn't a win. Debuts, new managers and new contracts have their own kinds. 1,787 of 40,744 lines change kind.
  - Headlines: words inside quote marks are never swapped. FURY only for fuming or seething, THE CHOP not on "could be sacked", CRISIS only for pressure on someone. Rewrites that came out as broken English ("seals move to on loan", "seething by") are fixed. 350 of 1,993 rewritten headlines change.
  - The press: transfer, injury, partnership, dressing-room and pressure questions are recognised more tightly (the injury topic from 774 questions to 159, pressure lines from 1,505 to 759). "How do you move on from here?" is no longer a transfer question; "withdraws transfer request" settles a dressing-room story.
- **Core 0.2.5:** the old tabs no longer show for a few seconds at the end of loading.
- Nothing else changes: the same language (**English (FM27 Media Mod 2)**), Media Lab 0.6.2, Team Talk Filter 0.3.1 and Reader 0.2.3. The Treatment Room (0.6.6) and Partnerships (0.3.1) are unchanged; their zips now carry Core 0.2.5.

## v0.9.3-beta (28th November 2026)

A fix release for three problems players reported. Thank you to everyone who sent logs.

- **The language is now made on a fresh install.** The builder looked for FM's language template as `example.ltf`, but FM ships it zipped (`example.zip`), so on a new install the mod's language was never made, however often FM was restarted. The builder (1.0.2) now reads the template straight from FM's zip; the language it makes is exactly the same. If `builder.log` said "example.ltf is not there yet", start FM once with 0.9.3, then choose **English (FM27 Media Mod 2)**.
- **A reminder to choose the language.** Until **English (FM27 Media Mod 2)** is chosen in Preferences > Language, a note at the top of the screen says so (Press Room 0.15.3). Without the language, the mod's extra questions and chat replies show up blank. **Close** hides the note for the session; `[Notices] LanguageCheck` in `uk.nik.fm27mediamod.pressroom.cfg` turns it off.
- **Uninstalling: a missing step.** FM keeps a compiled copy of the press and chat files in its caches, so after the mod is removed they need clearing, or the mod's lines stay and show blank. The full steps are in INSTALL.md.
- Nothing else changes: the same language data (version 2), Tabloid 0.6.8, Media Lab 0.6.2, Team Talk Filter 0.3.1, Core 0.2.4 and Reader 0.2.3. The Treatment Room and Partnerships are unchanged.

## v0.9.2-beta (24th November 2026)

Three downloads from now on: the Media Mod, and the first betas of its two sister mods, the **Treatment Room** and **Partnerships**. Each works on its own.

### The Media Mod

- **The Press Office** (Press Room 0.15.1; the Media Office until now) has a new look and a front page, **This week**:
  - the pressure on you, with your league position and last five results;
  - the next press conference, and which journalist is likely to come after you, and why;
  - your press office's hours, the jobs on your desk and the stories running;
  - how the press room, the fans and the dressing room feel about you.

  Every other tab has the new look too.
- **Contract talks aren't transfers.** Talks over a new contract for one of your own players now read as renewals in the whispers, the press and the deals list, not as a signing. Earlier renewals in a save are refiled when it loads.
- **How they took it.** After a chat or a team meeting, the Dressing room tab records your line and the room's reaction ("16 Downcast, 11 Unimpressed"), with how the room felt before.
- A brief back against an agent now waits for a question it fits.
- With the sister mods installed, the press raise their stories (at most one of each per press conference): a recurring injury, a squad stretched by injuries, the department short of staff, a partnership split up or back together, a new pair starting to click. In The Terraces, fans now and then talk about a partnership under the match stories (Tabloid 0.6.8).
- **One column of buttons on the right-hand edge** (new: Core 0.2.4). The Press Office, the Treatment Room and Partnerships each get a button, stacked with Heffem's Academy Manager hub if you have it. A short note pops out beside a button when there's something worth a look, and opens the right page. The buttons show only in a game, not on the start screens.
- **A fact sheet** (new: Reader 0.2.3). On each load and each new game day, the Reader reads a few facts from the game (league position, the next and last opponents, the head physio and the medical lead) for the other parts. It only reads.
- No new language data: the language is still **English (FM27 Media Mod 2)**, and the builder (1.0.1) is unchanged. Media Lab (0.6.2) and Team Talk Filter (0.3.1) are unchanged.

### Treatment Room 0.6.6-beta (new)

Your medical department, readable. It reads Training > Medical Centre, a player's medical pages and Club > Staff > Medical Team, keeps a record per save, and changes nothing in the game.

- **Guidance from the team:** who's out, who's at risk as far as your department can see, and what's waiting on you. One card for each problem (low condition, low match sharpness, workload and tactical intensity, recurring problems): what it is, who to watch, what the department would do and why, signed by the member of staff who'd give that advice. How far the department sees depends on how good your staff are.
- **Your medical team** at the top, with faces from your facepack if it has them.
- **Sports science:** the latest risk assessment, workload, the season's injuries by month, and how good the flags have been.
- **Briefing, Player files** (each player's record and the physio's view), **Department** (the club's medical staff and their skills, filtered by squad and role, against the division), **Physio's record** (how the estimates held up) and **Diary**.
- A panel on Medical Centre > Season Summary, and a note when a treatment choice lands in your inbox.

### Partnerships 0.3.1-beta (new)

Your player partnerships, readable. It reads the tactics screen, the match screen and the players' happiness pages, keeps a record per save, and changes nothing in the game.

- **This XI:** your XI on a pitch with a line for each partnership, on a seven-step scale built on the game's own bands. For each pair: results when both start and when one plays without the other, the positions they've played together in (and how each went), and who's next when one is missing.
- **Every partnership**, **Coming through** (pairs building an understanding before the game recognises them) and **What the players say**.
- An optional PAIRS button on the tactics pitch that draws the same lines there.

## v0.9.1-beta (22nd November 2026)

- **Language data version 2** (choose **English (FM27 Media Mod 2)** in Preferences > Language):
  - 448 lines that called a named player or manager "they" now use the game's own he/she wording, as SI's originals did ("Every club would want Pablo Felipe after the way he's played").
  - Opposition players are named by surname in the post-match answers ("Morishita was superb", not "Ryoya").
  - Reworded: the "supporters left early" answer that sounded as if you'd scored after they left; "Okay; done."; and one line that read too much like SI's own wording.
- **Press Room voices:** the journalist versions of four questions follow the same wording.
- **Builder 1.0.1:** counts new entries correctly in its log, says "the game's file (SI's, or another mod's)" when it backs up a file another mod has changed, and tells you when an older mod language is still in your languages folder.
- Works alongside mods that replace `simatch.fmf` with different files inside (checked with the Realistic Match Ratings & Smarter AI Selection Mod).

## v0.9.0-beta (22nd November 2026)

First public beta.
