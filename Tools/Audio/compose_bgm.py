"""Render County Mystery's original instrumental loops (Python + NumPy only).

No recordings, third-party samples, or copyrighted melodies are used.
The note events and reverb wrap around the loop, preserving their tails.
Run with --output <Assets/Resources/Audio/Bgm> to regenerate the full score.
Use --tracks followed by resource names to render selected tracks.
"""

import argparse
import json
import math
import wave
from pathlib import Path

import numpy as np

RATE = 44100


def frequency(midi):
    return 440.0 * 2.0 ** ((midi - 69) / 12.0)


def instrument(midi, seconds, velocity, kind):
    t = np.arange(round(seconds * RATE), dtype=np.float32) / RATE
    f = frequency(midi)
    if kind == "pulse":
        return (np.sin(2 * np.pi * f * t + 8 * (1 - np.exp(-t / .035)))
                * np.exp(-t / .08) * (1 - np.exp(-t / .003)) * velocity).astype(np.float32)
    if kind in ("pluck", "wood", "harp"):
        decay = {"pluck": .8, "wood": .36, "harp": 1.75}[kind]
        tone = (np.sin(2 * np.pi * f * t) * np.exp(-t / decay)
                + .28 * np.sin(2 * np.pi * f * 2 * t) * np.exp(-t / (decay * .45))
                + .10 * np.sin(2 * np.pi * f * 4 * t) * np.exp(-t / (decay * .2)))
        return (tone * np.minimum(t / .004, 1) * np.clip((seconds - t) / .05, 0, 1) * velocity).astype(np.float32)
    if kind in ("strings", "flute", "cello"):
        vibrato = .0018 * np.sin(2 * np.pi * 4.4 * t) * np.minimum(t, 1)
        phase = 2 * np.pi * f * t + vibrato
        harmonics = (.18, .06) if kind == "flute" else (.42, .21)
        tone = np.sin(phase) + harmonics[0] * np.sin(2 * phase) + harmonics[1] * np.sin(3 * phase)
        envelope = np.minimum(t / (.22 if kind == "flute" else .12), 1) * np.clip((seconds - t) / .4, 0, 1)
        if kind == "cello": envelope *= .83 + .17 * np.sin(2 * np.pi * 3.1 * t)
        return (tone * envelope * np.exp(-t / 4) * velocity).astype(np.float32)
    if kind == "pad":
        tone = (np.sin(2 * np.pi * f * t)
                + .24 * np.sin(2 * np.pi * (2 * f + .11) * t)
                + .10 * np.sin(2 * np.pi * (3 * f - .08) * t))
        envelope = np.minimum(t / .8, 1) * np.minimum((seconds - t) / 1.2, 1)
        envelope = np.maximum(envelope, 0) ** 1.5
        return (tone * envelope * velocity).astype(np.float32)
    tone = np.zeros_like(t)
    # Decaying, slightly inharmonic partials give a soft struck-string timbre.
    for harmonic, strength in enumerate((1, .31, .14, .07, .04, .022, .012), 1):
        tuning = math.sqrt(1 + .00012 * harmonic * harmonic)
        decay = (2.8 if kind == "piano" else 3.7) / (1 + .24 * harmonic)
        tone += strength * np.sin(2 * np.pi * f * harmonic * tuning * t) * np.exp(-t / decay)
    envelope = (1 - np.exp(-t / .009)) * np.clip((seconds - t) / .24, 0, 1)
    if kind == "bell":
        tone += .055 * np.sin(2 * np.pi * f * 2.756 * t) * np.exp(-t / 1.2)
    return (tone * envelope * velocity).astype(np.float32)


def add_event(mix, at, midi, seconds, velocity, pan, kind="piano"):
    note = instrument(midi, seconds, velocity, kind)
    index = round(at * RATE) % len(mix)
    gains = (math.sqrt((1 - pan) * .5), math.sqrt((1 + pan) * .5))
    for channel, gain in enumerate(gains):
        first = min(len(note), len(mix) - index)
        mix[index:index + first, channel] += note[:first] * gain
        if first < len(note):
            mix[:len(note) - first, channel] += note[first:] * gain


SCORES = {
    "StationTide": {
        "tempo": 72,
        "title": "潮汐车站",
        "chords": [(50, 57, 62, 66), (47, 54, 61, 66), (43, 55, 62, 66), (45, 57, 62, 64),
                   (50, 57, 61, 66), (47, 54, 62, 66), (43, 55, 59, 66), (45, 57, 61, 64)],
        "melody": [[(1, 69, 2.5)], [(0, 66, 1.8), (2.5, 64, 1.4)],
                   [(0, 62, 2.4), (3, 66, 1.5)], [(1, 64, 2.8)],
                   [(0, 69, 1.6), (2.5, 71, 1.4)], [(0, 66, 2), (2.5, 62, 1.5)],
                   [(0, 64, 1.5), (2, 66, 1.5), (3, 69, 1.4)], [(0, 64, 2.2), (2.5, 62, 2)]],
    },
    "PaperMemories": {
        "tempo": 68,
        "title": "纸页里的回忆",
        "chords": [(40, 55, 59, 66), (48, 55, 59, 64), (43, 55, 59, 62), (50, 57, 62, 66),
                   (40, 55, 59, 64), (48, 55, 62, 64), (43, 55, 59, 66), (50, 57, 61, 64)],
        "melody": [[(0, 71, 2.5), (3, 67, 1.5)], [(1, 64, 2.8)],
                   [(0, 67, 2.5), (3, 69, 1.3)], [(0, 66, 3.2)],
                   [(1, 71, 1.5), (3, 74, 1.6)], [(0, 72, 2.5), (3, 71, 1.5)],
                   [(0, 69, 1.5), (2, 67, 2)], [(0, 66, 2.2), (2.5, 64, 2)]],
    },
    "QuietClues": {
        "tempo": 64,
        "title": "线索之间",
        "chords": [(45, 52, 59, 60), (41, 53, 57, 64), (38, 53, 57, 64), (40, 52, 59, 62),
                   (45, 52, 60, 64), (41, 53, 59, 64), (38, 53, 57, 60), (40, 52, 57, 59)],
        "melody": [[(1, 76, 3.5)], [], [(2, 71, 3)], [(1, 72, 3)],
                   [(0, 69, 3.5)], [(2, 65, 3)], [(1, 64, 3.5)], [(0, 71, 2), (3, 69, 2.5)]],
    },
}


def phrase(notes, sparse=False):
    result = []
    for bar in range(8):
        values = []
        for offset, note in zip((.5, 2.5), notes[bar * 2:bar * 2 + 2]):
            if note is not None:
                values.append((offset, note, 2.9 if sparse else 1.7))
        result.append(values)
    return result


def score(title, tempo, chords, notes, lead, pattern, **kwargs):
    return {"title": title, "tempo": tempo, "chords": chords * (8 // len(chords)),
            "melody": phrase(notes, kwargs.get("sparse", False)), "lead": lead,
            "pattern": pattern, **kwargs}


SCORES.update({
    "AfterSchool": score("放学后的风", 92,
        [(41, 57, 60, 67), (38, 53, 57, 64), (46, 53, 58, 62), (48, 55, 60, 64)],
        [69, 67, 65, 64, 65, 69, 67, None, 72, 69, 67, 65, 64, 62, 60, None],
        "pluck", (.25, 1, 1.75, 2.5, 3.25), backing="pluck", bass="pluck", pulse=.015, room=.55),
    "CatFootsteps": score("黑猫的脚步", 108,
        [(48, 55, 60, 64), (45, 57, 60, 67), (41, 53, 57, 65), (43, 55, 59, 62)],
        [76, 79, 84, 83, 81, 79, 76, None, 77, 81, 79, 74, 72, 76, 74, None],
        "wood", (0, .75, 1.5, 2.5, 3.25), backing="pluck", bass="wood", pad=.007, room=.38),
    "LanternShadows": score("路灯照不到的地方", 56,
        [(40, 52, 59, 66), (36, 55, 59, 62), (38, 54, 57, 64), (35, 54, 59, 62)],
        [None, 71, None, 66, 67, None, 64, None, None, 74, 71, None, 66, None, 64, None],
        "bell", (1.5, 3.5), backing="flute", pad=.025, sparse=True, lead_gain=.10, room=1.1, cutoff=4700),
    "NightRun": score("夜路奔逃", 128,
        [(38, 50, 57, 62), (34, 50, 53, 58), (43, 50, 55, 58), (45, 52, 57, 61)],
        [74, 77, 76, 74, 72, 69, 73, None, 74, 81, 79, 77, 76, 73, 74, None],
        "strings", (0, .5, 1, 1.5, 2, 2.5, 3, 3.5), backing="strings", bass="pluck",
        pulse=.12, lead_gain=.13, pad=.01, room=.35, cutoff=6500),
    "EmptyHome": score("空屋里的钟", 60,
        [(45, 57, 60, 64), (41, 53, 60, 64), (38, 53, 57, 62), (40, 52, 59, 64)],
        [76, None, 72, None, 71, 69, None, None, 77, None, 76, 72, 71, None, 69, None],
        "bell", (.5, 3), backing="wood", bass="piano", sparse=True, pad=.015, lead_gain=.115, room=.95),
    "ChalkAndSunlight": score("粉笔与阳光", 88,
        [(50, 57, 62, 66), (43, 55, 59, 62), (47, 54, 59, 66), (45, 57, 61, 64)],
        [66, 69, 74, 73, 71, 69, 66, None, 67, 71, 74, 76, 73, 71, 69, None],
        "wood", (.5, 1.5, 2.25, 3.5), backing="piano", bass="pluck", pad=.01, room=.5),
    "UnseenWhispers": score("看不见的低语", 52,
        [(39, 51, 58, 65), (35, 54, 58, 61), (42, 54, 61, 65), (46, 53, 58, 63)],
        [75, None, 70, None, 73, 72, None, None, 77, None, 75, None, 70, None, 68, None],
        "flute", (1, 3.25), backing="bell", sparse=True, pad=.026, lead_gain=.12, room=1.3, cutoff=4200),
    "RoofEdge": score("天台边缘", 104,
        [(42, 54, 61, 66), (38, 54, 57, 64), (47, 54, 59, 62), (49, 56, 61, 65)],
        [78, None, 77, 73, 74, None, 73, 72, 78, 81, 80, 78, 77, 73, 78, None],
        "cello", (0, .75, 1.5, 2, 2.75, 3.5), backing="strings", pulse=.07, pad=.017,
        lead_gain=.115, room=.65),
    "UnsentLetter": score("未寄出的信", 70,
        [(40, 56, 59, 63), (37, 52, 56, 64), (45, 57, 61, 64), (47, 54, 59, 63)],
        [68, 66, 64, None, 63, 64, 68, None, 71, 68, 66, 64, 63, 61, 64, None],
        "piano", (.5, 1.5, 2.5, 3.5), backing="harp", pad=.022, room=.85),
    "BehindTheWindow": score("窗后的真相", 54,
        [(36, 48, 55, 62), (32, 51, 55, 58), (29, 48, 53, 60), (31, 50, 55, 59)],
        [67, None, 62, None, 63, None, 60, None, 68, None, 67, 62, 59, None, 60, None],
        "cello", (0, 2.5), backing="flute", sparse=True, pad=.029, pulse=.025,
        lead_gain=.135, room=1.15, cutoff=4000),
    "TomorrowAgain": score("也许是完美的明天", 80,
        [(43, 55, 59, 62), (50, 57, 62, 66), (40, 55, 59, 64), (48, 55, 60, 64)],
        [67, 71, 74, 76, 74, 71, 69, None, 72, 76, 79, 78, 76, 74, 71, 67],
        "harp", (0, .75, 1.5, 2.5, 3.25), backing="piano", pad=.024, lead_gain=.22, room=.8),
    "GlassStation": score("玻璃站台", 62,
        [(42, 57, 61, 68), (38, 54, 57, 64), (45, 57, 61, 64), (40, 56, 59, 66)],
        [73, None, 68, 66, 64, None, 61, None, 76, 73, 68, None, 66, None, 68, None],
        "bell", (.5, 2.5), backing="harp", pad=.022, sparse=True, lead_gain=.125, room=1.25)
})


def render(name, score, output):
    beat = 60 / score["tempo"]
    bar = beat * 4
    seconds = 24 * bar
    mix = np.zeros((round(seconds * RATE), 2), dtype=np.float32)
    mystery = name == "QuietClues"
    modern = "lead" in score
    rng = np.random.default_rng(3981 + (sum(map(ord, name)) if modern else 0))
    for measure in range(24):
        chord = score["chords"][measure % 8]
        at = measure * bar
        variation = measure // 8
        for i, pitch in enumerate(chord):
            # Gentle harmonic bed; the bass is kept out of the pad register.
            add_event(mix, at, pitch + (12 if i == 0 else 0), bar + 1.4,
                      score.get("pad", .021 if mystery else .016), (i - 1.5) * .2, "pad")
        add_event(mix, at + .01, chord[0], 3.4, .14 if mystery else .18, -.35, score.get("bass", "piano"))
        offsets = score.get("pattern", (0, 2.5) if mystery else (.5, 1.5, 2.5, 3.5))
        for i, offset in enumerate(offsets):
            pitch = chord[1 + i % 3]
            add_event(mix, at + offset * beat + rng.uniform(-.014, .014), pitch,
                      min(3.3, beat * 1.3) if modern else 3.3,
                      (.065 if mystery else .105) * rng.uniform(.90, 1.06),
                      min(.6, .12 + i * (.06 if modern else .10)), score.get("backing", "piano"))
        for offset, pitch, length in score["melody"][measure % 8]:
            # A quieter middle passage leaves room for the story's sound cues.
            velocity = score.get("lead_gain", .105 if mystery else .195) * (.82 if variation == 1 else 1)
            add_event(mix, at + offset * beat + .025, pitch, length * beat + .8,
                      velocity, -.12, score.get("lead", "bell" if mystery else "piano"))
        if score.get("pulse", 0):
            for offset in (0, 1, 2, 3):
                add_event(mix, at + offset * beat, 33, .3, score["pulse"], 0, "pulse")
        if variation == 2 and not mystery and not modern and measure % 2 == 0:
            add_event(mix, at + 2.75 * beat, chord[2] + 12, 2.6, .045, .42, "bell")

    # Circular room reflections also retain their tails across the loop boundary.
    wet = np.zeros_like(mix)
    for delay, gain in ((.117, .11), (.193, .095), (.283, .08), (.419, .07),
                        (.641, .055), (.937, .04), (1.279, .028)):
        wet[:, 0] += np.roll(mix[:, 1], round(delay * RATE)) * gain
        wet[:, 1] += np.roll(mix[:, 0], round((delay + .019) * RATE)) * gain
    mix += wet * score.get("room", 1)
    # A soft low-pass prevents sharp upper partials from competing with SFX.
    frequencies = np.fft.rfftfreq(len(mix), 1 / RATE)
    lowpass = 1 / np.sqrt(1 + (frequencies / score.get("cutoff", 6200)) ** 8)
    for channel in range(2):
        spectrum = np.fft.rfft(mix[:, channel])
        mix[:, channel] = np.fft.irfft(spectrum * lowpass, n=len(mix)).astype(np.float32)
    mix -= mix.mean(axis=0)
    # Match overall level without compressing the note attacks.
    rms = float(np.sqrt(np.mean(mix ** 2)))
    gain = min(.11 / max(rms, 1e-8), .76 / max(float(np.max(np.abs(mix))), 1e-8))
    mix *= gain
    pcm = np.round(np.clip(mix, -1, 1) * 32767).astype("<i2")
    destination = output / (name + ".wav")
    with wave.open(str(destination), "wb") as writer:
        writer.setnchannels(2)
        writer.setsampwidth(2)
        writer.setframerate(RATE)
        writer.writeframes(pcm.tobytes())
    stats = {"file": destination.name, "title": score["title"], "seconds": len(mix) / RATE,
             "peak": float(np.max(np.abs(mix))), "rms": float(np.sqrt(np.mean(mix ** 2))),
             "loop_sample_jump": float(np.max(np.abs(mix[0] - mix[-1])))}
    if stats["loop_sample_jump"] > .02 or stats["peak"] >= .99:
        raise RuntimeError("Audio failed loop or clipping check: " + json.dumps(stats))
    print(json.dumps(stats, ensure_ascii=False), flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--tracks", nargs="+", choices=list(SCORES))
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    for name in args.tracks or SCORES:
        render(name, SCORES[name], args.output)
