"""Makes the three animal calls for the harder levels (D-082): the deer, the wild pig and the kite.

Run from the Unity project folder:  python Tools/Audio/make_animals_audio.py   (needs ffmpeg and Pillow)
It writes sfx_deer.wav, sfx_wild_pig.wav and sfx_kite.wav to Assets/Audio/ and a review graph to .scratch/animals/audio-preview.png.
The sounds use fixed random seeds, so each run makes the same files.
"""
import math  # Gives the sound envelopes and waves
from pathlib import Path  # Finds the asset and preview folders
from tempfile import TemporaryDirectory  # Holds temporary files
import make_mountains_audio as ma  # Shares the project paths and sample rate
import make_hills_normal_audio as hn  # Shares soft noise, the effect writer and measuring
import make_plains_normal_audio as pn  # Shares the unit scaler and the review sheet

RATE = ma.RATE  # Keeps the usual sample rate
PREVIEW = Path(ma.AUDIO).parents[1] / ".scratch" / "animals" / "audio-preview.png"  # Holds the review graph


def voice(seconds, calls, bands, breath_level, seed):
    """Makes short calls. Each call has a start, a length, two pitches and a loudness; the bands shape the mouth."""
    count = int(seconds * RATE)  # Samples in the sound
    breath = pn.unit(list(hn.soft_noise(seconds, seed, 300, 3000)))  # Soft breath noise
    out = [0.0] * count  # Holds the sound
    for start, length, low, high, loud in calls:  # Each call in turn
        phase = 0.0  # Wave turn, added up so the pitch stays smooth
        for j in range(int(length * RATE)):  # Each sample of this call
            i = int(start * RATE) + j  # Its place in the sound
            if i >= count: break  # Stops at the end
            u = j / (length * RATE)  # How far through the call, 0 to 1
            f0 = low + (high - low) * u  # Pitch slides from the first to the second
            phase += math.tau * f0 / RATE  # Turns the wave
            tone = sum(math.sin(h * phase) * (0.2 / h + sum(math.exp(-((h * f0 - hz) / width) ** 2) for hz, width in bands)) for h in range(1, 15))  # Overtones shaped by the mouth
            out[i] += (tone + breath[i] * breath_level) * math.sin(math.pi * u) ** 0.8 * loud  # Soft rise and fall
    return out  # The finished sound


def deer():
    """A short, soft bleat that falls a little."""
    return voice(0.45, ((0.02, 0.38, 520, 400, 1.0),), ((900, 300), (1900, 400)), 0.25, 8201)  # One call


def wild_pig():
    """Three quick, low grunts."""
    return voice(0.6, ((0.01, 0.13, 120, 95, 0.8), (0.18, 0.13, 130, 95, 0.9), (0.35, 0.22, 150, 85, 1.0)), ((450, 200), (1100, 300)), 1.1, 8203)  # Breathy grunts


def kite():
    """A thin, falling whistle with a quick shake."""
    count = int(0.75 * RATE)  # Samples in the sound
    phase, out = 0.0, []  # Wave turn and the sound
    for i in range(count):  # Each sample
        u = i / count  # How far through the call
        pitch = 2700 - 900 * u + 70 * math.sin(math.tau * 14 * i / RATE)  # Falls and shakes
        phase += math.tau * pitch / RATE  # Turns the wave
        out.append((math.sin(phase) + 0.25 * math.sin(2 * phase)) * math.sin(math.pi * min(1.0, u * 4) / 2) * (1 - u) ** 0.7)  # Quick start, slow end
    return out  # The finished sound


def shifted(samples, factor):
    """Plays a call faster (factor above 1, higher pitch) or slower (below 1, lower pitch), as a species shift (D-087)."""
    count = int(len(samples) / factor)  # Length after the shift
    out = []  # Holds the shifted sound
    for i in range(count):  # Each new sample
        x = i * factor  # Where it falls in the old sound
        j = int(x)  # The sample before
        k = min(j + 1, len(samples) - 1)  # The sample after
        out.append(samples[j] + (samples[k] - samples[j]) * (x - j))  # Straight line between the two
    return out  # The shifted call


def monkey():
    """Monkey body type: two short, harsh alarm barks (D-087)."""
    return voice(0.5, ((0.01, 0.12, 480, 380, 1.0), (0.2, 0.15, 520, 360, 0.9)), ((1200, 400), (2600, 500)), 0.9, 8205)  # Barks


def lizard():
    """Lizard body type: a long breathy hiss (D-087)."""
    count = int(0.7 * RATE)  # Samples in the sound
    noise = pn.unit(list(hn.soft_noise(0.7, 8207, 2500, 7000)))  # Bright air noise
    return [noise[i] * math.sin(math.pi * min(1.0, i / count * 3) / 2) * (1 - i / count) ** 0.5 for i in range(count)]  # Quick start, slow fade


def goose():
    """Goose body type: a soft, two-part honk, as the nene's name says (D-087)."""
    return voice(0.6, ((0.01, 0.2, 330, 360, 0.9), (0.28, 0.26, 360, 300, 1.0)), ((800, 300), (1600, 400)), 0.3, 8209)  # Nay-nay


def croak():
    """Crow and hornbill body type: a deep, rough croak (D-087)."""
    return voice(0.45, ((0.02, 0.3, 260, 200, 1.0),), ((700, 250), (1500, 400), (2400, 500)), 1.3, 8211)  # One croak


# Each new species: its call file, the body type call and the pitch shift (D-087, batch 1: Mountains).
MOUNTAINS = [
    ("sfx_ibex.wav", deer, 0.8, -25.0),  # Deeper bleat than the deer
    ("sfx_macaque.wav", monkey, 1.0, -24.0),  # Monkey bark
    ("sfx_blue_monkey.wav", monkey, 0.8, -24.0),  # Deeper bark
    ("sfx_monitor.wav", lizard, 1.0, -27.0),  # Hiss
    ("sfx_nene.wav", goose, 1.0, -25.0),  # Honk
    ("sfx_luzon_hornbill.wav", croak, 1.2, -25.0),  # Higher croak
    ("sfx_mindanao_hornbill.wav", croak, 1.05, -25.0),  # Croak
    ("sfx_chough.wav", croak, 1.8, -26.0),  # High chirping croak
    ("sfx_raven.wav", croak, 0.85, -25.0),  # Deep croak
    ("sfx_hawk.wav", kite, 0.85, -27.0),  # Lower whistle than the kite
    ("sfx_ph_eagle.wav", kite, 1.15, -27.0),  # Higher, piercing whistle
]


def crab():
    """Crab body type: a quick run of dry claw clicks (D-087, batch 2)."""
    count = int(0.5 * RATE)  # Samples in the sound
    noise = pn.unit(list(hn.soft_noise(0.5, 8213, 1800, 6000)))  # Dry, bright noise
    out = [0.0] * count  # Holds the sound
    for n, start in enumerate((0.0, 0.07, 0.13, 0.24, 0.3)):  # Five clicks in two quick groups
        for j in range(int(0.025 * RATE)):  # Each click is very short
            i = int(start * RATE) + j  # Its place in the sound
            if i < count: out[i] += noise[i] * (1 - j / (0.025 * RATE)) ** 2 * (1.0 - 0.1 * n)  # Sharp start, fast end
    return out  # The finished sound


def cluck():
    """Chicken body type: three short, rising clucks (D-087, batch 2)."""
    return voice(0.55, ((0.01, 0.09, 380, 520, 0.8), (0.15, 0.09, 400, 540, 0.9), (0.3, 0.2, 420, 700, 1.0)), ((1000, 300), (2200, 500)), 0.5, 8215)  # Buk, buk, bukaw


def mew():
    """Small walker body type (civet and cat): one mew that rises and falls (D-087, batch 2)."""
    return voice(0.55, ((0.02, 0.48, 520, 700, 1.0),), ((1100, 350), (2600, 500)), 0.35, 8217)  # Mee-ow; the species shift gives the civet a lower growl


def gull():
    """Gull body type: a short laughing series of high calls (D-087, batch 2)."""
    return voice(0.7, ((0.0, 0.12, 900, 1100, 0.8), (0.17, 0.1, 1000, 1150, 0.9), (0.32, 0.1, 1000, 1150, 0.9), (0.47, 0.18, 1050, 850, 1.0)), ((1800, 500), (3200, 600)), 0.4, 8219)  # Ha-ha-ha-haaw


# Batch 2: the Hills species (D-087, approved 2026-12-15). The water buffalo keeps the old herd hooves, so it has no new call.
HILLS = [
    ("sfx_ghost_crab.wav", crab, 1.0, -27.0),  # Claw clicks
    ("sfx_water_monitor.wav", lizard, 0.85, -27.0),  # Lower hiss than the forest monitor
    ("sfx_chicken.wav", cluck, 1.0, -25.0),  # Clucks
    ("sfx_civet.wav", mew, 0.7, -25.0),  # Low, rough mew
    ("sfx_serpent_eagle.wav", kite, 0.95, -27.0),  # Loud whistle, a little lower than the kite
    ("sfx_goat.wav", deer, 1.2, -25.0),  # Higher bleat than the deer
    ("sfx_sheep.wav", deer, 0.9, -25.0),  # Lower bleat
    ("sfx_herring_gull.wav", gull, 1.0, -26.0),  # Laughing call
    ("sfx_cat.wav", mew, 1.0, -25.0),  # Mew
    ("sfx_yl_gull.wav", gull, 0.9, -26.0),  # Deeper laughing call
    ("sfx_cormorant.wav", croak, 0.7, -25.0),  # Deep grunting croak
]
BATCHES = {"mountains": MOUNTAINS, "hills": HILLS}  # Each batch by its name


def batch(rows, install, name="mountains"):
    """Writes one batch of species calls: to .scratch/animals/audio-<batch>/ for review, or to Assets/Audio/ when installed."""
    if not install:  # Review copies only
        folder = PREVIEW.parent / f"audio-{name}"  # Next to the art preview
        folder.mkdir(parents=True, exist_ok=True)  # Makes it
        ma.AUDIO = str(folder); hn.AUDIO = folder  # The shared writers save here for now
    paths = [hn.make_effect(name, shifted(call(), factor), level) for name, call, factor, level in rows]  # Writes each call
    for path in paths: print(f"{path.name}: length, mean {hn.measure(path)}")  # Prints length and loudness


def main():
    """Writes, measures and previews the calls."""
    import sys  # Reads the options
    if "--batch" in sys.argv:  # Rollout species (D-087)
        name = sys.argv[sys.argv.index("--batch") + 1] if len(sys.argv) > sys.argv.index("--batch") + 1 and not sys.argv[sys.argv.index("--batch") + 1].startswith("--") else "mountains"  # The batch name; mountains when none is given, as before
        batch(BATCHES[name], "--install" in sys.argv, name); return  # Writes that batch
    PREVIEW.parent.mkdir(parents=True, exist_ok=True)  # Makes the preview folder
    paths = [hn.make_effect("sfx_deer.wav", deer(), -25.0), hn.make_effect("sfx_wild_pig.wav", wild_pig(), -23.0), hn.make_effect("sfx_kite.wav", kite(), -27.0)]  # Writes the files
    pn.PREVIEW = PREVIEW  # Points the shared review sheet here
    with TemporaryDirectory(prefix="landgrand-animals-") as folder: pn.preview(paths, Path(folder))  # Draws the graph
    for path in paths: print(f"{path.name}: mean, peak {hn.measure(path)[:2]}")  # Prints the loudness


if __name__ == "__main__":  # Only when run directly
    main()  # Makes the sounds
