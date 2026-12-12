# Trial layouts (D-082), checked 2026-12-12

Source: `bot/TrialLevels.cs`. Everything not listed stays as it is in `LevelData.cs`. All x values are level pixels.

## Mountains Normal 1, Mount Pulag

| Object | Now | Trial |
| --- | --- | --- |
| Spike traps | 1700, 4150, 5550, 6850 | adds 1330, 2900, 3430, 5330 |
| Falling rocks (x, offset) | none | 1790 (0.5), 3120 (0), 4250 (2), 4620 (1) |
| Deer (walkers, gentle) | none | 540-650, 5400-5510, 6370-6580 |
| Ledges | 3 | adds x 6440, top 80, width 64; only reached by bouncing on the third deer |
| Last granite pickup | 6500, height 48 | 6472, height 80, on the new ledge |

## Mountains Hard 1, Mount Mayon

| Object | Now | Trial |
| --- | --- | --- |
| Spike traps | 6 | adds 3140 |
| Falling rocks | 2600 (0), 4500 (1), 8600 (0.5) | adds 1380 (1.5), 6940 (0.5), 8500 (2) |
| Wild pigs (chargers, dangerous) | none | 470-650, 4295-4455, 9050-9180 |
| Kites (swoopers, gentle) | none | 5560-5700 (phase 0), 8180-8320 (phase 1) |
| Pit at 8200 | 64 wide | 96 wide, crossed by 3 crumbling ledges at 8200, 8232, 8264 |
| Steam vent | none | 3840; lifts to three new ledges at 3900, 4040 and 4180 (top 100, width 96), a second route over the spikes at 4000 and the pit at 4200 |

Final challenge: kite over the crumbling bridge (8180), spikes (8400), two falling rocks (8500, 8600), rolling boulder (9000 to 8780), wild pig (9050-9180).

## Check results

| Level | Goal reached | Time | Pickups | Dangers, now and trial |
| --- | --- | --- | --- | --- |
| Normal 1 | 16 of 16 start times | 83.8-85.2 s | 7 of 7 | 9 and 20 |
| Hard 1 | 16 of 16 start times | 113.7-116.5 s | 9 of 9 | 21 and 30 |

Dangers are pits, spike traps, falling rocks, rolling boulders and animals; crumbling ledges are not counted. One Normal 1 start time needed one extra wait.

**Limits of this check.** It proves that both trails can be finished; it does not prove that they feel harder. A simulated player who jumps up to 0.15 s late was caught more often in Normal 1 (7%, 0% and 25% in the three parts, 0% before) but about as often in Hard 1 (46%, 25%, 49%, 53%; before 45%, 26%, 55%, 49%). That player always waits correctly for rocks and kites, so it misses part of the new difficulty. The user's play test decides.
