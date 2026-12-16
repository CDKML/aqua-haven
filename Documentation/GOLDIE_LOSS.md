# Goldie loss · Adventure animation handoff

Open [GoldieLoss.html](References/GoldieLoss.html) in a browser. The file includes both sounds and all artwork. Select a cause, press Replay, or scrub from 350 ms before the loss. Preview at 100% on an 848 × 477 or larger display. The HTML stages the Unity sprites over Sunlit Cove with HUD elements from [this gameplay capture](Screenshots/AdventureStarveRescuePhone.png). Both sequences are proposals.

## [#93 · Starvation](https://github.com/CDKML/aqua-haven/issues/93)

![Goldie floats belly-up at 810 ms](Screenshots/GoldieStarvationLossPhone.png)

At zero, clear the countdown, stop swimming, close the eye and play [FishLost.wav](../AquaHaven/Assets/AquaHaven/Content/Audio/FishLost.wav) once. Turn belly-up by 690 ms, drain the colour by 770 ms and drift up roughly one body length. Fade from 820 to 1500 ms. Keep clear of the HUD.

## [#98 · Later enemy](https://github.com/CDKML/aqua-haven/issues/98)

![Goldie dissolves into bubbles at 375 ms](Screenshots/GoldieEnemyLossPhone.png)

Chomper stays nonlethal in both modes. This study assumes a later Adventure enemy strikes from the right. Mirror the recoil for the opposite side.

- At confirmed impact play [Adventure-Enemy-Loss.wav](AudioAuditions/Adventure-Enemy-Loss.wav) once through SFX. Use this cue alone. Recoil about 30% of a body length away from impact over 105 ms.
- Release bubble clusters at 92, 235 and 422 ms with the descending notes. Fade Goldie from 140 to 630 ms. Clear bubbles by 1 second and let the 1.12-second audio tail finish.
- Import the mono 24 kHz, 16-bit PCM audition as a one-shot following the existing FishLost import settings. Compare against Undertow on a phone speaker before settling gain.

## Shared checks

Remove the fish from simulation immediately. Animate a pooled copy of its last pose. Never replay on reload, a successful rescue or a scare. Keep the cause visible with sound muted. Reduced Motion uses a 340 ms fade with the same cue and notice. Retry only when no fish remain and a replacement is unaffordable.

Rebuild both the WAV and the standalone preview with `node ArtSource/build-goldie-loss.mjs` from the repository root. The local AudioAuditions directory may be excluded from Git. The generator and standalone HTML both preserve the cue.
