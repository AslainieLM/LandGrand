"""Draws the rollout animals by body type (D-087, ticket 05). Batch 1 is the Mountains species.

Body types and the species drawn from them:
    hoofed walker   the deer drawing with another coat and head: Alpine ibex
    monkey walker   long-tailed macaque, blue monkey
    lizard charger  Northern Sierra Madre forest monitor
    goose walker    nene (Hawaiian goose)
    bird swooper    the kite drawing in other colours: Luzon hornbill, Mindanao hornbill, alpine chough, white-necked raven, Hawaiian hawk
    rare bird       Philippine eagle, the kite drawing with its own crest and bill; only dodged, never landed on
Batch 2 is the Hills species (hills_rows):
    crab walker     ghost crab, sideways on eight legs
    lizard charger  marbled water monitor, the monitor drawing in grey with pale bands
    chicken walker  Ifugao native chicken, the goose shape with a comb, wattle and tail
    small walker    Philippine civet and cat, one long low body with a long tail
    hoofed walker   goat (a charger) and sheep, the deer drawing with other coats and heads
    herd walker     water buffalo (carabao), drawn like the old herds at 32x16
    bird swooper    Philippine serpent eagle, herring gull, yellow-legged gull, great cormorant
Every picture faces left. Ground animals are 32x24 and stand on the bottom row; birds are 32x20.
All colours come from make_mainmenu_art.py or mix two of its colours.
make_animals_art.py calls this file for its preview sheet and for --install.
"""
from contextlib import contextmanager  # skin swaps the deer colours and head for a moment
import make_mainmenu_art as mm  # Palette, new_image and fill_rect
import make_level_art as la  # put and outline
import make_normal_art as na  # mix
from make_plains_hard_art import ell, line  # Filled ellipse and straight line

mix = na.mix  # The colour halfway between two palette colours
WALK = [[(10, 23), (13, 22), (19, 23), (22, 22)], [(11, 22), (13, 23), (20, 22), (22, 23)], [(9, 23), (14, 23), (18, 23), (23, 23)]]  # Leg places for three walk frames
RUN = [[(8, 22), (12, 23), (21, 23), (25, 22)], [(12, 23), (14, 22), (17, 22), (19, 23)]]  # Stretched and gathered legs


def zzz(img, x, y):
    """Paints two small sleep letters above a napping animal."""
    for ox, oy in ((0, 5), (6, 0)):  # Two letters, rising
        line(img, x + ox, y + oy, x + ox + 3, y + oy, mm.WHITE)  # Top bar
        la.put(img, x + ox + 2, y + oy + 1, mm.WHITE)  # Upper slant
        la.put(img, x + ox + 1, y + oy + 2, mm.WHITE)  # Lower slant
        line(img, x + ox, y + oy + 3, x + ox + 3, y + oy + 3, mm.WHITE)  # Bottom bar


def four_legs(img, spots, top, color, foot):
    """Paints four legs from the body down, each ending in a foot."""
    for x, bottom in spots:  # Each leg
        mm.fill_rect(img, x, top, 2, bottom - top, color)  # The leg
        mm.fill_rect(img, x, bottom, 2, 1, foot)  # The foot


def recolor(img, swaps):
    """Returns a copy with each listed colour replaced; every other pixel stays the same."""
    out = img.copy()  # Keeps the original
    px = out.load()  # Fast pixel access
    table = {tuple(a[:3]): b for a, b in swaps.items()}  # Old colour to new colour
    for y in range(out.height):  # Each row
        for x in range(out.width):  # Each pixel
            c = px[x, y]  # Its colour
            if c[3] and c[:3] in table: n = table[c[:3]]; px[x, y] = (n[0], n[1], n[2], c[3])  # Swaps it
    return out  # The recoloured picture


# ---------- Hoofed walker: the deer drawing with an ibex coat and horns ----------

IBEX = mix(mm.MASK_SH, mm.GROUND)  # Grey-brown coat
IBEX_SH = mix(mm.MASK_SH, mm.GROUND_SH)  # Coat in shade
IBEX_BELLY = mix(mm.MASK, mm.VEST)  # Pale belly
HORN = mix(mm.STRAP, mm.MASK_SH)  # Dark ridged horns


def ibex_head(img, x, y):
    """Paints an ibex head that looks left, with a beard and long horns curving back."""
    import make_animals_art as aa  # The deer colours, swapped by skin
    ell(img, x, y, 3, 2.4, aa.DEER, aa.DEER_SH)  # Head
    mm.fill_rect(img, x - 4, y, 2, 2, aa.DEER_SH)  # Dark muzzle
    la.put(img, x - 4, y, mm.OUTLINE)  # Nose
    la.put(img, x - 1, y - 1, mm.OUTLINE)  # Eye
    line(img, x - 3, y + 2, x - 3, y + 4, aa.DEER_SH)  # Beard
    for i, (hx, hy) in enumerate(((x, y - 3), (x + 1, y - 4), (x + 2, y - 5), (x + 3, y - 6), (x + 5, y - 6), (x + 6, y - 5), (x + 7, y - 4))):  # Horn arching back
        la.put(img, hx, hy, HORN)  # One horn pixel
        if i < 5: la.put(img, hx + 1, hy, HORN)  # Thicker near the head


@contextmanager
def skin(**colours):
    """Swaps the deer drawing's colours and head while the deer functions run."""
    import make_animals_art as aa  # The deer drawing
    old = {k: getattr(aa, k) for k in colours}  # Keeps the deer's own
    for k, v in colours.items(): setattr(aa, k, v)  # Puts on the new skin
    try: yield aa  # Lets the caller draw
    finally:
        for k, v in old.items(): setattr(aa, k, v)  # Puts the deer back


def ibex_poses():
    """The ibex: the deer's walk, graze, look-up, run and nap with the ibex coat and horns."""
    with skin(DEER=IBEX, DEER_SH=IBEX_SH, BELLY=IBEX_BELLY, WHITE=IBEX_BELLY, deer_head=ibex_head) as aa:  # Ibex skin
        return [("walk", [aa.deer(f) for f in range(3)]), ("graze", [aa.deer_graze(f) for f in range(2)]), ("lookup", [aa.deer_lookup()]), ("run", [aa.deer_run(f) for f in range(2)]), ("nap", [aa.deer_nap(f) for f in range(2)])]  # Same poses as the deer


# ---------- Monkey walker ----------

MACAQUE = {"fur": mix(mm.MASK, mm.GROUND), "shade": mix(mm.MASK_SH, mm.GROUND), "face": mm.PLATEAU, "throat": mix(mm.MASK, mm.GROUND)}  # Grey-brown fur, pink face
BLUE_MONKEY = {"fur": mm.MASK_SH, "shade": mm.DARK, "face": mm.DARK, "throat": mm.WHITE}  # Dark grey fur, black face, white throat


def monkey(pal, legs=0, pose="walk"):
    """A monkey on all fours with a long tail; pose is walk, graze, lookup, run or nap."""
    img = mm.new_image(32, 24)  # Empty picture
    fur, shade = pal["fur"], pal["shade"]  # Its colours
    if pose == "nap":  # Curled up asleep
        ell(img, 17, 19, 8, 4, fur, shade)  # Round back
        ell(img, 9, 20, 3, 2.5, fur, shade)  # Head tucked down
        mm.fill_rect(img, 7, 20, 2, 2, pal["face"])  # Face
        line(img, 7, 20, 8, 20, mm.OUTLINE)  # Closed eye
        line(img, 25, 21, 30, 22, shade)  # Tail along the ground
        img = la.outline(img)  # Dark edge
        zzz(img, 14 + legs, 4 - legs)  # Sleep letters float up
        return img  # The finished picture
    body_y = 14 if pose != "run" else 13  # A running monkey stretches lower
    four_legs(img, (RUN[legs] if pose == "run" else WALK[legs if pose == "walk" else 0]), body_y + 2, shade, mm.OUTLINE)  # Thin arms and legs
    ell(img, 17, body_y, 8, 4, fur, shade)  # Body
    hx, hy = {"walk": (7, 11), "run": (6, 12), "graze": (6, 17 + legs), "lookup": (8, 7)}[pose]  # Where the head is
    if pose == "lookup": mm.fill_rect(img, 8, 9, 4, 5, fur)  # Sits up a little: chest raised
    if pose == "graze": mm.fill_rect(img, 8, 15, 3, 7, shade)  # Hand picking food from the ground
    ell(img, hx, hy, 3, 3, fur, shade)  # Head
    mm.fill_rect(img, hx - 3, hy, 3, 2, pal["face"])  # Face and muzzle
    mm.fill_rect(img, hx - 1, hy + 2, 2, 1, pal["throat"])  # Throat
    la.put(img, hx - 2, hy - 1, mm.OUTLINE)  # Eye
    tail = 3 if pose == "lookup" else 0  # The tail lifts in alarm
    for i in range(7): la.put(img, 25 + i // 2 + (i > 3), body_y - 1 - i + (i * i) // 8 - tail * (i > 3), shade)  # Long curving tail
    return la.outline(img)  # Dark edge


def monkey_poses(pal):
    """All poses of one monkey species."""
    return [("walk", [monkey(pal, f) for f in range(3)]), ("graze", [monkey(pal, f, "graze") for f in range(2)]), ("lookup", [monkey(pal, 0, "lookup")]), ("run", [monkey(pal, f, "run") for f in range(2)]), ("nap", [monkey(pal, f, "nap") for f in range(2)])]  # Walker poses


# ---------- Lizard charger ----------

MONITOR = {"skin": mix(mm.HILLS_SH, mm.DARK), "shade": mm.DARK, "spot": mm.HELMET}  # Dark olive skin with yellow spots


def lizard(pal, legs=0, pose="wait"):
    """A long, low monitor lizard; pose is wait, warn, run, graze, lookup or nap."""
    img = mm.new_image(32, 24)  # Empty picture
    hide, shade = pal["skin"], pal["shade"]  # Its colours
    body_y = 18 if pose != "nap" else 20  # Low to the ground, but a big lizard
    if pose != "nap":  # Standing on bent legs
        places = RUN[legs] if pose == "run" else WALK[0]  # Leg places
        for x, bottom in places: mm.fill_rect(img, x, body_y + 2, 3, bottom - body_y - 1, shade)  # Short bent leg
    ell(img, 16, body_y, 10, 3.6, hide, shade)  # Long heavy body
    for i in range(7): mm.fill_rect(img, 25 + i, body_y + i // 3, 1, 3 - i // 3, hide if i < 4 else shade)  # Thick tapering tail
    for sx, sy in ((10, -1), (13, -2), (17, -2), (21, -1), (12, 1), (16, 0), (20, 1)): la.put(img, sx, body_y + sy, pal["spot"])  # Rows of yellow spots
    hy = {"warn": body_y - 6, "lookup": body_y - 6, "graze": body_y + 1}.get(pose, body_y - 2)  # Head height
    mm.fill_rect(img, 2, hy, 7, 4, hide)  # Long head
    mm.fill_rect(img, 6, min(hy + 1, body_y), 4, abs(body_y - hy) + 2, hide)  # Thick neck to the body
    if pose == "nap": line(img, 4, hy + 1, 5, hy + 1, mm.OUTLINE)  # Closed eye
    else: la.put(img, 5, hy + 1, mm.OUTLINE)  # Eye
    if pose in ("warn", "graze"): line(img, 1, hy + 3, 0, hy + 3 + legs, mm.SCARF)  # Forked tongue flicks out
    img = la.outline(img)  # Dark edge
    if pose == "nap": zzz(img, 14 + legs, 6 - legs)  # Sleep letters float up
    return img  # The finished picture


def lizard_poses(pal):
    """All poses of one lizard species, as a charger."""
    return [("wait", [lizard(pal, 0)]), ("warn", [lizard(pal, f, "warn") for f in range(2)]), ("run", [lizard(pal, f, "run") for f in range(2)]), ("graze", [lizard(pal, f, "graze") for f in range(2)]), ("lookup", [lizard(pal, 0, "lookup")]), ("nap", [lizard(pal, f, "nap") for f in range(2)])]  # Charger poses


# ---------- Goose walker ----------

NENE = {"body": mix(mm.VEST, mm.MASK_SH), "bar": mix(mm.GROUND_SH, mm.MASK_SH), "neck": mm.DARK, "cheek": mm.VEST, "foot": mm.DARK}  # Grey-buff barred body, black head, buff cheek
GOOSE_WALK = [[(14, 23), (18, 22)], [(15, 23), (17, 23)], [(13, 22), (19, 23)]]  # Two legs: three walk frames
GOOSE_RUN = [[(12, 22), (20, 23)], [(15, 23), (17, 22)]]  # Two legs: two run frames


def goose(pal, legs=0, pose="walk"):
    """A goose on two legs; pose is walk, graze, lookup, run or nap."""
    img = mm.new_image(32, 24)  # Empty picture
    if pose == "nap":  # Sitting with the head on the back
        ell(img, 17, 19, 8, 4, pal["body"], pal["bar"])  # Body on the ground
        for bx in (13, 17, 21): line(img, bx, 17, bx + 2, 19, pal["bar"])  # Bars on the wing
        ell(img, 13, 15, 2.5, 2, pal["neck"])  # Head tucked on the back
        la.put(img, 12, 16, pal["cheek"])  # Cheek
        img = la.outline(img)  # Dark edge
        zzz(img, 16 + legs, 3 - legs)  # Sleep letters float up
        return img  # The finished picture
    spots = GOOSE_RUN[legs] if pose == "run" else GOOSE_WALK[legs if pose == "walk" else 0]  # Leg places
    for x, bottom in spots: mm.fill_rect(img, x, 18, 1, bottom - 17, pal["foot"])  # Thin dark leg
    ell(img, 17, 14, 8, 4.5, pal["body"], pal["bar"])  # Body
    for bx in (13, 17, 21): line(img, bx, 12, bx + 2, 15, pal["bar"])  # Bars on the wing
    if pose == "run": line(img, 14, 10, 22, 8, pal["bar"])  # Wing half open
    if pose == "graze":  # Neck down to the grass
        for i in range(8): mm.fill_rect(img, 9 - i // 2, 12 + i, 2, 2, pal["neck"])  # One slice of the neck
        hx, hy = 5, 20 + legs  # Head low
    else:  # Neck up
        top = 2 if pose == "lookup" else 4  # A tall neck when it looks up
        mm.fill_rect(img, 9, top + 2, 2, 12 - top, pal["neck"])  # Upright black neck
        for y in range(top + 3, 13, 2): la.put(img, 10, y, pal["cheek"])  # Pale furrows on the neck
        hx, hy = 8, top + 1  # Head high
    ell(img, hx, hy, 2.5, 2, pal["neck"])  # Black head
    la.put(img, hx + 1, hy + 1, pal["cheek"])  # Buff cheek
    mm.fill_rect(img, hx - 4, hy, 2, 1, pal["neck"])  # Short black bill
    la.put(img, hx - 1, hy - 1, mm.WHITE if pose == "lookup" else pal["cheek"])  # Eye shine
    return la.outline(img)  # Dark edge


def goose_poses(pal):
    """All poses of one goose species."""
    return [("walk", [goose(pal, f) for f in range(3)]), ("graze", [goose(pal, f, "graze") for f in range(2)]), ("lookup", [goose(pal, 0, "lookup")]), ("run", [goose(pal, f, "run") for f in range(2)]), ("nap", [goose(pal, f, "nap") for f in range(2)])]  # Walker poses


# ---------- Bird swooper: the kite drawing in other colours ----------

def bird_poses(swaps, extra=None):
    """The kite's circle, dive and perch frames recoloured; extra adds marks such as a big bill to every frame."""
    import make_animals_art as aa  # The kite drawing
    def paint(img, pose, f):  # Recolours one frame and adds its marks
        out = recolor(img, swaps)  # New colours
        if extra: extra(out, pose, f)  # Species marks
        return out  # The finished frame
    return [("circle", [paint(aa.kite(f), "circle", f) for f in range(3)]), ("dive", [paint(aa.kite_dive(), "dive", 0)]), ("perch", [paint(aa.kite_perch(f), "perch", f) for f in range(2)])]  # Swooper poses; the dive shadow is shared


def kite_colours():
    """The kite colours that a bird recolour may swap."""
    import make_animals_art as aa  # The kite drawing
    return aa.KITE, aa.KITE_SH, aa.WHITE, aa.BEAK  # Wings, wing shade, head and breast, beak


def head_at(pose, f):
    """The middle of the bird's head in each pose, from the kite drawing."""
    return {"circle": (14, 7), "dive": (8, 13)}.get(pose, (16 - f, 5))  # Circle, dive, perch


def big_bill(color, ridge):
    """Adds a large curved hornbill bill with a casque in front of the head."""
    def add(img, pose, f):  # Marks one frame
        x, y = head_at(pose, f)  # Head middle
        for i in range(5): la.put(img, x - 3 - i, y + i // 2, color)  # Long curved bill
        line(img, x - 5, y - 1, x - 2, y - 1, ridge)  # Casque on top
    return add  # The marker


def white_nape(img, pose, f):
    """Adds the raven's white patch on the back of the neck."""
    x, y = head_at(pose, f)  # Head middle
    for dx, dy in ((2, -1), (3, 0), (2, 1)): la.put(img, x + dx, y + dy, mm.WHITE)  # White crescent


def crest(img, pose, f):
    """Adds the Philippine eagle's shaggy crest and its deep blue-grey bill."""
    x, y = head_at(pose, f)  # Head middle
    for i, (dx, dy) in enumerate(((1, -3), (2, -4), (3, -3), (4, -4), (3, -2), (5, -3))): la.put(img, x + dx, y + dy, mm.VEST if i % 2 else mm.VEST_SH)  # Long crest feathers sticking back
    bill = mix(mm.SKY_LIGHT, mm.MASK_SH)  # Blue-grey
    mm.fill_rect(img, x - 4, y, 2, 2, bill)  # Deep bill
    la.put(img, x - 4, y + 2, bill)  # Hooked tip


def mountains_rows():
    """Batch 1: the Mountains species for the preview sheet, as (name, poses) rows."""
    KITE, KITE_SH, WHITE, BEAK = kite_colours()  # The kite colours to swap
    luzon_hornbill = bird_poses({KITE: mm.STRAP, KITE_SH: mm.DARK, WHITE: mix(mm.VEST, mm.WHITE), BEAK: mm.HEADLAMP}, big_bill(mm.HEADLAMP, mix(mm.HEADLAMP, mm.GROUND)))  # Brown back, pale head, ivory bill
    mindanao_hornbill = bird_poses({KITE: mm.DARK, KITE_SH: mm.OUTLINE, WHITE: mix(mm.VEST, mm.PLATEAU), BEAK: mm.HELMET}, big_bill(mm.HELMET, mm.SCARF))  # Dark back, rufous head, yellow bill
    chough = bird_poses({KITE: mm.DARK, KITE_SH: mm.OUTLINE, WHITE: mm.DARK, BEAK: mm.HELMET})  # All black with a yellow bill
    raven = bird_poses({KITE: mm.DARK, KITE_SH: mm.OUTLINE, WHITE: mm.DARK, BEAK: mm.OUTLINE}, white_nape)  # Black with a white nape
    hawk = bird_poses({KITE: mm.STRAP, KITE_SH: mm.DARK, WHITE: mix(mm.VEST, mm.GROUND), BEAK: mm.HELMET_SH})  # Dark brown wings, buff head and breast
    eagle = bird_poses({KITE: mm.GROUND_SH, KITE_SH: mm.STRAP, WHITE: mix(mm.WHITE, mm.VEST), BEAK: mm.HELMET}, crest)  # Brown back, cream front, crest
    return [  # One row per species
        ("ibex", ibex_poses()),  # Matterhorn, Hard 5
        ("macaque", monkey_poses(MACAQUE)),  # Matutum Normal 3, Hamiguitan Hard 4
        ("blue_monkey", monkey_poses(BLUE_MONKEY)),  # Kilimanjaro Hard 6 (swap for the baboon)
        ("monitor", lizard_poses(MONITOR)),  # Sierra Madre Hard 2
        ("nene", goose_poses(NENE)),  # Mauna Kea Hard 7 (swap for the wild goat)
        ("luzon_hornbill", luzon_hornbill),  # Sierra Madre Hard 2
        ("mindanao_hornbill", mindanao_hornbill),  # Hamiguitan Hard 4
        ("chough", chough),  # Matterhorn Hard 5
        ("raven", raven),  # Kilimanjaro Hard 6
        ("hawk", hawk),  # Mauna Kea Hard 7
        ("ph_eagle", eagle),  # Kitanglad Hard 3, rare: only dodged
    ]


# ---------- Batch 2: the Hills species (D-087, ticket 05, approved swaps 2026-12-15) ----------

def crab(pal, legs=0, pose="walk"):
    """A ghost crab that walks sideways on eight legs; pose is walk, graze, lookup, run or nap."""
    img = mm.new_image(32, 24)  # Empty picture
    by = 20 if pose == "nap" else 17  # Body middle; a napping crab sinks flat
    for side, size in ((-1, 2.5), (1, 1.8)):  # One big claw and one small claw
        cy = {"lookup": by - 9, "graze": by - 1 - legs}.get(pose, by - 5)  # Raised high in alarm, or bringing food to the mouth
        cx = 16 + side * (4 if pose == "graze" else 6)  # Close to the mouth when eating
        line(img, 16 + side * 3, by - 2, cx, cy + 1, pal["leg"])  # Arm to the claw
        ell(img, cx, cy, size, size * 0.8, pal["shell"], pal["shade"])  # The claw
    ell(img, 16, by, 6, 3.5, pal["shell"], pal["shade"])  # Square sandy shell
    stalk = {"lookup": 6, "nap": 0}.get(pose, 4)  # Eye stalks stand tall when it looks up
    for ex in (14, 18):  # Two eyes on stalks
        if stalk: line(img, ex, by - 3, ex, by - 3 - stalk, pal["shade"])  # The stalk
        mm.fill_rect(img, ex, by - 4 - stalk, 1, 2 if stalk else 1, pal["eye"])  # The tall dark eye, flat when asleep
    img = la.outline(img)  # Dark edge
    for i in range(4):  # Four thin legs on each side, painted after the edge so they stay apart
        for side in (-1, 1):  # Left side, right side
            if pose == "nap":  # Legs folded close to the shell
                la.put(img, 16 + side * (7 + i), by + 2, pal["leg"])  # One folded leg
                continue  # Next leg
            lift = 1 if pose in ("walk", "run") and (i + legs + (side > 0)) % 2 else 0  # Every other foot lifts as it steps
            reach = 2 if pose == "run" and legs else 0  # Running legs reach wider
            kx, ky = 16 + side * (6 + i * 2), by - 2 - i // 2 - lift  # The bent knee, out from the shell
            line(img, 16 + side * (5 + i), by + 1, kx, ky, pal["leg"])  # Upper leg out from the shell
            line(img, kx, ky, 16 + side * (8 + i * 2 + reach), 23 - lift, pal["leg"])  # Lower leg down to the sand
    if pose == "nap": zzz(img, 14 + legs, 6 - legs)  # Sleep letters float up
    return img  # The finished picture


def crab_poses(pal):
    """All poses of one crab species, as a walker."""
    return [("walk", [crab(pal, f) for f in range(3)]), ("graze", [crab(pal, f, "graze") for f in range(2)]), ("lookup", [crab(pal, 0, "lookup")]), ("run", [crab(pal, f, "run") for f in range(2)]), ("nap", [crab(pal, f, "nap") for f in range(2)])]  # Walker poses


def chicken(pal, legs=0, pose="walk"):
    """A native chicken on two legs with a red comb and an arched dark tail; pose is walk, graze, lookup, run or nap."""
    img = mm.new_image(32, 24)  # Empty picture
    up = 3 if pose == "lookup" else 0  # The tail lifts in alarm
    if pose == "nap":  # Sitting with the head tucked in
        ell(img, 17, 19, 7, 4, pal["body"], pal["shade"])  # Body on the ground
        for i in range(5): la.put(img, 23 + i, 17 - i, pal["tail"])  # Tail curving up
        ell(img, 12, 16, 2.5, 2, pal["hackle"])  # Head tucked on the breast
        la.put(img, 12, 13, pal["comb"]); la.put(img, 13, 13, pal["comb"])  # Comb
        line(img, 10, 16, 11, 16, mm.OUTLINE)  # Closed eye
        img = la.outline(img)  # Dark edge
        zzz(img, 16 + legs, 3 - legs)  # Sleep letters float up
        return img  # The finished picture
    spots = GOOSE_RUN[legs] if pose == "run" else GOOSE_WALK[legs if pose == "walk" else 0]  # Leg places
    for x, bottom in spots: mm.fill_rect(img, x, 18, 1, bottom - 17, pal["foot"])  # Thin leg
    for i in range(7): mm.fill_rect(img, 22 + i // 2, 13 - i - up, 2, 3, pal["tail"])  # Tail feathers arching up and back
    la.put(img, 25, 7 - up, pal["sheen"]); la.put(img, 24, 9 - up, pal["sheen"])  # Green shine on the tail
    ell(img, 16, 14, 6, 4.5, pal["body"], pal["shade"])  # Body
    if pose == "run": line(img, 13, 10, 21, 8, pal["shade"])  # Wing half open
    if pose == "graze":  # Pecking at the ground
        for i in range(6): mm.fill_rect(img, 10 - i // 2, 12 + i, 3, 2, pal["hackle"])  # Neck down
        hx, hy = 7, 19 + legs  # Head low
    else:  # Head up
        top = 4 if pose == "lookup" else 6  # Taller when it looks up
        mm.fill_rect(img, 10, top + 2, 3, 12 - top, pal["hackle"])  # Golden neck feathers
        hx, hy = 10, top + 1  # Head high
    ell(img, hx, hy, 2.5, 2, pal["hackle"])  # Head
    line(img, hx - 1, hy - 3, hx + 1, hy - 3, pal["comb"]); la.put(img, hx, hy - 4, pal["comb"])  # Red comb
    mm.fill_rect(img, hx - 2, hy + 2, 1, 2, pal["comb"])  # Red wattle
    mm.fill_rect(img, hx - 4, hy, 2, 1, pal["beak"])  # Short beak
    la.put(img, hx - 1, hy - 1, mm.OUTLINE)  # Eye
    return la.outline(img)  # Dark edge


def chicken_poses(pal):
    """All poses of one chicken, as a walker."""
    return [("walk", [chicken(pal, f) for f in range(3)]), ("graze", [chicken(pal, f, "graze") for f in range(2)]), ("lookup", [chicken(pal, 0, "lookup")]), ("run", [chicken(pal, f, "run") for f in range(2)]), ("nap", [chicken(pal, f, "nap") for f in range(2)])]  # Walker poses


def small_walker(pal, legs=0, pose="walk"):
    """A civet or a cat: a long low body, pointed ears and a long tail; pose is walk, graze, lookup, run or nap."""
    img = mm.new_image(32, 24)  # Empty picture
    fur, shade = pal["fur"], pal["shade"]  # Its colours
    if pose == "nap":  # Curled up asleep
        ell(img, 17, 19, 8, 4, fur, shade)  # Round back
        for i in range(9): la.put(img, 10 + i * 2 // 2, 22 - (i > 6), pal["tail"] if i % 2 or not pal["band"] else pal["band"])  # Tail wrapped round the front
        ell(img, 10, 18, 3, 2.5, fur, shade)  # Head resting on the paws
        mm.fill_rect(img, 7, 18, 3, 2, pal["face"])  # Face
        la.put(img, 10, 15, fur); la.put(img, 12, 15, fur)  # Ears
        line(img, 8, 18, 9, 18, mm.OUTLINE)  # Closed eye
        img = la.outline(img)  # Dark edge
        zzz(img, 15 + legs, 4 - legs)  # Sleep letters float up
        return img  # The finished picture
    by = 15 if pose == "run" else 16  # A running body stretches lower
    four_legs(img, (RUN[legs] if pose == "run" else WALK[legs if pose == "walk" else 0]), by + 2, shade, mm.OUTLINE)  # Short legs
    ell(img, 17, by, 8, 3.5, fur, shade)  # Long body
    for i, (mx, my) in enumerate(((12, -2), (15, -2), (18, -2), (21, -1), (13, 0), (17, 0), (20, 1))):  # Marks on the coat
        if pal["pattern"] == "stripes": line(img, mx, by - 3, mx - 1, by + 1, pal["mark"]) if i < 4 else None  # Tabby stripes down the side
        else: la.put(img, mx, by + my, pal["mark"])  # Rows of dark spots
    tail = -4 if pose == "lookup" else 0  # The tail lifts in alarm
    for i in range(8): la.put(img, 25 + i // 1 - i // 2, by - 1 + i // 2 + tail * (i > 3) // 2, pal["band"] if pal["band"] and i % 2 else pal["tail"])  # Long tail, banded on some species
    hx, hy = {"walk": (7, by - 2), "run": (6, by - 1), "graze": (6, by + 4 + legs), "lookup": (8, by - 6)}[pose]  # Where the head is
    if pose == "lookup": mm.fill_rect(img, 8, hy + 2, 4, by - hy, fur)  # Chest raised
    ell(img, hx, hy, 3.2, 2.6, fur, shade)  # Head
    la.put(img, hx, hy - 3, fur); la.put(img, hx + 2, hy - 3, shade)  # Two pointed ears
    mm.fill_rect(img, hx - 4, hy, 3, 2, pal["face"])  # Snout
    la.put(img, hx - 4, hy, mm.OUTLINE)  # Nose
    la.put(img, hx - 1, hy - 1, pal["eye"])  # Eye
    la.put(img, hx, hy + 1, pal["cheek"])  # Pale cheek
    return la.outline(img)  # Dark edge


def small_walker_poses(pal):
    """All poses of one small walker."""
    return [("walk", [small_walker(pal, f) for f in range(3)]), ("graze", [small_walker(pal, f, "graze") for f in range(2)]), ("lookup", [small_walker(pal, 0, "lookup")]), ("run", [small_walker(pal, f, "run") for f in range(2)]), ("nap", [small_walker(pal, f, "nap") for f in range(2)])]  # Walker poses


def goat_head(img, x, y):
    """Paints a goat head that looks left, with short horns curving back, a drooping ear and a beard."""
    import make_animals_art as aa  # The deer colours, swapped by skin
    ell(img, x, y, 3, 2.2, aa.DEER, aa.DEER_SH)  # Head
    mm.fill_rect(img, x - 4, y, 2, 2, aa.DEER)  # Narrow muzzle
    la.put(img, x - 4, y, mm.OUTLINE)  # Nose
    la.put(img, x - 1, y - 1, mm.HELMET)  # Pale goat eye
    line(img, x - 3, y + 2, x - 3, y + 4, aa.DEER_SH)  # Beard
    mm.fill_rect(img, x + 2, y, 2, 2, aa.DEER_SH)  # Drooping ear
    for hx, hy in ((x, y - 3), (x + 1, y - 4), (x + 2, y - 4), (x + 3, y - 3)): la.put(img, hx, hy, HORN)  # Short horn curving back


def sheep_head(img, x, y):
    """Paints the black face of a hill sheep, with an ear sticking out and no horns."""
    ell(img, x, y, 3, 2.4, mm.DARK, mm.OUTLINE)  # Black face
    mm.fill_rect(img, x - 4, y, 2, 2, mm.DARK)  # Muzzle
    la.put(img, x - 1, y - 1, mm.WHITE)  # Eye shine
    mm.fill_rect(img, x + 2, y - 2, 3, 1, mm.DARK)  # Ear sticking out
    mm.fill_rect(img, x + 1, y - 3, 3, 2, mm.HEADLAMP)  # Wool on top of the head


GOAT = {"DEER": mix(mm.STRAP, mm.GROUND_SH), "DEER_SH": mm.DARK, "BELLY": mm.VEST_SH, "WHITE": mix(mm.STRAP, mm.GROUND_SH)}  # Dark brown native goat
SHEEP = {"DEER": mm.HEADLAMP, "DEER_SH": mm.MASK, "BELLY": mm.MASK, "WHITE": mm.HEADLAMP}  # Cream wool, grey legs


def goat_warn(frame):
    """The goat's warning: head down to butt, one front foot pawing up dust (call inside the goat skin)."""
    import make_animals_art as aa  # The deer drawing in the goat skin
    img = mm.new_image(32, 24)  # Empty picture
    foot = (5, 22) if frame == 0 else (8, 23)  # The pawing foot
    aa.legs(img, (foot, (11, 23), (20, 23), (23, 23)), 16, aa.DEER_SH, aa.EYE)  # Legs
    ell(img, 16, 14, 9, 4, aa.DEER, aa.DEER_SH)  # Body
    line(img, 11, 17, 20, 17, aa.BELLY)  # Belly
    for i in range(3): mm.fill_rect(img, 7 + i, 12 + i, 3, 2, aa.DEER)  # Short neck pushed forward
    aa.deer_head(img, 6, 14)  # Head low, horns forward
    mm.fill_rect(img, 25, 11, 2, 3, aa.WHITE)  # Short tail
    img = la.outline(img)  # Dark edge
    for x, y in (((13, 22), (17, 20)) if frame else ((12, 21), (16, 22))): mm.fill_rect(img, x, y, 3, 2, mm.HEADLAMP)  # Dust puffs under the body
    mm.fill_rect(img, 5, 1, 2, 5, mm.SCARF)  # Red warning mark, as on the pig
    mm.fill_rect(img, 5, 7, 2, 2, mm.SCARF)  # Its dot
    return img  # The finished picture


def goat_poses():
    """The goat as a charger: the deer's poses in the goat skin, plus its own warning."""
    with skin(deer_head=goat_head, **GOAT) as aa:  # Goat skin
        return [("wait", [aa.deer(0)]), ("warn", [goat_warn(f) for f in range(2)]), ("run", [aa.deer_run(f) for f in range(2)]), ("nap", [aa.deer_nap(f) for f in range(2)]), ("graze", [aa.deer_graze(f) for f in range(2)]), ("lookup", [aa.deer_lookup()])]  # Charger poses


def sheep_poses():
    """The sheep as a walker: the deer's poses with a woolly coat and a black face."""
    with skin(deer_head=sheep_head, **SHEEP) as aa:  # Sheep skin
        return [("walk", [aa.deer(f) for f in range(3)]), ("graze", [aa.deer_graze(f) for f in range(2)]), ("lookup", [aa.deer_lookup()]), ("run", [aa.deer_run(f) for f in range(2)]), ("nap", [aa.deer_nap(f) for f in range(2)])]  # Same poses as the deer


BUFF = mix(mm.STRAP, mm.MASK_SH)  # Slate-grey hide
BUFF_SH = mm.STRAP  # Hide in shade
BUFF_HORN = mm.MASK  # Pale grey horns


def buffalo(legs=0, head=0, body=0, tail=0):
    """The water buffalo (carabao), drawn like the old herds at 32x16 with wide horns swept back."""
    import make_plains_hard_art as pha  # Herd legs
    import make_herd_animals_art as herds  # Folded legs
    img = mm.new_image(32, 16)  # Empty picture
    ell(img, 16, 7 + body, 11, 4, BUFF, BUFF_SH)  # Heavy body
    if legs is None: herds.folded(img, 8, 24, BUFF_SH)  # Folded legs
    else: pha.legs(img, legs, BUFF_SH, mm.OUTLINE)  # Legs and hooves
    if head > 0: mm.fill_rect(img, 5, 6 + body, 4, head + 1, BUFF)  # Neck bent down to the grass
    hx, hy = 5, 7 + head + body  # Head middle
    ell(img, hx, hy, 3, 2.5, BUFF, BUFF_SH)  # Low head
    for dx, dy in ((0, -3), (1, -4), (2, -4), (3, -4), (4, -3), (5, -2)): mm.fill_rect(img, hx + dx, hy + dy, 1, 2, BUFF_HORN)  # Wide, thick horn sweeping back
    la.put(img, hx - 1, hy - 3, BUFF_HORN)  # Front horn tip
    mm.fill_rect(img, hx - 3, hy + 1, 2, 2, mm.MASK_SH)  # Grey muzzle
    la.put(img, hx + 1, hy + 3, mm.MASK)  # Pale mark on the throat
    if legs is None: line(img, hx - 1, hy - 1, hx, hy - 1, mm.OUTLINE)  # Closed eye
    else: la.put(img, hx - 1, hy - 1, mm.OUTLINE)  # Eye
    line(img, 27, 6 + body, 29, 12 + body - tail, BUFF_SH)  # Thin tail
    return la.outline(img)  # Dark edge


def red_spot(img, pose, f):
    """Adds the red spot near the tip of a big gull's yellow bill."""
    x, y = head_at(pose, f)  # Head middle
    la.put(img, x - 3, y + 1, mm.SCARF)  # Red spot


def serpent_crest(img, pose, f):
    """Adds the serpent eagle's short black-and-white crest and its yellow face."""
    x, y = head_at(pose, f)  # Head middle
    for i, (dx, dy) in enumerate(((1, -2), (2, -3), (3, -2), (4, -3))): la.put(img, x + dx, y + dy, mm.WHITE if i % 2 else mm.OUTLINE)  # Crest at the back of the head
    la.put(img, x - 1, y, mm.HELMET)  # Bare yellow skin around the eye


def cormorant_face(img, pose, f):
    """Adds the cormorant's long hooked bill, yellow chin and white cheek."""
    x, y = head_at(pose, f)  # Head middle
    line(img, x - 5, y, x - 2, y, mm.MASK_SH)  # Long thin bill
    la.put(img, x - 5, y + 1, mm.MASK_SH)  # Hooked tip
    la.put(img, x - 2, y + 1, mm.HELMET)  # Yellow chin
    la.put(img, x, y + 1, mm.WHITE)  # White cheek


CRAB = {"shell": mix(mm.HEADLAMP, mm.VEST), "shade": mm.VEST, "leg": mix(mm.VEST_SH, mm.DARK), "eye": mm.OUTLINE}  # Sandy ghost crab with dark eyes
WATER_MONITOR = {"skin": mix(mm.STRAP, mm.MASK_SH), "shade": mm.STRAP, "spot": mm.MASK}  # Grey with pale bands
NATIVE_CHICKEN = {"body": mm.PLATEAU_SH, "shade": mm.BACKPACK_SH, "hackle": mm.HELMET_SH, "tail": mm.DARK, "sheen": mm.LEAF, "comb": mm.SCARF, "beak": mm.HEADLAMP, "foot": mm.MASK_SH}  # Red-brown hen-and-rooster colours
CIVET = {"fur": mix(mm.MASK_SH, mm.VEST_SH), "shade": mm.STRAP, "mark": mm.DARK, "pattern": "spots", "face": mm.DARK, "cheek": mm.MASK, "eye": mm.HEADLAMP, "tail": mm.DARK, "band": None}  # Grey-brown with dark spots, dark mask and tail
CAT = {"fur": mix(mm.HELMET_SH, mm.PLATEAU), "shade": mm.PLATEAU_SH, "mark": mm.PLATEAU_SH, "pattern": "stripes", "face": mix(mm.HELMET_SH, mm.PLATEAU), "cheek": mm.HEADLAMP, "eye": mm.HILLS, "tail": mix(mm.HELMET_SH, mm.PLATEAU), "band": mm.PLATEAU_SH}  # Ginger tabby with green eyes


def hills_rows():
    """Batch 2: the Hills species for the preview sheet, as (name, poses) rows."""
    import make_herd_animals_art as herds  # Herd poses
    KITE, KITE_SH, WHITE, BEAK = kite_colours()  # The kite colours to swap
    serpent_eagle = bird_poses({KITE: mm.GROUND_SH, KITE_SH: mm.DARK, WHITE: mm.VEST_SH, BEAK: mm.HELMET}, serpent_crest)  # Dark brown, buff head, crest
    herring_gull = bird_poses({KITE: mm.MASK, KITE_SH: mm.MASK_SH, BEAK: mm.HELMET}, red_spot)  # Pale grey back, black tips, yellow bill
    yl_gull = bird_poses({KITE: mix(mm.MASK, mm.MASK_SH), KITE_SH: mm.MASK_SH, BEAK: mm.HELMET}, red_spot)  # A shade darker grey back
    cormorant = bird_poses({KITE: mm.DARK, KITE_SH: mm.OUTLINE, WHITE: mm.DARK, BEAK: mm.MASK_SH}, cormorant_face)  # Black with a white cheek
    return [  # One row per species
        ("ghost_crab", crab_poses(CRAB)),  # Hundred Islands, Normal 1
        ("water_monitor", lizard_poses(WATER_MONITOR)),  # Pagsanjan, Normal 3
        ("chicken", chicken_poses(NATIVE_CHICKEN)),  # Banaue, Normal 4 (swap for the duck)
        ("civet", small_walker_poses(CIVET)),  # Corella, Hard 1
        ("serpent_eagle", serpent_eagle),  # Corella, Hard 1 (swap for the owl)
        ("goat", goat_poses()),  # Antipolo, Hard 2, a charger
        ("water_buffalo", herds.herd_poses("water_buffalo", buffalo, 5, -2, 4, 4)),  # Pililla Hard 4 (carabao) and Guilin Hard 7
        ("sheep", sheep_poses()),  # Clew Bay, Hard 5
        ("herring_gull", herring_gull),  # Clew Bay, Hard 5
        ("cat", small_walker_poses(CAT)),  # Rome, Hard 6
        ("yl_gull", yl_gull),  # Rome, Hard 6
        ("cormorant", cormorant),  # Guilin, Hard 7
    ]
