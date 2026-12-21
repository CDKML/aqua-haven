// Offline #97 audition. Node 20+, no dependencies. No edits to Unity assets.
import { readFileSync, writeFileSync, mkdirSync } from 'node:fs';
import { strict as assert } from 'node:assert';

const rate = 24000, period = 32 * rate;
const samples = seconds => Math.round(seconds * rate);
const audio = new URL('../AquaHaven/Assets/AquaHaven/Content/Audio/', import.meta.url);
const preview = new URL('../Documentation/ChomperMusic/', import.meta.url);
const scratch = new URL('../Local/ChomperMusic/', import.meta.url);
const db = a => (20 * Math.log10(a)).toFixed(2);
const smooth = x => x * x * (3 - 2 * x);

// The checked-in source clips are 16-bit PCM with a canonical 44-byte header.
function read(name, channels) {
    const b = readFileSync(new URL(name + '.wav', audio));
    assert.equal(b.toString('ascii', 36, 40), 'data', name);
    assert.deepEqual([b.readUInt32LE(16), b.readUInt16LE(20), b.readUInt16LE(22),
        b.readUInt32LE(24), b.readUInt16LE(34), b.readUInt32LE(40)],
        [16, 1, channels, rate, 16, b.length - 44], name);
    const out = new Float64Array((b.length - 44) / (channels * 2));
    for (let i = 0; i < out.length; i++) {
        for (let c = 0; c < channels; c++)
            out[i] += b.readInt16LE(44 + 2 * (i * channels + c)) / (32768 * channels);
    }
    return out;
}

function write(folder, name, signal) {
    const b = Buffer.alloc(44 + 2 * signal.length);
    b.write('RIFF'); b.writeUInt32LE(b.length - 8, 4);
    b.write('WAVEfmt ', 8); b.writeUInt32LE(16, 16);
    b.writeUInt16LE(1, 20); b.writeUInt16LE(1, 22);
    b.writeUInt32LE(rate, 24); b.writeUInt32LE(rate * 2, 28);
    b.writeUInt16LE(2, 32); b.writeUInt16LE(16, 34);
    b.write('data', 36); b.writeUInt32LE(b.length - 44, 40);
    let peak = 0;
    for (let i = 0; i < signal.length; i++) {
        peak = Math.max(peak, Math.abs(signal[i]));
        if (!(peak < 1)) throw Error(name + ' invalid sample at ' + i);
        b.writeInt16LE(Math.round(32767 * signal[i]), 44 + 2 * i);
    }
    mkdirSync(folder, { recursive: true });
    writeFileSync(new URL(name + '.wav', folder), b);
    console.log(name, 'peak dBFS', db(peak));
}

const calm = read('Afterglow', 2), old = read('Undertow', 2);
assert.equal(calm.length, period);
assert.equal(old.length, period);
const chase = new Float64Array(period);
const rise = new Float64Array(samples(3));

// Two related timbres. A damped pluck carries the pulse on small speakers.
// A slow detuned pair swells underneath it. Wrap tails only on the music loop.
function voice(track, start, key, gain, decay, pad = false) {
    const hz = 440 * 2 ** ((key - 69) / 12);
    const offset = samples(start);
    const count = Math.min(samples(5 * decay), track === chase ? period : track.length - offset);
    for (let i = 0; i < count; i++) {
        const t = i / rate, phase = 2 * Math.PI * hz * t;
        const attack = smooth(Math.min(1, t / (pad ? .46 : .009)));
        const tail = smooth(Math.min(1, (count - 1 - i) / samples(.055)));
        const tone = pad
            ? .55 * Math.sin(phase) + .43 * Math.sin(phase * 1.006) + .17 * Math.sin(phase * 2)
            : Math.sin(phase) + .44 * Math.sin(phase * 2.003) +
              .24 * Math.sin(phase * 3.01) * Math.exp(-t * 10);
        track[(offset + i) % track.length] += gain * attack * tail * Math.exp(-t / decay) * tone;
    }
}

// Afterglow's A, F#m, D, Esus and E changes. Low answers invert its high falling figure.
const bars = [
    [45, 52, 59, 61], [45, 52, 61, 59], [42, 49, 57, 64], [42, 49, 64, 61],
    [38, 45, 54, 61], [38, 45, 61, 57], [40, 47, 57, 66], [40, 47, 56, 59],
];
for (const [bar, [root, fifth, answer, color]] of bars.entries()) {
    const t = bar * 4;
    voice(chase, t, root + 12, .091, 1.9, true);
    voice(chase, t + .18, color, .054, 1.65, true);
    for (const [beat, key, gain] of [
        [0, root + 12, .145], [.38, fifth + 12, .071], [.75, answer, .114],
        [1.50, fifth + 12, .112], [1.76, root + 12, .058], [2, root + 12, .137],
        [2.75, color, .124], [3.25, answer, .085], [3.63, fifth + 12, .072],
    ]) voice(chase, t + beat, key, gain, .145);
    voice(chase, t + .75, answer + 12, .055, .27);
    voice(chase, t + 2.75, color + 12, .048, .32);
}

// A separate Music one-shot starts on the warning frame regardless of loop phase.
for (const [t, key, gain] of [
    [0, 57, .146], [.44, 59, .119], [.83, 64, .127], [1.20, 66, .131],
    [1.55, 69, .105], [1.88, 71, .105], [2.19, 76, .092], [2.48, 71, .083], [2.74, 69, .06],
]) {
    voice(rise, t, key, gain, .18);
    voice(rise, t + .14, key - 12, gain * .26, .15);
}
voice(rise, 0, 52, .086, 1.65, true);
// About 3 dB more presence for the rhythmic layer. Leave the warning and SFX untouched.
for (let i = 0; i < period; i++) chase[i] *= 1.45;
write(scratch, 'Pursuit-loop', chase);
write(scratch, 'Warning-music', rise);

// Express AudioSource gains relative to Music (.25), before the Unity mixer.
const events = [
    [4, 'ChomperWarning', .48], [7, 'ChomperEntrance', .62], [8, 'ChomperTap', .65],
    [9.25, 'ChomperLunge', .62], [11, 'ChomperTap', .65], [12.5, 'ChomperTap', .65],
    [13.8, 'ChomperTap', .65], [14, 'EncounterClear', .62],
];
const effects = new Float64Array(samples(21));
for (const [t, name, gain] of events) {
    const cue = read(name, 1);
    for (let i = 0; i < cue.length; i++) effects[samples(t) + i] += cue[i] * gain * (name === 'ChomperWarning' ? 1 : .76) / .25;
}

const master = .52;
function render(revised, withEffects, start = 26.25) {
    const mix = new Float64Array(effects.length);
    for (let i = 0; i < mix.length; i++) {
        const t = i / rate, pos = (i + samples(start)) % period;
        const intensity = smooth(Math.max(0, Math.min(1, (t - 4) / 3, (18 - t) / 4)));
        const warning = revised && t >= 4 && t < 7 ? rise[i - samples(4)] : 0;
        const music = calm[pos] * (1 - (revised ? .74 : .32) * intensity)
            + (revised ? chase[pos] : old[pos]) * intensity + warning;
        const edge = smooth(Math.min(1, i / 480, (mix.length - 1 - i) / 480));
        mix[i] = master * edge * (music + (withEffects ? effects[i] : 0));
    }
    return mix;
}

function rms(signal, from, to) {
    const part = signal.subarray(samples(from), samples(to));
    return db(Math.sqrt(part.reduce((sum, v) => sum + v * v, 0) / part.length));
}

for (const fx of [false, true]) {
    const a = render(false, fx), b = render(true, fx);
    assert.deepEqual(a.subarray(0, samples(4)), b.subarray(0, samples(4)));
    assert.deepEqual(a.subarray(samples(18)), b.subarray(samples(18)));
    for (const [label, signal] of [['A-current', a], ['B-candidate', b]]) {
        write(preview, label + (fx ? '-effects' : '-music'), signal);
        console.log('calm / warning / chase RMS dBFS', rms(signal, 0, 4), rms(signal, 4, 7), rms(signal, 7, 14));
    }
}

// Check every possible phase conservatively, including a warning on the loop boundary.
const peak = signal => signal.reduce((p, v) => Math.max(p, Math.abs(v)), 0);
const upper = master * (Math.max(peak(calm), peak(calm) * .26 + peak(chase)) + peak(rise) + peak(effects));
assert.ok(upper < 1, 'Insufficient sample headroom');
console.log('Candidate peak upper bound across phases (dBFS)', db(upper));
