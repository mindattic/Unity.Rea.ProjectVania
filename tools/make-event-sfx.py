"""Writes the event cues audio.json names that the original had no wave for (U.VAN-T93).

Every sound is synthesised here, so nothing is sampled from anywhere: 44.1 kHz 16-bit stereo PCM like the original's
waves, into Assets/Unity.Rea.ProjectVania/Resources/Audio. Rerun it after changing a voice; the output is deterministic.
"""
import math
import random
import struct
import sys
import wave
from pathlib import Path

RATE = 44100
OUT = Path(__file__).resolve().parent.parent / "Assets" / "Unity.Rea.ProjectVania" / "Resources" / "Audio"


def envelope(t, length, attack=0.005, release=None):
    release = release if release is not None else length * 0.6
    if t < attack:
        return t / attack
    left = length - t
    return max(0.0, min(1.0, left / release))


def square(phase):
    return 1.0 if math.sin(phase) >= 0 else -1.0


def tones(notes, voice=math.sin, gap=0.0, amp=0.5):
    """Notes in sequence: (frequency, seconds)."""
    out = []
    for freq, length in notes:
        n = int(length * RATE)
        for i in range(n):
            t = i / RATE
            out.append(amp * envelope(t, length) * (0.6 * voice(2 * math.pi * freq * t) + 0.4 * math.sin(2 * math.pi * freq * 2 * t)))
        out.extend([0.0] * int(gap * RATE))
    return out


def sweep(start, end, length, amp=0.5, voice=math.sin):
    out, phase = [], 0.0
    n = int(length * RATE)
    for i in range(n):
        t = i / RATE
        freq = start * (end / start) ** (t / length)
        phase += 2 * math.pi * freq / RATE
        out.append(amp * envelope(t, length, 0.01, length * 0.5) * voice(phase))
    return out


def noise(length, amp=0.5, smooth=0.2, rise=0.4, seed=1):
    rng = random.Random(seed)
    out, last = [], 0.0
    n = int(length * RATE)
    for i in range(n):
        t = i / RATE
        last += smooth * (rng.uniform(-1, 1) - last)
        shape = t / (length * rise) if t < length * rise else (length - t) / (length * (1 - rise))
        out.append(amp * shape * last)
    return out


def click(length=0.035, freq=2400, amp=0.4, seed=2):
    rng = random.Random(seed)
    n = int(length * RATE)
    return [amp * math.exp(-i / (RATE * length / 6)) * (0.7 * math.sin(2 * math.pi * freq * i / RATE) + 0.3 * rng.uniform(-1, 1)) for i in range(n)]


def mix(*parts):
    n = max(len(p) for p in parts)
    return [sum(p[i] for p in parts if i < len(p)) for i in range(n)]


VOICES = {
    "character_switch": lambda: tones([(660, 0.07), (990, 0.11)], voice=square, amp=0.35),
    "camera_mode": lambda: mix(click(0.03, 3200, 0.5, 3), [0.0] * int(0.06 * RATE) + click(0.04, 1800, 0.4, 4)),
    "reset_warp": lambda: mix(sweep(1200, 180, 0.45, 0.45), noise(0.45, 0.25, 0.08, 0.1, 5)),
    "editor_toggle": lambda: tones([(523, 0.09), (784, 0.09), (1046, 0.14)], amp=0.45),
    "quickbar_slide": lambda: noise(0.24, 0.6, 0.12, 0.5, 6),
    "menu_back": lambda: tones([(880, 0.06), (587, 0.1)], voice=square, amp=0.3),
    "console_key": lambda: click(0.03, 2600, 0.45, 7),
    "console_submit": lambda: mix(tones([(784, 0.16)], amp=0.35), tones([(1175, 0.16)], amp=0.25)),
}


def write(name, samples):
    peak = max(1e-9, max(abs(s) for s in samples))
    scale = 0.9 / peak
    frames = bytearray()
    for s in samples:
        v = int(max(-1.0, min(1.0, s * scale)) * 32767)
        frames += struct.pack("<hh", v, v)
    path = OUT / (name + ".wav")
    with wave.open(str(path), "wb") as w:
        w.setnchannels(2)
        w.setsampwidth(2)
        w.setframerate(RATE)
        w.writeframes(bytes(frames))
    print(f"{path.name}: {len(samples) / RATE:.2f} s")


if __name__ == "__main__":
    names = sys.argv[1:] or list(VOICES)
    for name in names:
        write(name, VOICES[name]())
