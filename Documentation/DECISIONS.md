# Prototype decisions · 2026-12-13

## Hidden appetite (#10)

Approved by the owner on 2026-12-13, replacing the off-by-default "sated fish ignore food" proposal. Goldies eat only when their fullness is below a hidden threshold:
- **Just fed:** pellets sink past the fish and expire as before, so overfeeding wastes coins. The player learns the rhythm and decides how much food to drop.
- **Threshold:** `CoveBalance.eatsBelow` 0.65, kept above the Peckish line (0.5), so a fish eats again before its hunger bubble shows. It is never shown on screen.
- **Per fish:** each fish's threshold is shifted by up to ±0.05 (`appetiteSpread`) using a hash of its id. This draws nothing from the simulation's random numbers, so replays and saves are unchanged.
- **Switch:** `fullFishIgnoreFood` (on) can turn the rule off for comparison.

Pacing effect, with no other numbers changed: a new Goldie (0.55 full) takes its first pellet, then ignores food for about 19 s; after later meals it waits about 26 s. The third meal lands around 45 s, matching the adult age gate. The sixth meal lands around two minutes, so Evolved now comes about 30 s later than its 90 s age gate. Tune `eatsBelow` or `nutrition` if that feels slow.

## Starving colour (#22)

In a playtest, a fish about to starve was hard to spot: its grey-blue tint blended into the water. The body tint now runs through three warm stages, which contrast with the blue tank:
- **Peckish:** the same muted, cool tint as before.
- **Hungry:** a coral wash. It stays faint while the fish still has food in its belly, then deepens through the empty-belly grace period (`Hunger.Warning`).
- **Starving:** a slow pulse between coral and red. With Reduced motion on, it holds a steady red.

Colour is never the only cue: the droop, the slower fins and the hunger bubble stay. The three colours and the pulse rate are in `CoveBalance` (*Hunger cue*), so they can be tuned in the Inspector. Starving is still the sandbox consequence; fish don't die.

## First-time coach and shop row (#35)

In a playtest, a first-time player did not notice she could buy more fish: + Goldie sat alone in the bottom-right corner.

**Shop row.** + Goldie now sits in the top shop row as **Goldie 75**, in the same style as Lumi and Koro, with a picture and price. Until the helpers unlock, the goal bar sits beside it; after that, Lumi and Koro take its place. The bottom bar keeps only Feed and the hint. The hint mirrors Feed's width on both sides, so it never overlaps a button.

**Coach.** `Coach.Next` points out each purchase once, the first time it is affordable: a second Goldie, then Lumi, then Koro. A thin gold frame pulses around that button (still under Reduced motion), and the hint names it. The coach is worked out from the saved tank, so it needs no extra settings and stops after the purchase. Hunger alerts still come first. Restart counts as a new player.

**Builder.** `CoveBuilder.RebuildLayout` (menu *Rebuild Cove Layout*) regenerates only the Sunlit Cove, camera, Tank and HUD prefabs and keeps Goldie, Coin and Pellet. In this change, only `HUD.prefab` differed; the others came out identical, with stable internal IDs.

## Scene built from prefabs (#30)

The owner asked for prefabs, so the scene no longer has to change all the time. The Cove scene now holds only an instance of `Sunlit Cove.prefab`. Inside it, the camera, Tank and HUD are nested prefabs, and the links between them (the HUD's camera, the tank's safe area and water input) are saved on the root prefab.

`CoveBuilder.Build` is now non-destructive: it reuses every existing prefab. Regenerating from code is a separate, confirmed menu item, `RebuildAll`. The same split is how `ApplyIcons` avoids hand-edited settings, which become the source of truth only where intended.

## Release signing (#19)

Release builds are signed with one upload key, and Google Play distributes them with Play App Signing. The key lives outside the repository. Its path and password reach Unity only through `AQUAHAVEN_KEYSTORE`, `AQUAHAVEN_KEYSTORE_PASS` and, optionally, `AQUAHAVEN_KEY_ALIAS` and `AQUAHAVEN_KEY_PASS`.

`AndroidBuild.Release` writes two files:
- an App Bundle, for Play
- a release APK, for sharing directly

It then clears the custom keystore from Player Settings, so nothing about the key is saved in `ProjectSettings.asset`. The existing IL2CPP / ARM64 configuration already meets Play's 64-bit requirement.

**Package name (#33, owner decision):** `com.cdkgames.aquahaven`. It replaces `com.aquahaven.prototype` and is permanent after the first Play upload. `CoveBuilder.PackageName` holds it, and `VersionTests` guards it. Android treats a different package as a separate app, so the old prototype install and its save stay separate: uninstall it from test phones. Steps are in `RELEASING.md`.

## App icon (#17)

The icon is composed from the in-game adult Goldie layers (body, fan tail, fin, at the scene offsets) over the Cove's calm water, soft light shafts, three bubbles and the sand bank. It's original art with no new style. `ArtSource/DrawIcon.ps1` regenerates 1024 px PNGs in `Content/Art/Icon/`:
- `AppIcon`: the full icon, used as the default, legacy and round icon.
- `AppIconBackground` and `AppIconForeground`: the Android adaptive layers. Goldie stays inside the 66% safe zone that launchers never mask.

`AndroidBuild.ApplyIcons` sets the uncompressed, mip-free import settings and assigns every Android icon kind at build time, like the version, so hand-edited Player Settings are never the source.

**Saved in Player Settings (#39).** Applying the icons only at build time left Player Settings showing *Default Icon: None*, and builds from Unity's own Build button got Unity's default icon. The icons are now saved in `ProjectSettings.asset`: the default icon plus every Android legacy, round and adaptive slot. *AquaHaven → Apply App Icons* (`AndroidBuild.SaveIcons`) reapplies them after `ArtSource/DrawIcon.ps1` redraws the art; commit `ProjectSettings.asset` afterwards. The build still reapplies them, and `IconTests` fails if any slot is empty.

## HUD hint layout (#2)

The bottom hint was scaled by screen width alone, `clamp((width − 860) / 570, 0.55, 1)`, and never checked the Feed and + Goldie buttons beside it. On views narrower than about 1.3:1 it overlapped them. `HudLayout.HintScale` now measures both buttons:
- The hint shrinks to fit the gap between them, keeping a 12-unit margin.
- If it would drop below 55%, it sits just above the button row at up to full size instead.

Layout re-runs only when the safe-area width changes. At 16:9 to 22:9 the hint stays full size, in the row. Feed and + Goldie themselves still overlap below about 0.8:1, which is outside the supported landscape range.

## Playtest feedback round

- **Lumi drifts.** Lumi was pinned to the constant `TankState.LumiPosition`, with only a scale pulse, so it looked static. It now drifts in a slow figure-eight around that point. The drift spans ±3.2 × ±0.55 tank units, takes 30 s per lap and peaks at about 0.67 units/s. The aura ring travels with it. The path is a pure function of a saved, lap-wrapped clock (`lumiTime`), so it is deterministic and restores exactly. The farthest drift is 3.25 units, inside the 4.6 radius, so a fish at the centre point never leaves the ring. Setting `lumiRoam` to zero restores the fixed Lumi. *Reversible; confirm in playtest that a moving ring still reads clearly.*
- **Hunger cue.** Fullness has four bands, configured in `CoveBalance`:
  - Hungry, at or below 22% (the existing production throttle): a full-size food bubble with a slow bob.
  - Peckish, below 50%: a faint, smaller food bubble.
  - Content, from 50% to under 90%: no cue.
  - Sated, at 90% or more: no cue.

  Below 50% the body also tints toward a muted, cooler colour. Player rule: feed fish that show a bubble and stop when the bubbles are gone.
- **Full fish and food: proposal, not a bug.** Any fish that is not chewing and holds no pellet can reserve one, full fish included. Fuller fish lose ties to hungrier ones (score + fullness × 16). GAME_DESIGN asks that reachable food not be ignored, and M1 decided meals count toward growth when full. **Proposal:** sated fish (≥ 90%) ignore pellets, leaving them to hungry fish or letting them expire. Implemented and tested behind `satedFishIgnoreFood`, **off by default**, for a playtest A/B test.
- **Coin expiry warning.** Floor coins pulse for the last `coinWarningSeconds` (3 s) of their 10 s floor life:
  - Opacity follows a cosine between 1 and `coinDimAlpha` (0.25).
  - The pulse starts at `coinPulseRate` (2.5 per second) and doubles by expiry.
  - Reduced motion replaces the pulse with a steady fade.
  - Falling coins never warn.

  The view only writes `SpriteRenderer.color` on the pooled renderers, so it allocates nothing.
- **Ambience.** The old Shallows was filtered white noise with a few tonal blips, which reads as wind or static. It is now a 20 s seamless loop, generated by `ArtSource/audio.py` with the standard library only (original, no licence needed). Its layers, all under a soft 2.6 kHz low-pass:
  - muffled low-passed water with slow swells
  - a quiet 100 Hz filter-pump hum with weak harmonics
  - an air-stone stream of 13–31 tiny rising-pitch bubbles per second
  - occasional larger glugs

  Routing is unchanged: Ambient mixer group, trim 0.32.
- **Helper clarity.** One Lumi and one Koro per tank, already enforced (GAME_DESIGN: one modifier of each type). The simulation now accumulates `lumiBonus`, the coins' worth of production Lumi has added. After purchase the Lumi button shows `+N coins`. Koro's button counts its catches (limit: one pickup per second). Tapping an owned helper says "One Lumi per tank" or "One Koro per tank".
- **Pause menu.** The motion button names its state (`Motion: Full` / `Motion: Reduced`), and a caption explains it. Reduced motion is an accessibility setting that removes fish wobble, coin spin, bobbing and pulses. **Save & exit** saves, then quits. In the editor it stops Play Mode. It is hidden on iOS, where apps should not quit themselves. Both items are built at runtime from existing menu pieces, so the scene needs no rebuild.
- **Lumi reads visually, with less text.** GAME_DESIGN defines Lumi as a +25% **rate** bonus within a fixed radius, so the cues show strength, never size. On purchase the ring keeps its size but flashes bright, and Lumi hops and tints mint. Each new link flashes the ring briefly. While any Goldie is linked the ring glows brighter and Lumi pulses faster. Linked Goldies beat their fins 25% faster, matching the production boost. Text is cut to "Lumi joined!", "Coins +25% in the ring" on the first link, and `+N coins` on the button. Tapping the owned Lumi replays the flash with "One Lumi per tank".
- **Starving state, soft consequence.** GAME_DESIGN says "hunger slows production; test starvation only in adventure, never offline", and M1 decided "no deaths". So the Cove sandbox has no death.
  - **Stages:** Content, then Peckish, then Hungry (the warning, with production at 35%), then Starving once the belly has been empty for `starvingAfterSeconds` (10 s). Draining from Hungry to empty takes about 16 s, so the warning lasts about 26 s.
  - **Starving fish:** tip nose-down, sag, beat their fins slowly, turn grey, bob their food bubble quickly and wander at `starvingSwimFactor` (50%) speed. Chasing food stays at full speed, so rescue is quick. The hint reads "Starving! Feed now". One meal clears the state.
  - **Approved by the user: starvation death is adventure-only.** Fish never die in the Cove sandbox or offline. In a future adventure mode a starving fish may die after a longer, clearly telegraphed grace period. This applies only to adventure-scoped fish: per GAME_DESIGN, a player's favourite persistent fish is never lost. Not built yet, because no adventure mode exists.
- **Tank full.** At capacity (12) the buy button reads "Full", the goal bar (while shown) says `Tank full 12 / 12`, and tapping buy explains why. Longer-term options are proposals in BACKLOG.

## Audio starter mix

Use the native Unity mixer and four scene-local 2D sources. The simulation owns rewards. Presentation listens to events and limits repeated pickup, bite and aura cues to one per 75 ms, 90 ms and four seconds respectively. Pausing suspends the loops and stops current effects while leaving UI feedback available. Source trims set initial relative levels. Player-facing settings and a soundtrack remain open.

These are reversible implementation choices for the first playtest. The design documents still define the approved direction.

## M2 · Ecosystem experiment

The v2 roadmap supersedes the earlier encounter order. Ecosystem is the default and extends the existing save with optional fields. Classic isolates its balance and progress in `classic.json`. The Inspector choice applies on scene load and is logged locally. Use fresh tanks for comparisons.

Prototype assumptions are one of each helper after any Goldie reaches adulthood, a fixed Lumi in the upper center, and Koro starting at floor center. Prices are 100 and 125. The 4.6-unit radius approximates two adult body lengths and projects with the tank coordinates. Each tick evaluates mature Goldies after movement. Only the strongest applicable bonus adjusts future progress. A transition updates the chevrons. The first activation displays an explanation.

Koro targets the nearest settled coin after expiry checks, breaking ties by pool order. Travel speed is four tank units per second and the minimum pickup interval is 60 ticks. The player and Koro both claim a slot and generation ID on the simulation thread. The slot retires before reward callbacks. New drops get fresh IDs, including when a pooled slot is reused.

## M0 · Rendering comparison

Use **layered native sprites provisionally** in an orthographic URP Universal Renderer. The same camera can draw the alternative mesh. The measured comparison here is of character assets on that renderer. A dedicated URP 2D Renderer and hardware frame costs remain untested.

| Question | Native sprites | Orthographic mesh |
|---|---|---|
| Fidelity | Warm outline, cream belly, brow, blush and curved fins are clear against the muted water. Three drawings distinguish the forms. | Stronger three-prong silhouette. The polygonal crest and planar bands look stiffer. The eye and lip lose contrast without a full outline. |
| Movement | Hinged fan and side fin with phase offset, direction squeeze, body bob, growth, meal and coin reactions. | Direction squeeze and shared reactions plus slight body yaw. The source has a looping fan animation. The combined Unity mesh is rigid and omits the Blender clip. |
| Rendering work | Three full-rect quads per fish plus a conditional cue. Roughly 6.7 MiB for five 512² uncompressed RGBA layers including mip chains before platform overrides. Alpha overdraw and texture switches need measurement. | One mesh and matte vertex-color material, 2,416 imported triangles. Opaque depth writes avoid transparent fin layers. Geometry and an eventual rig cost more vertex work. |
| Production effort | Two reusable fin layers and three body paths. Fast to revise the face. More angles and expressions cost additional drawings. | Required mesh generation, axis correction, color conversion, export and a custom shader. A reusable rig could amortize that work across variations. No time trial was run. |
| Evolution and upkeep | Shared pivots and event timing make side-view shape swaps cheap. Keep a single art source and atlas later if justified. | Current test scales one body. Changing silhouettes needs new geometry or shape keys, deformation checks and a tested export contract. |

Compare the [sprite](Screenshots/SunlitCove.png) and [mesh](Screenshots/GoldieMesh.png) at the same simulated instant. The sprite captures Goldie's expression better in this view. The current mesh lacks equivalent animation, so this is not a final verdict on 3D. Revisit after a device profile, player recognition tests and a rigged motion comparison.

## M1 · Rules and ownership

- The scene owns the composition root. A fixed 60 Hz simulation consumes tank-space commands. A saved random seed controls destinations. View updates, camera layout and animations cannot issue rewards. Single-species tuning lives in one ScriptableObject until a second species justifies splitting it.
- Pool limits are 16 pellets and 64 coins, with lazily reused renderers. The proposed playtest cap is 12 fish. The higher 30-fish target is a stress case. Input uses the project Input System actions and uGUI raycasts. Food is committed on tap release so a swipe that starts in empty water can collect safely.
- Keep the proposed prices, 45-second adult minimum and 8-second production interval. Add **one** first-meal coin per tank to test the early reward hypothesis. Evolution requires six total meals and 90 seconds. Meals still count when full. Hunger below or at 22% throttles production to 35%. No deaths or offline drain. A player below food cost can drop one free pellet when no food or coin remains.
- Three Goldies is a sandbox goal. The victory rule with a threat belongs to M2. Local JSON v1 includes currency, fish, active drops, reservations and timing. Save on pause and quit, every 20 seconds and after changes with a one-second write throttle. Invalid data falls back to a backup, then to a fresh tank. No accounts, cloud saves, backend, monetization or game analytics were added.
- The package identifier `com.aquahaven.prototype` is temporary (superseded by `com.cdkgames.aquahaven` in #33). Keep the final name and store identifiers open. Android and iOS allow landscape rotations. The mobile URP preset uses 0.8 render scale. The 60 FPS frame-rate request and >40% D1 objective are targets only.
