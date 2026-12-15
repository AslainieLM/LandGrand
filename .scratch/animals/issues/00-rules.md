# Rules for every animals rollout ticket (D-087)

Design: `../spec.md` (section 3 animal rules, section 9 rollout). Decisions: D-036, D-040, D-061, D-082, D-084, D-085, D-086, D-087.

- No falling rocks anywhere (D-084). Never add Rockfall entries.
- No animal is ever hurt. Calming makes an animal nap or leave. Rare animals (Philippine eagle, crocodile and similar) are only dodged, never landed on.
- Time limits (Normal 180 s, Hard 240 s), checkpoint flags and Easy levels stay the same.
- Hard contact with a dangerous animal = the trap rule (last checkpoint, timer running, items kept, D-040). Normal contact = 40 px knock-back plus 1 s rest. Gentle animals only push.
- Fairness: every animal and trap shows a warning first; no animal path within 100 px of a start, checkpoint or goal; the first animal of each type appears alone on flat ground; the goal is reachable without calming any animal; every danger passable with 0.3 s reaction; the bot finishes from 16 start times.
- D-061: species, movement, reactions and traps are data in LevelCatalog. No per-level, per-landform or per-species if-branches in play scripts.
- Rules are plain C# without Unity types, with NUnit EditMode tests. Play jobs are level parts with Begin(LevelController); moving things read LevelClock.Now; sounds go through LevelController.PlaySfx.
- Every new code line ends with a short basic-English comment (D-033). Never reorder enums or ids; append at the end.
- Art and sound come only from scripts in Tools/Art and Tools/Audio. The user approves a preview picture before code uses new art.
- Scenes are made only by the editor builders. Never hand-edit .unity files. Batch Unity needs the Editor closed.
- Git: the user makes commits. Do not commit or push unless asked.
- After each ticket report: files changed, tests added and pass count (or "not run" and why), numbers that differ from spec.md or layouts.md and why, and the Unity menu items the user must run.
