# Reefcrab · #180

Original WPF vector art based on the project’s Habitats.html study, with synthesized shell clicks and damped wooden tones. No external samples or artwork. The broad ridged shell and raised red claws distinguish Reefcrab from Koro’s spiral shell.

| Approach | Gate blocked |
| --- | --- |
| ![Walk](ReefcrabWalk.png) | ![Both](ReefcrabBoth.png) |
| Screen left still holding | Screen right still holding |
| ![Left](ReefcrabLeft.png) | ![Right](ReefcrabRight.png) |

![Freed](ReefcrabStartled.png)

## Placement and input

These are offline 848 × 477 mockups over Terrace3.png. Each transparent 512 × 512 sprite has a centred pivot at 200 PPU. Use the same 174 × 174 display box for all poses. Rectangles start at the top left.

| Pose | x, y | Active targets |
| --- | --- | --- |
| ReefcrabWalk | 473, 270 | None |
| ReefcrabBoth | 668, 210 | Both |
| ReefcrabLeft | 668, 210 | Screen left only |
| ReefcrabRight | 668, 210 | Screen right only |
| ReefcrabStartled | 668, 210 | None |

Use sprite-local centres (80, 120) and (432, 120) from top left. These land at roughly (695, 251) and (815, 251) in the preview. Try 28 px radius at this scale. Anchor to the rendered gate, avoid mirroring and verify the right target clears the device inset. Shift the gate and crab together if needed. A left tap on Both selects Right, and vice versa. Ignore repeated taps on released claws. Keep the pose swap under Reduced Motion.

## Sound

Play ReefcrabGrip.wav once when both claws latch. Play ReefcrabRelease.wav once when the last claw releases. Avoid replay on view rebuild or load. Respect mute and SFX gain. Verify phone balance over music. Both are mono 24 kHz PCM16, 420 ms, −6 dBFS peak.

From the repository root run `pwsh -Sta -File ArtSource/Kingdom/Reefcrab.ps1` and `node ArtSource/Kingdom/reefcrab-audio.mjs`. Regenerate Terrace3.png with Restoration.ps1 first if the gate moves.
