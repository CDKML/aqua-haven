# Eelshade · Emerald Forest #168

![Swim, coiled around Lumi, startled on release](EelshadePhone.png)

Offline 848 × 477 comparison on the current Emerald Forest painting. The preview uses 130 px boxes for Eelshade and 65 px for Lumi. All three are transparent 512 × 512 sprites at 200 PPU with centred pivots. A 256 px Lumi at the same transform scale fits the opening. The coil leaves x 184–328 and y 212–272 transparent for the eyes and mouth.

- Swim faces left. Mirror horizontally for rightward travel.
- Centre the coil on Lumi while the bonus is suppressed. Verify both orientations during the pulse and accept taps on either side of the loop.
- Swap to Startled on release. The amber marks are part of the sprite. Keep the pose change under Reduced Motion and omit movement. Check against the live HUD in Unity.
- Proposed SFX use a hollow A5 then E5 on capture and the reverse on release, 150 ms apart. Trigger once on state transition. No audio files included.

Original vector paths by Codex based on the project’s Habitats.html study, rendered with the shared WPF helpers. No third-party artwork. Run `pwsh -Sta -File ArtSource/Eelshade.ps1` from the repository root on Windows. The drawing-tools switch only loads helpers, leaving existing characters unchanged.
