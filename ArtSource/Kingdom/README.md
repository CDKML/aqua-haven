# Forgotten Kingdom · #180

![Bare tank, 848 × 477](KingdomBarePhone.png)

Use Content/Art/ForgottenKingdomPlate.png for the unrestored tank. Its centre pivot and 100 PPU match the Cove plate. The pale palace on the left is distant scenery. The foreground arch, coral, fallen stone, mosaic and ambient bubbles are absent so they can be revealed independently.

## Proposed placement

Plate coordinates start at the upper left and increase right and down. Only the plate ships in this pass. The remaining rows reserve space for later cut-outs. Confirm exact footprints with the delivered sprites before wiring the stage layout.

| Layer | x | y | Width | Height | Bottom centre |
| --- | ---: | ---: | ---: | ---: | --- |
| Plate | 0 | 0 | 1672 | 941 | 836, 941 |
| 1 · Mosaic and column fragment | 105 | 648 | 344 | 210 | 277, 858 |
| 2 · Coral fan on rock | 16 | 465 | 194 | 315 | 113, 780 |
| 3 · Shell arch | 1248 | 260 | 368 | 532 | 1432, 792 |

Seat the arch in the low stone landing. Keep the centre clear for fish and pickup cues. Check claw hit areas against the right safe inset before placing Reefcrab.

## Provenance and checks

OpenAI image generation edited the project’s [concept painting](../../Documentation/References/ForgottenKingdomConcept.png) to remove foreground objects and fill the exposed water and sand. No external assets. Recheck AI labelling if this art appears in future Play listing assets.

Run `pwsh -Sta -File ArtSource/Kingdom/Preview.ps1` from the repository root on Windows to verify the dimensions and regenerate the offline phone preview. Unity import and live HUD framing remain integration checks.
