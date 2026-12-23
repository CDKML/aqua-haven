# AquaHaven image index

Use the Unity sprites for implementation and the concept sheets for visual direction. Jump to [habitats](#habitats-and-restoration) or the [upgrade shop](#upgrade-shop-concept).

## Characters

![Original cast](References/OriginalCast.png)

[Character sheet](References/CharacterDesign.png) · [Roles and poses](CHARACTER_DESIGN.md) · [Visual style](References/VisualStyle.png)

| Character | Unity sprites | Other references |
| --- | --- | --- |
| Goldie | [Goldie0](../AquaHaven/Assets/AquaHaven/Content/Art/Goldie0.png) · [Goldie1](../AquaHaven/Assets/AquaHaven/Content/Art/Goldie1.png) · [Goldie2](../AquaHaven/Assets/AquaHaven/Content/Art/Goldie2.png) | [Blender study](../ArtSource/Blender/Goldie.png) · [Mesh test](Screenshots/GoldieMesh.png) |
| Lumi | [Lumi](../AquaHaven/Assets/AquaHaven/Content/Art/Lumi.png) · [Radius](../AquaHaven/Assets/AquaHaven/Content/Art/Radius.png) · [Boost](../AquaHaven/Assets/AquaHaven/Content/Art/Boost.png) | [Ecosystem](Screenshots/Ecosystem.png) |
| Koro | [Koro](../AquaHaven/Assets/AquaHaven/Content/Art/Koro.png) | [Coin pickup](Screenshots/Pickup.png) |
| Bloo | [Bloo](../AquaHaven/Assets/AquaHaven/Content/Art/Bloo.png) · [BlooPuff](../AquaHaven/Assets/AquaHaven/Content/Art/BlooPuff.png) · [BlooShove](../AquaHaven/Assets/AquaHaven/Content/Art/BlooShove.png) · [BlooRing](../AquaHaven/Assets/AquaHaven/Content/Art/BlooRing.png) | [Pose sheet](References/BlooConcept.png) · [BlooSwimPhone](Screenshots/BlooSwimPhone.png) · [BlooInflatePhone](Screenshots/BlooInflatePhone.png) · [BlooRepelPhone](Screenshots/BlooRepelPhone.png) · [BlooInGameBrace](Screenshots/BlooInGameBrace.png) · [BlooInGameShove](Screenshots/BlooInGameShove.png) |
| Chomper | [Chomper](../AquaHaven/Assets/AquaHaven/Content/Art/Chomper.png) · [Ripple](../AquaHaven/Assets/AquaHaven/Content/Art/Ripple.png) | [Concept](References/ChomperConcept.png) · [Phone lineup](Screenshots/ChomperLineupPhone.png) |
| Momo | Four poses and 14 frames in `Content/Art` | [Poses and sources](Momo/README.md) |
| Sera | No individual Unity sprites yet | [Cast concepts](References/OriginalCast.png) |

[Possible future threats](GAME_DESIGN.md#threats-and-defense) include Eelshade, Bubble Thief, Inkling, Reefcrab and Parasite Swarm. No individual sprites found.

## Habitats and restoration

[Sunlit Cove background](../AquaHaven/Assets/AquaHaven/Content/Art/SunlitCove.png) · [In game](Screenshots/SunlitCove.png) · [M4 scenery](References/SunlitCoveRestorationScenery.png) · [Restoration handoff](SUNLIT_COVE_RESTORATION_MOCKUP.md)

| Before | After · M4 mockup |
| --- | --- |
| ![Before](Screenshots/SunlitCoveRestorationBeforePhone.png) | ![After](Screenshots/SunlitCoveRestorationAfterPhone.png) |

### Future habitat concepts

[Compare the Cove, kelp canopy and palace terrace at phone size](Aquariums/README.md)

[Try four Adventure encounters offline](Habitats.html) · [Phone previews and design proposals](HABITATS.md)

These [proposed habitats](GAME_DESIGN.md#restoration-and-progression) keep the central swimming area clear. Check fish, coins and warning cues against each palette at phone size before using them in Unity.

| Emerald Forest · kelp and feeding | Forgotten Kingdom · ruins and defense |
| --- | --- |
| ![Jade water framed by tall kelp](References/EmeraldForestConcept.png) | ![Shell gateway and submerged palace](References/ForgottenKingdomConcept.png) |
| **Amethyst Caverns · rare evolution** | **Midnight Abyss · advanced threats** |
| ![Violet water and quartz outcrops](References/AmethystCavernsConcept.png) | ![Indigo trench with vents and fan coral](References/MidnightAbyssConcept.png) |

## Shop and upgrades

![Current gameplay and purchase controls](Screenshots/BlooInGameBrace.png)

[Phone HUD](Screenshots/Phone.png) · [Wide HUD](Screenshots/Wide.png) · [Early gameplay concept](References/GameplayMockup.png)

### Upgrade shop concept

![Koro selected with Landing sense for 400 coins, Swim speed for 150 and Pickup time for 150](References/UpgradeShopConcept.png)

The current shop sells creatures. This proposed panel shows Koro’s first upgrades with an example balance of 800 coins. Food and Lumi are available as tabs in this example. Use the [progression proposal](PROGRESSION.md) for unlocks, levels and prices. Build the controls with live text and existing sprites so values can change as players buy upgrades.

| Group | Proposed upgrades |
| --- | --- |
| Koro | Landing sense, swim speed, pickup time |
| Food | Pellet limit |
| Lumi | Ring radius, coin boost |
| Bloo | Repel radius and cooldown, deferred pending playtesting |

**Existing UI and effect art** · [Coin](../AquaHaven/Assets/AquaHaven/Content/Art/Coin.png) · [Pellet](../AquaHaven/Assets/AquaHaven/Content/Art/Pellet.png) · [Heart](../AquaHaven/Assets/AquaHaven/Content/Art/Heart.png) · [Hungry](../AquaHaven/Assets/AquaHaven/Content/Art/Hungry.png) · [Chip](../AquaHaven/Assets/AquaHaven/Content/Art/Chip.png) · [Fan](../AquaHaven/Assets/AquaHaven/Content/Art/Fan.png) · [Wing](../AquaHaven/Assets/AquaHaven/Content/Art/Wing.png)

## Other screens and branding

- Adventure gameplay · [Warning](Screenshots/AdventureStarveWarningPhone.png) · [Rescue](Screenshots/AdventureStarveRescuePhone.png) · [Stranded](Screenshots/AdventureStarveStrandedPhone.png)
- Adventure concepts · [Early warning](References/AdventureStarvationWarning.png) · [AdventureStarvationWarning](Screenshots/AdventureStarvationWarning.png) · [AdventureFeedingRescue](Screenshots/AdventureFeedingRescue.png) · [AdventureStarvationRecovery](Screenshots/AdventureStarvationRecovery.png). Show recovery only when no fish remain and the player cannot afford another Goldie.
- Game states · [Paused](Screenshots/Paused.png) · [WinScreen](Screenshots/WinScreen.png) · [WinScreenPhone](Screenshots/WinScreenPhone.png)
- Itch page · [AquaHaven-Itch-Cover](References/AquaHaven-Itch-Cover.png) · [AquaHaven-Itch-Banner](References/AquaHaven-Itch-Banner.png)
- App icon · [AppIcon](../AquaHaven/Assets/AquaHaven/Content/Art/Icon/AppIcon.png) · [AppIconBackground](../AquaHaven/Assets/AquaHaven/Content/Art/Icon/AppIconBackground.png) · [AppIconForeground](../AquaHaven/Assets/AquaHaven/Content/Art/Icon/AppIconForeground.png)

## Generation notes

<details>
<summary>Built-in ImageGen prompts for the four habitats and upgrade shop</summary>

For each environment, use the [Sunlit Cove background](../AquaHaven/Assets/AquaHaven/Content/Art/SunlitCove.png) with the shared instructions followed by the corresponding habitat paragraph.

Create a single full-bleed 16:9 landscape underwater gameplay background for AquaHaven. Use the supplied Sunlit Cove image as the precise style and spatial template. A new neighboring area, same illustrator. Match the broad dry-brushed gouache marks, matte simplified shapes, quiet atmospheric depth, and soft angled light. Side view. Keep 70 percent open for fish. Preserve a completely uninterrupted low-contrast water gradient across the middle, detail only at extreme side margins, continuous shallow gently undulating seabed in bottom 12 percent. Sparse bubbles near edges. Replace the reference arch, amphora and vegetation with the new habitat features below. No fish or animals, UI, text, coins, frames, sparkle clutter, neon, 3D or photorealism.

Emerald Forest. Clear jade and deep green-blue water, pale mint sunlit surface. Tall supple olive kelp with long curled broad blades and small amber floats grows from mossy boulders up the far left to the surface, shorter waving fronds at right, hazy distant kelp silhouettes. Pale ochre sand and a small cluster of peach tube sponges.

Forgotten Kingdom. Cool Mediterranean turquoise fading to petrol blue. At the far right a broken monumental stone gateway with a carved scallop crest and two fluted pillars, timeworn warm limestone with sparse sea moss. Far left a fallen column drum, fragments of a faded terracotta mosaic and a few rust sea fans. Ghostly distant stepped palace silhouette at left only. Cream sand.

Amethyst Caverns. Water shifts from soft lavender overhead through periwinkle to muted deep violet blue. Cave walls frame only outer corners, a soft shaft of light from a fissure above. A small outcrop of large matte faceted lilac quartz prisms at lower left and smaller rose-violet mineral shards at lower right embedded in dark slate. A few curling pale blue sea ferns. Quiet pale mauve sandy floor. No magical glow.

Midnight Abyss. A tranquil deep ocean trench, no visible sea surface. Deep ultramarine and midnight indigo with soft diffused blue light from high above, keep center a readable mid blue. Distant receding spires in mist. At far left two dark basalt vent chimneys exhale a faint curling wisp. At right a low ledge carrying a delicate fan coral in muted red and a few tiny pale cyan bioluminescent tube tips. Muted blue ash sand. Mysterious, welcoming, never scary.

**Upgrade shop** · Use the same background followed by the [gameplay capture](Screenshots/BlooInGameBrace.png).

A polished 16:9 horizontal mobile game UI mockup, full bleed screenshot, no device frame. First reference is the exact background to keep, slightly dimmed. Second is the style reference for UI, star coin, pellet and creature icons only. Replace all HUD and actors with a single centered upgrade shop panel occupying about 78% width and 86% height. Leave some painterly underwater Sunlit Cove visible around the edges. Match the game's clean dark ink teal outlines, warm matte cream rounded panels, bold friendly sans serif, flat colors and simple cel-shaded icons. No gloss, tiny print, extra text or ornament. Make text LARGE for phone readability.
Dark teal header with cream title "Upgrades" on left, gold star coin icon and wallet "800" on right next to a circular X close button. Below header three horizontal wide tabs, selected golden "Koro" with his coral hermit crab and spiral shell icon, "Food" with pellet icon, "Lumi" with mint jellyfish icon. Below tabs exactly three spacious rows on cream, thin dividing lines. Each has a simple colorful icon at left, bold dark teal name and one short subtitle beneath, and aligned at far right a large mint purchase pill containing a gold star coin icon and bold price. Exact text top to bottom:
Row 1 falling coin over a target icon, "Landing sense" and "Move before the coin lands" and price "400".
Row 2 speed lines behind Koro icon, "Swim speed" and "4 → 5 units/s" and price "150".
Row 3 stopwatch icon, "Pickup time" and "1 → 0.75 s" and price "150".
Show these labels once each, no other writing. Balanced margins, crisp production quality UI.

</details>
