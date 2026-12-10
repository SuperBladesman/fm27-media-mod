# Installing Super Bladesman's FM27 Media Mod (beta)

The mod changes Football Manager 27's media and dressing-room world: press conferences, interviews, player and staff chats, team talks, news and fan reactions. It never touches the match engine.

The same steps install the two sister mods, the **Treatment Room** and **Partnerships** (see [The sister mods](#the-sister-mods-treatment-room-and-partnerships) below). Each is a separate download and works with or without the Media Mod.

## What you need

- **Football Manager 27 on Windows**, with the game in English. Tested on Steam; Epic should work but hasn't been tried. macOS is not supported in the beta.
- **BepInEx 6 (bleeding edge, Unity IL2CPP, x64)**, the loader that runs code mods in FM27. The mod is tested with build **be.785**; newer builds should work.
- About 5 minutes, plus a slow first launch while BepInEx prepares itself.
- A **single-player** game. Online and shared saves aren't supported.

The mod is free. It ships only its own files: it never includes BepInEx, Sports Interactive's files or anyone else's mods.

---

## Step 1: Do you already have BepInEx?

Open your FM27 game folder. On Steam: right-click Football Manager 27 > **Manage** > **Browse local files**. It's the folder with `fm.exe` in it.

You **already have BepInEx** if you see **all** of these:

- a `BepInEx` folder;
- a `dotnet` folder;
- **either** `winhttp.dll` **or** `version.dll` (some mods, such as BassyBoy's stadium pack, install BepInEx with `version.dll`).

These sit in the game folder itself, beside `fm.exe`, not inside `BepInEx`. **Can't see either one?** Windows hides file extensions by default, so the file may show as just **winhttp** or **version** (type: *Application extension*). In File Explorer, choose **View > Show > File name extensions** (Windows 10: tick **File name extensions** on the View tab) to see the `.dll`.

**The surest test:** open `BepInEx\LogOutput.log` in Notepad. If its date changes each time you start FM, BepInEx is working. Its first line also shows your build, something like `BepInEx 6.0.0-be.785`.

- **LogOutput.log updates when you start FM:** you have BepInEx. Skip to **Step 3**. Do **not** install a second copy, and never have both `winhttp.dll` and `version.dll` in the game folder.
- **No LogOutput.log, or it never updates:** BepInEx isn't loading. Do **Step 2** first.

## Step 2: Install BepInEx (only if you don't have it)

1. Close FM27.
2. Go to the BepInEx bleeding-edge builds page: <https://builds.bepinex.dev/projects/bepinex_be>
3. Under build **#785**, download **`BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.785+6abdba4.zip`**. Make sure it's **Unity.IL2CPP**, **win**, **x64**. Mono or x86 builds won't work.
4. Extract the zip **straight into the game folder**, so that `BepInEx`, `dotnet`, `winhttp.dll` and `doorstop_config.ini` sit beside `fm.exe`. No extra folder level.
5. Start FM27 and wait. **The first launch can take several minutes** while BepInEx builds its files, and FM may look frozen. Leave it until the main menu appears.
6. Quit FM27. You should now have `BepInEx\plugins`, `BepInEx\config` and `BepInEx\interop` folders.

## Step 3: Install the mod

1. Close FM27.
2. Download the latest `FM27-Media-Mod-<version>.zip` from the [Releases page](https://github.com/SuperBladesman/fm27-media-mod/releases).
3. Extract it **into the game folder**, letting the zip's `BepInEx` folder merge with yours. You should end up with:
   - in `BepInEx\plugins`: `FM27MediaMod PressRoom`, `FM27MediaMod Tabloid`, `FM27MediaMod MediaLab`, `FM27MediaMod TeamTalkFilter`, `FM27MediaMod Core` and `FM27MediaMod Reader`;
   - in `BepInEx\patchers`: `FM27MediaMod Builder` (the builder and its `data` folder).
4. Start FM27. Before the main menu, the mod's **builder** runs once. It takes about 10 to 30 seconds, and FM may look frozen while it works. It:
   - writes the mod's language file, built from your own copy of FM27's English, into your languages folder;
   - updates the game's question, chat and commentary files (`media.fmf`, `simatch.fmf`), keeping copies of SI's originals in `BepInEx\FM27MediaMod\backups`;
   - moves FM's caches aside (into `_to_delete` beside them) so FM rebuilds them.

   What it did is written to `BepInEx\FM27MediaMod\builder.log`. After that it checks in under a second and does nothing unless something has changed.
5. Go to **Preferences > Language** and choose **English (FM27 Media Mod 2)** (the number is the mod's data version; always pick the highest). FM compiles it the first time, which takes a moment.

   **Don't skip this step.** The mod's extra questions and answers exist only in its own language. On FM's ordinary English, some questions show up blank and some answers are missing. Until you choose it, a note at the top of the screen reminds you which language to pick.
6. Load your save, or start a new game. In a game, a column of buttons appears on the right-hand edge of the screen (beside Heffem's Academy Manager hub, if you have it). **P** opens the Press Office.

### If the language isn't in the list

Open `BepInEx\FM27MediaMod\builder.log` and look at the lines that start with `language:`.

- **"built"** or **"up to date"**: the language is in your languages folder (`Documents\Sports Interactive\Football Manager 27\languages`, as `FM27 Media Mod 2.ltf`). Look for **English (FM27 Media Mod 2)** in the list.
- **"example.ltf is not there yet"**: you have 0.9.2 or earlier. Those versions looked for FM's language template in a form FM doesn't provide, so restarting FM never helped. Update to 0.9.3 or later and start FM: the builder makes the language from FM's own `example.zip`.
- **"template was not found"**: FM's `example.zip` is missing from both your languages folder and the game's `data\game_simulation\templates\user_folder\languages`. Steam: verify the game files, then start FM again.
- **"FM27's own folder was not found"** (0.9.5 and later) or **"Could not find a part of the path"** (earlier): you have moved FM's folder to another drive (FM's Preferences > Detailed > Your World, or the `--user_data_location` launch option) and the builder couldn't tell where. It builds nothing until it knows, so no question shows blank. Start FM, load a save, close FM and start it again: from 0.9.5 the mod remembers the folder of the save you loaded. Or tell it directly: with FM closed, open `BepInEx\config\uk.nik.fm27mediamod.builder.cfg` in Notepad and set `LanguagesFolder` to the `languages` folder inside your moved FM folder, for example `LanguagesFolder = D:\Games\Sports Interactive\Football Manager 27\languages`.

---

## Updating the mod

1. Close FM27 and extract the new zip over the old one, letting the folders merge.
2. Start FM. If the builder's data has changed, it rebuilds (10 to 30 seconds); otherwise it checks in under a second.
3. If the language number has gone up, choose the new one in **Preferences > Language**. The older `FM27 Media Mod <n>.ltf` stays in your languages folder; you can delete it (and its `.ltc`) with FM closed.

From 0.9.1 to 0.9.5 the language stays at **English (FM27 Media Mod 2)**, so there's nothing to choose. If your language was never made (see [If the language isn't in the list](#if-the-language-isnt-in-the-list)), 0.9.3 and later make it at the next start: then choose it.

---

## The sister mods: Treatment Room and Partnerships

Two separate downloads from the same [Releases page](https://github.com/SuperBladesman/fm27-media-mod/releases). Each works on its own or alongside the Media Mod. They read the game's own screens and change nothing in the game.

- **Treatment Room** (`FM27-Treatment-Room-<version>.zip`): your medical department, readable. Guidance from your own staff, the sports science evidence, each player's record, your physios' track record. In a game, **+** opens it.
- **Partnerships** (`FM27-Partnerships-<version>.zip`): your player partnerships, readable. How each pair does together and apart, in which positions, who's next, who's coming through. In a game, **&** opens it.

To install either one:

1. Close FM27.
2. Extract the zip into the game folder, letting its `BepInEx` folder merge with yours. Each zip also holds `FM27MediaMod Core` and `FM27MediaMod Reader`, the same files as in the Media Mod's zip: if Windows asks, let it replace them.
3. Start FM and load your save. There's no builder run and no language to choose.

They learn as you go, from the screens you open:

- **Treatment Room:** open **Training > Medical Centre** and **Club > Staff > Medical Team** once, then save the game. If your facepack has photos of your head physio and medical lead, they show on its front page.
- **Partnerships:** open your **Tactics** screen and watch your matches. The results and positions fill in over a few matches.

With the Media Mod installed as well, the press and the fans pick up their stories: an injury crisis, a partnership split up, a pair back together.

## After an FM27 patch

- SI's patches restore the game's media files, and BepInEx rebuilds its own files on the next launch, which is slow again, once.
- The builder notices the patch on that launch and redoes its work. No restart is needed.
- If SI has changed a file the mod patches so that a change no longer fits, the builder leaves SI's files as they are and says so in `builder.log`. The game then runs without the mod's extra questions, chats and commentary until a mod update arrives.
- If something stops working after a patch, check the Releases page for an update before reporting it.

## If the builder says "already holds mod content"

The game's `media.fmf` or `simatch.fmf` already has mod changes in it that the builder didn't make, for example from an older hand-made version. Steam: right-click FM27 > **Properties** > **Installed Files** > **Verify integrity of game files**, then start FM again.

## Your saves

The mod keeps its own memory (what you said, who you've upset, your press office, and the Treatment Room's and Partnerships' records) **per save**, in `BepInEx\FM27MediaMod`. Loading a save brings back that save's memory; a new game starts fresh. From 0.9.5 this works wherever the save is: cloud saves, a moved FM folder and subfolders included (up to 0.9.4 only saves in `Documents\...\games` were found, so other loads started with a blank memory). What the mod learns after your last save is lost if you reload without saving, as it is in the game.

## Settings

Most options are on the Press Office's **Settings** tab. The rest are in `BepInEx\config\uk.nik.fm27mediamod.<name>.cfg`, which you can open with Notepad while FM is closed.

## Uninstalling

From 0.9.4, the builder puts SI's own files back for you. Do it in this order:

1. Close FM27. In `BepInEx\plugins`, delete the Media Mod's plugin folders: `FM27MediaMod PressRoom`, `FM27MediaMod Tabloid`, `FM27MediaMod MediaLab` and `FM27MediaMod TeamTalkFilter`, plus `FM27MediaMod Core` and `FM27MediaMod Reader` unless you keep a sister mod. **Leave the builder where it is for now.**
2. Start FM27 and wait for the main menu. With none of the mod's plugins left, the builder makes nothing: it puts SI's own `media.fmf` and `simatch.fmf` back from its backups and moves FM's caches aside, so the mod's lines don't linger. `BepInEx\FM27MediaMod\builder.log` says "uninstall: SI's own media.fmf put back".
3. Set **Preferences > Language** back to **English**, then close FM27.
4. Delete the `FM27MediaMod Builder` folder from `BepInEx\patchers`, and the `BepInEx\FM27MediaMod` folder (it also holds the sister mods' records). You can also delete the `FM27 Media Mod <n>.ltf` files (and `.ltc`) from `Documents\Sports Interactive\Football Manager 27\languages`, and the `_to_delete` folder the builder leaves in `%LOCALAPPDATA%\Sports Interactive\Football Manager 27`.
5. Only if no other mod needs BepInEx: delete `BepInEx`, `dotnet`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` and `changelog.txt` from the game folder. Leave `version.dll` alone if another mod installed it.

### If the questions still show blank after uninstalling

This happens if the builder was deleted before FM was started without the plugins, if `BepInEx\FM27MediaMod` (which holds the backups) had already gone, if `builder.log` says "still holds the mod's changes", or if you uninstalled 0.9.3 or earlier. The game's media files still hold the mod's questions, and the game's own English has no words for them. To fix it:

1. Close FM27. Make sure the `FM27MediaMod Builder` folder is gone from `BepInEx\patchers`.
2. Steam: right-click FM27 > **Properties** > **Installed Files** > **Verify integrity of game files**. This puts SI's original media files back. It also removes any other mod's `simatch.fmf` or `media.fmf`, so copy those back in afterwards if you use one.
3. **Clear FM's caches.** With FM closed, paste `%LOCALAPPDATA%\Sports Interactive\Football Manager 27` into the File Explorer address bar and delete the `Caches` folder (or rename it). FM keeps its own compiled copy of the press, chat and interview files there, and rebuilds the folder at the next start, which takes a little longer once.

**Uninstalling a sister mod:** close FM27 and delete `FM27MediaMod TreatmentRoom` or `FM27MediaMod Partnerships` from `BepInEx\plugins`. Delete `FM27MediaMod Core` and `FM27MediaMod Reader` too if nothing else of the mod's is left. Nothing else to undo: neither changes the game's files.

## Works with

- BassyBoy's stadium pack, which installs BepInEx itself (see Step 1).
- Heffem Academy Manager.
- Other BepInEx plugins, as long as only one copy of BepInEx is installed.
- **Other mods that replace `simatch.fmf` or `media.fmf`** (match-rating or match-engine mods, for example), as long as they change different files inside the archive. This mod changes only `events/match_events.xml` in `simatch.fmf`, and the press, chat and interview files in `media.fmf`. Install the other mod's file, then start FM: the builder keeps a copy of it and adds this mod's changes on top. Checked with the *Realistic Match Ratings & Smarter AI Selection Mod*.
  - After an SI patch or a Steam verify, copy the other mod's file back in (once it has been updated for the patch). The builder adds this mod again at the next start.
  - If the other mod changes the same file inside the archive, the builder leaves the game's file as it is and says so in `builder.log`.

## Known limits (beta)

- English only. Windows only. Single-player only.
- Built for men's and women's football; please report anything that reads wrong in a women's save.
- It changes words, memory and the media screens. It does not change the match engine.
- The right-hand buttons are tested beside Heffem's Academy Manager. Without it, they sit in a column down the right-hand edge (`FallbackTop` in `uk.nik.fm27mediamod.core.cfg` moves them).

## Reporting a problem

Open an [issue on GitHub](https://github.com/SuperBladesman/fm27-media-mod/issues). Please attach a screenshot, `BepInEx\LogOutput.log` and `BepInEx\FM27MediaMod\builder.log`, and say which screen you were on. The logs can contain your save's folder path, so check them before posting if that matters to you.

## Support the mod

The mod is and will stay free, with no paid features or early access. If you'd like to say thanks, there's a [Ko-fi page](https://ko-fi.com/superbladesman), also behind the **Sponsor** button at the top of the GitHub page.

*Super Bladesman's FM27 Media Mod is a fan-made mod with no official link to SEGA or Sports Interactive. Football Manager is a trademark of Sports Interactive Limited.*
