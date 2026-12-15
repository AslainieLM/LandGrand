# Animals and harder Normal and Hard levels (D-082)

Status 2026-12-12: the `Animal` rule with 9 tests, the two checked layouts (`layouts.md`) and the art preview (`art-preview.png`) are made. The user approved the art. The sounds, `AnimalHerd` and `AnimalObjects` are written, and the two trial scenes are built and ran without errors in an automated Unity check. The user's play test decides whether the other 46 levels follow. The trial is Mountains Normal 1 and Mountains Hard 1. The other 46 Normal and Hard levels wait until the user has played the trial.

## 1. What the user decided (2026-12-12)

| Question | Choice |
| --- | --- |
| How to overcome animals | Dodge and calm: jump over, wait for a gap, or land on the animal's back so it naps or leaves for a few seconds. No animal is hurt. |
| Contact | Normal: the animal knocks the explorer back. Hard: dangerous animals send the explorer to the last checkpoint. |
| Difficulty | A clear step up. Normal: a few more traps and one animal type per level. Hard: trap combinations, two animal types and a final challenge before the goal. Time limits and flags stay the same. |
| Order | Two trial levels first. |

Easy levels do not change.

## 2. Why the levels feel easy now

- The test runner finishes most Normal levels in about 84-112 of 180 seconds and Hard levels in about 113-156 of 240 seconds.
- Most Normal levels of Hills, Plains and Plateaus have only 3 pits and 2 or 3 spike traps. Mountains Normal has 4 or 5 pits and 3 or 4 spike traps.
- Traps mostly stand alone, so the player meets one problem at a time.
- The only animals are gentle bats and herds. They follow a fixed loop and only nudge.

## 3. Animal rules

One new plain C# rule, `Animal`, with tests. Species are data: picture, sound, size and movement. No level or theme `if` in play scripts (D-061).

| Movement | What it does | How to overcome it |
| --- | --- | --- |
| Walker | Walks between two points and turns at each end | Jump over it, or land on its back |
| Charger | Stops and paws the ground for 0.6 s when the explorer is near, then runs at double speed to the end of its path and rests for 1.5 s | Jump over the run, or land on it while it rests |
| Swooper | Circles high, shows a shadow on the ground for 0.8 s, then dives and climbs away | Keep moving past the shadow, or wait for the climb |

- **Calm:** landing on a walker or charger bounces the explorer up and makes the animal sit and nap for 4 s. A napping animal cannot hurt the explorer. The bounce can reach a high ledge, and the explorer can bounce again on a napping animal.
- **Swoopers cannot be landed on.**
- **Normal contact:** a 40 px knock-back, then a 1 s rest, as with bats (bats push 24 px).
- **Hard contact:** a dangerous animal uses the existing trap rule: last checkpoint, timer running, items kept (D-040). Gentle animals still only push in Hard.
- **Fairness:** every animal shows its warning on screen before it can touch the explorer. No animal path is within 100 px of the start, a checkpoint or the goal. The first animal of each type appears alone on flat ground.
- **Pause, pop-ups and respawn:** animals stop with the level clock. When the explorer returns to a checkpoint, animals go back to their starting points.
- Existing bats and herds keep their rule in this trial.

## 4. Trial levels

The checked positions are in `layouts.md`. The first time targets were dropped: the checker hardly slows down for dangers, so its time does not measure difficulty.

### Mountains Normal 1, Mount Pulag

Now: 5 pits, 4 spike traps, 8 crumbling ledges.

- Animal: **Philippine deer**, 3 walkers. The first stands alone. The second walks between two spike traps. The third is the step to a high ledge with a pickup.
- Add 4 spike traps and 4 falling rocks (first planned as 2 and 2; the check showed that was too little). Frost-cracked rock fits the weathering lesson.

### Mountains Hard 1, Mount Mayon

Now: 5 pits, 6 spike traps, 3 falling rocks, 7 rolling boulders.

- Animals: **wild pig**, 3 chargers (dangerous), and **Brahminy kite**, 2 swoopers (gentle, pushes).
- Combinations: a pig's run that ends at a pit; a kite over a crumbling bridge; a rolling boulder that arrives just after falling rock.
- Add 1 spike trap, 3 falling rocks, 1 crumbling bridge of 3 slabs and 1 steam vent that lifts the explorer over a danger as a second route.
- **Final challenge** between the last flag (x 7200) and the goal (x 9440): the three learned dangers in a row, each with a safe spot before it.

### Checks before building

1. The goal can be reached without calming an animal. Every pickup can be reached; one Normal 1 pickup needs a bounce on a deer, and the deer always comes back.
2. The checker finishes from 16 different start times, so animal timing never blocks the trail.
3. Every danger can be passed with a reaction time of 0.3 s.

### Trial play test

The user plays both levels and answers: too easy, right or too hard; which danger felt unfair; did any animal look scary or hurt. If possible, one Grade 5 learner also tries them, with the adult arrangements the study needs (Q-05).

## 5. Animal for every Normal and Hard level (draft)

These are proposals. Check that each animal really lives at or near the place before drawing it, and record the source. A teacher reviews them with the lesson content (Q-04).

| Landform | Normal | Hard (two each) |
| --- | --- | --- |
| Mountains | 1 Pulag: Philippine deer. 2 Pinatubo: wild pig. 3 Matutum: long-tailed macaque. 4 Apo: Philippine warty pig. 5 Everest: yak. | 1 Mayon: wild pig, Brahminy kite. 2 Sierra Madre: monitor lizard, hornbill. 3 Kitanglad: deer, Philippine eagle. 4 Hamiguitan: macaque, hornbill. 5 Matterhorn: ibex, alpine chough. 6 Kilimanjaro: baboon, white-necked raven. 7 Mauna Kea: wild goat, Hawaiian hawk. |
| Hills | 1 Hundred Islands: crab. 2 Callao Cave: bats (already there). 3 Pagsanjan: monitor lizard. 4 Banaue: duck. 5 Cappadocia: horse. | 1 Corella: civet, owl. 2 Antipolo: goat, kite. 3 Masungi: macaque, bats (already there). 4 Pililla: carabao, kite. 5 Clew Bay: sheep, gull. 6 Rome: cat, gull. 7 Guilin: water buffalo, cormorant. |
| Plains | 1 Candaba: heron. 2 Lahar Plain: goat. 3 Agno Delta: crab. 4 Agusan Marsh: crocodile. 5 Mekong: duck. | 1 Great Plains: bison, prairie falcon. 2 Serengeti: wildebeest (already there), vulture. 3 Pampas: rhea, caracara. 4 West Siberia: elk, crane. 5 Nullarbor: kangaroo, eagle. 6 Ganges: water buffalo, kite. 7 Mongolia: horse, steppe eagle. |
| Plateaus | 1 Table Mountain: rock hyrax. 2 Monument Valley: coyote. 3 Grand Canyon: bighorn sheep. 4 Roraima: coati. 5 Uyuni: llama (already there). | 1 Deccan: blackbuck, kite. 2 Ethiopia: gelada (already there), bearded vulture. 3 Tassili: Barbary sheep, falcon. 4 Mesa Verde: mule deer, raven. 5 Antarctica: skua only; few animals reach this far inland. 6 Loess Plateau: goat, kestrel. 7 Tibet: yak, vulture. |

Rare animals such as the Philippine eagle and the crocodile are only dodged, never landed on.

### 5a. Species check, batch 1: Mountains (ticket 05, 2026-12-14)

Each species was checked by a web search on 2026-12-14. "Confirmed" means a source names the species at that place. Swaps and open points wait for the user's approval with the art preview.

| Level | Species | Body type, movement | Check | Source |
| --- | --- | --- | --- | --- |
| Normal 1 Pulag | Philippine deer | hoofed walker | built in the trial (D-082) | - |
| Normal 2 Pinatubo | wild pig (Philippine warty pig) | pig charger | a wild pig is confirmed on Pinatubo (species not named); the warty pig is confirmed in the same Zambales zone | Field Museum Pinatubo mammal survey (attheu.utah.edu/?p=63455); BirdLife IBA Bataan and Subic Bay factsheet |
| Normal 3 Matutum | long-tailed macaque | monkey walker | not confirmed for Matutum; the Philippine long-tailed macaque is confirmed on the nearby Mount Apo range | Journal of Threatened Taxa 8213 (Mount Apo range inventory); BirdLife IBA Mount Matutum factsheet lists no macaque |
| Normal 4 Apo | Philippine warty pig | pig charger | confirmed | DENR Mount Apo camera traps (tribune.net.ph 2026-07-04); Journal of Threatened Taxa 8213 |
| Normal 5 Everest | yak (domestic herd) | herd walker | confirmed: yaks carry loads in Sagarmatha National Park | GRID-Arendal 4087; Sagarmatha National Park pages |
| Hard 1 Mayon | wild pig, Brahminy kite | pig charger, bird swooper | built in the trial (D-082) | - |
| Hard 2 Sierra Madre | Northern Sierra Madre forest monitor; Luzon hornbill | lizard charger; bird swooper | confirmed (the spec's "hornbill" is the Luzon hornbill) | PMC2936141 (Varanus bitatawa description); BirdLife IBA Northern Sierra Madre Natural Park |
| Hard 3 Kitanglad | Philippine brown deer; Philippine eagle (rare) | hoofed walker; rare bird swooper | confirmed | BirdLife IBA Mount Kitanglad; ASEAN Heritage Parks Mt Kitanglad |
| Hard 4 Hamiguitan | Philippine long-tailed macaque; Mindanao hornbill | monkey walker; bird swooper | confirmed | DENR-Davao camera traps (BusinessWorld, SunStar Davao); BirdLife IBA Mount Hamiguitan |
| Hard 5 Matterhorn | Alpine ibex; alpine chough | hoofed walker; bird swooper | confirmed | zermatt.ch wildlife watching; zermatt.ch birdwatching |
| Hard 6 Kilimanjaro | **swap: baboon to blue monkey**; white-necked raven | monkey walker; bird swooper | baboon sightings "extremely rare"; blue monkeys and colobus are the common forest primates; raven confirmed on the moorland | climbmountkilimanjaro.com fauna; peakplanet.com Kilimanjaro wildlife |
| Hard 7 Mauna Kea | **swap: wild goat to nene**; Hawaiian hawk ('io) | goose walker; bird swooper | goats were removed (26 shot 2003-2014); the sheep there are introduced hybrid mouflon being removed; the nene's historic range reaches Mauna Kea's north-east flank and tracked birds fly to its south slope; the 'io lives on Mauna Kea's east flank (Hakalau) | dlnr.hawaii.gov restoremaunakea sheep eradication; USGS nene tracking; Condor 47 (1945); BirdLife IBA Hamakua Forests; FWS 'io spotlight |

Body types and calls in batch 1: hoofed walker (deer bleat, ibex 0.8), monkey walker (bark; blue monkey 0.8), lizard charger (hiss), goose walker (two-part honk), bird swooper (kite whistle: hawk 0.85, eagle 1.15; croak: hornbills 1.2 and 1.05, chough 1.8, raven 0.85).

### 5b. Species check, batch 2: Hills (ticket 05, 2026-12-15)

Each species was checked by a web search on 2026-12-15. "Confirmed" means a source names the species at that place. "Weak" means only a travel or tourist source names it. Swaps and open points wait for the user's approval.

Already in the game: bats (`Animal.Flitter`) in Hills Normal 2 Callao Cave (3), Normal 4 Banaue (1), Hard 3 Masungi (6) and Hard 7 Guilin (2). There are no herds in Hills. Bats stay as they are and get no new art.

| Level | Species | Body type, movement | Check | Source |
| --- | --- | --- | --- | --- |
| Normal 1 Hundred Islands | ghost crab | crab walker (new body), sideways | weak: ghost crabs and hermit crabs are listed among the park's animals | Wikipedia "Hundred Islands National Park"; alaminoscity.gov.ph Hundred Islands page |
| Normal 2 Callao Cave | bats | flitter (already there) | already in the game | - |
| Normal 3 Pagsanjan | marbled water monitor (Luzon water monitor) | lizard charger, recoloured | weak: a Pagsanjan boatman reports bayawak (monitor lizards) on the river; Laguna monitors are known, but their species is unsettled (V. marmoratus or a related species). The forest monitor drawn in batch 1 lives in the Sierra Madre only, so a new grey, pale-banded water monitor colour is proposed | taraletsanywhere.com Pagsanjan Falls; animalscene.mb.com.ph "The mystery of the Laguna monitors"; Wikipedia "Marbled water monitor" |
| Normal 4 Banaue | **swap: duck to Ifugao native chicken** | goose walker body with a chicken head and tail | ducks are not confirmed in the Ifugao terraces; FAO names native pigs and chickens raised from the swidden fields | FAO GIAHS "Ifugao Rice Terraces" (fao.org/giahs/around-the-world/detail/philippines-ifugao) |
| Normal 5 Cappadocia | horse | herd walker (already drawn, `AnimalKind.Horse`) | confirmed: horse ranches in Goreme run rides through the valleys; the name is often read as "land of beautiful horses" | GoTurkiye horseback riding; Daily Sabah 2018-07-04 |
| Hard 1 Corella | Philippine civet (palm civet); **swap: owl to Philippine serpent eagle** | small walker (new body); bird swooper with a crest | civet weak (sanctuary guide); owls only named as "native owls" in the same guide, with no species; serpent eagles are named in the same guide | bohol-philippines.com Corella tarsier sanctuary guide; Afar "Philippine Tarsier and Wildlife Sanctuary" |
| Hard 2 Antipolo | goat; Brahminy kite | hoofed walker, recoloured; bird swooper (already drawn) | goat confirmed (an Antipolo goat farm; the city gave goats to residents); kite not confirmed for Antipolo itself, only raptor reports in Rizal (2020) | mb.com.ph 2023-09-28 Rizal goat farm; mb.com.ph 2022-10-24 Antipolo goats; Inquirer 1275837 (raptors in Rizal) |
| Hard 3 Masungi | Philippine long-tailed macaque; bats | monkey walker (already drawn); flitter (already there) | confirmed: a camera trap filmed a macaque troop in Masungi in 2020 | BusinessMirror 2020-08-02 |
| Hard 4 Pililla | carabao; Brahminy kite | bovine walker (the cattle herd drawing, recoloured); bird swooper (already drawn) | carabao weak: Pililla is called the "Green Field Municipality" and carabaos work most Philippine rice farms, with a carabao festival in nearby Angono, Rizal; no source names carabaos at Pililla itself. Kite as for Antipolo | Wikipedia "Pililla"; DA Philippine Carabao Industry Roadmap 2022-2026; Inquirer 1275837 |
| Hard 5 Clew Bay | sheep; herring gull | woolly hoofed walker, recoloured; bird swooper, recoloured | sheep confirmed: brought by boat to graze Inishgort; herring gull confirmed at Clare Island SPA at the mouth of the bay | Irish Examiner "Leading light of Clew Bay"; NPWS site synopsis SY004136 |
| Hard 6 Rome | cat; yellow-legged gull | small walker (the civet body, recoloured); bird swooper, recoloured | cat confirmed: the Torre Argentina cat sanctuary in the ruins; yellow-legged gull confirmed: Rome had Italy's first urban colony (1971) | Wikipedia "Torre Argentina Cat Sanctuary"; PMC8542655 |
| Hard 7 Guilin | water buffalo; great cormorant; bats | bovine walker (same drawing as the carabao); bird swooper, recoloured; flitter (already there) | confirmed: buffalo graze along the Li River; cormorant fishing goes on, now mostly for visitors | China Daily 2021-06-14 Li River; chinatravel.com Guilin cormorant fishing; tenckhoff.de Li River cormorant fishermen |

Proposed open points:

- Antipolo and Pililla keep the Brahminy kite, as Matutum kept the macaque: it is a common lowland raptor around Laguna de Bay, but no source names it at either place.
- Pililla keeps the carabao for the same reason.
- The carabao (Pililla) and the water buffalo (Guilin) are the same species, so they share one kind and one drawing.
- Natures: the water monitor and the goat are dangerous chargers; every other new Hills kind is gentle.

Approved by the user on 2026-12-15, every recommended answer: both swaps (Banaue chicken, Corella serpent eagle); the weak picks stay and are recorded as weak (kite at Antipolo and Pililla, carabao, ghost crab, a new grey water monitor colour); the water monitor and the goat are dangerous; the carabao and the water buffalo share one kind.

## 6. New art and sound for the trial

Deer, wild pig and kite: walk or fly pictures, a warning pose, a nap pose, and one short sound each, made by scripts in `Tools/Art` and `Tools/Audio` like the rest. The user approves a preview picture before the code uses it.

## 7. Build order

1. The `Animal` rule with tests.
2. Layout checker support, then the two checked layouts.
3. Art and sound previews for approval.
4. Play scripts and builders. Other levels must stay the same.
5. The two scenes, all tests, then the user's play test.

## 8. Manuscript (D-036)

The manuscript names obstacles, traps, pitfalls and time limits (LG-11). It does not name animals as dangers. They are an addition: tell the adviser and panel, and add them to Chapter III if they are kept (Q-13 d).

## 9. Rollout, decided 2026-12-14 (D-087)

The user played the trial (Mountains Normal 1 and Mountains Hard 1) and approved it on 2026-12-14: "yes, roll out the animals to all levels, make it sure to make it more interactive, add more traps specially in Hard Difficulties". The answers below were settled in a grilling round the same day; the user accepted every recommended answer.

### Scope

- Animals go into all 48 Normal and Hard levels. Easy levels do not change.
- Time limits (Normal 180 s, Hard 240 s) and checkpoint flags do not change.
- No falling rocks anywhere (D-084). The `Rockfall` code stays unused.

### More interactive (Normal and Hard)

| Part | Rule |
| --- | --- |
| Reactions, gentle walkers | Graze while the explorer is far. Look up when the explorer is within 160 px. Flee to the far end of their path when the explorer lands from a jump within 80 px; walking up calmly does not scare them. A fled animal walks back after 3 s. Follow at a distance when the explorer stands still for 2 s: never closer than 60 px and only on their own path. |
| Reactions, dangerous walkers and chargers | Graze, look up within 160 px, then their existing warning. They never follow or flee. |
| Swoopers | Circle, shadow and dive as before. Gentle birds may perch (bird hint). |
| Bounce chains | Each level moves one existing pickup to a high ledge reached only by bouncing on calmed animals. Each Hard level also has one shortcut ledge reached by a bounce that skips a trap stretch; the long way stays open. A missed pickup costs a star, never the goal. |
| Animal as a step | A calmed animal naps 4 s (the tested value) and can be used as a step. |
| Bird hint | Only in levels with a gentle bird: one pickup is hidden behind leaves or grass (a faint outline, still collectable by touch). The bird lands on it every few seconds and the pickup shows plainly while the bird sits there. |
| Warning calls | Each body type has its own warning call and pose; each species shifts the call's pitch. |

Not built: the learn-the-animal fact card and the animal collection page or badge.

### More traps

- Normal: 2 to 3 more traps per level, and at least 1 trap-plus-animal combination.
- Hard: 4 to 6 more traps per level, at least 3 trap-plus-animal combinations, and a final challenge between the last flag and the goal.
- Only existing trap kinds. No new trap kind.

### Art and sound

- Shared drawings by body type (about 12 to 15), recoloured per species. Rare animals (Philippine eagle, crocodile) get their own drawing and are only dodged.
- Sounds by body type with a pitch shift per species.
- Every species is checked against a source for its place. A species that does not live there is swapped for a nearby native animal of the same body type; every swap is listed in the art preview for one approval by the user.

### Trial levels and old animals

- Mountains Normal 1 and Mountains Hard 1 get the new interactions; their traps stay as played.
- The gentle bats, herds, wildebeest, llama and gelada move to the `Animal` rule as gentle walkers or swoopers with the same pictures.

### Order

Landform by landform: Mountains, Hills, Plains, Plateaus. Normal before Hard in each. The user play-checks each landform before the next starts.

### Before the rollout

The D-085/D-086 scenes were rebuilt on 2026-12-14 in batch Unity (`LevelBuilder.BuildAll`, `MainMenuBuilder.Build`, both exit 0, 61 scenes saved). The user has not yet play-checked the pause-menu Settings and the sound mix.

### Ticket 02 decisions (2026-12-14, user: "Accept all")

- Bats keep their checked low loop as a new movement, `Flitter`: gentle, a 24 px push, cannot be landed on, no reactions.
- The six herds (wildebeest, cattle, horse, llama, gelada, yak) become gentle walkers 48 px each side of their old place, at the walker speed (30 px/s) with grazing pauses and a 40 px push. Their graze, look-up and nap pictures are drawn in each herd's own style (`Tools/Art/make_herd_animals_art.py`); the user approved them. Fleeing uses the walk frames at double speed.
- Props beside the Plateaus Hard herds keep the old 8 px clearance, so they do not move.

### Ticket 03 built (2026-12-14)

- `Pickup.Hidden` marks a pickup under leaves; `Animal.Perch` gives a gentle swooper the hidden pickup it lands on. Only a gentle swooper can perch.
- A perching bird adds a perch part after each dive: 1.5 s gliding down, 2.5 s sitting (pose `Perch`), 1.5 s flying back up. It never touches the explorer and shows no dive shadow in that part.
- The hidden pickup shows faintly (35 %) under a leaf cover and plainly while the bird sits on it; touch collects it at any time.
- Tracer: Mountains Hard 1, the scoria at 6332 on the 6300 ledge, shown by the first kite. Kite perch pose and leaf cover approved by the user.

### Ticket 04 built (2026-12-14): the layout checker

- `bot/Coverage.cs`, run by `dotnet run -c Release --no-build -- catalog <SceneNames...>` (after the old report) and `-- cover` (both trial levels plus the broken layouts).
- Fairness, which must pass: goal from 16 start times; goal with calming switched off (`Sim.NoCalm`); every pickup reachable; every hidden pickup has a gentle perching bird and every perch has a hidden pickup; charger warning and dive shadow of at least 0.3 s; no animal catches a player who presses every jump 0.3 s late where the same layout without animals passes; a following gentle walker never pushes; the old lint plus the animal lint; no falling rocks.
- Targets, reported per level: traps (pits, spikes, rolling boulders and logs, crumbling groups, gusts, ice, mud, float groups) and traps added against `bot/baseline-traps.txt` (the catalog before the landform tickets, one line "<SceneName> <trapCount>"); trap-plus-animal combinations (a trap within 120 px of an animal's path); final challenge (a combination between the last flag + 100 px and the goal − 100 px); bounce pickups; bounce shortcut ledges (reached only with a bounce and holding no pickup); animal types; flees.
- Normal targets: 2 to 3 traps added, at least 1 combination, at least 1 bounce pickup. Hard targets: 4 to 6 traps added, at least 3 combinations, a final challenge, a bounce pickup, a bounce shortcut, 2 animal types.
- Result: both trial levels pass fairness. Their targets are not met, as decided (Q4: the trials keep their traps). All 6 broken layouts fail. Log: `logs/bot-cover-04.txt`.

### Ticket 05 batch 1 approved and installed (2026-12-14, user: "Approve all")

- Swaps approved: Kilimanjaro baboon to blue monkey; Mauna Kea wild goat to nene. Matutum keeps the long-tailed macaque (confirmed on the nearby Mount Apo range only).
- Installed: 11 species' pictures (`Tools/Art/make_species_art.py`, run by `make_animals_art.py --batch mountains --install`) and 11 calls (`make_animals_audio.py --batch mountains --install`).
- `AnimalKind` gained, at the end: Ibex, Macaque, BlueMonkey, Monitor, Nene, LuzonHornbill, MindanaoHornbill, Chough, Raven, Hawk, PhilippineEagle. `AnimalNature` holds each kind's movement, danger and rarity; `Animal.Of(kind, x0, x1)` places an animal from it. The level builder has their pose and call rows.
- Hills, Plains and Plateaus species are checked and drawn in later batches, before their landform tickets.

### Ticket 05 batch 2 approved and installed (2026-12-15, user: "Approve all")

- Species check and swaps in section 5b. Swaps approved: Banaue duck to Ifugao native chicken; Corella owl to Philippine serpent eagle. Weak picks kept and recorded as weak.
- Installed: 12 species' pictures (`make_animals_art.py --batch hills --install`, 102 files) and 11 calls (`make_animals_audio.py --batch hills --install`). The water buffalo uses the old herd hooves (`sfx_herd_hooves.wav`) and flees on its walk frames, like the herds.
- `AnimalKind` gained, at the end: GhostCrab, WaterMonitor, NativeChicken, Civet, SerpentEagle, Goat, WaterBuffalo, Sheep, HerringGull, Cat, YellowLeggedGull, Cormorant. WaterMonitor and Goat are dangerous chargers; the rest are gentle. The level builder has their pose and call rows; the two kind tests in `AnimalTests.cs` cover them.
- Reused without new art: Horse (Cappadocia), Macaque (Masungi), Kite (Antipolo, Pililla), Bat (already in four Hills levels).
- `LevelBuilder.BuildAll` in batch Unity 6000.6.9f1 exit 0; 654/654 EditMode tests pass; `ProjectSettings` unchanged. No level uses the Hills species yet (tickets 08 and 09).

### Ticket 06 built (2026-12-14)

Mountains Normal 2-5 have their animals, 2-3 added spikes, two or more trap-plus-animal combinations and one bounce pickup each; the numbers are in `layouts.md`.
The Everest gust at 2000 now ends at 2360, 40 px before the 2400 flag (user: "Shorten to 2360").
The bot passes all four levels (`logs/bot-after-06.txt`); Level Builder rebuilt the scenes and 647/647 EditMode tests pass.
No Mountains Normal level has a gentle bird, so none has a bird hint.

### Ticket 07 built (2026-12-14)

Mountains Hard 2-7 have their two animal types, 4-5 added spikes, at least four trap-plus-animal combinations, a final challenge, one bounce pickup, one bounce shortcut and, where the bird is gentle, a bird hint; the numbers are in `layouts.md`.
Two older fairness faults were fixed with the user's yes ("Yes, apply both"): Hamiguitan's goal spikes and Matterhorn's last gust and 4700 boulder run.
The bot passes all six levels; Level Builder rebuilt the scenes and 654/654 EditMode tests pass.
