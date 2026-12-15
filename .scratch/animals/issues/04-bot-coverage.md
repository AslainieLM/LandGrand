# 04: Bot covers every new part

**What to build:** The layout checker understands bounce chains to a ledge pickup, Hard bounce shortcuts that skip a trap stretch, flee, follow, the bird hint and trap-plus-animal combinations, so landform layouts can be checked before building.

**Blocked by:** 01, 03

**Status:** done 2026-12-14

**Rules for every ticket:** see `00-rules.md`.

- [x] Sim.cs reports: goal reached without calming, every pickup reachable, shortcut and long way both open, 0.3 s reaction margin, 16 start times
- [x] Counts per level: traps added, combinations, final challenge present (Hard)
- [x] Checked against both trial layouts and one deliberately broken layout that must fail
