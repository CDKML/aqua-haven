# Enemy music · #330

Integrated in 0.2.25: `CoveAudio.Attack.cs` plays the themes, and the files live in the game's `Content/Audio`. They replace the earlier Undertow layer. Listening on a phone is pending.

Approved instrumental directions for Claude to integrate on develop. These are isolated music cues. The aquarium recordings and gameplay effects stay in their own channels.

| Enemy | Aquarium bed | Warning | Repeat | Frames per repeat | Tail | Loop loudness |
| --- | --- | --- | --- | ---: | --- | ---: |
| Chomper | Afterglow | [Warning](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockChomperWarning.wav) | [Snap Attack](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockChomperLoop.wav) | 1,152,000 | [Retreat](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockChomperRetreat.wav) | −14.6 LUFS |
| Eelshade | Canopy | [Warning](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockEelshadeWarning.wav) | [Electric Undertow](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockEelshadeLoop.wav) | 1,152,000 | [Retreat](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockEelshadeRetreat.wav) | −14.7 LUFS |
| Reefcrab | Terrace | [Warning](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockReefcrabWarning.wav) | [Iron Claws](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockReefcrabLoop.wav) | 1,097,143 | [Retreat](../../AquaHaven/Assets/AquaHaven/Content/Audio/RockReefcrabRetreat.wav) | −14.7 LUFS |

## Unity handoff

1. On a separate gameplay branch copy the nine WAVs into AquaHaven/Assets/AquaHaven/Content/Audio, preserving the Rock prefix. Keep ChomperWarning.wav and all existing effects intact. In Editor/AudioImportRules.cs explicitly recognize **all nine** as stereo music. Only the Loop files repeat. Keep the source WAVs as PCM. Follow #340 for runtime music imports (Vorbis quality 0.7, DecompressOnLoad, preserve 48 kHz). Separate stereo music classification from playback repeat behavior. Check decoded sample counts, levels and seams in Unity and on Android before accepting compression. Disable normalization, check platform overrides and commit Unity metadata. Load the active set before a warning. Update Editor/CoveAudioSetup.cs, serialized links and clip checks as needed.
2. In Runtime/Presentation/CoveAudio.cs select by actual enemy. Keep the aquarium AudioSource running and attenuate its gain. Bypass the old Undertow layer for these encounters. Start Warning once at the telegraph. Its duration is exactly 144,000 frames (3 seconds). Schedule the looping source at warning DSP start + 3 seconds, with a shared DSP clock and pitch 1. If telegraph duration changes, align to actual entry and fade a shortened pickup. Never delay simulation for audio.
3. Use a smooth bed fade to silence over the warning. As a starting mix the approved previews raised the raw bed by 4.3 dB for Afterglow and 4.6 dB for Canopy and Terrace relative to these files. Equivalently leave the bed at its usual gain and multiply rock gains by 0.61 or 0.59 respectively. Apply the music slider and effects ducking to both. Keep strong variants on the same theme. A second attacker must not restart or stack music.
4. On last enemy retreat at a loop boundary, play Retreat once in place of the next repeat. For a mid-phrase exit crossfade from the current loop into Retreat over roughly 100 ms. Restore the still-running bed over about 3 seconds. On a cancelled warning drop the queued loop and fade directly to calm. A fresh warning cancels any old tail and ramps from current gains. Clear pending starts on exit and tank changes.
5. Check warning, cancellation, instant win, overlapping attackers, pause/resume during scheduled starts, repeated loops, Music at zero and independent effects. Verify alert intelligibility and peak headroom on Android, including starvation and fish loss. Record results in #330. No acceptance on device is implied by the offline tests.

## Source and verification

Original instrumental takes generated for AquaHaven using OpenAI Sound, then edited from the owner-approved recordings. No third-party recordings or reference songs were supplied. Keep source continuation data private. Review applicable generation terms and disclosures if using in promotional materials.

Stereo PCM16 WAV. Two 24-second loops and one 22.857146-second loop retain the original timing. An 18 ms equal-power edit at the end of each cycle leads into the original attack pickup. The retreat starts with the same continuation. No silence was appended to the loops. Leave the existing sample boundaries intact.

Run python Documentation/EnemyMusic/verify.py from the repository root. It checks format, frame counts, channel separation, peak range and boundary steps against each channel’s nearby 99th percentile. All nine joins passed. Warning, repeat and retreat transitions were also auditioned offline. Highest measured true peak among the nine clips was −2.3 dBTP. Unity scheduling and the combined gameplay mix remain for integration.
