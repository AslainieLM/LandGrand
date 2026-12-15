# Next session: ticket 05 batch 2, Hills species, art and sound (D-087)

Paste everything below the line into a new session that starts in `D:\LandGrand\LandGrand-Sources`.

---

Start ticket 05 batch 2: the Hills species check, art and sound for the animal rollout (D-087).

## Read first

1. `D:\LandGrand\LandGrand-Sources\AGENTS.md`, then `LandGrand/Current Focus.md` and `LandGrand/Maintenance/Skill Guide.md` (choose the skills before you start).
2. `D:\LandGrand\LandGrand\.scratch\animals\issues\00-rules.md` and `issues\05-species-art-sound.md`.
3. `D:\LandGrand\LandGrand\.scratch\animals\spec.md`: section 5 (the Hills row), section 5a (how batch 1, Mountains, was checked and recorded), the "Ticket 05 batch 1 approved and installed" notes, and section 9 (the rollout decisions).
4. `Tools/Art/make_species_art.py`, `Tools/Art/make_animals_art.py` (the `--batch` and `--install` modes, `preview()`), `Tools/Art/make_herd_animals_art.py`, and `Tools/Audio/make_animals_audio.py` (the `MOUNTAINS` list and `batch()`). Batch 2 repeats their pattern for Hills.
5. `Assets/Scripts/Rules/Animal.cs` (`AnimalKind`, `AnimalNature`, `Animal.Of`) and `Assets/Scripts/Play/AnimalObjects.cs` (pose rows and sound names per kind).

## What batch 2 must do

Check every Hills species planned in spec section 5 against a source for its place, and list every swap. Then draw the Hills animals, make their calls, show the user one preview picture and one sound preview, and stop until the user approves. Only after approval, install the art and sounds and add the new `AnimalKind` values.

Planned Hills animals (spec section 5):

- **Normal:**
  - 1 Hundred Islands: crab.
  - 2 Callao Cave: bats (already there).
  - 3 Pagsanjan: monitor lizard.
  - 4 Banaue: duck.
  - 5 Cappadocia: horse.
- **Hard (two each):**
  - 1 Corella: civet, owl.
  - 2 Antipolo: goat, kite.
  - 3 Masungi: macaque, bats (already there).
  - 4 Pililla: carabao, kite.
  - 5 Clew Bay: sheep, gull.
  - 6 Rome: cat, gull.
  - 7 Guilin: water buffalo, cormorant.

Already known from earlier sessions (verify, do not trust blindly):

- **Already in the game:** bats as `Animal.Flitter`, and herds as gentle walkers in Hills Normal 2 and 4 and Hills Hard 3 and 7 (ticket 02). Count those animals; do not add new art for them.
- **Banaue:** the Philippine duck was not confirmed in the Cordillera. Propose a confirmed native swap of the same body type, or keep it and record why.
- **Corella (Bohol):** the Philippine tarsier and the civet are confirmed there; the scops owl is not. Propose a confirmed bird or swap.
- **Reuse:** the monitor lizard (Pagsanjan), the macaque (Masungi) and the kite (Antipolo, Pililla) already exist as kinds from batch 1 or the trial. Reuse them where the species check allows, and recolour only if the local species looks different.

## Rules that must hold

- D-036: the game follows the final manuscript, Chapters I–III. Animals are an addition: record them in Q-13 (d) and the Decision Register, and remind the user to tell the adviser and panel.
- D-084: no falling rocks anywhere.
- No animal is ever hurt. Rare animals are only dodged, never landed on.
- D-061: species, movement and traps are data in `LevelCatalog`. No per-level, per-landform or per-species if-branches in play scripts.
- Art and sound come only from scripts in `Tools/Art` and `Tools/Audio`. The user approves a preview picture before code uses new art.
- Never reorder enums or ids; append at the end. Every new code line ends with a short basic-English comment (D-033).
- Rules are plain C# with NUnit EditMode tests.
- Scenes are made only by the editor builders; never hand-edit `.unity` files.
- Batch Unity needs the Editor closed. Use Unity 6000.6.9f1 only. Write logs to `.scratch/animals/logs/`.
- Every species must really live at its level's place. Check it with a web search and record the source in spec section 5b, in the same table layout as 5a.
- Git: the user makes the commits. Do not commit or push unless the user asks for that specific commit. A commit has a one-sentence message and no `Co-Authored-By` trailer or other AI attribution line.
- Keep the user's email and personal details private.

## Current state (2026-12-15)

- Tickets 01–04 are done. Ticket 05 batch 1 (Mountains) is installed. Tickets 06 (Mountains Normal 2–5) and 07 (Mountains Hard 2–7) are built.
- D-088: the explorer now walks at 96 px/s and the first jump is 300 (about 50 px; double jump about 79 px). The bot (`.scratch/animals/bot/Sim.cs`) uses the same numbers. Bounce-only ledges must stay at 88 px or higher.
- EditMode tests: 654/654 pass. Build Everything finishes all 9 builders (the static `Reset` in `StartScreenMusic` was renamed `ForgetLastGame`).
- The user's play check of Mountains, including the new movement, is still outstanding. Hills levels (tickets 08 and 09) must wait for it. The species check and art previews in this batch do not.
- Nothing from this work is committed.

## Steps

1. Run the species check. Write spec section 5b with Level, Species, Body type and movement, Check, and Source, and list every proposed swap.
2. Ask the user to approve the swaps in one round, with a recommended answer for each.
3. Draw the new body types and recolours in `Tools/Art/make_species_art.py`, behind a `--batch hills` mode. Write `art-preview-hills.png`.
4. Add the Hills calls to `Tools/Audio/make_animals_audio.py` as a `HILLS` list. The preview goes to `.scratch/animals/audio-hills/`.
5. Show the preview picture and the sounds, then STOP until the user approves.
6. After approval:
   - Install the PNGs and sounds with `--install`.
   - Append the `AnimalKind` values and their `AnimalNature` rows.
   - Add pose rows and calls in `AnimalObjects.cs`.
   - Extend the two kind tests in `AnimalTests.cs`.
7. Run the batch build (`LevelBuilder.BuildAll`) and the EditMode tests with Unity 6000.6.9f1. Check that `ProjectSettings` did not change.
8. Record the batch in `spec.md`, in ticket 05 and in `LandGrand/Maintenance/Change Log.md`. Update Q-13 (d) in `LandGrand/Questions/Open Questions.md`.
9. Tell the user that tickets 08 (Hills Normal) and 09 (Hills Hard) come next, after their Mountains play check.
