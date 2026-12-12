# Plateaus Hard 1–7 and the Completion Screen handover

Implementation baseline is 97c223f. The Codex prompt, start guide and related plan edits were present at intake. The build uses Unity 6000.6.9f1.

## Ticket checkpoints

### 01. Kinds, themes and completion totals

- Assets/Scripts/Rules/LevelData.cs appends three draft kind cards and shares nine kinds with Plateaus.
- Assets/Scripts/Rules/LevelLayout.cs appends seven theme values.
- Assets/Scripts/Rules/PlayerProgress.cs exposes whether all four landforms are complete.
- Assets/Scripts/Rules/CompletionSummary.cs and its .meta add the ending totals.
- Assets/Tests/EditMode/CollectionTests.cs checks the revised shelf counts and shared kinds.
- Assets/Tests/EditMode/HillsNormalLevelsTests.cs accounts for zeolite also appearing on Plateaus.
- Assets/Tests/EditMode/PlateausRulesTests.cs checks kind and theme order, the revised shelf, the three cards and completion totals.
- .scratch/plateaus-hard/issues/01-kinds-and-themes.md records the checkpoint.

563 EditMode tests passed at baseline. Five focused expectations failed before the change. All 571 passed after the change, including eight added cases. Unity imported metadata for the assets supplied at baseline. Builder commands and deviations from the spec or layout were both none.

### 02. Seven Plateaus Hard layouts

- Assets/Scripts/Rules/LevelData.cs adds the seven Hard trails, with draft lessons and reviews and the shared Hard start, flags and goal.
- Assets/Tests/EditMode/PlateausHardLevelsTests.cs and its .meta check each trail's size, kinds and marked secret, the final Next button and the five existing badges.
- .scratch/plateaus-hard/issues/02-plateaus-hard-level-data.md records the checkpoint.

All eight new cases failed before the level data was added. All 579 EditMode tests passed after the change. Builder commands and deviations from the spec or layout were both none. Each marked secret is an authored pickup on a high ledge. Other high pickups in the supplied layouts retain their exact positions.

### 03. Theme art, moving slabs, decoration and level builds

- Assets/Editor/LevelThemes.cs adds optional vent, gust and sand art with old defaults and registers the seven themes.
- Assets/Editor/PlateausHardThemes.cs and its .meta connect the new themes and their trail props.
- Assets/Editor/LevelBuilder.cs reads the vent art from the theme.
- Assets/Editor/LevelObjects.cs reads the gust art and uses the slab view for the new vertical platforms.
- Assets/Editor/HardLevelObjects.cs reads the theme's soft-ground tile.
- Assets/Editor/PixelSceneKit.cs names the generator for the new lesson and item cards.
- Assets/Scripts/Play/MovingPlatformView.cs positions both types of slab with the existing travel rule and shared clock.
- Assets/Editor/ThemeArtDefaultsTests.cs checks all old defaults and the new art overrides.
- Assets/Scenes/PlateausHard1.unity through PlateausHard7.unity and their .meta files are generated play scenes.
- Assets/Scenes/Lesson.unity includes the new draft lesson and item pictures.
- ProjectSettings/EditorBuildSettings.asset registers the seven levels.
- .scratch/plateaus-hard/issues/03-themes-objects-props-build.md records the checkpoint.

All 585 EditMode tests passed, including six added art cases. Unity ran LevelBuilder.BuildAll, LessonBuilder.Build and SelectionBuilder.Build. The level builder ran again after limiting herd clearance to the new themes. All 53 earlier play scenes matched 97c223f after comparison of their serialized objects, positions, sprites and timings. The comparison normalizes local IDs, default zero platform fields and appended picture references for kinds never used in the old play scenes.

Two isolated passes of the three asset generators reproduced 148 supplied PNG and WAV outputs byte for byte. The published background preview used existing ground tiles, so each reproduction builds backdrops before generating the new tiles. The project art, sound and generator files retain their baseline bytes. All seven goals keep the specified offset and all gameplay numbers match layouts.md. The prop adjustments appear below.

### 04. Completion Screen, final Description and map

- Assets/Scripts/Rules/CompletionRoute.cs and its .meta add the tested screen choices.
- Assets/Scripts/Rules/CompletionSummary.cs formats the three computed totals.
- Assets/Scripts/Common/GameSettings.cs stores the one-time ending flag on the device.
- Assets/Scripts/Common/CompletionScreenController.cs and its .meta fill the ending totals and return to the map.
- Assets/Scripts/Common/LandformDescriptionController.cs connects the final message, first ending and book button.
- Assets/Scripts/Play/ResultScreen.cs uses the approved first-clear route from Back to Map.
- Assets/Scripts/LandformMap/LandformMapController.cs shows the champion decorations after a full clear.
- Assets/Editor/CompletionBuilder.cs and its .meta build the ending.
- Assets/Editor/LandformDescriptionBuilder.cs adds the final message and See Ending.
- Assets/Editor/LandformMapBuilder.cs adds the animated flag and ribbon.
- Assets/Editor/LevelObjects.cs uses the correct art-generator name if a platform sprite is missing.
- Assets/Editor/LevelThemes.cs and Assets/Editor/ThemeArtDefaultsTests.cs verify all seven authored goal names.
- Assets/Tests/EditMode/CompletionTests.cs and its .meta check the routes and the formatted totals.
- Assets/Scenes/CompletionScreen.unity and its .meta are the new built ending scene.
- Assets/Scenes/LandformDescription.unity and Assets/Scenes/LandformMap.unity include the new controls and decorations.
- ProjectSettings/EditorBuildSettings.asset registers CompletionScreen.
- .scratch/plateaus-hard/issues/04-completion-screen-and-map-flag.md records the checkpoint.

Unity ran LandformDescriptionBuilder.Build, LandformMapBuilder.Build and CompletionBuilder.Build. Six focused cases failed before wiring. All 605 EditMode tests then passed, including 13 ending cases and seven goal-name cases added during review. The built Completion Screen was opened in Play Mode and rendered at 960 × 540 (16:9) and 1200 × 540 (20:9). All six Micro 5 labels fit at 22 px. Both frames were inspected. The audit restored the existing device ending flag afterward.

The approved deviation is the first-clear result button route described below. No authored level numbers changed.

### 05. Full rebuild and handover

- CONTEXT.md adds Hot-spring vent, Gelada troop and Completion Screen.
- Assets/Scenes/Profile.unity includes the new item pictures.
- .scratch/plateaus-hard/issues/05-final-check-and-handover.md records the final checkpoint.
- .scratch/plateaus-hard/HANDOVER.md records the build evidence, inventory and play checklist.

All seven builders succeeded, writing 67 scenes in total. All 605 EditMode tests passed with zero failures or skips. The final scene audit confirmed 53 earlier play scenes match their baseline behavior in serialized data and confirmed the new ending assets. 58 earlier scene files were checked against the baseline. 55 rebuilt files with equivalent serialization were restored to their baseline bytes. The four shared scenes with requested updates were kept.


## Layout and art checks

All seven gameplay layouts match layouts.md. The start is (40, 0), the three checkpoints are at 2400, 4800 and 7200, and the goal is at 9440 on a 9600-pixel trail. Each has a 240-second limit, nine pickups and one marked secret on a high ledge. The marked secret retains its exact position even where a trail has other high pickups. Walk speed stays 84 px/s.

Each goal sprite has visible pixels on its bottom row. All seven use the specified (24, 24) offset from the goal line and ground. The saved scenes place their centres at (9464, 24). The scene audit checked all seven names and sprites, 42 backdrop layers, each trail's music and ambience, the theme-specific art and sound references, all five slab routes and the three decorative ladders.

The re-run of the supplied walk-84 physics bot reached all seven goals in 112.6–128.3 seconds. All 63 pickups were reachable, the layout lint passed, and all 91 time-shift runs finished. The same run reproduced the earlier Hills Hard and Plains Hard timings.

The existing prop-fit helpers choose clear spots near the planned placements. Grounded prop centres were adjusted to match the visible bottom row of the supplied pictures.

| Trail | Prop | Planned centre y | Built centre y |
| --- | --- | ---: | ---: |
| H2 | Giant lobelia | 10 | 12 |
| H4 | Juniper | 10 | 8 |
| H6 | Millet | 6 | 7 |
| H6 | Terrace step | 8 | 5 |

The three Mesa Verde ladder centres are (2296, 95), (3608, 95) and (4588, 127). Each picture's small sandstone lip meets its ledge top. The ladders have no collision or climbing script.

### Props moved more than 64 px

| Trail | Prop | Planned x | Built x | Distance |
| --- | --- | ---: | ---: | ---: |
| H2 | lammergeier | 2000 | 2065 | 65 px |
| H3 | sand_ripple | 1720 | 1909 | 189 px |
| H3 | sand_ripple | 1920 | 2073 | 153 px |
| H3 | sand_ripple | 3920 | 4059 | 139 px |
| H3 | sand_ripple | 8520 | 8709 | 189 px |
| H3 | sand_ripple | 8720 | 8873 | 153 px |
| H4 | juniper_mesa | 3560 | 3625 | 65 px |
| H5 | snow_drift | 1840 | 2209 | 369 px |
| H5 | snow_drift | 2120 | 2349 | 229 px |
| H5 | snow_drift | 2400 | 2489 | 89 px |
| H5 | snow_drift | 3520 | 3709 | 189 px |
| H5 | snow_drift | 5200 | 5409 | 209 px |
| H5 | snow_drift | 5480 | 5549 | 69 px |
| H5 | snow_drift | 7720 | 8109 | 389 px |
| H5 | snow_drift | 8000 | 8249 | 249 px |
| H5 | snow_drift | 8280 | 8389 | 109 px |
| H6 | millet | 1920 | 1710 | 210 px |
| H6 | millet | 2060 | 2238 | 178 px |
| H6 | millet | 2200 | 2308 | 108 px |
| H6 | millet | 5000 | 5406 | 406 px |
| H6 | millet | 5140 | 5476 | 336 px |
| H6 | millet | 5280 | 5546 | 266 px |
| H6 | millet | 5420 | 5616 | 196 px |
| H6 | millet | 5560 | 5686 | 126 px |
| H6 | millet | 8920 | 9156 | 236 px |
| H6 | millet | 9060 | 9226 | 166 px |
| H6 | millet | 9200 | 9296 | 96 px |
| H6 | millet | 9340 | 8570 | 770 px |
| H7 | alpine_cushion | 680 | 907 | 227 px |
| H7 | alpine_cushion | 860 | 1039 | 179 px |
| H7 | alpine_cushion | 1040 | 1129 | 89 px |
| H7 | alpine_cushion | 4280 | 4655 | 375 px |
| H7 | alpine_cushion | 4460 | 4745 | 285 px |
| H7 | alpine_cushion | 4640 | 4835 | 195 px |
| H7 | alpine_cushion | 4820 | 4925 | 105 px |
| H7 | alpine_cushion | 5000 | 5407 | 407 px |
| H7 | alpine_cushion | 5180 | 5539 | 359 px |
| H7 | alpine_cushion | 5360 | 5629 | 269 px |
| H7 | alpine_cushion | 5540 | 5719 | 179 px |
| H7 | alpine_cushion | 5720 | 5863 | 143 px |
| H7 | alpine_cushion | 8780 | 8907 | 127 px |
| H7 | bharal | 5800 | 5735 | 65 px |

## Changes not in the spec

The user approved one change to the Result Screen route on 2026-11-24. On the first completed Hard 7 result, Back to Map opens the Plateaus Description Screen so its map button can open the ending. Next stays hidden. The Result Screen layout and badge notification keep their existing behavior. Once the device has seen the ending, the result's Back to Map action goes directly to the map. The Plateaus book can reopen the ending.

## Review

- **Standards.** The Codex review found zero hard violations. The follow-up fixed the generator name in a missing-platform error. The existing Champion badge predicate was kept and tested against the completion rule.
- **Spec.** The Codex review found zero runtime mismatches. The follow-up added seven EditMode assertions for the authored goal names.
- Claude's independent review compares the uncommitted working tree against 97c223f. The source, scenes, metadata and tests include untracked files.

## Editor evidence and remaining checks

- The ending was inspected in the Unity Game view at [16:9](../../Logs/PlateausHard/completion-gameview-960x540.png) and [20:9](../../Logs/PlateausHard/completion-gameview-1200x540.png). All six lines fit at 22 px in Micro 5. These views were opened directly in the Editor to check layout.
- The full final progression through the result, description, ending and map has automated route coverage. The hands-on sequence, the seven manual trail runs, in-game audio, and an Android build and device playthrough remain open.
- All lesson, review, kind and ending text retains its draft status under Q-04. Teacher review remains open.

## Play checklist for the user

The user reported on 2026-12-12: "Yes, all passed". The Android Back check on a device stays open until a device build exists.

- [x] H1–H7 each. Check the lesson, place banner, goal alignment and 240-second limit. Collect all nine pickups on each trail, including the marked secret.
- [x] H1 hot springs puff and lift. H2 geladas nudge and chatter. H3 sand gusts push left and play the stronger gust sound. H4 slabs move both ways and the ladders are decoration. H5 blue ice slides and snow gusts push left. H6 loess slows walking. H7 combines gusts, ice, crumbling ledges, updrafts, yaks and the vertical slab.
- [x] Check that the old vents in Mountains Easy 2, gusts in Mountains Normal, sand in Hills Easy 3, and herds in Plains Hard still look and sound as before.
- [x] Check the Plateaus Collection shelf has 36 kinds and that the coal, meteorite and opal cards open.
- [x] Finish Hard 7 with the previous levels cleared. Confirm there is no Next Episode button and the Land Grand Champion notice appears. Tap Back to Map and check the Plateaus Description message.
- [x] From the description, open the Completion Screen. Check the stars out of 180, rocks and minerals out of 67, and badges out of 46. Tap Back to Map and check the golden flag and the “All landforms explored!” ribbon. Try Android Back on the ending when checking a device.
- [x] Replay Hard 7 or revisit the description after the first ending. Check the map action skips the ending. Open the Plateaus book and use See Ending to reopen the screen on demand. Check that levels remain replayable.

## Builds and logs

Use the Unity 6000.6.9f1 batch commands in [CODEX-START.md](CODEX-START.md), with one builder per Editor process.

1. LevelBuilder.BuildAll
2. LessonBuilder.Build
3. SelectionBuilder.Build
4. LandformMapBuilder.Build
5. LandformDescriptionBuilder.Build
6. ProfileBuilder.Build
7. CompletionBuilder.Build

Builder logs, EditMode XML, asset reproduction results and the serialized scene comparison are under Logs/PlateausHard. The builders reported no project compilation, missing asset or builder errors. Unity's licensing client logged an access-token refresh warning and continued with the existing local license.

## Scene files built

- Assets/Scenes/MountainsEasy1.unity
- Assets/Scenes/MountainsEasy2.unity
- Assets/Scenes/MountainsEasy3.unity
- Assets/Scenes/MountainsNormal1.unity
- Assets/Scenes/MountainsNormal2.unity
- Assets/Scenes/MountainsNormal3.unity
- Assets/Scenes/MountainsNormal4.unity
- Assets/Scenes/MountainsNormal5.unity
- Assets/Scenes/MountainsHard1.unity
- Assets/Scenes/MountainsHard2.unity
- Assets/Scenes/MountainsHard3.unity
- Assets/Scenes/MountainsHard4.unity
- Assets/Scenes/MountainsHard5.unity
- Assets/Scenes/MountainsHard6.unity
- Assets/Scenes/MountainsHard7.unity
- Assets/Scenes/HillsEasy1.unity
- Assets/Scenes/HillsEasy2.unity
- Assets/Scenes/HillsEasy3.unity
- Assets/Scenes/HillsNormal1.unity
- Assets/Scenes/HillsNormal2.unity
- Assets/Scenes/HillsNormal3.unity
- Assets/Scenes/HillsNormal4.unity
- Assets/Scenes/HillsNormal5.unity
- Assets/Scenes/HillsHard1.unity
- Assets/Scenes/HillsHard2.unity
- Assets/Scenes/HillsHard3.unity
- Assets/Scenes/HillsHard4.unity
- Assets/Scenes/HillsHard5.unity
- Assets/Scenes/HillsHard6.unity
- Assets/Scenes/HillsHard7.unity
- Assets/Scenes/PlainsEasy1.unity
- Assets/Scenes/PlainsEasy2.unity
- Assets/Scenes/PlainsEasy3.unity
- Assets/Scenes/PlainsNormal1.unity
- Assets/Scenes/PlainsNormal2.unity
- Assets/Scenes/PlainsNormal3.unity
- Assets/Scenes/PlainsNormal4.unity
- Assets/Scenes/PlainsNormal5.unity
- Assets/Scenes/PlainsHard1.unity
- Assets/Scenes/PlainsHard2.unity
- Assets/Scenes/PlainsHard3.unity
- Assets/Scenes/PlainsHard4.unity
- Assets/Scenes/PlainsHard5.unity
- Assets/Scenes/PlainsHard6.unity
- Assets/Scenes/PlainsHard7.unity
- Assets/Scenes/PlateausEasy1.unity
- Assets/Scenes/PlateausEasy2.unity
- Assets/Scenes/PlateausEasy3.unity
- Assets/Scenes/PlateausNormal1.unity
- Assets/Scenes/PlateausNormal2.unity
- Assets/Scenes/PlateausNormal3.unity
- Assets/Scenes/PlateausNormal4.unity
- Assets/Scenes/PlateausNormal5.unity
- Assets/Scenes/PlateausHard1.unity
- Assets/Scenes/PlateausHard2.unity
- Assets/Scenes/PlateausHard3.unity
- Assets/Scenes/PlateausHard4.unity
- Assets/Scenes/PlateausHard5.unity
- Assets/Scenes/PlateausHard6.unity
- Assets/Scenes/PlateausHard7.unity
- Assets/Scenes/Lesson.unity
- Assets/Scenes/DifficultySelection.unity
- Assets/Scenes/LevelSelection.unity
- Assets/Scenes/LandformMap.unity
- Assets/Scenes/LandformDescription.unity
- Assets/Scenes/Profile.unity
- Assets/Scenes/CompletionScreen.unity

## Final file inventory

215 files added or changed by this work. The pre-existing Codex prompt and planning edits are outside this inventory.

- .scratch/plateaus-hard/HANDOVER.md
- .scratch/plateaus-hard/issues/01-kinds-and-themes.md
- .scratch/plateaus-hard/issues/02-plateaus-hard-level-data.md
- .scratch/plateaus-hard/issues/03-themes-objects-props-build.md
- .scratch/plateaus-hard/issues/04-completion-screen-and-map-flag.md
- .scratch/plateaus-hard/issues/05-final-check-and-handover.md
- Assets/Art/Completion.meta
- Assets/Art/Completion/Sprites.meta
- Assets/Art/Completion/Sprites/completion_plateau.png.meta
- Assets/Art/Items/Sprites/coal.png.meta
- Assets/Art/Items/Sprites/meteorite.png.meta
- Assets/Art/Items/Sprites/opal.png.meta
- Assets/Art/LandformMap/Sprites/Labels/champion_ribbon.png.meta
- Assets/Art/LandformMap/Sprites/Plateaus/champion_flag_0.png.meta
- Assets/Art/LandformMap/Sprites/Plateaus/champion_flag_1.png.meta
- Assets/Art/Lesson/Sprites/lesson_antarctic.png.meta
- Assets/Art/Lesson/Sprites/lesson_deccan.png.meta
- Assets/Art/Lesson/Sprites/lesson_ethiopia.png.meta
- Assets/Art/Lesson/Sprites/lesson_loess.png.meta
- Assets/Art/Lesson/Sprites/lesson_mesa_verde.png.meta
- Assets/Art/Lesson/Sprites/lesson_tassili.png.meta
- Assets/Art/Lesson/Sprites/lesson_tibet.png.meta
- Assets/Art/Level/Sprites/Backdrop/CliffDwellings.meta
- Assets/Art/Level/Sprites/Backdrop/CliffDwellings/L0.png.meta
- Assets/Art/Level/Sprites/Backdrop/CliffDwellings/L1.png.meta
- Assets/Art/Level/Sprites/Backdrop/CliffDwellings/L2.png.meta
- Assets/Art/Level/Sprites/Backdrop/CliffDwellings/L3.png.meta
- Assets/Art/Level/Sprites/Backdrop/CliffDwellings/L4.png.meta
- Assets/Art/Level/Sprites/Backdrop/CliffDwellings/L5.png.meta
- Assets/Art/Level/Sprites/Backdrop/DeccanTraps.meta
- Assets/Art/Level/Sprites/Backdrop/DeccanTraps/L0.png.meta
- Assets/Art/Level/Sprites/Backdrop/DeccanTraps/L1.png.meta
- Assets/Art/Level/Sprites/Backdrop/DeccanTraps/L2.png.meta
- Assets/Art/Level/Sprites/Backdrop/DeccanTraps/L3.png.meta
- Assets/Art/Level/Sprites/Backdrop/DeccanTraps/L4.png.meta
- Assets/Art/Level/Sprites/Backdrop/DeccanTraps/L5.png.meta
- Assets/Art/Level/Sprites/Backdrop/IcePlateau.meta
- Assets/Art/Level/Sprites/Backdrop/IcePlateau/L0.png.meta
- Assets/Art/Level/Sprites/Backdrop/IcePlateau/L1.png.meta
- Assets/Art/Level/Sprites/Backdrop/IcePlateau/L2.png.meta
- Assets/Art/Level/Sprites/Backdrop/IcePlateau/L3.png.meta
- Assets/Art/Level/Sprites/Backdrop/IcePlateau/L4.png.meta
- Assets/Art/Level/Sprites/Backdrop/IcePlateau/L5.png.meta
- Assets/Art/Level/Sprites/Backdrop/LoessTerraces.meta
- Assets/Art/Level/Sprites/Backdrop/LoessTerraces/L0.png.meta
- Assets/Art/Level/Sprites/Backdrop/LoessTerraces/L1.png.meta
- Assets/Art/Level/Sprites/Backdrop/LoessTerraces/L2.png.meta
- Assets/Art/Level/Sprites/Backdrop/LoessTerraces/L3.png.meta
- Assets/Art/Level/Sprites/Backdrop/LoessTerraces/L4.png.meta
- Assets/Art/Level/Sprites/Backdrop/LoessTerraces/L5.png.meta
- Assets/Art/Level/Sprites/Backdrop/RoofOfWorld.meta
- Assets/Art/Level/Sprites/Backdrop/RoofOfWorld/L0.png.meta
- Assets/Art/Level/Sprites/Backdrop/RoofOfWorld/L1.png.meta
- Assets/Art/Level/Sprites/Backdrop/RoofOfWorld/L2.png.meta
- Assets/Art/Level/Sprites/Backdrop/RoofOfWorld/L3.png.meta
- Assets/Art/Level/Sprites/Backdrop/RoofOfWorld/L4.png.meta
- Assets/Art/Level/Sprites/Backdrop/RoofOfWorld/L5.png.meta
- Assets/Art/Level/Sprites/Backdrop/SandstoneArches.meta
- Assets/Art/Level/Sprites/Backdrop/SandstoneArches/L0.png.meta
- Assets/Art/Level/Sprites/Backdrop/SandstoneArches/L1.png.meta
- Assets/Art/Level/Sprites/Backdrop/SandstoneArches/L2.png.meta
- Assets/Art/Level/Sprites/Backdrop/SandstoneArches/L3.png.meta
- Assets/Art/Level/Sprites/Backdrop/SandstoneArches/L4.png.meta
- Assets/Art/Level/Sprites/Backdrop/SandstoneArches/L5.png.meta
- Assets/Art/Level/Sprites/Backdrop/SimienHighlands.meta
- Assets/Art/Level/Sprites/Backdrop/SimienHighlands/L0.png.meta
- Assets/Art/Level/Sprites/Backdrop/SimienHighlands/L1.png.meta
- Assets/Art/Level/Sprites/Backdrop/SimienHighlands/L2.png.meta
- Assets/Art/Level/Sprites/Backdrop/SimienHighlands/L3.png.meta
- Assets/Art/Level/Sprites/Backdrop/SimienHighlands/L4.png.meta
- Assets/Art/Level/Sprites/Backdrop/SimienHighlands/L5.png.meta
- Assets/Art/Level/Sprites/Props/alpine_cushion.png.meta
- Assets/Art/Level/Sprites/Props/bharal_00.png.meta
- Assets/Art/Level/Sprites/Props/bharal_01.png.meta
- Assets/Art/Level/Sprites/Props/cliff_ladder.png.meta
- Assets/Art/Level/Sprites/Props/dry_teak.png.meta
- Assets/Art/Level/Sprites/Props/giant_lobelia.png.meta
- Assets/Art/Level/Sprites/Props/gust_sand_00.png.meta
- Assets/Art/Level/Sprites/Props/gust_sand_01.png.meta
- Assets/Art/Level/Sprites/Props/gust_sand_02.png.meta
- Assets/Art/Level/Sprites/Props/gust_sand_03.png.meta
- Assets/Art/Level/Sprites/Props/gust_snow_00.png.meta
- Assets/Art/Level/Sprites/Props/gust_snow_01.png.meta
- Assets/Art/Level/Sprites/Props/gust_snow_02.png.meta
- Assets/Art/Level/Sprites/Props/gust_snow_03.png.meta
- Assets/Art/Level/Sprites/Props/hotspring_steam_00.png.meta
- Assets/Art/Level/Sprites/Props/hotspring_steam_01.png.meta
- Assets/Art/Level/Sprites/Props/hotspring_steam_02.png.meta
- Assets/Art/Level/Sprites/Props/hotspring_steam_03.png.meta
- Assets/Art/Level/Sprites/Props/hotspring_steam_warn_00.png.meta
- Assets/Art/Level/Sprites/Props/hotspring_steam_warn_01.png.meta
- Assets/Art/Level/Sprites/Props/juniper_mesa.png.meta
- Assets/Art/Level/Sprites/Props/lammergeier_00.png.meta
- Assets/Art/Level/Sprites/Props/lammergeier_01.png.meta
- Assets/Art/Level/Sprites/Props/langur_00.png.meta
- Assets/Art/Level/Sprites/Props/langur_01.png.meta
- Assets/Art/Level/Sprites/Props/millet_00.png.meta
- Assets/Art/Level/Sprites/Props/millet_01.png.meta
- Assets/Art/Level/Sprites/Props/saharan_cypress.png.meta
- Assets/Art/Level/Sprites/Props/sand_ripple.png.meta
- Assets/Art/Level/Sprites/Props/snow_drift.png.meta
- Assets/Art/Level/Sprites/Props/snow_petrel_00.png.meta
- Assets/Art/Level/Sprites/Props/snow_petrel_01.png.meta
- Assets/Art/Level/Sprites/Props/terrace_step.png.meta
- Assets/Art/Level/Sprites/Props/wild_turkey_00.png.meta
- Assets/Art/Level/Sprites/Props/wild_turkey_01.png.meta
- Assets/Art/Level/Sprites/blue_ice_top.png.meta
- Assets/Art/Level/Sprites/boulder_big_deccan.png.meta
- Assets/Art/Level/Sprites/boulder_big_iceplateau.png.meta
- Assets/Art/Level/Sprites/boulder_big_loess.png.meta
- Assets/Art/Level/Sprites/boulder_big_mesaverde.png.meta
- Assets/Art/Level/Sprites/boulder_big_simien.png.meta
- Assets/Art/Level/Sprites/boulder_big_tassili.png.meta
- Assets/Art/Level/Sprites/boulder_big_tibet.png.meta
- Assets/Art/Level/Sprites/boulder_small_deccan.png.meta
- Assets/Art/Level/Sprites/boulder_small_iceplateau.png.meta
- Assets/Art/Level/Sprites/boulder_small_loess.png.meta
- Assets/Art/Level/Sprites/boulder_small_mesaverde.png.meta
- Assets/Art/Level/Sprites/boulder_small_simien.png.meta
- Assets/Art/Level/Sprites/boulder_small_tassili.png.meta
- Assets/Art/Level/Sprites/boulder_small_tibet.png.meta
- Assets/Art/Level/Sprites/cave_house.png.meta
- Assets/Art/Level/Sprites/cliff_palace_ladder.png.meta
- Assets/Art/Level/Sprites/deccan_soil.png.meta
- Assets/Art/Level/Sprites/deccan_top.png.meta
- Assets/Art/Level/Sprites/gelada_00.png.meta
- Assets/Art/Level/Sprites/gelada_01.png.meta
- Assets/Art/Level/Sprites/gelada_02.png.meta
- Assets/Art/Level/Sprites/highland_village.png.meta
- Assets/Art/Level/Sprites/hill_fort_gate.png.meta
- Assets/Art/Level/Sprites/iceplateau_soil.png.meta
- Assets/Art/Level/Sprites/iceplateau_top.png.meta
- Assets/Art/Level/Sprites/ledge_deccan.png.meta
- Assets/Art/Level/Sprites/ledge_iceplateau.png.meta
- Assets/Art/Level/Sprites/ledge_loess.png.meta
- Assets/Art/Level/Sprites/ledge_mesaverde.png.meta
- Assets/Art/Level/Sprites/ledge_simien.png.meta
- Assets/Art/Level/Sprites/ledge_tassili.png.meta
- Assets/Art/Level/Sprites/ledge_tibet.png.meta
- Assets/Art/Level/Sprites/loess_soft_top.png.meta
- Assets/Art/Level/Sprites/loess_soil.png.meta
- Assets/Art/Level/Sprites/loess_top.png.meta
- Assets/Art/Level/Sprites/mesaverde_soil.png.meta
- Assets/Art/Level/Sprites/mesaverde_top.png.meta
- Assets/Art/Level/Sprites/research_station.png.meta
- Assets/Art/Level/Sprites/rock_art_shelter.png.meta
- Assets/Art/Level/Sprites/sandstone_slab.png.meta
- Assets/Art/Level/Sprites/simien_soil.png.meta
- Assets/Art/Level/Sprites/simien_top.png.meta
- Assets/Art/Level/Sprites/summit_camp.png.meta
- Assets/Art/Level/Sprites/tassili_soil.png.meta
- Assets/Art/Level/Sprites/tassili_top.png.meta
- Assets/Art/Level/Sprites/tibet_soil.png.meta
- Assets/Art/Level/Sprites/tibet_top.png.meta
- Assets/Art/Level/Sprites/vent_hotspring.png.meta
- Assets/Art/Level/Sprites/yak_00.png.meta
- Assets/Art/Level/Sprites/yak_01.png.meta
- Assets/Art/Level/Sprites/yak_02.png.meta
- Assets/Audio/sfx_gelada.wav.meta
- Assets/Audio/sfx_gust_strong.wav.meta
- Assets/Editor/CompletionBuilder.cs
- Assets/Editor/CompletionBuilder.cs.meta
- Assets/Editor/HardLevelObjects.cs
- Assets/Editor/LandformDescriptionBuilder.cs
- Assets/Editor/LandformMapBuilder.cs
- Assets/Editor/LevelBuilder.cs
- Assets/Editor/LevelObjects.cs
- Assets/Editor/LevelThemes.cs
- Assets/Editor/PixelSceneKit.cs
- Assets/Editor/PlateausHardThemes.cs
- Assets/Editor/PlateausHardThemes.cs.meta
- Assets/Editor/ThemeArtDefaultsTests.cs
- Assets/Scenes/CompletionScreen.unity
- Assets/Scenes/CompletionScreen.unity.meta
- Assets/Scenes/LandformDescription.unity
- Assets/Scenes/LandformMap.unity
- Assets/Scenes/Lesson.unity
- Assets/Scenes/PlateausHard1.unity
- Assets/Scenes/PlateausHard1.unity.meta
- Assets/Scenes/PlateausHard2.unity
- Assets/Scenes/PlateausHard2.unity.meta
- Assets/Scenes/PlateausHard3.unity
- Assets/Scenes/PlateausHard3.unity.meta
- Assets/Scenes/PlateausHard4.unity
- Assets/Scenes/PlateausHard4.unity.meta
- Assets/Scenes/PlateausHard5.unity
- Assets/Scenes/PlateausHard5.unity.meta
- Assets/Scenes/PlateausHard6.unity
- Assets/Scenes/PlateausHard6.unity.meta
- Assets/Scenes/PlateausHard7.unity
- Assets/Scenes/PlateausHard7.unity.meta
- Assets/Scenes/Profile.unity
- Assets/Scripts/Common/CompletionScreenController.cs
- Assets/Scripts/Common/CompletionScreenController.cs.meta
- Assets/Scripts/Common/GameSettings.cs
- Assets/Scripts/Common/LandformDescriptionController.cs
- Assets/Scripts/LandformMap/LandformMapController.cs
- Assets/Scripts/Play/MovingPlatformView.cs
- Assets/Scripts/Play/ResultScreen.cs
- Assets/Scripts/Rules/CompletionRoute.cs
- Assets/Scripts/Rules/CompletionRoute.cs.meta
- Assets/Scripts/Rules/CompletionSummary.cs
- Assets/Scripts/Rules/CompletionSummary.cs.meta
- Assets/Scripts/Rules/LevelData.cs
- Assets/Scripts/Rules/LevelLayout.cs
- Assets/Scripts/Rules/PlayerProgress.cs
- Assets/Tests/EditMode/CollectionTests.cs
- Assets/Tests/EditMode/CompletionTests.cs
- Assets/Tests/EditMode/CompletionTests.cs.meta
- Assets/Tests/EditMode/HillsNormalLevelsTests.cs
- Assets/Tests/EditMode/PlateausHardLevelsTests.cs
- Assets/Tests/EditMode/PlateausHardLevelsTests.cs.meta
- Assets/Tests/EditMode/PlateausRulesTests.cs
- CONTEXT.md
- ProjectSettings/EditorBuildSettings.asset
