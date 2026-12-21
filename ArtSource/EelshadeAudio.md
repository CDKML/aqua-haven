# Eelshade audio · #177

| Event | Clip | Trigger |
| --- | --- | --- |
| Coil | [A5 to E5](../AquaHaven/Assets/AquaHaven/Content/Audio/EelshadeCoil.wav) | Once when the coil first suppresses Lumi’s bonus |
| Release | [E5 to A5](../AquaHaven/Assets/AquaHaven/Content/Audio/EelshadeRelease.wav) | Once when Lumi’s bonus returns and Eelshade starts to recoil |

Use the SFX channel and respect mute. Keep music running. Avoid a second reward chime on release. Suppress playback when restoring a save, switching tanks or rebuilding the view. Keep the two visual states legible with audio off. Compare both cues against pickups, warnings and encounter music on a phone before settling the gain.

Original synthesized wooden mallet tones by Codex with no external samples. Rebuild with `node ArtSource/eel-audio.mjs`. Both files use mono 24 kHz signed 16-bit PCM, 370 ms duration, 150 ms between strikes and a peak of −6 dBFS. Repeat renders matched. Decoded samples passed pitch-order, format, peak and zero-endpoint checks.
