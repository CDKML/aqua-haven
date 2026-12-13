import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';

const output = new URL('../Documentation/AudioAuditions/', import.meta.url);
const ambience = new URL('../AquaHaven/Assets/AquaHaven/Content/Audio/Shallows.wav', import.meta.url);
const rate = 24000;
const tau = 2 * Math.PI;
const frames = seconds => Math.round(seconds * rate);
const hz = note => 440 * 2 ** ((note - 69) / 12);
const silence = seconds => new Float32Array(frames(seconds));

function addVoice(track, start, duration, note, gain, {
    attack = .008, decay = .15, bend = 0, partials = [[1, 1]], pan = 0, loop = false,
} = {}) {
    const [left, right] = track;
    const offset = frames(start);
    const length = frames(duration);
    const frequency = hz(note);
    for (let i = 0; i < length; i++) {
        const time = i / rate;
        const rise = Math.min(1, time / attack);
        const tail = Math.min(1, (length - 1 - i) / frames(.06));
        const envelope = gain * rise ** 2 * tail ** 2 * Math.exp(-time / decay);
        // A brief pitch slide gives bubbles and shell taps a physical attack.
        const cycles = frequency * time + bend * .028 * (1 - Math.exp(-time / .028));
        let sound = 0;
        for (const [ratio, weight] of partials)
            sound += Math.sin(tau * cycles * ratio) * weight;
        const index = loop ? (i + offset) % left.length : i + offset;
        left[index] += sound * envelope * (1 - .35 * Math.max(0, pan));
        if (right) right[index] += sound * envelope * (1 + .35 * Math.min(0, pan));
    }
}

function wave(name, track) {
    const channels = track.length;
    const count = track[0].length;
    const size = count * channels * 2;
    const file = Buffer.alloc(44 + size);
    file.write('RIFF', 0);
    file.writeUInt32LE(36 + size, 4);
    file.write('WAVEfmt ', 8);
    file.writeUInt32LE(16, 16);
    file.writeUInt16LE(1, 20);
    file.writeUInt16LE(channels, 22);
    file.writeUInt32LE(rate, 24);
    file.writeUInt32LE(rate * channels * 2, 28);
    file.writeUInt16LE(channels * 2, 32);
    file.writeUInt16LE(16, 34);
    file.write('data', 36);
    file.writeUInt32LE(size, 40);
    let peak = 0;
    for (let i = 0; i < count; i++) {
        for (let channel = 0; channel < channels; channel++) {
            const sample = track[channel][i];
            peak = Math.max(peak, Math.abs(sample));
            if (!Number.isFinite(sample) || Math.abs(sample) > 1)
                throw new Error(`${name} has invalid or clipped samples`);
            file.writeInt16LE(Math.round(sample * 32767), 44 + (i * channels + channel) * 2);
        }
    }
    writeFileSync(new URL(`${name}.wav`, output), file);
    console.log(`${name} | ${(count / rate).toFixed(2)} s | peak ${(20 * Math.log10(peak)).toFixed(1)} dBFS`);
}

mkdirSync(output, { recursive: true });

const glass = [[1, 1], [2.01, .20], [3.02, .10], [4.23, .05]];
const wood = [[1, 1], [2.76, .23], [4.12, .09]];
const cues = new Map([
    ['Pellet-Ploop', [.29, [
        [0, .20, 66, .53, { bend: -210, decay: .045 }],
        [.041, .16, 78, .19, { bend: -320, decay: .026 }],
    ]]],
    ['Pearl-Collect', [.38, [
        [0, .25, 83, .39, { partials: glass, decay: .077 }],
        [.054, .28, 90, .35, { partials: glass, decay: .074 }],
    ]]],
    ['Koro-Shell-Snap', [.26, [
        [0, .14, 63, .49, { partials: wood, decay: .024, attack: .002 }],
        [.039, .15, 58, .34, { partials: wood, decay: .033, attack: .003, bend: 115 }],
    ]]],
    ['Lumi-Link', [.88, [
        [0, .76, 71, .31, { partials: glass, decay: .26, attack: .062, bend: -28 }],
        [.096, .72, 76, .25, { partials: glass, decay: .26, attack: .085 }],
        [.19, .62, 85, .095, { decay: .21, attack: .08 }],
    ]]],
    ['Goldie-Growth', [1.32, [
        [0, .72, 69, .27, { partials: wood, decay: .24 }],
        [.10, .72, 73, .29, { partials: wood, decay: .25 }],
        [.20, .81, 76, .33, { partials: glass, decay: .28 }],
        [.34, .94, 81, .38, { partials: glass, decay: .34, attack: .023 }],
    ]]],
]);

const rendered = new Map();
for (const [name, [duration, voices]] of cues) {
    const track = [silence(duration)];
    for (const voice of voices) addVoice(track, ...voice);
    wave(name, track);
    rendered.set(name, track[0]);
}

// Eight 4-beat bars at 60 BPM. Wrap all voices and echoes through the loop point.
const music = [silence(32), silence(32)];
const bars = [
    { chord: [45, 57, 61, 64, 71], melody: [[.50, 76], [1.75, 73], [3.25, 71]] },
    { chord: [45, 57, 61, 64, 71], melody: [[1.50, 69]] },
    { chord: [42, 54, 57, 61, 64], melody: [[.75, 73], [2.50, 76]] },
    { chord: [42, 54, 57, 61, 64], melody: [[1.25, 81], [3.00, 76]] },
    { chord: [38, 50, 54, 57, 61], melody: [[.50, 78], [1.75, 76], [3.25, 73]] },
    { chord: [38, 50, 54, 57, 61], melody: [[1.50, 69]] },
    { chord: [40, 52, 57, 61, 66], melody: [[.75, 71], [2.00, 73]] },
    { chord: [40, 52, 56, 59, 64], melody: [[1.25, 76], [3.00, 71]] },
];
for (const [index, { chord, melody }] of bars.entries()) {
    const start = index * 4;
    for (const [voice, note] of chord.entries()) {
        addVoice(music, start + voice * .11, 5.3, note, voice < 2 ? .071 : .030, {
            attack: voice < 2 ? .54 : .97, decay: 2.3, pan: (voice - 2) * .22,
            partials: [[1, 1], [1.997, .14], [3.01, .048]], loop: true,
        });
    }
    for (const [offset, note] of melody) {
        addVoice(music, start + offset, 2.5, note, .155, {
            attack: .018, decay: .55, partials: wood, pan: -.3, loop: true,
        });
        addVoice(music, start + offset + .54, 2.5, note, .030, {
            attack: .058, decay: .63, partials: wood, pan: .7, loop: true,
        });
    }
}
wave('Sunlit-Cove-Afterglow', music);

const preview = [silence(16), silence(16)];
const tank = readFileSync(ambience);
// The existing generator emits a canonical 44-byte WAV header and mono PCM16.
if (tank.toString('ascii', 36, 40) !== 'data' || tank.readUInt16LE(20) !== 1 ||
    tank.readUInt16LE(22) !== 1 || tank.readUInt32LE(24) !== rate ||
    tank.readUInt16LE(34) !== 16 || tank.readUInt32LE(40) < preview[0].length * 2)
    throw new Error('Expected the original Shallows mono PCM16 render at 24 kHz');

for (const [channel, samples] of preview.entries()) {
    for (let i = 0; i < samples.length; i++)
        samples[i] = music[channel][i] * .64 + tank.readInt16LE(44 + i * 2) / 32768 * .28;
    for (const [name, start, gain] of [
        ['Pellet-Ploop', 2, .53], ['Pearl-Collect', 3.2, .55], ['Pearl-Collect', 3.42, .47],
        ['Koro-Shell-Snap', 4.8, .36], ['Lumi-Link', 6.55, .46], ['Pellet-Ploop', 8.3, .50],
        ['Goldie-Growth', 10.1, .61], ['Pearl-Collect', 12.35, .50], ['Koro-Shell-Snap', 13.2, .36],
    ]) {
        const cue = rendered.get(name);
        for (let i = 0; i < cue.length; i++) samples[frames(start) + i] += cue[i] * gain;
    }
    for (let i = 0; i < samples.length; i++) {
        const fade = Math.min(1, i / frames(.3), (samples.length - 1 - i) / frames(1.75));
        samples[i] *= 1.4 * fade;
    }
}
wave('Cove-Audio-Audition', preview);
