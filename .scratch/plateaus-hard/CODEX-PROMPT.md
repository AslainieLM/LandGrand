You are building Plateaus Hard 1–7 and the Completion Screen for LandGrand, a Unity 6000.6.9f1 2D pixel-art platformer for Grade 5 pupils in the Philippines. This is the LAST episode. Repo: D:\LandGrand\LandGrand. 480x270 pixel-perfect camera. The ART, BACKGROUNDS, SOUND and bot-checked LAYOUTS are already made by Claude (commit 97c223f). Your job is the C# code only.

=== READ FIRST, IN THIS ORDER ===
1. AGENTS.md (repo root).
2. .scratch/plateaus-hard/CODEX-START.md — house rules, batch commands, ticket order.
3. .scratch/plateaus-hard/spec.md — decisions (section 2), levels (3), code changes (4), objects (5), content (6), the Completion Screen (7), assets, theme table and props (8).
4. .scratch/plateaus-hard/layouts.md — the exact data for H1–H7 (bot-checked at walk 84; bot files .scratch/plateaus-hard/bot-check-*.txt). Copy the numbers exactly.
5. .scratch/plateaus-normal/HANDOVER.md, .scratch/plains-hard/HANDOVER.md and CONTEXT.md — patterns to reuse: optional ThemeArt fields with null defaults (PlatformSprite, PlatformArtAbove, BatFrames, BatSound, IceTop and their *Script fields), herds on the Bat rule, updrafts, vertical moving platforms, trail prop helpers.
6. Each ticket in .scratch/plateaus-hard/issues/ right before you start it.

=== WHAT YOU ARE BUILDING ===
- Seven Hard levels (width 9600, start (40, 0), goal 9440, checkpoints 2400, 4800 and 7200, 240 s, 9 pickups with one secret at y >= 72):
  H1 Deccan Plateau (DeccanTraps, goal Hill Fort Gate) — hot-spring vents (SteamVent rule) and crumbling ledges.
  H2 Ethiopian Highlands (SimienHighlands, goal Highland Village) — gelada troops (herd = new Bat(cx, 6f, 48f, 0f, period, phase)).
  H3 Tassili n'Ajjer (SandstoneArches, goal Rock Art Shelter) — sand gusts (WindZone, pushes LEFT only) and soft sand.
  H4 Mesa Verde (CliffDwellings, goal Cliff Palace Ladder) — high ledges, updrafts, sandstone slabs (horizontal MovingPlatform and MovingPlatform.Vertical); ladders are props only.
  H5 Antarctic Plateau (IcePlateau, goal Research Station) — blue ice (IceZone) and snow gusts.
  H6 Loess Plateau (LoessTerraces, goal Cave House) — loess sand (SandZone) and crumbling ledges.
  H7 Tibetan Plateau finale (RoofOfWorld, goal Summit Camp) — snow gusts, ice, crumbles, updrafts, yak herds, vertical slabs.
- NO new rules. Every object reuses an existing rule and its numbers.
- New optional ThemeArt fields (null keeps today's art, so every old level is unchanged): VentRim (null = "vent"), VentSteamFrames (null = "Props/steam"), VentWarnFrames (null = "Props/steam_warn"), GustFrames (null = "Props/gust"), GustSound (null = "sfx_gust.wav"), SandTop (null = "soft_top"), each with a script field for the missing-asset message. The vent build (LevelBuilder.cs), gust build (LevelObjects.cs) and soft-sand strip (HardLevelObjects.cs) read them.
- Theme looks (spec section 8 table): DeccanTraps hot-spring vent art; SimienHighlands gelada herd (gelada, 3 frames, facing right, sfx_gelada.wav); SandstoneArches sand gusts (Props/gust_sand, sfx_gust_strong.wav); CliffDwellings sandstone_slab platforms; IcePlateau blue_ice_top and snow gusts (Props/gust_snow, sfx_gust_strong.wav); LoessTerraces SandTop "loess_soft_top"; RoofOfWorld blue ice, snow gusts, yak herd (yak, 3 frames, sfx_herd_hooves.wav from make_plains_hard_audio.py), sandstone slabs.
- Kinds: append coal (rock), meteorite (rock), opal (mineral) at the END of ItemCatalog.All (Plateaus only, IsDraft). Add Episode.Plateaus to zeolite, calcite, olivine, clay, loess, feldspar, mica, chromite and serpentinite. Plateaus shelf 24 -> 36; Collection total 64 -> 67.
- Themes appended at the END of LevelTheme: DeccanTraps, SimienHighlands, SandstoneArches, CliffDwellings, IcePlateau, LoessTerraces, RoofOfWorld.
- Ambience: the existing Plateaus Hard entry amb_highwind_hard for all seven; music bgm_plateaus. No new badges (mesa_ranger, world_plateaus, steady_plateaus, plateau_master and land_grand_champion already exist).
- Completion Screen (spec section 7; the manuscript's name, P069 and Figure 4E): PlayerProgress.IsGameComplete and CompletionSummary (plain C#, tested); the Plateaus Description Screen shows "You explored all four landforms!" when the game is complete, goes to the new CompletionScreen scene once (PlayerPrefs "LandGrand.CompletionSeen"), and shows a "See Ending" button on book visits after completion; the new scene (CompletionScreenController + CompletionBuilder.Build, menu "LandGrand > Build Completion Scene", in Build Settings) shows the start-up background layers, completion_plateau with the explorer on it, "Land Grand Explorer!", "You explored mountains, hills, plains and plateaus!", Stars n/180, Rocks and minerals n/67, Badges n/total, "Thank you for playing Land Grand!", one Back to Map button, menu music; the Landform Map shows the golden champion flag and the "All landforms explored!" ribbon only when the game is complete.

=== TICKETS (follow blocking edges) ===
01 Kinds, themes, IsGameComplete, CompletionSummary (no blockers), with tests (shelf 36, total 67, ids appended).
02 Level data (needs 01): Plateaus Hard 1–7 exactly as layouts.md, with a PlateausHard(...) helper like PlainsHard(...); text from spec section 6; PlateausHardLevelsTests.cs; progression and badge tests (Plateaus Hard 7 has no Next Episode).
03 Theme fields, seven themes, props, build (needs 01, 02): the six ThemeArt fields and the defaults test, vent/gust/sand builds, seven theme entries, living props via the trail prop helpers (report any moved > 64 px), missing-asset errors naming make_plateaus_hard_art.py / make_plateaus_hard_backdrops.py / make_plateaus_hard_audio.py. Run the three scripts (identical output) and the level, lesson and selection builders. Check old vents, gusts, sand, herds, ice and platforms are unchanged against HEAD.
04 Completion Screen, last Description Screen, map flag (needs 01): route rule in plain C# with tests; CompletionScreen scene and builder; description and map builders.
05 Final check (needs all): all seven builders, tests, CONTEXT.md words (Hot-spring vent, Gelada troop, Completion Screen), .scratch/plateaus-hard/HANDOVER.md with the play checklist from ticket 05.

=== HARD RULES ===
- D-061: level differences are data. No per-level, per-landform or per-theme if-branches in play scripts.
- Rules are plain C# with NO Unity types and NUnit EditMode tests. 563 tests pass now; report the new count.
- Do NOT change the SteamVent, WindZone, SandZone, IceZone, Bat, Updraft, CrumbleLedge or MovingPlatform rules. Gusts push left only.
- Timed things read LevelClock.Now; sounds via LevelController.PlaySfx.
- Never reorder Episode, LevelTheme, badge ids or kind ids; add at the end. The save file format does not change; "Completion seen" is a device setting.
- Walk speed is 84 px/s everywhere.
- Mountains, Hills, Plains, Plateaus Easy and Plateaus Normal must play and look exactly as before.
- Do NOT edit anything in Tools/Art or Tools/Audio or any PNG/OGG/WAV. Only run the scripts. If an asset is missing or looks wrong, stop and report.
- Use layouts.md numbers exactly. If one cannot work, stop and report; never change it silently. If a goal sprite has clear rows at its base, you may lower its offset but report it.
- All lesson, review, kind and screen text is a draft (Q-04): use the spec text as written.
- Every new code line ends with a short basic-English comment (D-033).
- Scenes are made only by the editor builders. Never hand-edit .unity files.
- Anything not in the spec is a change: write it down and ask.
- Do NOT commit or push. Do NOT edit the Obsidian vault (D:\LandGrand\LandGrand-Sources).
- Batch Unity needs the Editor closed. If Unity cannot run, still write the tests and say clearly they were not run.

=== AFTER EACH TICKET, REPORT ===
Files added/changed (one line each); tests added and the pass count (or "not run" and why); any number changed from spec.md or layouts.md and why; the Unity builder command(s) to run, or "none". Set the ticket's Status line to done (<date>, <test count>).

=== FINAL HANDOVER (ticket 05) ===
In .scratch/plateaus-hard/HANDOVER.md and your last message: every file built, final test count, every changed number with reason, every prop moved > 64 px, any goal offset changed, everything not checked in the Editor, "Changes not in the spec", and the user play checklist. Claude reviews the build after you hand over.
