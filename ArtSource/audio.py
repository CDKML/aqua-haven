"""Regenerate the original mono Cove sounds with Python 3, standard library only."""
import math
import random
import wave
import struct
from pathlib import Path

folder = Path(__file__).resolve().parents[1] / "AquaHaven/Assets/AquaHaven/Content/Audio"
rate = 24000
rng = random.Random(37)


def save(name, samples):
    with wave.open(str(folder / (name + ".wav")), "wb") as stream:
        stream.setparams((1, 2, rate, 0, "NONE", ""))
        stream.writeframes(struct.pack("<%dh" % len(samples), *[
            round(max(-1, min(1, x)) * 30000) for x in samples]))


def tone(buffer, start, hz, duration, level, sweep=0):
    for i in range(int(duration * rate)):
        t = i / rate
        phase = math.tau * (hz * t + sweep * t*t / (2 * duration))
        env = min(1, t * 240) * math.exp(-5*t/duration) * min(1, (duration-t)*180)
        buffer[(round(start*rate)+i) % len(buffer)] += level * env * (
            math.sin(phase) + .13 * math.sin(phase*2.01))


for name, notes, length, sweep in [
    ("Pellet", [420, 670], .14, 340),
    ("Nibble", [730, 480], .10, -220),
    ("Pearl", [987.77, 1318.51], .36, 0),
    ("Growth", [523.25, 659.25, 784, 1174.66], .58, 0),
    ("Lumi", [784, 987.77, 1174.66], .65, 0)]:
    delay = min(length*.39, .115)
    sound = [0.] * math.ceil(rate*(length+delay*len(notes)))
    for i, note in enumerate(notes):
        tone(sound, i * delay, note, length, .52, sweep)
    save(name, sound)

# Cyclic filtered water noise with scattered distant bubbles.
bed = [0.] * (rate*14)
low = deep = 0
for i in range(len(bed)):
    low += .076 * (rng.uniform(-1, 1)-low)
    deep += .017 * (low-deep)
    bed[i] = (low-deep) * (.36+.08*math.sin(math.tau*i/len(bed)*3)) * min(1,i/900,(len(bed)-1-i)/900)
for _ in range(18):
    start = rng.uniform(0,14)
    for n in range(rng.randint(1,3)):
        tone(bed,start+n*.125,rng.uniform(320,820),.19,.065,230)
save("Shallows",bed)

# Small listening sample, kept outside the player build.
preview = [sample*.32 for sample in bed[:rate*8]]
for name, start, gain in [("Pellet", .6, .55), ("Nibble", 1.2, .5),
                          ("Pearl", 2, .48), ("Growth", 3.2, .62),
                          ("Lumi", 5, .32), ("Pearl", 6.7, .48)]:
    with wave.open(str(folder / (name+".wav")), "rb") as source:
        samples = struct.unpack("<%dh" % source.getnframes(), source.readframes(source.getnframes()))
    for i, sample in enumerate(samples):
        preview[round(start*rate)+i] += sample / 30000 * .76 * gain
for i in range(rate):
    preview[-1-i] *= i/rate
folder = Path(__file__).resolve().parents[1] / "Documentation"
print("Preview peak", round(max(map(abs,preview)),3))
save("CovePreview",preview)
