# Reward and arrival auditions · #260

Open [index.html](index.html) locally with all six WAVs beside it. Choose A or B independently for each event. My starting picks are A for the bright shell reveal, A for a slow change of scenery and B for the accelerating threat.

| Cue | Peak dBFS | RMS dBFS | Filtered RMS dBFS |
| --- | ---: | ---: | ---: |
| [Daily shell A](DailyShell-A.wav) | -8.2 | -18.8 | -21.8 |
| [Daily shell B](DailyShell-B.wav) | -9.9 | -18.8 | -22.4 |
| [New aquarium A](NewAquarium-A.wav) | -9.6 | -18.8 | -23.0 |
| [New aquarium B](NewAquarium-B.wav) | -9.7 | -18.8 | -23.0 |
| [Strong enemy A](StrongEnemy-A.wav) | -6.9 | -16.0 | -23.0 |
| [Strong enemy B](StrongEnemy-B.wav) | -6.9 | -16.0 | -21.5 |
| ChomperWarning | -7.4 | -23.7 | -29.7 |
| PearlCollect | -6.0 | -19.2 | -21.4 |
| EncounterClear | -5.1 | -18.2 | -22.9 |
| StarvationWarning | -2.4 | -12.8 | -15.7 |

Run node generate.mjs here to regenerate and measure mono 24 kHz PCM16 clips. Levels include tails. The last column subtracts two low-pass outputs (coefficients 0.59 and 0.10) to estimate midrange audibility. Both threats retain over 6 dB more midrange RMS than the ordinary warning. Physical phone listening remains pending.

## Claude handoff after selection

- #254 Play once as the lid starts to lift. Let the hinge sound lead the reveal by about 0.15 seconds. Avoid layering PearlCollect.
- #253 Start on the first view of the new tank. Let the 3-second swell resolve over the incoming music. Skip on menu revisits.
- #255 Substitute the selected threat for ChomperWarning on strong visits only. Keep the existing warning window and music transition. Leave room after the 1.5-second cue for the entrance.
- Route through SFX volume and mute. Check on a phone over each habitat track and Undertow, including overlapping feeding and coin sounds. Verify the threat is distinct from hunger and loss without looking.

Original procedural synthesis for AquaHaven. CDK Games may use, modify and distribute the script and recordings commercially with the project. No external samples or attribution requirements. Only the PCM format header is reused from a project WAV. No Unity, store or data changes.
