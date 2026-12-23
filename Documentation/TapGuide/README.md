# First steps · #287

![Approach, contact and lift at 48 px in three habitats](Contact.png)

## Claude handoff

The hand faces up for controls. Both PNGs are transparent 256 × 256. At the first half-opacity row the fingertip is centered at (98, 12) from top left. For the full square image set the RectTransform pivot to (0.3828125, 0.953125) in Unity bottom-left coordinates. Give the ring its own centered pivot. Keep both images noninteractive with raycastTarget false.

- In CoveHud.Guide, keep the existing arrow for the passive wait in Lumi’s light. Use the hand for actionable steps only. Reset rotation and pivot when the guide switches mode.
- For controls transform the center of the tappable rectangle into the safe area, replacing the old offset under the button. For world targets keep the existing screen-to-safe conversion. Anchor the ring at this target. Rotate only the hand by 180 degrees for downward pointing.
- At contact the hand pivot and ring center must coincide. Move only the hand away between taps. Expand and fade a single reused ring while the finger lifts. The comparison shows three instants per scene, not simultaneous pointers. Keep a static contact pose and ring with reduced motion.
- Verify changing targets and hiding the guide cancel the old ripple. Check top controls, moving tank targets, safe edges, pause and the Lumi wait on device. Confirm touches pass through and the guide never triggers gameplay itself.

Run Draw.ps1 in Windows PowerShell with WPF in STA mode to reproduce the sprites and verify the fingertip. Contact.png is a placement study only. Original vector artwork for CDK Games to use, modify and distribute with AquaHaven. Existing aquarium paintings retain their original terms. No runtime, SDK or Play changes here.
