# 01: Gentle and dangerous animal reactions

**What to build:** Animals react to the explorer. Gentle walkers graze while the explorer is far, look up within 160 px, flee to the far end of their path when the explorer lands from a jump within 80 px (walking up calmly does not scare them) and walk back after 3 s, and follow at a distance (never closer than 60 px, only on their own path) when the explorer stands still for 2 s. Dangerous walkers and chargers graze, look up within 160 px, then give their existing warning; they never follow or flee. Swoopers are unchanged. Both trial levels (Mountains Normal 1 deer, Mountains Hard 1 wild pigs) show the reactions; their traps stay as played.

**Blocked by:** None (can start immediately)

**Status:** done 2026-12-14, waiting for the user's play check

**Rules for every ticket:** see `00-rules.md`.

- [x] Reaction rule in the Rules assembly, with tests for graze, look up, flee on landing, walk back, follow distance, and no follow or flee for dangerous animals
- [x] Existing trial behaviour (calm, nap 4 s, push, charge, swoop) unchanged; the 9 existing Animal tests still pass
- [x] Reaction kind is data per animal, not a species branch
- [x] New graze and look-up poses for deer and wild pig from Tools/Art; preview shown and approved by the user before use
- [x] Bot (Sim.cs) models flee and follow; both trial layouts still finish from 16 start times
- [x] Level Builder rebuilds both trial scenes; all EditMode tests pass (count reported)
- [x] User play-check list for the two trial levels
