# Forgotten Kingdom · palace terrace (#180)

Use the approved [Terrace.png](../../Documentation/Aquariums/Terrace.png) from #185. Claude handles the runtime plate swap in #186. The original study below used different terrain.

| Bare | 1 · Royal mosaic |
| --- | --- |
| ![Terrace](Terrace0.png) | ![Mosaic](Terrace1.png) |
| 2 · Rose fan | 3 · Shell gate |
| ![Coral](Terrace2.png) | ![Gate](Terrace3.png) |

Render the three Content/Art/Kingdom sprites behind creatures and pickups in table order. Rectangles use top-left coordinates on the 1672 × 941 plate. Each sprite uses 100 PPU and a bottom-centre pivot. The subfolder avoids the builder’s top-level creature defaults.

| Sprite | x, y, width, height | Bottom centre |
| --- | --- | --- |
| RoyalMosaic | 164, 649, 344, 206 | 336, 855 |
| RoseFan | 12, 536, 210, 280 | 117, 816 |
| ShellGate | 1322, 232, 332, 492 | 1488, 724 |

Keep stone still. The gate feet touch the landing around y 706 inside the transparent margin. The two pillars align near x 1368 and 1604. Check the right claw target against the device safe area. The centre of the arch was checked for transparency from local x 102–230 and y 151–440.

OpenAI image generation painted the three independent transparent cutouts using the approved terrace as the style reference. No outside assets. WPF downsampling produced the plate-scale PNGs. Run `pwsh -Sta -File ArtSource/Kingdom/Restoration.ps1` to validate dimensions and reproduce the four offline previews at 848 × 477. Verify gameplay framing in Unity. Review store AI labels before using in new listing assets.

## Archived first study · superseded by #185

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
