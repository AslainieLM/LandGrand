"""Draws the trial animals for the harder Normal and Hard levels (D-082): the Philippine deer, the wild pig and the Brahminy kite.

Run from the Unity project folder:
    python Tools/Art/make_animals_art.py            draws only the preview sheet at .scratch/animals/art-preview.png
    python Tools/Art/make_animals_art.py --install  also writes the game pictures to Assets/Art/Level/Sprites/Animals/
Ground animals are 32x24, face left and stand on the bottom row. The kite is 32x20 and faces left.
All colours come from make_mainmenu_art.py or mix two of its colours.
"""
import os  # os joins folder paths
import sys  # sys reads the --install option
from PIL import Image, ImageDraw  # Image builds the preview sheet, ImageDraw writes its labels
import make_mainmenu_art as mm  # Palette, new_image and fill_rect
import make_level_art as la  # put and outline
import make_normal_art as na  # mix
from make_plains_hard_art import ell, line  # Filled ellipse and straight line
import make_herd_animals_art as herds  # The old bats and herds with their new poses (D-087)

mix = na.mix  # The colour halfway between two palette colours
PREVIEW = os.path.join(mm.ROOT, ".scratch", "animals", "art-preview.png")  # Where the preview goes
OUT = os.path.join(mm.ROOT, "Assets", "Art", "Level", "Sprites", "Animals")  # Where the game pictures go

DEER = mix(mm.PLATEAU_SH, mm.GROUND)  # Warm brown coat
DEER_SH = mm.GROUND_SH  # Coat in shade
BELLY = mm.VEST  # Pale belly and muzzle
ANTLER = mm.HEADLAMP  # Pale antlers
PIG = mix(mm.STRAP, mm.GROUND_SH)  # Dark bristly coat
PIG_SH = mm.STRAP  # Coat in shade
MANE = mm.OUTLINE  # Stiff dark mane
SNOUT = mix(mm.PLATEAU, mm.MASK_SH)  # Pink-grey snout
KITE = mm.PLATEAU_SH  # Chestnut wings
KITE_SH = mm.BACKPACK_SH  # Wings in shade
WHITE = mm.WHITE  # Head and breast
BEAK = mm.HELMET  # Yellow beak
EYE = mm.OUTLINE  # Dark eye
WALK = [  # Leg positions for the three walk frames: (x, bottom row) of each leg
    ((8, 23), (11, 23), (20, 23), (23, 23)),  # All feet down
    ((6, 22), (11, 23), (21, 23), (25, 22)),  # Two feet lifted
    ((9, 23), (12, 22), (18, 22), (22, 23)),  # The other two lifted
]
RUN = [  # Leg positions for the two run frames
    ((4, 21), (7, 22), (24, 22), (27, 21)),  # Stretched out
    ((11, 22), (13, 23), (17, 23), (19, 22)),  # Gathered under the body
]


def legs(img, spots, top, color, hoof):
    """Paints four legs from the body down, each ending in a hoof."""
    for x, bottom in spots:  # Each leg
        mm.fill_rect(img, x, top, 2, bottom - top, color)  # The leg
        mm.fill_rect(img, x, bottom, 2, 1, hoof)  # The hoof


def zzz(img, x, y):
    """Paints two small sleep letters above a napping animal."""
    for ox, oy in ((0, 5), (6, 0)):  # Two letters, rising
        line(img, x + ox, y + oy, x + ox + 3, y + oy, mm.WHITE)  # Top bar
        la.put(img, x + ox + 2, y + oy + 1, mm.WHITE)  # Upper slant
        la.put(img, x + ox + 1, y + oy + 2, mm.WHITE)  # Lower slant
        line(img, x + ox, y + oy + 3, x + ox + 3, y + oy + 3, mm.WHITE)  # Bottom bar


def deer_head(img, x, y):
    """Paints a deer head that looks left, with an ear and small antlers."""
    ell(img, x, y, 3, 2.4, DEER, DEER_SH)  # Head
    mm.fill_rect(img, x - 4, y, 2, 2, BELLY)  # Pale muzzle
    la.put(img, x - 4, y, EYE)  # Nose
    la.put(img, x - 1, y - 1, EYE)  # Eye
    mm.fill_rect(img, x + 3, y - 2, 2, 1, DEER_SH)  # Ear
    line(img, x + 1, y - 3, x + 2, y - 6, ANTLER)  # Main antler
    la.put(img, x, y - 5, ANTLER)  # Front point
    la.put(img, x + 4, y - 6, ANTLER)  # Back point
    la.put(img, x + 3, y - 5, ANTLER)  # Joins the back point


def deer(frame):
    """A walking deer with its head up."""
    img = mm.new_image(32, 24)  # Empty picture
    legs(img, WALK[frame], 16, DEER_SH, EYE)  # Thin legs
    ell(img, 16, 14, 9, 4, DEER, DEER_SH)  # Body
    line(img, 11, 17, 20, 17, BELLY)  # Pale belly
    for i in range(5):  # Slanted neck
        mm.fill_rect(img, 7 + i, 9 + i, 3, 2, DEER)  # One slice of the neck
    deer_head(img, 6, 8)  # Head
    mm.fill_rect(img, 25, 11, 2, 3, WHITE)  # White tail
    return la.outline(img)  # Dark edge


def deer_nap(frame):
    """A deer lying down with its legs folded and its head low."""
    img = mm.new_image(32, 24)  # Empty picture
    ell(img, 17, 19, 10, 4, DEER, DEER_SH)  # Body on the ground
    line(img, 12, 22, 23, 22, BELLY)  # Folded legs
    deer_head(img, 6, 19)  # Head on the ground
    la.put(img, 5, 18, DEER)  # Covers the open eye
    line(img, 4, 18, 5, 18, EYE)  # Closed eye
    img = la.outline(img)  # Dark edge
    zzz(img, 14 + frame, 4 - frame)  # Sleep letters float up
    return img  # The finished picture


def deer_graze(frame):
    """A deer eating with its head down to the ground; the head bobs as it chews (D-087)."""
    img = mm.new_image(32, 24)  # Empty picture
    legs(img, WALK[0], 16, DEER_SH, EYE)  # Thin legs, all feet down
    ell(img, 16, 14, 9, 4, DEER, DEER_SH)  # Body
    line(img, 11, 17, 20, 17, BELLY)  # Pale belly
    for i in range(7):  # Neck bent down to the grass
        mm.fill_rect(img, 7 + (6 - i) // 2, 12 + i, 3, 2, DEER)  # One slice of the neck
    deer_head(img, 5, 19 + frame)  # Head low, chewing
    mm.fill_rect(img, 25, 12, 2, 2, WHITE)  # Tail down
    return la.outline(img)  # Dark edge


def deer_lookup():
    """A deer standing tall with its head high and its white tail raised in alarm (D-087)."""
    img = mm.new_image(32, 24)  # Empty picture
    legs(img, WALK[0], 16, DEER_SH, EYE)  # Thin legs, all feet down
    ell(img, 16, 14, 9, 4, DEER, DEER_SH)  # Body
    line(img, 11, 17, 20, 17, BELLY)  # Pale belly
    for i in range(6):  # Upright neck
        mm.fill_rect(img, 7 + i // 2, 7 + i, 3, 2, DEER)  # One slice of the neck
    deer_head(img, 6, 6)  # Head high
    mm.fill_rect(img, 25, 7, 2, 5, WHITE)  # White tail raised as a warning flag
    return la.outline(img)  # Dark edge


def deer_run(frame):
    """A deer running away with its neck stretched forward and its tail up (D-087)."""
    img = mm.new_image(32, 24)  # Empty picture
    legs(img, RUN[frame], 16, DEER_SH, EYE)  # Legs stretched or gathered
    ell(img, 16, 13, 9, 4, DEER, DEER_SH)  # Body
    line(img, 11, 16, 20, 16, BELLY)  # Pale belly
    for i in range(4):  # Neck reaching forward
        mm.fill_rect(img, 6 + i, 10 + i, 3, 2, DEER)  # One slice of the neck
    deer_head(img, 5, 10)  # Head forward
    mm.fill_rect(img, 25, 8, 2, 4, WHITE)  # White tail up
    return la.outline(img)  # Dark edge


def pig_body(img, y, head_y):
    """Paints the round body, mane, head, tusk and tail of the pig."""
    ell(img, 17, y, 10, 5, PIG, PIG_SH)  # Body
    for x in range(8, 22, 2):  # Stiff mane along the back
        la.put(img, x, y - 5 + (1 if x < 11 else 0), MANE)  # One tuft
    ell(img, 7, head_y, 4.5, 3.6, PIG, PIG_SH)  # Head
    mm.fill_rect(img, 1, head_y, 3, 3, SNOUT)  # Snout
    la.put(img, 1, head_y + 1, EYE)  # Nostril
    mm.fill_rect(img, 8, head_y - 4, 2, 2, PIG_SH)  # Ear
    la.put(img, 4, head_y + 3, WHITE)  # Tusk
    la.put(img, 3, head_y + 2, WHITE)  # Tusk tip
    line(img, 27, y - 2, 29, y, MANE)  # Tail


def pig(spots, head_y=15, y=15):
    """A standing or moving wild pig."""
    img = mm.new_image(32, 24)  # Empty picture
    legs(img, spots, 18, PIG_SH, EYE)  # Short legs
    pig_body(img, y, head_y)  # Body and head
    la.put(img, 6, head_y - 1, WHITE)  # Eye shine
    la.put(img, 5, head_y - 1, EYE)  # Eye
    return la.outline(img)  # Dark edge


def pig_warn(frame):
    """The warning: head low, one front foot pawing up dust."""
    foot = ((5, 22) if frame == 0 else (9, 23))  # The pawing foot
    img = pig((foot, (12, 23), (20, 23), (23, 23)), head_y=17)  # Head low
    for x, y in (((13, 22), (17, 20)) if frame else ((12, 21), (16, 22))):  # Dust kicked under the body
        mm.fill_rect(img, x, y, 3, 2, mm.HEADLAMP)  # One puff
    mm.fill_rect(img, 5, 1, 2, 5, mm.SCARF)  # Red warning mark
    mm.fill_rect(img, 5, 7, 2, 2, mm.SCARF)  # Its dot
    return img  # The finished picture


def pig_nap(frame):
    """A wild pig asleep on its belly."""
    img = mm.new_image(32, 24)  # Empty picture
    pig_body(img, 18, 19)  # Low body
    mm.fill_rect(img, 10, 22, 14, 1, PIG_SH)  # Folded legs
    line(img, 5, 18, 6, 18, mm.MASK)  # Closed eye
    img = la.outline(img)  # Dark edge
    zzz(img, 14 + frame, 1 + (1 - frame))  # Sleep letters
    return img  # The finished picture


def pig_graze(frame):
    """A wild pig rooting in the ground with its snout; dirt flies up (D-087)."""
    img = pig(WALK[0], head_y=19)  # Head down at the ground
    for x, y in (((0, 21), (3, 19)) if frame else ((2, 22), (0, 18))):  # Two specks of dirt
        mm.fill_rect(img, x, y, 2, 1, mm.GROUND_SH)  # One speck
    return img  # The finished picture


def pig_lookup():
    """A wild pig with its head lifted, looking at the explorer (D-087)."""
    img = pig(WALK[0], head_y=12)  # Head up
    return img  # The finished picture


def kite(frame):
    """A circling kite: chestnut wings, white head; the wings rise and fall."""
    img = mm.new_image(32, 20)  # Empty picture
    lift = (-5, 0, 4)[frame]  # Height of the wing tips
    for i in range(12):  # Both wings, slice by slice
        rise = round(lift * (i / 11.0))  # Bends toward the tip
        tall = 4 if i < 7 else 3 if i < 10 else 2  # Narrower at the tip
        for side in (-1, 1):  # Left wing, right wing
            x = 16 + side * (2 + i)  # Column of this slice
            mm.fill_rect(img, x, 8 + rise, 1, tall, KITE)  # Wing
            la.put(img, x, 8 + rise + tall - 1, KITE_SH if i < 8 else EYE)  # Dark back edge and tip
    ell(img, 16, 10, 3, 4, KITE, KITE_SH)  # Body
    ell(img, 14, 7, 2.5, 2.5, WHITE)  # White head
    mm.fill_rect(img, 14, 9, 3, 2, WHITE)  # White breast
    la.put(img, 11, 7, BEAK)  # Beak
    la.put(img, 11, 8, BEAK)  # Hooked tip
    la.put(img, 13, 6, EYE)  # Eye
    mm.fill_rect(img, 15, 14, 4, 2, KITE)  # Tail
    return la.outline(img)  # Dark edge


def kite_dive():
    """A diving kite with half-folded wings and its feet forward."""
    img = mm.new_image(32, 20)  # Empty picture
    for i in range(13):  # Folded wing, swept back
        mm.fill_rect(img, 14 + i, 9 - i // 2, 2, 4 if i < 8 else 2, KITE)  # One slice
        la.put(img, 15 + i, 9 - i // 2, KITE_SH)  # Front edge
    ell(img, 14, 12, 6, 2.8, KITE, KITE_SH)  # Body
    ell(img, 8, 13, 3, 2.4, WHITE)  # White head
    mm.fill_rect(img, 9, 14, 4, 1, WHITE)  # White breast
    la.put(img, 4, 14, BEAK)  # Beak
    la.put(img, 5, 14, BEAK)  # Beak base
    la.put(img, 7, 12, EYE)  # Eye
    line(img, 19, 12, 24, 11, KITE_SH)  # Tail
    line(img, 12, 15, 10, 17, BEAK)  # Feet
    return la.outline(img)  # Dark edge


def kite_perch(frame):
    """A kite sitting upright on a pickup with its wings folded; frame 1 turns the head (D-087)."""
    img = mm.new_image(32, 20)  # Same size as the flying kite
    ell(img, 17, 11, 4, 6, KITE, KITE_SH)  # Folded wings and body, upright
    mm.fill_rect(img, 15, 8, 3, 5, WHITE)  # White breast
    ell(img, 16 - frame, 5, 2.5, 2.5, WHITE)  # White head
    la.put(img, 13 - 2 * frame, 5, BEAK)  # Beak
    la.put(img, 13 - 2 * frame, 6, BEAK)  # Hooked tip
    la.put(img, 15 - frame, 4, EYE)  # Eye
    mm.fill_rect(img, 18, 16, 3, 3, KITE_SH)  # Tail hanging down
    line(img, 15, 17, 15, 19, BEAK)  # Front foot
    line(img, 17, 17, 17, 19, BEAK)  # Back foot
    return la.outline(img)  # Dark edge


def leaf_cover():
    """A 24x14 clump of leaves that hides a pickup; the pickup shows through faintly (D-087)."""
    img = mm.new_image(24, 14)  # Covers the 24-pixel pickup picture
    for cx, cy, rx, ry in ((5, 9, 5, 4), (12, 7, 6, 6), (19, 9, 5, 4), (9, 11, 5, 3), (16, 11, 5, 3)):  # Overlapping leaves
        ell(img, cx, cy, rx, ry, mm.LEAF, mm.HILLS_SH)  # One leaf, darker below
    for x, y in ((6, 7), (11, 3), (14, 5), (18, 7), (9, 9)):  # Light veins
        la.put(img, x, y, mm.HILLS)  # One bright spot
    return la.outline(img)  # Dark edge


def shadow():
    """The dark oval on the ground that warns of a dive."""
    img = mm.new_image(32, 6)  # Empty picture
    for y, inset in enumerate((9, 5, 3, 3, 5, 9)): mm.fill_rect(img, inset, y, 32 - 2 * inset, 1, mm.OUTLINE)  # Solid rounded rows; the game fades it
    return img  # No outline


SHEET = [  # Name, pictures and what the pose means
    ("deer", [("walk", [deer(f) for f in range(3)]), ("nap", [deer_nap(f) for f in range(2)]), ("graze", [deer_graze(f) for f in range(2)]), ("lookup", [deer_lookup()]), ("run", [deer_run(f) for f in range(2)])]),  # Walker; graze, lookup and run added for D-087
    ("pig", [("wait", [pig(WALK[0])]), ("warn", [pig_warn(f) for f in range(2)]), ("run", [pig(s) for s in RUN]), ("nap", [pig_nap(f) for f in range(2)]), ("graze", [pig_graze(f) for f in range(2)]), ("lookup", [pig_lookup()])]),  # Charger; graze and lookup added for D-087
    ("kite", [("circle", [kite(f) for f in range(3)]), ("dive", [kite_dive()]), ("shadow", [shadow()]), ("perch", [kite_perch(f) for f in range(2)])]),  # Swooper; perch added for D-087
    ("leaf", [("cover", [leaf_cover()])]),  # Hides a pickup that a bird shows (D-087)
] + herds.sheet_rows()  # The bat and the six herds (D-087)


def preview(rows=None, path=None):
    """Builds the labelled sheet, with the explorer beside the animals for size; rows and path pick a species batch (D-087)."""
    rows, path = rows or SHEET, path or PREVIEW  # The trial sheet unless a batch is asked for
    scale = 5  # Screen pixels per art pixel
    sheet = Image.new("RGB", (13 * 34 * scale + 20, len(rows) * 34 * scale + 10), (150, 190, 150))  # Soft green ground
    pen = ImageDraw.Draw(sheet)  # Writes the labels
    hero_path = os.path.join(mm.ROOT, HERO)  # The explorer standing
    hero = Image.open(hero_path).convert("RGBA") if os.path.exists(hero_path) else None  # Size guide
    for row, (name, poses) in enumerate(rows):  # One row per animal
        x, base = 10, (row + 1) * 34 * scale - 6  # Left edge and ground line
        if hero: big = hero.resize((hero.width * scale, hero.height * scale), Image.NEAREST); sheet.paste(big, (x, base - big.height), big); x += max(big.width, 100) + 10  # The explorer
        for pose, pictures in poses:  # Each pose
            pen.text((x, base - 32 * scale), f"{name}: {pose}", fill=(20, 20, 20), font_size=18)  # Its label
            for picture in pictures:  # Each frame
                big = picture.resize((picture.width * scale, picture.height * scale), Image.NEAREST)  # Crisp enlargement
                sheet.paste(big, (x, base - big.height), big)  # Stands on the ground line
                x += 34 * scale - 10  # Next place
    sheet.save(path)  # Writes the sheet


HERO = os.path.join("Assets", "Art", "StartScreen", "Sprites", "Explorer", "explorer_00.png")  # The explorer, for size


def main():
    """Draws the preview, and the game pictures when asked."""
    rows, path = SHEET, PREVIEW  # The trial animals and the old herds
    if "--batch" in sys.argv:  # A batch of rollout species (D-087)
        import make_species_art as sp  # The species drawings by body type
        batch = sys.argv[sys.argv.index("--batch") + 1]  # For example mountains
        rows, path = getattr(sp, batch + "_rows")(), PREVIEW.replace("art-preview.png", f"art-preview-{batch}.png")  # Its rows and its own sheet
    preview(rows, path)  # Always draws the sheet
    print("wrote", path)  # Says where it is
    if "--install" not in sys.argv: return  # The game pictures wait for approval
    os.makedirs(OUT, exist_ok=True)  # Makes the folder
    for name, poses in rows:  # Each animal
        for pose, pictures in poses:  # Each pose
            for i, picture in enumerate(pictures): picture.save(os.path.join(OUT, f"{name}_{pose}_{i:02d}.png"))  # One file per frame


if __name__ == "__main__":  # Only when run directly
    main()  # Draws
