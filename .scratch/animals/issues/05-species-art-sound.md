# 05: Species check, shared body-type art and sound

**What to build:** Every species in spec section 5 is checked against a source for its place; species that do not live there are swapped for a nearby native animal of the same body type. About 12 to 15 shared body-type drawings, recoloured per species, plus own drawings for rare animals (Philippine eagle, crocodile). One warning call per body type, pitch-shifted per species.

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

**Rules for every ticket:** see `00-rules.md`.

- [ ] Species table with a source per species and every swap listed, written into spec.md section 5
- [ ] Body-type drawings (walk, warn, graze, look up, nap or perch, dive for birds) and recolours from Tools/Art
- [ ] Warning calls from Tools/Audio
- [ ] One preview picture and one sound preview per batch; STOP until the user approves
- [ ] New AnimalKind values appended at the end with size, movement, danger and sound data

## Progress

- Batch 1 (Mountains): approved and installed 2026-12-14 (spec section 5a).
- Batch 2 (Hills): approved and installed 2026-12-15 (spec section 5b and "Ticket 05 batch 2 approved and installed"). 12 new kinds; 654/654 EditMode tests pass.
- Batches 3 (Plains) and 4 (Plateaus): still to do, before their landform tickets.
