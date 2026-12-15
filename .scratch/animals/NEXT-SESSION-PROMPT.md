# Next session: roll out animals to every Normal and Hard level (D-082 rollout)

Written 2026-12-14. Paste the block below as the first message of the next session (working folder `D:\LandGrand\LandGrand-Sources`, game repo `D:\LandGrand\LandGrand`).

---

```
/ask-matt We are starting the D-082 animals rollout for LandGrand. Read this whole prompt before doing anything.

=== THE USER'S DECISION (2026-12-14, verbatim) ===
"yes, roll out the animals to all levels, make it sure to make it more interactive, add more traps specially in Hard Difficulties"

So:
1. The trial is APPROVED. Mountains Normal 1 (3 deer) and Mountains Hard 1 (3 wild pigs, 2 kites) passed the user's play test.
2. Animals go into ALL the other 46 Normal and Hard levels (Mountains Normal 2-5, Mountains Hard 2-7, Hills/Plains/Plateaus Normal 1-5 and Hard 1-7). Easy levels do NOT change.
3. Animals must be MORE INTERACTIVE than the trial's dodge/calm-only behaviour. What "interactive" means is NOT decided yet: settle it with the user first (see step 1 below).
4. Add MORE TRAPS, above all in Hard. Normal gets a smaller step up.

=== READ FIRST, IN THIS ORDER ===
1. D:\LandGrand\LandGrand-Sources\AGENTS.md and LandGrand/Current Focus.md (last entries: D-082 trial, D-084, D-085, D-086).
2. LandGrand/Decisions/Decision Register.md: D-036, D-040, D-061, D-082, D-084, D-085, D-086.
3. LandGrand/Questions/Open Questions.md: Q-04 (teacher review), Q-05 (learner testing), Q-13 (d) (additions not in the manuscript).
4. D:\LandGrand\LandGrand\.scratch\animals\spec.md: the animal rules (section 3), the trial (section 4) and the DRAFT species table for every level (section 5).
5. D:\LandGrand\LandGrand\.scratch\animals\layouts.md and .scratch\animals\bot\ (Sim.cs, TrialLevels.cs, HillsHardLevels.cs, PlainsHardLevels.cs): how layouts are checked.
6. Code: Assets/Scripts/Rules/Animal.cs, Assets/Scripts/Rules/LevelLayout.cs (all trap lists), Assets/Scripts/Rules/LevelData.cs (the Deer/Pig/Kite helpers near line 3185 and the two trial levels), Assets/Scripts/Play/AnimalHerd.cs, Assets/Scripts/Play/HazardWatcher.cs, Assets/Editor/AnimalObjects.cs, Assets/Tests/EditMode/AnimalTests.cs, Tools/Art/make_animals_art.py, Tools/Audio/make_animals_audio.py.
7. A past prompt that worked well, for the house style: .scratch/hills-hard/CODEX-PROMPT.md.

=== PRECONDITION (ask, do not block on it) ===
The D-085/D-086 changes (pause-menu Settings, quieter effects, louder music) are in code but the scenes have not been rebuilt or play-checked. Ask the user whether they ran LandGrand > Build Levels and LandGrand > Build Main Menu Scene and how the sound felt. If something is wrong, fix it before the rollout.

=== RULES THAT MUST HOLD ===
- D-084: NO falling rocks anywhere. spec.md section 4 still mentions rockfalls for the trial; they were removed. Never add Rockfall entries. Keep the Rockfall code unused.
- D-036: the manuscript (Chapters I-III) names obstacles, traps, pitfalls and time limits, NOT animals. Animals and any new interaction are additions: record them in Q-13 (d) and in the Decision Register, and remind the user to tell the adviser and panel.
- No animal is ever hurt. Calming makes an animal nap or leave. Rare animals (Philippine eagle, crocodile and similar) are only dodged, never landed on.
- Time limits (Normal 180 s, Hard 240 s), checkpoint flags and Easy levels stay the same.
- Hard contact with a dangerous animal = the existing trap rule (last checkpoint, timer running, items kept, D-040). Normal contact = 40 px knock-back plus 1 s rest. Gentle animals only push.
- Fairness (spec section 3): every animal and trap shows a warning first; no animal path within 100 px of a start, checkpoint or goal; the first animal of each type appears alone on flat ground; the goal is reachable without calming any animal; every danger passable with 0.3 s reaction; the bot finishes from 16 start times.
- D-061: species, movement and traps are DATA in LevelCatalog. No per-level, per-landform or per-species if-branches in play scripts.
- Rules are plain C# without Unity types, with NUnit EditMode tests. New play jobs are level parts with Begin(LevelController); moving things read LevelClock.Now; sounds go through LevelController.PlaySfx (which uses GameSettings.GameplaySfxVolume, D-085).
- Every new code line ends with a short basic-English comment (D-033). Never reorder enums or ids; append at the end.
- Art and sound come only from scripts in Tools/Art and Tools/Audio. The user approves a preview picture of every new species before code uses it.
- Scenes are made only by the editor builders. Never hand-edit .unity files. Batch Unity needs the Editor closed; if it is open, ask the user to run the builders.
- Every species must really live at or near the level's place: check it and record the source (spec section 5 is only a draft). A teacher reviews the animals with the lessons (Q-04).
- Git: the user makes commits. Do not commit or push unless asked. A requested commit has a one-sentence message and no Co-Authored-By or AI attribution line.

=== STEP 1: GRILL BEFORE BUILDING (/grill-with-docs) ===
Settle these with the user, one round at a time, each with a recommended answer:

A. "More interactive". Offer concrete options, for example:
   - Animals react to the explorer: graze or look up, flee when the explorer runs close, follow at a distance when the explorer is still.
   - Bounce chains: calming one animal and bouncing off it reaches a secret pickup or a shortcut ledge.
   - Animal helpers: a calmed animal stays as a step for a few seconds, or a gentle animal shows a hidden path (a bird lands where a pickup is buried).
   - Learn-the-animal card: the first time an animal is met, a short fact card names it and its home (ties to the landform lesson; needs teacher review, Q-04).
   - Sound and look cues: each species has its own warning call and pose, so the player reads danger by ear.
   - A collection page or badge for animals met (would touch Profile and achievements).
   Ask which ones, and whether they apply in Normal, Hard or both.
B. "More traps, specially in Hard". Propose numbers from the current counts, for example Normal +2 to +3 traps per level and Hard +4 to +6 traps, at least 3 trap-plus-animal combinations, and a final challenge between the last flag and the goal (as in Mountains Hard 1). Only existing trap kinds (pits, spikes, crumbling ledges, rolling boulders and logs, ice, mud, sand, wind, currents, moving platforms, vents, updrafts, straw piles), unless the user wants a new trap kind. No falling rocks.
C. Species count and art cost: spec section 5 needs about 40 species. Ask whether to reuse shared sprites (one goat, one wild pig, one deer, one kite or eagle, one crab, one duck, one buffalo, and so on) or to draw every species.
D. Do the trial levels get the new interactions and extra traps too, or stay as played?
E. Existing gentle bats, herds, wildebeest, llama and gelada: keep them, or turn them into the new Animal rule?
F. Batch order: landform by landform (recommended: Mountains, then Hills, Plains, Plateaus) and Normal before Hard, with a user play check after each landform?

Record every answer in spec.md (new section "9. Rollout, decided 2026-12-XX"), and as D-087 in the Decision Register, Change Log, Current Focus and Q-13 (d).

=== STEP 2: TICKETS (/to-tickets) ===
Split the decided spec into tracer-bullet tickets in .scratch/animals/issues/, each with blocking edges. Likely shape:
01 Rules: new interaction behaviour in Animal.cs (or a new rule beside it) with tests; trial behaviour unchanged unless D says otherwise.
02 Species data: new AnimalKind values appended at the end, size, movement and sound per species; sources recorded.
03 Art and sound: extend make_animals_art.py / make_animals_audio.py, a preview picture per batch, STOP for the user's approval.
04 Bot checker: Sim.cs support for the new interactions and trap combinations.
05-12 One ticket per landform and difficulty (Mountains Normal 2-5, Mountains Hard 2-7, Hills Normal, Hills Hard, Plains Normal, Plains Hard, Plateaus Normal, Plateaus Hard): bot-checked layouts first (written into layouts.md), then LevelData, level tests, builders, and a play checklist.
13 Final check: all builders, all EditMode tests (report the count), HANDOVER.md with every changed number, everything not checked in the Editor, and the user's play checklist.

=== STEP 3: BUILD (/implement per ticket, /clear between tickets) ===
After each ticket report: files changed, tests added and the pass count (or "not run" and why), any number that differs from spec.md or layouts.md and why, and the Unity menu items the user must run.

=== DONE MEANS ===
All 48 Normal and Hard levels have their decided animals, interactions and extra traps; no falling rocks; Easy levels unchanged; all tests pass; scenes rebuilt by the builders; the user has play-checked each landform; the notes (Decision Register, Change Log, Current Focus, Gameplay Design, Q-13 (d)) are up to date. Nothing committed unless the user asks.
```
