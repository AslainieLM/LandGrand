"""Draws the old herds and bats as Animal pictures (D-087): walk, graze, look-up and nap poses for the wildebeest,
cattle, horse, llama, gelada and yak, and the bat's three wing frames.

The walk frames are the same pictures as before, redrawn here with the head as a setting so the new poses match them.
Every picture faces left, as the Animal pictures do. Walk, graze and look-up pictures are 32x16 with the feet on the
bottom row; nap pictures are 32x24 so the sleep letters fit above the animal.
make_animals_art.py calls this file for its preview sheet and for --install.
"""
from PIL import Image  # Image pastes the nap pictures and flips the right-facing animals
import make_mainmenu_art as mm  # Palette, new_image and fill_rect
import make_level_art as la  # put and outline
import make_plains_hard_art as pha  # Herd colours, LEG_FRAMES, ell and line
import make_plateaus_hard_art as pta  # Gelada and yak colours and legs
import make_plateaus_normal_art as pna  # Llama colours and legs
import make_hills_normal_art as hna  # The bat

ell, line = pha.ell, pha.line  # Filled ellipse and straight line


def zzz(img, x, y):
    """Paints two small sleep letters, as on the deer and pig."""
    for ox, oy in ((0, 5), (6, 0)):  # Two letters, rising
        line(img, x + ox, y + oy, x + ox + 3, y + oy, mm.WHITE)  # Top bar
        la.put(img, x + ox + 2, y + oy + 1, mm.WHITE)  # Upper slant
        la.put(img, x + ox + 1, y + oy + 2, mm.WHITE)  # Lower slant
        line(img, x + ox, y + oy + 3, x + ox + 3, y + oy + 3, mm.WHITE)  # Bottom bar


def folded(img, x0, x1, color):
    """Paints folded legs as one dark strip on the bottom row of a sleeping animal."""
    mm.fill_rect(img, x0, 15, x1 - x0, 1, color)  # The legs tucked under the body


def nap_frame(body, frame):
    """Puts a 32x16 sleeping body on a 32x24 picture with sleep letters above it."""
    img = mm.new_image(32, 24)  # Taller picture
    img.paste(body, (0, 8), body)  # The animal on the bottom rows
    zzz(img, 14 + frame, 2 - frame)  # Sleep letters float up
    return img  # The finished picture


# ---------- Plains Hard herds, drawn facing left ----------

def wildebeest(legs=0, head=0, body=0, tail=0):
    """The wildebeest: legs is a walk frame or None, head and body move down (+) or up (-), tail lifts the tail."""
    img = mm.new_image(32, 16)  # Empty picture
    ell(img, 16, 7 + body, 11, 4, pha.WILDE, pha.WILDE_SH)  # Body
    if legs is None: folded(img, 8, 24, pha.WILDE_SH)  # Folded legs
    else: pha.legs(img, legs, pha.WILDE_SH, mm.OUTLINE)  # Legs and hooves
    top = min(5, 5 + head)  # Top of the neck
    mm.fill_rect(img, 8, top + body, 4, 5 + abs(head), pha.WILDE)  # Neck to the head
    ell(img, 6, 9 + head + body, 4, 4, pha.WILDE, pha.WILDE_SH)  # Head
    mm.fill_rect(img, 2, 12 + head + body, 2, 2, mm.STRAP)  # Beard
    line(img, 6, 5 + head + body, 2, 3 + head + body, mm.VEST)  # Curved horn
    line(img, 7, 4 + head + body, 10, 2 + head + body, mm.VEST_SH)  # Horn behind the head
    if legs is None: line(img, 3, 7 + head + body, 5, 7 + head + body, mm.OUTLINE)  # Closed eye
    else: la.put(img, 4, 7 + head + body, mm.OUTLINE)  # Eye
    line(img, 27, 6 + body, 30, 11 + body - tail, mm.STRAP)  # Tail
    return la.outline(img)  # Dark edge


def cattle(legs=0, head=0, body=0, tail=0):
    """The brown and white cow with the same settings as the wildebeest."""
    img = mm.new_image(32, 16)  # Empty picture
    ell(img, 16, 7 + body, 11, 4, pha.CARA_WHITE, mm.MASK)  # Body
    ell(img, 12, 6 + body, 3, 2, pha.CARA_SPOT, pha.WOOD_DK)  # Brown patch on the back
    ell(img, 22, 5 + body, 2, 2, pha.CARA_SPOT)  # Second patch
    if legs is None: folded(img, 8, 24, mm.MASK_SH)  # Folded legs
    else: pha.legs(img, legs, mm.MASK_SH, mm.STRAP)  # Legs and hooves
    if head > 0: mm.fill_rect(img, 5, 6 + body, 4, head + 1, pha.CARA_WHITE)  # Neck bent down to the grass
    ell(img, 5, 6 + head + body, 3, 3, pha.CARA_WHITE, mm.MASK)  # Head
    ell(img, 3, 4 + head + body, 1, 1, pha.CARA_SPOT)  # Brown patch on the head
    la.put(img, 5, 2 + head + body, mm.HEADLAMP)  # Horn
    mm.fill_rect(img, 2, 8 + head + body, 2, 2, mm.PLATEAU)  # Pink muzzle
    if legs is None: line(img, 4, 5 + head + body, 5, 5 + head + body, mm.OUTLINE)  # Closed eye
    else: la.put(img, 5, 5 + head + body, mm.OUTLINE)  # Eye
    line(img, 27, 6 + body, 29, 12 + body - tail, pha.WOOD_DK)  # Tail
    return la.outline(img)  # Dark edge


def horse(legs=0, head=0, body=0, tail=0):
    """The chestnut Mongolian horse with the same settings; a lowered head bends the neck forward and down."""
    img = mm.new_image(32, 16)  # Empty picture
    ell(img, 16, 7 + body, 11, 4, pha.CHESTNUT, pha.CHESTNUT_SH)  # Body
    if legs is None: folded(img, 8, 24, pha.CHESTNUT_SH)  # Folded legs
    else: pha.legs(img, legs, pha.CHESTNUT_SH, mm.STRAP)  # Short legs and hooves
    if head > 0:  # Grazing: the neck slopes down to the grass
        for i in range(head + 6): mm.fill_rect(img, 4 + (head + 5 - i) * 4 // (head + 6), 4 + i + body, 4, 2, pha.CHESTNUT)  # One slice of the neck
    else: mm.fill_rect(img, 5, 3 + head + body, 4, 6 - head, pha.CHESTNUT)  # Upright neck
    ell(img, 4, 4 + head + body, 3, 2, pha.CHESTNUT, pha.CHESTNUT_SH)  # Head
    line(img, 8, 2 + head + body, 5, 4 + head + body, pha.CHESTNUT_SH)  # Dark mane
    mm.fill_rect(img, 1, 5 + head + body, 2, 1, pha.CHESTNUT_SH)  # Muzzle
    if legs is None: line(img, 2, 3 + head + body, 3, 3 + head + body, mm.OUTLINE)  # Closed eye
    else: la.put(img, 3, 3 + head + body, mm.OUTLINE)  # Eye
    line(img, 26, 6 + body, 30, 12 + body - tail, pha.CHESTNUT_SH)  # Dark tail
    return la.outline(img)  # Dark edge


# ---------- Plateaus herds: the llama drawn facing left, the gelada and yak facing right and then turned ----------

def llama(legs=0, head=0, body=0, tail=0):
    """The cream llama; head above 0 bends the long neck down to the grass."""
    img = mm.new_image(32, 16)  # Empty picture, facing left
    if legs is None: folded(img, 10, 28, pna.LLAMA_SH)  # Folded legs
    else:  # Standing
        for x, bottom in pna.LLAMA_LEGS[legs]:  # Each leg
            mm.fill_rect(img, x, 9, 2, bottom - 8, pna.LLAMA_SH)  # The long leg
            mm.fill_rect(img, x, bottom, 2, 1, mm.STRAP)  # The foot
    ell(img, 18, 7 + body, 10, 3, pna.LLAMA, pna.LLAMA_SH)  # Woolly body
    ell(img, 22, 6 + body, 3, 2, pna.LLAMA_PATCH)  # Brown patch on the back
    if head > 0:  # Grazing: the neck slopes forward and down
        for i in range(8): mm.fill_rect(img, 8 - i // 2, 5 + i + body, 3, 2, pna.LLAMA)  # One slice of the neck
        hx, hy = 4, min(13, 11 + head + body)  # Head near the grass
    else:  # Upright neck
        mm.fill_rect(img, 6, 2 + head + body, 4, 7 - head, pna.LLAMA)  # Long upright neck
        mm.fill_rect(img, 9, 3 + head + body, 1, 6 - head, pna.LLAMA_SH)  # Back of the neck in shade
        hx, hy = 6, max(1, 2 + head + body)  # Head high
    ell(img, hx, hy, 3, 1.5, pna.LLAMA)  # Head
    mm.fill_rect(img, hx - 4, hy, 2, 2, pna.LLAMA_PATCH)  # Brown muzzle
    if hy >= 2:  # Room for the ears
        la.put(img, hx, hy - 2, pna.LLAMA)  # Front ear
        la.put(img, hx + 2, hy - 2, pna.LLAMA_SH)  # Back ear
        la.put(img, hx + 1, hy - 2, pna.LLAMA_TASSEL)  # Red wool tassel
    else: la.put(img, hx + 1, 0, pna.LLAMA_TASSEL)  # Only the tassel shows at the top edge
    if legs is None: line(img, hx - 2, hy, hx - 1, hy, mm.OUTLINE)  # Closed eye
    else: la.put(img, hx - 1, hy, mm.OUTLINE)  # Eye
    mm.fill_rect(img, 28, 4 + body - tail, 2, 3, pna.LLAMA_SH)  # Short fluffy tail
    return la.outline(img)  # Dark edge; already facing left


def gelada(legs=0, head=0, body=0, tail=0):
    """The gelada as before, facing right; head moves the hairy head down (+) or up (-)."""
    img = mm.new_image(32, 16)  # Empty picture, facing right
    if legs is None: folded(img, 6, 26, pta.GEL_SH)  # Folded hands and feet
    else:  # Standing on all fours
        for x, bottom in pta.GELADA_LEGS[legs]:  # Each leg
            mm.fill_rect(img, x, 10, 2, bottom - 9, pta.GEL_SH)  # The leg
            mm.fill_rect(img, x, bottom, 2, 1, mm.DARK)  # Dark hand or foot
    for (x, y) in ((5, 8), (4, 9), (3, 10), (2, 11), (2, 12), (1, 13)):  # Long tail hanging down behind
        la.put(img, x, min(15, y + body) - tail, pta.GEL_SH)  # One tail pixel
    mm.fill_rect(img, 0, min(14, 13 + body) - tail, 2, 2, pta.GEL_MANE)  # Tuft on the tail tip
    pta.ph.ell(img, 14, 8 + body, 9, 3, pta.GEL, pta.GEL_SH)  # Body
    pta.ph.ell(img, 20, 7 + body, 5, 4, pta.GEL_MANE)  # Long cape of hair
    for x in range(16, 26, 2): la.put(img, x, min(15, 11 + body), pta.GEL_MANE)  # Ragged hair hanging down
    mm.fill_rect(img, 22, 9 + body, 3, 2, pta.GEL_CHEST)  # Red chest patch
    h = head + body  # Total head shift
    pta.ph.ell(img, 26, 5 + h, 3, 2.5, pta.GEL_MANE)  # Hairy head
    mm.fill_rect(img, 27, 4 + h, 3, 4, pta.GEL_FACE)  # Dark face
    mm.fill_rect(img, 29, 6 + h, 2, 2, pta.GEL_FACE)  # Short muzzle
    if legs is None: line(img, 27, 5 + h, 28, 5 + h, mm.OUTLINE)  # Closed eyes
    else: la.put(img, 28, 5 + h, mm.HEADLAMP)  # Pale eyelid
    if 3 + h >= 0: la.put(img, 25, 3 + h, pta.GEL_SH)  # Small ear
    return la.outline(img).transpose(Image.FLIP_LEFT_RIGHT)  # Dark edge, then face left


def yak(legs=0, head=0, body=0, tail=0):
    """The yak as before, facing right; head moves the low head down (+) or up (-)."""
    img = mm.new_image(32, 16)  # Empty picture, facing right
    if legs is None: folded(img, 6, 25, pta.YAK)  # Folded legs under the hair
    else:  # Standing
        for x, bottom in pta.YAK_LEGS[legs]:  # Each leg
            mm.fill_rect(img, x, 11, 2, bottom - 10, pta.YAK)  # Short sturdy leg
            mm.fill_rect(img, x, bottom, 2, 1, mm.MASK_SH)  # Grey hoof
    pta.ph.ell(img, 14, 7 + body, 10, 4.5, pta.YAK_LT, pta.YAK)  # Big body
    pta.ph.ell(img, 19, 4 + body, 4, 3, pta.YAK_LT)  # Shoulder hump
    for x in range(5, 24):  # Long hair skirt
        la.put(img, x, min(15, 11 + body + (x % 3 == 0)), pta.YAK)  # Ragged hair ends
        la.put(img, x, min(15, 10 + body), pta.YAK)  # Hair over the belly line
    for (x, y) in ((8, 4), (11, 3), (14, 4), (17, 3), (20, 2), (10, 7), (15, 7)): la.put(img, x, y + body, pta.YAK_HI)  # Shine on the hair
    for (x, y) in ((4, 5), (3, 6), (3, 7), (2, 8), (2, 9), (3, 10)): la.put(img, x, y + body - tail, pta.YAK_LT)  # Plume tail
    h = head + body  # Total head shift
    pta.ph.ell(img, 26, 8 + h, 3, 2.5, pta.YAK_LT)  # Head
    mm.fill_rect(img, 28, 9 + h, 2, 2, pta.YAK)  # Muzzle
    if legs is None: line(img, 26, 7 + h, 27, 7 + h, mm.OUTLINE)  # Closed eye
    else: la.put(img, 27, 7 + h, mm.HEADLAMP)  # Eye shine
    for (x, y) in ((25, 5), (24, 4), (24, 3), (25, 2)):  # Back horn
        if 0 <= y + h < 16: la.put(img, x, y + h, pta.HORN_SH)  # One horn pixel
    for (x, y) in ((28, 6), (29, 5), (29, 4), (28, 3)):  # Front horn
        if 0 <= y + h < 16: la.put(img, x, y + h, pta.HORN)  # One horn pixel
    return la.outline(img).transpose(Image.FLIP_LEFT_RIGHT)  # Dark edge, then face left


# Head shift for grazing, looking up and sleeping, and how far the body sinks in a nap, for each herd.
HERDS = [  # name, drawing, graze head, look-up head, nap head, nap body
    ("wildebeest", wildebeest, 2, -4, 1, 4),  # Its walk already holds the head low
    ("cattle", cattle, 5, -2, 4, 4),  # Head down to the grass
    ("horse", horse, 8, -2, 7, 4),  # Long neck down
    ("llama", llama, 1, -1, 1, 4),  # Any head above 0 bends the neck
    ("gelada", gelada, 6, -2, 5, 4),  # Plucks grass with its hands
    ("yak", yak, 4, -2, 3, 4),  # Head low already
]


def herd_poses(name, draw, graze, look, nap_head, nap_body):
    """All poses of one herd, as (pose, pictures) pairs."""
    return [  # The poses in order
        ("walk", [draw(legs=f) for f in range(3)]),  # Three walk frames, the same as before
        ("graze", [draw(legs=0, head=graze), draw(legs=0, head=graze + 1, tail=1)]),  # Eating; the head bobs and the tail flicks
        ("lookup", [draw(legs=0, head=look, tail=2)]),  # Head up, tail raised
        ("nap", [nap_frame(draw(legs=None, head=nap_head, body=nap_body), f) for f in range(2)]),  # Lying down asleep
    ]


def bat_fly():
    """The bat's three wing frames, the same as before, on the animal picture list."""
    return [hna.bat(f) for f in range(3)]  # The bat faces the viewer, so it needs no turn


def sheet_rows():
    """The rows for the preview sheet: the bat and every herd."""
    return [("bat", [("fly", bat_fly())])] + [(name, herd_poses(name, draw, *rest)) for name, draw, *rest in HERDS]  # Bat first, then the herds
