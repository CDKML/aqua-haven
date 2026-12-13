# Prototype decisions · 2026-12-13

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
- The package identifier `com.aquahaven.prototype` is temporary. Keep the final name and store identifiers open. Android and iOS allow landscape rotations. The mobile URP preset uses 0.8 render scale. The 60 FPS frame-rate request and >40% D1 objective are targets only.
