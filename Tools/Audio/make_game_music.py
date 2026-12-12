"""Makes the 14 energetic music loops for LandGrand from free CC0 tracks (D-081).

Run from the Unity project folder:  python Tools/Audio/make_game_music.py
To remake only some files, add their names:  python Tools/Audio/make_game_music.py bgm_mainmenu
Needs ffmpeg on the PATH. No other packages are needed.

The track list, artists, licences and links are in Tools/Audio/music_credits.json.
A missing track is downloaded again into .scratch/music-audition/tracks (ignored by git).

Finished songs lose the silence at both ends, and their last ringing notes are folded onto the start, so the
repeat sounds natural. Tracks that are already made as loops keep their exact length.
"""
import array  # array holds the sound samples
import json  # json reads the track list
import math  # math turns loudness in dB into sample levels
import os  # os joins paths and makes folders
import re  # re finds the loudness in ffmpeg's report
import subprocess  # subprocess runs ffmpeg
import sys  # sys stops the script with a message
import urllib.request  # urllib downloads a missing track

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))  # The Unity project folder
CREDITS = os.path.join(ROOT, "Tools", "Audio", "music_credits.json")  # The track list
SOURCES = os.path.join(ROOT, ".scratch", "music-audition", "tracks")  # The downloaded tracks
OUT = os.path.join(ROOT, "Assets", "Audio")  # The finished music files
RATE = 44100  # Samples per second
RAW = ["-f", "f32le", "-ar", str(RATE), "-ac", "2"]  # Plain stereo samples, for passing sound to and from ffmpeg
SILENCE = 10 ** (-50 / 20)  # Anything below -50 dB counts as silence
TAIL_DROP = 20  # The ending starts when the song stays this many dB below its usual level
MAX_TAIL = 5.0  # Longest ending folded onto the start, in seconds
LIMIT = 10 ** (-1.5 / 20)  # Loudest allowed peak (-1.5 dB)


def ffmpeg(args, data=None):
    """Runs ffmpeg and gives back its output and its report."""
    done = subprocess.run(["ffmpeg", "-hide_banner", "-nostats", "-y"] + args, input=data, capture_output=True)  # Run it
    report = done.stderr.decode("utf-8", "replace")  # The text report
    if done.returncode != 0:  # ffmpeg failed
        sys.exit(report)  # Stop and show why
    return done.stdout, report  # Sound and report


def loudness(report):
    """Reads the overall loudness (LUFS) from an ebur128 report."""
    return float(re.findall(r"I:\s+(-?[\d.]+) LUFS", report)[-1])  # The last value is the whole track


def levels(samples, step):
    """Gives the loudness in dB of each half second, using every 8th frame to save time."""
    result = []  # One value per half second
    for i in range(0, len(samples) - step + 1, step):  # Each half second
        part = samples[i:i + step:16]  # Every 8th frame of the left side
        result.append(10 * math.log10(sum(v * v for v in part) / len(part) + 1e-10))  # Average power in dB
    return result  # All values


def make_loop(samples):
    """Trims a finished song and folds its ending onto its start."""
    first = next(i for i, v in enumerate(samples) if abs(v) > SILENCE) // 2 * 2  # First audible frame
    last = next(i for i in range(len(samples) - 1, -1, -1) if abs(samples[i]) > SILENCE) // 2 * 2 + 2  # Just after the last audible frame
    samples = samples[max(0, first - 882):last]  # Keep 10 ms before the first note
    step = RATE  # Half a second of stereo samples
    level = levels(samples, step)  # Loudness over time
    quiet = sorted(level)[len(level) // 2] - TAIL_DROP  # Below this the song is ending
    end = len(level)  # Count back from the last half second
    while end > 0 and level[end - 1] < quiet:  # Still inside the quiet ending
        end -= 1  # One step earlier
    cut = len(samples) if end == len(level) else end * step  # The song repeats from here; a song with no quiet ending keeps its full length and its beat
    tail = samples[cut:cut + int(MAX_TAIL * RATE) * 2]  # The ringing notes after it
    loop = samples[:cut]  # The repeating part
    frames = len(tail) // 2  # Length of the ending
    for i in range(frames):  # Each frame of the ending
        fade = 1 - i / frames  # Fades smoothly to nothing
        loop[2 * i] += tail[2 * i] * fade  # Left side
        loop[2 * i + 1] += tail[2 * i + 1] * fade  # Right side
    return loop  # Ready to repeat


def cut_loop(samples, seconds):
    """Cuts a loop at an exact length and folds the notes that ring after the cut onto the start."""
    cut = round(seconds * RATE) * 2  # Samples to keep
    loop = samples[:cut]  # The repeating part
    for i, value in enumerate(samples[cut:]):  # The ringing notes
        loop[i] += value  # They sound over the start of the repeat
    return loop  # Ready to repeat


def smooth_join(loop):
    """Removes a click where the end meets the start, by easing the first 10 ms from the last sample."""
    frames = RATE // 100  # 10 ms
    for side in (0, 1):  # Left, then right
        gap = loop[side - 2] - loop[side]  # The jump from the last sample to the first
        for i in range(frames):  # Each frame of the easing
            loop[2 * i + side] += gap * (1 - i / frames) ** 2  # Starts level with the end, then fades away


def main():
    """Makes every loop in the track list."""
    with open(CREDITS, encoding="utf-8") as file:  # Open the track list
        tracks = json.load(file)  # Read it
    tracks = [t for t in tracks if len(sys.argv) < 2 or t["game_file"] in sys.argv[1:]]  # Only the named files, or all of them
    os.makedirs(SOURCES, exist_ok=True)  # Make sure the download folder is there
    for track in tracks:  # Each track
        source = os.path.join(SOURCES, track["file"])  # The downloaded file
        if not os.path.exists(source):  # Not downloaded yet
            request = urllib.request.Request(track["source"], headers={"User-Agent": "Mozilla/5.0"})  # Ask like a browser
            with urllib.request.urlopen(request, timeout=180) as reply, open(source, "wb") as file:  # Open both ends
                file.write(reply.read())  # Save the track
        samples = array.array("f", ffmpeg(["-i", source, "-vn"] + RAW + ["-"])[0])  # Read the sound
        loop = samples if track["already_loops"] else make_loop(samples)  # Keep the length of ready-made loops
        if "loop_seconds" in track:  # A ready-made loop with silence at its end
            loop = cut_loop(samples, track["loop_seconds"])  # Cut it on the beat
        smooth_join(loop)  # No click on the repeat
        data = loop.tobytes()  # Plain samples for ffmpeg
        now = loudness(ffmpeg(RAW + ["-i", "-", "-af", "ebur128", "-f", "null", "-"], data)[1])  # Loudness before
        gain = track["target_lufs"] - now  # Change needed
        out = os.path.join(OUT, track["game_file"] + ".ogg")  # The finished file
        effects = f"volume={gain:.2f}dB,alimiter=limit={LIMIT:.4f}:level=disabled:latency=1"  # Set the loudness and stop clipping
        ffmpeg(RAW + ["-i", "-", "-af", effects, "-ar", str(RATE), "-map_metadata", "-1", "-c:a", "libvorbis", "-q:a", "5", out], data)  # Save it
        after = loudness(ffmpeg(["-i", out, "-af", "ebur128", "-f", "null", "-"])[1])  # Loudness after
        print(f"{track['game_file']}: {len(samples) / 2 / RATE:.1f} s to {len(loop) / 2 / RATE:.1f} s, gain {gain:+.1f} dB, {after:.1f} LUFS, {os.path.getsize(out) / 1e6:.2f} MB")  # Report


if __name__ == "__main__":  # Only when run as a script
    main()  # Make the music
