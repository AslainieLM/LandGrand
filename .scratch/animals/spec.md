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
