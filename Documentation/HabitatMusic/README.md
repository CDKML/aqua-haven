# Habitat music · #198

Listen to each calm master twice in a row at a fixed phone volume, then try the matching attack preview. Compare against [Afterglow](../../AquaHaven/Assets/AquaHaven/Content/Audio/Afterglow.wav). Listen for the upper melody, a smooth return to the start, and whether danger is audible without a jump in volume.

| Tank | Calm master | With Undertow | Calm RMS / peak dBFS |
| --- | --- | --- | --- |
| Emerald Forest | [Canopy](../../AquaHaven/Assets/AquaHaven/Content/Audio/Canopy.wav) | [Attack](Canopy-Undertow.wav) | −25.70 / −9.46 |
| Forgotten Kingdom | [Terrace](../../AquaHaven/Assets/AquaHaven/Content/Audio/Terrace.wav) | [Attack](Terrace-Undertow.wav) | −25.70 / −9.64 |

Canopy pairs staggered wooden plucks with a soft sustained answer. Terrace uses a descending bell phrase, a rolled harp and longer echoes. Both leave pauses between high notes for game cues. Each preview starts calm, warns at 4 s, reaches full attack at 7 s and retreats from 20 to 24 s. The mix follows CoveAudio with 32% calm reduction at full intensity. No effects or ducking in these previews.

## Production notes

Run `node ArtSource/habitat-music.mjs` from the repository root. Original additive synthesis, no external samples. Only the previews include the existing Undertow recording. The two masters use Afterglow’s eight 4/4 bars at 60 BPM in A major with A, F♯ minor, D, suspended E and E harmony. Notes and stereo reflections wrap across frame zero.

Each file has 768,000 stereo PCM16 frames at 24 kHz. Repeat renders matched byte for byte. Across the loop boundary the largest channel step was 79 PCM units for Canopy and 28 for Terrace, below their typical RMS steps of 184 and 181. Both passed a full-length overlay headroom check and the decoded previews matched the intended mix within one PCM unit.

The two calm masters ship as PCM in Content/Audio. Only the open tank's loop is loaded, so a tank stays within the 8 MB AudioTests limit. Preserve the shared DSP start with Undertow. Check post-import loop boundaries, memory, tank switching, pause and resume, and phone playback with coin and hunger cues. Keep the previews outside Assets.
