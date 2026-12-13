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

# Aquarium bed heard from inside the tank: muffled water, a soft filter hum and an
# air-stone bubble stream. Every layer is cyclic so the 20-second loop has no seam.
length = 20
n = rate * length
bed = [0.] * n


def lfo(i, cycles, phase=0.):
    return math.sin(math.tau * (cycles * i / n + phase))


# Muffled water: brown-ish noise through two passes of a one-pole low-pass.
# Filters run over the noise twice and keep the second lap, so the end meets the start.
noise = [rng.uniform(-1, 1) for _ in range(n)]
a = b = c = 0.
water = [0.] * n
for lap in range(2):
    for i in range(n):
        a += .035 * (noise[i] - a)      # ~135 Hz
        b += .035 * (a - b)
        c += .0025 * (b - c)            # remove sub-rumble below ~10 Hz
        if lap:
            water[i] = b - c
peak = max(map(abs, water))
for i in range(n):
    swell = .78 + .14 * lfo(i, 3) + .08 * lfo(i, 7, .3)
    bed[i] += water[i] / peak * .30 * swell

# Filter pump hum: 100 Hz with weak harmonics, slow beating. Integer cycles per loop.
for i in range(n):
    t = i / rate
    wobble = 1 + .25 * lfo(i, 5)
    bed[i] += .022 * wobble * (math.sin(math.tau * 100 * t) + .45 * math.sin(math.tau * 200 * t + .7)
                               + .18 * math.sin(math.tau * 300 * t + 1.9))


def bubble(start, hz, duration, level):
    # A bubble rings as a damped sine whose pitch rises as it leaves the stone.
    count = int(duration * rate)
    s = round(start * rate)
    phase = 0.
    for k in range(count):
        t = k / rate
        phase += math.tau * hz * (1 + 1.6 * t / duration) / rate
        env = min(1, t * 2000) * math.exp(-t / (duration * .28))
        bed[(s + k) % n] += level * env * math.sin(phase)


# Air stone: a dense stream of tiny bubbles whose rate breathes, plus a few larger glugs.
t = 0.
while t < length:
    density = 22 + 9 * math.sin(math.tau * 2 * t / length)
    t += rng.expovariate(density)
    if t >= length:
        break
    bubble(t, rng.uniform(900, 2300), rng.uniform(.012, .03), rng.uniform(.012, .035))
for _ in range(12):
    start = rng.uniform(0, length)
    for k in range(rng.randint(1, 3)):
        bubble(start + k * rng.uniform(.06, .12), rng.uniform(260, 520), rng.uniform(.05, .09), rng.uniform(.05, .09))

# Soft underwater muffling of the whole bed (bubbles included): gentle 2-pole low-pass at ~2.6 kHz.
x = y = 0.
smooth = [0.] * n
for lap in range(2):
    for i in range(n):
        x += .5 * (bed[i] - x)
        y += .5 * (x - y)
        if lap:
            smooth[i] = y
bed = smooth
level = max(map(abs, bed))
bed = [s / level * .82 for s in bed]
print("Shallows seam jump", round(abs(bed[0] - bed[-1]), 4), "rms", round(math.sqrt(sum(s*s for s in bed) / n), 3))
save("Shallows", bed)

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
