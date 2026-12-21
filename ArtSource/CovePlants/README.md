# Sunlit Cove plant layers · #134

Use this folder’s `SunlitCove.png` **instead of** the [baked original](../../AquaHaven/Assets/AquaHaven/Content/Art/SunlitCove.png) when drawing the layers. This is a source-art handoff for Claude. Nothing in Unity is changed here.

## Placement

All coordinates are pixel edges measured from the top left of the 1672 × 941 plate, x right and y down. Rectangles are x, y, width, height. Roots are bottom-edge anchors, including where a stem is hidden by the jar or rocks. The pivot column uses Unity's bottom-left convention. Keep the plate and sprites on the same transform and fit them as a unit at all aspect ratios.

| Straight-alpha PNG | Crop (px) | Root (px) | Normalized pivot | Max horizontal bend (px) |
| --- | --- | --- | --- | --- |
| Arch.png | 55, 637, 45, 127 | 63.5, 764 | 0.188889, 0 | 3 |
| Sand.png | 1180, 696, 110, 100 | 1181.5, 796 | 0.013636, 0 | 4 |
| Kelp.png | 1395, 347, 277, 397 | 1417, 744 | 0.079422, 0 | 12 |

Draw above the replacement plate and behind gameplay. For a centered plate, a root at (x, y) maps to local (x − 836, 470.5 − y) divided by the shared pixels per unit. Preserve the crop dimensions. Enable alpha transparency and clamp the texture edges.

## Suggested motion

The fronds disappear behind scenery at different heights. Bend horizontally with a subdivided mesh or UV offset. A rigid rotation would expose the straight cut on the far right. The offline test used this inverse sample in plate pixels, with v ranging from 0 at the bottom to 1 at the top.

```text
pin = clamp((1671 - x) / 120, 0, 1)
sampleX = x - sin(phase) * maxBend * v * v * pin * pin
```

Here x is the zero-based plate column. Sample transparent outside each crop. Give the arch room for 3 px of movement, sand 4 px and kelp 12 px. Pin the last screen-edge column of the plate. Keep phase at zero with reduced motion. Leave coral, vase and rocks fixed.

## Provenance and checks

The [original background](../SunlitCove.md) was AI-generated. ImageGen supplied a plant-free inpaint and a transparent extraction guide. A local C# export registered the guide against the original colors, refined the alpha edges and matched replacement water to adjacent pixels. The three crops retain the painted fronds, including the small arch cluster. Faint distant foliage stays on the plate.

At 848 × 477, the neutral composite differed from the original by 0.006 on average per RGB channel, with a peak of 9 on a 0–255 scale. Inspected both bend extremes without visible doubled plants or holes at that size. These checks used offline composites. Check the Unity import, reduced motion and wide-screen framing during integration.

No SDK, data, audience or store upload changed here. When recapturing screenshots or trailers, review each asset under [Google Play AI declarations](../../Documentation/GOOGLE_PLAY_DATA_SAFETY.md).

## Additional restoration pieces · #154

![Suggested restored sand at phone size](../../Documentation/Screenshots/ReefStudy.png)

Codex drew these original vector silhouettes with gradient washes in [Reef.html](Reef.html). No third-party artwork. Serve the repository locally over loopback and open that page to export the transparent PNGs and preview. The preview uses the existing baked Cove as a stand-in for the three restored layers. Keep the clean plate in Unity.

Replace the three duplicate Sand placements in TankView.Plants with these proposed rectangles. Keep the original three layers. Use 100 PPU, bottom centre pivots, no flip. Keep roots fixed and disable bending in Reduced Motion.

| Piece | Plate rectangle | Root | Suggested bend |
| --- | --- | --- | --- |
| ApricotFan | 308, 662, 164, 150 | 390, 812 | 2 px |
| RibbonGrass | 954, 696, 180, 156 | 1044, 852 | 5 px |
| HoneyTubes | 622, 742, 142, 98 | 693, 840 | static |

The warm fan makes the arch stage easier to spot. Keep each piece below fish and pickups. Both side columns tested fully transparent. Verify import, stage reveals, coin contrast and wide screens during integration. No runtime or store changes in this handoff.
