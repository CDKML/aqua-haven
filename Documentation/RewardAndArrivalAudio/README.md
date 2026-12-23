# Reward and arrival auditions · #260

Open [index.html](index.html) locally with all six WAVs beside it. Choose A or B independently for each event. My starting picks are A for the bright shell reveal, A for a slow change of scenery and B for the accelerating threat.

[Compare original and remastered](compare.html) locally. Matching is on by default and lowers the revised clips for a fairer tone comparison. Turn it off to hear the exported levels. Only the six WAVs in this folder are candidates for integration. Original/ is for comparison.

| Cue | Original LUFS | Revised LUFS | Revised RMS dBFS |
| --- | ---: | ---: | ---: |
| Daily shell A | -17.80 | -14.50 | -14.97 |
| Daily shell B | -18.45 | -14.50 | -14.71 |
| New aquarium A | -19.07 | -14.50 | -14.01 |
| New aquarium B | -19.32 | -14.50 | -13.92 |
| Strong enemy A | -16.84 | -13.54 | -12.65 |
| Strong enemy B | -16.54 | -13.52 | -12.80 |

Run node generate.mjs to render mono 24 kHz PCM16. The revised mix reduces upper harmonics and softens attacks. A high-pass filter, gentle compression and lookahead limiting replace the saturator. The sample peak ceiling is −2.2 dBFS. LUFS values are estimates from K-weighted gated 400 ms windows. Short effects still need listening checks in the game.

## Claude handoff after selection

- #254 Play once as the lid starts to lift. Let the hinge sound lead the reveal by about 0.15 seconds. Avoid layering PearlCollect.
- #253 Start on the first view of the new tank. Let the 3-second swell resolve over the incoming music. Skip on menu revisits.
- #255 Substitute the selected threat for ChomperWarning on strong visits only. Keep the existing warning window and music transition. Leave room after the 1.5-second cue for the entrance.
- Route through SFX volume and mute. Check on a phone over each habitat track and Undertow, including overlapping feeding and coin sounds. Verify the threat is distinct from hunger and loss without looking.

Original procedural synthesis for AquaHaven. CDK Games may use, modify and distribute the script and recordings commercially with the project. No external samples or attribution requirements. Only the PCM format header is reused from a project WAV. No Unity, store or data changes.
