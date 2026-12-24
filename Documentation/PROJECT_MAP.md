# Where to work in AquaHaven

Open [AquaHaven](../AquaHaven) in Unity. Start a different game from the [Mobile Kit](../Reusable/README.md). Keep new reusable code independent of this game's scenes, names and economy.

| Task | Start here | Keep with AquaHaven |
| --- | --- | --- |
| Game flow | [Core](../AquaHaven/Assets/AquaHaven/Runtime/Core) | CoveGame, mode progression, missions and balance |
| Gameplay rules | [Simulation](../AquaHaven/Assets/AquaHaven/Runtime/Simulation) | Fish, enemies, feeding, synergy and encounter rules |
| Save compatibility | [Persistence](../AquaHaven/Assets/AquaHaven/Runtime/Persistence) | Tank schema, migrations and old saves |
| Input and layout | [Input](../AquaHaven/Assets/AquaHaven/Runtime/Input), [UI](../AquaHaven/Assets/AquaHaven/Runtime/UI) and [Words](../AquaHaven/Assets/AquaHaven/Runtime/Words) | Tank coordinates, menu flow and translations |
| Rendering and audio | [Presentation](../AquaHaven/Assets/AquaHaven/Runtime/Presentation) and [Content](../AquaHaven/Assets/AquaHaven/Content) | Sprites, prefabs, mixes and cues |
| Source art and exports | [ArtSource](../ArtSource) and [Documentation](.) | Original project art, references and store materials |
| Verification and releases | [Tests](../AquaHaven/Assets/AquaHaven/Tests) and [Tools](../Tools) | Build numbers, app IDs, signing configuration and Play declarations |

## Reuse decisions

The [package](../Reusable/com.cdkgames.mobile) adapts Core/BestTimes, Core/DailyShell, Presentation/CoveAudio and Presentation/Haptics. It is a standalone starting point. Changes here do not automatically reach shipped games.

Before migrating AquaHaven, compare the existing numeric level keys with stable IDs, preserve daily dates relative to 2020, pending coins and the displayed keepsake, and check warning fades, pause and ducking on device. Keep isolated runs free of real saves. Ship migration tests before removing any original implementation.

For the next extraction, start with safe-area layout and language fallback once a second game's requirements are known. Separate screen geometry from HUD artwork and language selection from the word tables. Leave Play Games, Android updates and telemetry out until the receiving app has its own IDs, consent decisions and release checks. Keep signing material outside source control.

Legacy folders and handover archives stay in place until their owners verify what can be archived. The live game project is under AquaHaven, and the root VERSION applies only to that game.
