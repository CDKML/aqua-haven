"""Run with Python 3.9+ from any directory. No dependencies."""
from pathlib import Path
from array import array
import sys
import wave


def read(name, part, expected):
    path = Path(__file__).parents[2] / "AquaHaven/Assets/AquaHaven/Content/Audio" / ("Rock" + name + part + ".wav")
    with wave.open(str(path), "rb") as f:
        if f.getparams()[:4] != (2, 2, 48000, expected):
            raise ValueError(f"{path}: unexpected PCM format or frame count")
        samples = array("h", f.readframes(expected))
    if sys.byteorder != "little":
        samples.byteswap()
    if len(samples) != 2 * expected or not 0 < max(map(abs, samples)) < 32767:
        raise ValueError(f"{path}: incomplete, silent or clipped")
    if samples[::2] == samples[1::2]:
        raise ValueError(f"{path}: identical channels")
    return samples


def check(left, right):
    # Compare each join against the typical local sample-to-sample movement.
    for ch in range(2):
        a = left[-4800 + ch::2]
        b = right[ch:4800:2]
        delta = abs(a[-1] - b[0])
        steps = sorted(abs(x - y) for s in (a, b) for x, y in zip(s, s[1:]))
        if delta > steps[int(len(steps) * .99)]:
            raise ValueError(f"Unusual boundary step {delta} on channel {ch}")


for enemy, length in (("Chomper", 1152000), ("Eelshade", 1152000), ("Reefcrab", 1097143)):
    warning = read(enemy, "Warning", 144000)
    loop = read(enemy, "Loop", length)
    retreat = read(enemy, "Retreat", 1296960 - length)
    check(warning, loop)
    check(loop, loop)
    check(loop, retreat)
    print(f"{enemy}: {length} loop frames, all three stereo joins passed")
