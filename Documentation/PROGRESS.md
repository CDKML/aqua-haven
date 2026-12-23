# Progress · 2026-12-13

## 2026-12-17 · Google Play privacy

Added Pause → Settings → Privacy Policy to the shared HUD. The [Data safety checklist](GOOGLE_PLAY_DATA_SAFETY.md) covers the internal bundle and local changes. Existing installations need a new build to see the button.

## Upgrade shop (#114, #25)

- Food starts at **one pellet** in the water at a time. Six food upgrades raise it slowly to 8 (25 to 380 coins). Pips on the Feed button show how many pellets you can still drop.
- The **Upgrades** button above Feed opens the shop once anything is on sale, and shows a gold dot while you can afford something. The tank holds still while the shop is open.
- Tabs: **Food**, plus **Koro** (swim speed, pickup time, landing sense) and **Lumi** (ring radius, coin boost) once owned. Lumi now starts with a smaller ring and +20%, and grows from there.
- On an older HUD prefab run **AquaHaven → Install Upgrade Shop** once. It replaces the food chip of #54.
- Decisions and values: [DECISIONS.md](DECISIONS.md#upgrade-shop-and-food-from-one-pellet-114-25), [PROGRESSION.md](PROGRESSION.md).

## Playtest feedback round

- Lumi drifts slowly around the upper middle of the tank, and its ring moves with it. After purchase its button shows the coins Lumi has added: `+N coins`. Lumi and Koro are limited to one each per tank.
- Fish show hunger:
  - a faint bubble when peckish (below 50%)
  - a full, bobbing bubble when hungry (22% or less)
  - a cooler, muted body as they empty

  Feed fish that show a bubble.
- A fish left empty for 10 seconds starves: it tips 35° nose-down and sags, its body pulses dark and dull, its food bubble turns red, and it slows its fins and wanders at half speed until fed (#69). Nothing dies in the Cove.
- Buying Lumi flashes its ring and makes Lumi hop. The ring keeps its size: Lumi boosts strength, not range. While a Goldie is inside, the ring glows and that Goldie's fins beat faster.
- Coins on the sand pulse during their last 3 seconds; with reduced motion they fade instead.
- The ambience is a new underwater aquarium bed. The [preview](CovePreview.wav) uses it.
- Pause menu: `Motion: Full` / `Motion: Reduced` with an explanation, plus **Save & exit**.
- At 12 Goldies the buy button reads "Full".
- Tune in [Sunlit Cove.asset](../AquaHaven/Assets/AquaHaven/Content/Levels/Sunlit%20Cove.asset): Lumi roam and lap time, hunger bands, the sated-fish toggle (a proposal), and the coin warning length, rate and dim level. The asset lists these fields only after Unity re-saves it; until then the code defaults apply.

## Sunlit Cove audio

Open [AquaHaven.mixer](../AquaHaven/Assets/AquaHaven.mixer) in Unity. The four groups feed Master independently. Adjust their faders during playback. The scene's Sunlit Cove → Cove audio object holds the cue assignments. Rebuilding the scene also recreates these bindings. On an older saved scene use **AquaHaven → Install Cove Audio** once outside Play Mode.

| Group | Sounds |
|---|---|
| Ambient | Shallows, a 20-second seamless aquarium bed: muffled water, soft filter hum, air-stone bubbles |
| SFX | Pellet drop, nibble, collection, growth, Lumi link and Koro shell accent |
| UI | Pause and resume, successful and unsuccessful purchases |
| Music | Looping source ready for a track, currently silent |

The [eight-second preview](CovePreview.wav) mixes the original WAVs offline. Run [audio.py](../ArtSource/audio.py) with Python 3 to regenerate them. Four OGG files come from [Kenney Interface Sounds 1.0](https://kenney.nl/assets/interface-sounds) under [CC0](../AquaHaven/Assets/AquaHaven/Content/Audio/License.txt). The project keeps the supplied license. The preview excludes those UI and shell accents.

## M2 · Sunlit Cove ecosystem

The project uses the v2 design and the AquaHaven name. Open **AquaHaven/** in Unity 6000.3.15f1 and play [Sunlit Cove](../AquaHaven/Assets/AquaHaven/Scenes/SunlitCove.unity). Tap water or **Feed**. Collect by tap or swipe and buy fish with **+ Goldie**. Three meals and 45 seconds yield an adult, six meals and 90 seconds yield the evolved form. Pause for restart, reduced motion or development controls.

Once an adult appears, the goal bar becomes the helper shop. Save 100 coins for Lumi and 125 for Koro. Lead Goldie into the dotted ring with food and watch for mint chevrons. Let a coin settle and watch Koro scuttle over. Tap an owned helper's HUD button for a reminder.

Set **Variant** before Play on [Sunlit Cove.asset](../AquaHaven/Assets/AquaHaven/Content/Levels/Sunlit%20Cove.asset) to compare Ecosystem and Classic. The latter uses a separate local save. Inspect the same asset to tune helper prices, radius, rate bonus, speed and pickup interval. Regenerate the four placeholder PNGs with `pwsh -Sta -File ArtSource/Draw.ps1 -HelpersOnly`. No new packages or MCP connections. The earlier APK is M1 only.

## M0/M1 history

M0 and the M1 loop are playable in [Sunlit Cove](../AquaHaven/Assets/AquaHaven/Scenes/SunlitCove.unity). An ARM64 Android development APK was built and its signature verified. The handover had seven design documents, four reference PNGs, a ZIP, README and AGENTS. No Unity project, Blender scene or Git checkout was present. Local Git checkpoint `00a94cd` preserves the brief and `6553977` records the template. The original ZIP stays local. A separate v2 handover appeared during the build and remains outside this implementation.

| Step | Files and result | Validation and remaining work |
|---|---|---|
| M0 setup | `AquaHaven/Packages`, `ProjectSettings`, `Assets/Settings` and Editor scene builder. Installed Unity 6000.3.15f1, Universal 3D template 17.0.14, resolved URP 17.3.0, Input System 1.19.0, uGUI 2.0.0, Test Framework 1.6.0. | Project creation, import, shader compilation, landscape settings and build scene checked. Android SDK, NDK and OpenJDK present. iOS build module absent. |
| M0 art | `ArtSource/`, `Content/Art/` and `Content/Prefabs/`. Original vector layers and a Blender 5.3.0 mesh share one gameplay camera. [Background source and prompt](../ArtSource/SunlitCove.md). | Blender render and FBX imported, facing corrected, [Unity captures](TEST_RESULTS.md) reviewed. [Provisional comparison](DECISIONS.md) awaits hardware measurements. |
| M1 rules | `Runtime/Core`, `Simulation`, `Persistence`, `Content/Levels` and `Tests/EditMode`. Autonomous swimming, reservation, eating, hunger, growth, production, collection, shop and versioned save. | Eight EditMode tests passed. Next check mobile suspension and save recovery on hardware. |
| M1 presentation | `Runtime/Input`, `Presentation`, `UI`, `Scenes`, `Tests/PlayMode` and `Tools/Validate.ps1`. Touch and mouse, coin arc, fin lag, heart and hunger cues, contextual guidance, safe-area HUD, motion setting, pause, restart and debug controls. | Three Play Mode tests passed. Next run the [device and playtest checklist](BACKLOG.md). |

All paths under Content, Runtime, Scenes, Editor and Tests are relative to `AquaHaven/Assets/AquaHaven/`. Neither Unity nor Blender MCP was exposed. Used the installed Unity CLI 1.0.1 and batch Editor, plus Blender in background mode. The CLI advertised 1.3.0. No user tools were upgraded. Unity resolved its template packages on first import. No new cloud project, identity, login or terms acceptance. The template retains its engine diagnostics setting. There is no gameplay telemetry.

## Reproduce

Open the project and scene as above. The ordinary play workflow requires no generation. The balance asset exposes prices, capacity, speed, nutrition, lifetimes, age and meal thresholds. In development builds pause to switch Goldie view or playback rate. Editor Play Mode also exposes Debug Speed on the Sunlit Cove root. Resume to see movement. The main save is `sunlit-cove.json` under Unity's persistent data directory with a `.bak` fallback. Tests isolate their data.

With the Editor closed, run from the repository root on Windows in PowerShell 7.

```powershell
pwsh -File Tools/Validate.ps1
pwsh -File Tools/Validate.ps1 -Android
```

The first command runs both test suites and writes reports, logs and camera captures under the ignored `Local/` directory. The second includes a local Android development build. Pass `-Editor` to specify another path to the same Editor version.

For art or scene regeneration only, preserve manual changes first. The following commands regenerate owned outputs, including the scene, prefab connections, generated mesh, materials and build-scene list. The background is already tracked and the balance asset is preserved.

```powershell
pwsh -Sta -File ArtSource/Draw.ps1
& "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" --background --factory-startup --python-exit-code 1 --python ArtSource/Blender/goldie.py
pwsh -File Tools/Validate.ps1 -RebuildScene
```

The Blender script starts from an empty factory file in a separate process. It saves [Goldie.blend](../ArtSource/Blender/Goldie.blend), [a transparent still](../ArtSource/Blender/Goldie.png) and the static [test FBX](../AquaHaven/Assets/AquaHaven/Content/Art/Goldie/Goldie.fbx). The vector script uses Windows WPF. Blender is unnecessary to run the committed Unity project.

## Mobile Kit (#315)

Added a [project map](PROJECT_MAP.md) and [standalone Unity package](../Reusable/README.md) with local records, daily gifts, layered music and optional Android vibration.
