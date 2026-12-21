# Chomper music listening test · proposal for #97

Play the clips on the same phone speaker at a comfortable fixed volume. Turn off loudness normalization. Start with the two music clips and hide the screen. Ask a listener when danger first becomes clear and when they feel safe again. Alternate which version goes first between listeners. Then repeat with effects and ask which individual cues they recognize.

| Mix | Current arrangement | Proposed arrangement |
| --- | --- | --- |
| Music only | [A](A-current-music.wav) | [B](B-candidate-music.wav) |
| With warning, entrance, taps, lunge and retreat | [A + effects](A-current-effects.wav) | [B + effects](B-candidate-effects.wav) |

## Listening key

- **0–4 s** · Identical Afterglow. Both mixes start 26.25 s into the loop.
- **4–7 s** · Warning. A fades in Undertow. B adds a rising pluck on the first frame and brings forward a syncopated pulse. The underlying loop wraps at 5.75 s, during the warning.
- **7–14 s** · Pursuit. A retains 68% of Afterglow. B retains 26% and replaces Undertow with a darker response to Afterglow’s melody.
- **14–18 s** · Four-second smooth return to the uninterrupted Afterglow playhead. **18–21 s** is identical again.

These are mono source mixes at one shared gain (0.52), with short file-edge fades. They include the relative source gains from CoveAudioSetup. They omit Unity mixer processing, notification ducking, ambient water and device processing. The scripted SFX sequence is identical in each effects clip. A uses the production recordings and blend curve. Neither clip is a device recording.

## Measurements and handoff

For the music-only previews, RMS in dBFS over the warning moves from −31.12 to −28.58 and pursuit moves from −31.44 to −29.50. Both opening sections measure −32.35. The loudest sample across all four files is −4.52 dBFS. These figures measure the samples, not player perception.

Run `node ArtSource/chomper-music.mjs` from the repository root to regenerate the four 24 kHz mono PCM16 previews and two candidate stems under `Local/ChomperMusic/`. The script reads only project recordings and synthesizes the new material from oscillators, with no external samples or new licenses. Keep the two stems out of the player until listening feedback is in.

If selected, start the 32-second pursuit loop silently on the same clock as Afterglow. Trigger the three-second warning stem on the Music bus only at the warning edge. Stop it on cancellation or retreat with a short fade. Keep the existing Chomper warning cue on SFX and preserve independent volume controls. Freeze the music clock during pause. Test early retreat, back-to-back encounters, muted music, warning overlap with hunger and the real ducking envelope in Unity.

Record the build, speaker setup, order, first recognizable cue and any masked sounds in [#97](https://github.com/CDKML/aqua-haven/issues/97). The [phone playtest](https://github.com/CDKML/aqua-haven/issues/50) and runtime checks remain open.
