# Approved Goldie cues · [#233](https://github.com/CDKML/aqua-haven/issues/233)

Claude can integrate these original synthesized one-shots. No external samples are used in the three effects. Each is mono 24 kHz PCM16 and matches the duration of the existing clip.

| Approved file | Trigger | Length | RMS change vs f04c628 |
| --- | --- | --- | --- |
| [StarvationWarning.wav](StarvationWarning.wav) | Once when the rescue countdown starts | 1.11 s | +7.0 dB |
| [FishLost.wav](FishLost.wav) | Confirmed starvation death | 1.26 s | +8.1 dB |
| [EnemyLoss.wav](EnemyLoss.wav) | Confirmed lethal enemy attack | 1.12 s | +5.3 dB |

Replace only the three same-named WAVs in `AquaHaven/Assets/AquaHaven/Content/Audio/`. Keep their .meta files, GUIDs and event bindings. Start with the existing gains and music ducking. The increased levels are already in the audio. Individual peaks are −2.4 dBFS.

Keep both stereo previews outside Unity. [Current vs new](Current-vs-New.wav) plays each original followed by its replacement in table order. [With music](With-Music.wav) plays just the replacements. These are offline mixes with project music. To reproduce the original comparisons run `node ArtSource/goldie-alerts.mjs` before replacing the runtime WAVs. The script reads the current game files as its baseline.

Run audio and encounter tests. On an Android speaker, look away and check that warning and loss are distinguishable during calm play and an attack. Check overlapping alerts for clipping, SFX mute and volume, and no loss cue on rescue, Chomper scare or reload. Record results on #233 before closing it.
