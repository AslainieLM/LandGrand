# Rollout layouts (D-087)

Each layout was checked with the bot before it went into LevelData (`bot/MountainsNormalLevels.cs`, then `dotnet run -c Release --no-build -- catalog <Scenes>`).
Fairness: goal from 16 start times, goal without calming, every pickup reachable, 0.3 s late player never caught by an animal, lint clean.
Traps are counted against `bot/baseline-traps.txt`.

## Ticket 06: Mountains Normal 2-5 (2026-12-14)

| Level | Animals (one type) | Traps added | Traps before, after | Combinations | Bounce pickup | Bot run |
| --- | --- | --- | --- | --- | --- | --- |
| 2 Pinatubo | wild pig (charger) at 1000-1160, 3240-3380, 5600-5740 | spikes 1800, 3700, 5480 | 8, 11 | pig 3240 + pit 3500; pig 5600 + spikes 5480 | quartz from 3000 (ground) to 3392 on ledge 3360, top 88 | 16/16, 83.8 s |
| 3 Matutum | long-tailed macaque (walker) at 600-720, 2750-2880, 5850-5980 | spikes 4050, 6400 | 8, 10 | macaque 2750 + spikes 3000; macaque 5850 + pit 6100 | basalt from 1292 (ledge 72) to 662 on ledge 630, top 88 | 16/16, 99.9-103.6 s |
| 4 Apo | Philippine warty pig (WildPig, charger) at 2000-2150, 4200-4350, 5700-5850 | spikes 2750, 4470, 6000 | 9, 12 | pig 4200 + spikes 4470; pig 5700 + pit 5400 | obsidian from 2200 (ground) to 2152 on ledge 2120, top 88 | 16/16, 85.4-89.1 s |
| 5 Everest | yak (walker) at 300-420, 4300-4420, 5850-5960 | spikes 1900, 3150, 4480 | 14, 17 | yak 4300 + spikes 4480; yak 5850 + gust 5300 | limestone from 1232 (ledge 48) to 362 on ledge 330, top 88 | 16/16, 93.4-97.1 s |

Also in Everest: the gust at 2000 was shortened from 400 to 360 px, so it ends 40 px before the 2400 flag (user: "Shorten to 2360"). The bot had flagged "wind on checkpoint 2400"; that was there before the rollout.

No Mountains Normal level has a gentle bird, so none has a bird hint.
Logs: `logs/bot-before-06.txt`, `logs/bot-06-a.txt`, `logs/bot-06-b.txt`, `logs/bot-after-06.txt`.

## Ticket 07: Mountains Hard 2-7 (2026-12-14)

Drafts: `bot/MountainsHardLevels.cs` (`dotnet run -c Release --no-build -- mh`); the bounce and shortcut ledges were found by a search that keeps only ledges reached with the animals and not without them.
Every level: 16/16 start times, goal without calming, every pickup reachable, a 0.3 s late player never caught by an animal, lint clean.

| Level | Animals (walker x3, bird x2) | Spikes added | Traps before, after | Combinations | Final challenge | Bounce pickup | Shortcut ledge | Bird hint | Bot run |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 2 Sierra Madre | forest monitor (dangerous charger) 500-650, 5700-5850, 8600-8750; Luzon hornbill 7400-7540 (perches), 3300-3440 | 1500, 5200, 6650, 7900, 8820 | 26, 31 | 5 | monitor 8600 + pit 8500 | diorite 1732 to 652 on ledge 620, top 88 | 5860, top 88, width 160 | gold 7804 | 119.9-123.6 s |
| 3 Kitanglad | deer 600-720, 3400-3520, 7700-7820; Philippine eagle (rare) 4500-4640, 8600-8740 | 830, 3100, 5500, 7900, 9050 | 21, 26 | 4 | deer 7700 + spikes 7900; eagle 8600 + spikes 8700 | tuff 1292 (ledge 72) to 662 on ledge 630, top 88 | 7860, top 88, width 128 | none (the eagle is rare, not gentle) | 132.3-151.4 s |
| 4 Hamiguitan | long-tailed macaque 2550-2680, 5100-5230, 8900-9020; Mindanao hornbill 4400-4540 (perches), 2950-3080 | 600, 1700, 3400, 6400, 7600 | 24, 29 | 5 | macaque 8900 + crumbling slabs 8800 | serpentinite 1432 to 2642 on ledge 2610, top 88 | 5260, top 88, width 160 | serpentinite 4932 | 112.4-114.2 s |
| 5 Matterhorn | Alpine ibex 600-720, 5200-5330, 8000-8120; alpine chough 5850-5990 (perches), 3300-3440 | 3950, 4250, 7600, 7900 | 27, 31 | 5 | ibex 8000 + spikes 7900 | schist 2032 to 662 on ledge 630, top 88 | 8160, top 96, width 128 | schist 5504 | 118.0-121.5 s |
| 6 Kilimanjaro | blue monkey 560-680, 5900-6030, 8000-8120; white-necked raven 8300-8440 (perches), 2750-2880 | 1750, 5000, 5150, 7800 | 20, 24 | 5 | monkey 8000 + ice 8200; raven 8300 + ice | tanzanite 2100 to 622 on ledge 590, top 88 | 6060, top 88, width 160 | trachyte 8632 | 128.0-131.7 s |
| 7 Mauna Kea | nene 480-600, 5150-5280, 7400-7520; Hawaiian hawk 6800-6940 (perches), 4400-4540 | 1700, 2550, 3350, 6100, 8150 | 24, 29 | 5 | nene 7400 + gust 7400 | gabbro 1932 to 542 on ledge 510, top 88 | 5310, top 88, width 160 | gabbro 6732 | 120.2-126.4 s |

Pre-existing fairness fixes, approved by the user ("Yes, apply both"): Hamiguitan's spikes at 9300 moved to 9250 (they ended too near the goal); Matterhorn's last gust now ends at 9320 instead of 9380, and its 4700 boulder run moved 20 px left to 4460-4680 (it ended too near the 4800 flag).
Kitanglad's moved tuff and Sierra Madre's hidden gold and Matterhorn's hidden schist were the levels' secret pickups; they stay on high ledges.
Logs: `logs/bot-before-07.txt`, `logs/bot-07-*.txt`, `logs/bot-after-07-H2.txt` to `-H7.txt`.

## Movement change D-088 (2026-12-14)

Walk 96 px/s and first jump 300 (was 84 and 290). Bounce ledges moved: Mountains Normal 2 to 3380 (quartz 3412), Normal 4 to 2160 (obsidian 2192), Hard 2 to 660 (diorite 692); the Hard 2 shortcut at 5860 is 128 wide; Plains Easy 3 secret ledge at 100 (was 120). The tables above keep the ticket 06 and 07 numbers. Logs: `logs/bot-move-*.txt`, `logs/bot-move-fix-*.txt`.
