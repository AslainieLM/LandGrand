"""Draws wider and taller copies of the menu, map and camp backgrounds, so they fill long phones and tablets.

Run from the Unity project folder:  python Tools/Art/make_wide_backdrops.py
Run it after make_landform_map_art.py, make_selection_art.py or make_menu_camp.py changes a background.
Each copy is 672x360. Its middle 480x270 is the finished picture, unchanged; only the area around it is new.
"""
import os  # os joins paths
from PIL import Image  # Pillow draws and saves the pictures
import make_mainmenu_art as mm  # Palette and drawing helpers
import make_landform_map_art as lm  # The map
import make_selection_art as sel  # The four menu backgrounds
import make_menu_camp as camp  # The base camp

PAD_X, PAD_Y = 96, 45  # New pixels on each side, and above and below
W, H = 480 + 2 * PAD_X, 270 + 2 * PAD_Y  # Size of a wide picture


def wide(pixel):
    """A wide picture from a function that gives the colour at (x, y) of the normal screen, or None for see-through."""
    img = mm.new_image(W, H)  # Empty picture
    for y in range(H):  # Each row
        for x in range(W):  # Each pixel
            c = pixel(x - PAD_X, y - PAD_Y)  # Colour at this place
            if c is not None:  # Something is here
                img.putpixel((x, y), c + (255,))  # Paint it
    return img


def finish(img, folder, name):
    """Puts the finished 480x270 picture in the middle and saves the wide copy beside it."""
    img.paste(Image.open(os.path.join(folder, name + ".png")).convert("RGBA"), (PAD_X, PAD_Y))  # The middle stays exactly the same
    img.save(os.path.join(folder, name + "_wide.png"))  # Write the wide copy


def outside(first, step):
    """Columns left and right of the normal screen, in the same rhythm as a row that starts at first."""
    return [x for x in range(first - step * 12, 480 + PAD_X, step) if -PAD_X <= x < -4 or x >= 484]  # Only the new sides


def pine(img, x, base, rows):
    """A pine like the ones on the menu and the map."""
    for row in range(rows):  # Wider toward the bottom
        mm.fill_rect(img, x - row // 2 + PAD_X, base - rows + row + PAD_Y, 1 + (row // 2) * 2, 1, mm.LEAF)  # One row
    mm.fill_rect(img, x + PAD_X, base + PAD_Y, 1, 2, lm.HANDLE)  # Trunk


def round_tree(img, x):
    """A round tree along the foreground of a menu background."""
    base, r = sel.foot(x) + 8, 4  # Same place and size as the others
    for dy in range(-r, r + 1):  # Rows of the crown
        for dx in range(-r, r + 1):  # Columns of the crown
            px = x + dx + PAD_X  # Column in the wide picture
            if dx * dx + dy * dy <= r * r and 0 <= px < W:  # Inside the circle and the picture
                img.putpixel((px, base - r - 2 + dy + PAD_Y), (mm.LEAF if dx <= 0 else sel.TREE_SH) + (255,))  # Sunny left half
    mm.fill_rect(img, x + PAD_X, base - 2 + PAD_Y, 1, 2, lm.HANDLE)  # Trunk


def menus():
    """The four backgrounds behind the difficulty, level and lesson screens."""
    sel.NEAR_PEAKS += [(-70, 122, 1.2), (560, 118, 1.2)]  # A mountain on each new side
    sel.HILLS_NEAR += [(-85, 164, 24), (-40, 152, 24), (520, 160, 24), (565, 150, 28)]  # More hills
    sel.HILLS_FAR += [(-70, 142, 24), (-15, 146, 22), (500, 140, 24), (550, 146, 22)]  # More far hills
    for name, pixel, first, step in (("mountains", sel.mountains_pixel, 10, 21), ("hills", sel.hills_pixel, 14, 37),
                                     ("plains", sel.plains_pixel, 20, 47), ("plateaus", sel.plateaus_pixel, 10, 41)):  # Each landform and its tree rhythm
        img = wide(pixel)  # Land and sky
        for x in outside(first, step):  # Trees on the new sides
            if name == "mountains":  # Mountains have pines
                pine(img, x, sel.foot(x) + 8, 9)  # One pine
            else:  # The others have round trees
                round_tree(img, x)  # One tree
        finish(img, sel.OUT, "bg_" + name)  # Save it


def land_map():
    """The Landform Map and the grey copy of each region."""
    lm.NEAR_PEAKS += [(-50, 48, 1.1)]  # A mountain on the new left side
    base = wide(lambda x, y: lm.PIXEL[lm.region(x, y)](x, y))  # The whole land
    for x in outside(14, 23):  # Pines on the new left side
        if x < 0:  # Mountains are only on the left
            pine(base, x, 110 + round(3 * lm.math.sin(x / 13)), 7)  # One pine
    greys = [wide(lambda x, y: lm.grey(base.getpixel((x + PAD_X, y + PAD_Y))) if lm.region(x, y) == which else None) for which in range(4)]  # One region each
    finish(base, lm.OUT, "map")  # Save the map
    for name, img in zip(lm.NAMES, greys):  # Each region
        finish(img, os.path.join(lm.OUT, "Locked"), "locked_" + name)  # Save its grey copy


def sky_pixel(x, y):
    """Camp sky, the same bands as make_menu_camp.sky."""
    if y < 70:  # Top
        return lm.SKY if camp.dither(x, y, max(0.0, (y - 40) / 30)) else camp.SKY_TOP  # Deep blue to sky blue
    if y < 120:  # Middle
        return camp.SKY_LOW if camp.dither(x, y, (y - 70) / 50) else lm.SKY  # Sky blue to gold
    return camp.HORIZON if camp.dither(x, y, min(1.0, (y - 120) / 30)) else camp.SKY_LOW  # Gold near the horizon


def peak_pixel(x, y):
    """Camp mountains, the same shapes as make_menu_camp.peaks."""
    px, top, slope, depth = min(((300, 58, 0.62, 30), (160, 104, 0.7, 14), (430, 96, 0.68, 16)), key=lambda p: p[1] + p[2] * abs(x - p[0]) + lm.noise(x // 2, p[0]) % 3)  # The mountain at this column
    if not int(top + slope * abs(x - px) + lm.noise(x // 2, px) % 3) <= y < 200:  # Above the ridge or behind the ground
        return None  # See-through
    lit = x < px - (y - top) * 0.08  # Faces the sun
    if y < top + depth + (x * 7 % 5) - abs(x - px) * slope * 0.3:  # Snow cap
        return camp.PEAK_SNOW if lit else camp.PEAK_SNOW_SH  # Snow
    return camp.PEAK_LIT if lit else camp.PEAK  # Rock


def ground_pixel(x, y):
    """Camp grass, the same as make_menu_camp.camp, with the trail going on below the screen."""
    if y < 180:  # Above the clearing
        return None  # See-through
    if y >= 270 and abs(x - 236) <= 22:  # The trail, on tall screens
        return camp.DIRT_SH if abs(x - 236) > 20 else camp.DIRT  # Edge or middle
    if y < 184 and camp.dither(x, y, (184 - y) / 4):  # Soft edge by the forest
        return camp.GRASS_SH  # Shade
    if (x * 13 + y * 7) % 29 == 0 and y < 240:  # Tufts
        return camp.GRASS_SH  # Tuft
    return camp.GRASS_SH if camp.dither(x, y, max(0.0, min(1.0, (y - 236) / 30))) else camp.GRASS  # Grass


def base_camp():
    """The Main Menu and Profile background layers."""
    folder = os.path.join(camp.OUT, "Camp")  # Where the layers are
    finish(wide(sky_pixel), folder, "C0_sky")  # Sky
    finish(wide(peak_pixel), folder, "C2_peaks")  # Mountains
    trees = wide(lambda x, y: camp.FOREST if 172 + int(2 * camp.math.sin(x / 30)) <= y < 190 else None)  # Forest floor
    for x in outside(-4, 7):  # Pines on the new sides
        camp.pine(trees, x + PAD_X, 176 + int(2 * camp.math.sin(x / 30)) + PAD_Y, 16 + lm.noise(x, 5) % 12, camp.FOREST_LIT, camp.FOREST)  # One pine
    finish(trees, folder, "C3_forest")  # Forest
    finish(wide(ground_pixel), folder, "C4_camp")  # Clearing


if __name__ == "__main__":
    menus()  # Menu backgrounds
    land_map()  # Landform Map
    base_camp()  # Base camp
    print("Wide backgrounds written")  # Done
