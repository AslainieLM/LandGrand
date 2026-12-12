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


def main():
    """Writes, measures and previews the calls."""
    PREVIEW.parent.mkdir(parents=True, exist_ok=True)  # Makes the preview folder
    paths = [hn.make_effect("sfx_deer.wav", deer(), -25.0), hn.make_effect("sfx_wild_pig.wav", wild_pig(), -23.0), hn.make_effect("sfx_kite.wav", kite(), -27.0)]  # Writes the files
    pn.PREVIEW = PREVIEW  # Points the shared review sheet here
    with TemporaryDirectory(prefix="landgrand-animals-") as folder: pn.preview(paths, Path(folder))  # Draws the graph
    for path in paths: print(f"{path.name}: mean, peak {hn.measure(path)[:2]}")  # Prints the loudness


if __name__ == "__main__":  # Only when run directly
    main()  # Makes the sounds
