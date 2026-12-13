# Validation · 2026-12-13

## Audio starter mix

Unity 6000.3.15f1 passed 14 EditMode and 5 Play Mode tests in an isolated copy under Local/AudioCheck. AudioRoutesAndCues checked four output assignments, mixer identity, loop length, pause and gameplay balance while invoking playback. The offline preview peaked at 0.344 before WAV scaling. These checks do not measure perceived loudness, device latency or speaker playback.

## M2 · Ecosystem

Unity 6000.3.15f1 on Windows passed **14/14 EditMode and 4/4 Play Mode** tests. The first helper click test ran before the new buttons registered with the canvas. Waiting for the canvas pass fixed the timing. The rerun passed the full Play Mode suite without C# or shader errors.

- A controlled 2,520-tick run held one well-fed adult in range for 42 simulated seconds. Classic produced 5 coins, Ecosystem produced 6 and Koro caught 5 by the cutoff. The configured 25% progress bonus is continuous. Counts depend on the observation window.
- Covered range boundary, entry, exit, retained progress, strongest-only overlaps, frozen pause and cooldown, airborne exclusion, one-second pickup limit, both player/Koro claim orders and stale IDs after reuse.
- The [1600 × 900 Play Mode capture](Screenshots/Ecosystem.png) uses a seeded adult and 300 coins. Virtual mouse clicks purchased Lumi and Koro for 225 total. Koro's pickup credited 15 once, bringing the wallet to 90 before another feed. The test accelerated simulation ticks and held the scene for capture. Existing touch and mouse regressions passed.
- All ten installed handover Markdown files were hash-checked against v2. The Android package below predates M2. Physical device behavior, unassisted discovery time and retention remain unmeasured.

## M0/M1 · Editor and gameplay

Unity 6000.3.15f1 on Windows. The final scene generation and both test runs completed with no reported C# compilation or shader errors. `Tools/Validate.ps1` runs the full suites and regenerates local NUnit XML. Reports and raw machine logs stay out of Git.

| Run | Result | Coverage |
|---|---|---|
| EditMode | 8 passed, 0 failed | Exact-once pickup, insufficient funds, meals and age gates, hunger, reservation tie, recovery after expiry, floor coin reuse, deterministic movement and bounds over 6,000 steps, pause, JSON round-trip, invalid data and backup recovery. |
| PlayMode | 3 passed, 0 failed | Real scene and Input System virtual mouse and touchscreen. Food tap, 100 → 95 → 110 → 35 coin sequence, purchase, HUD priority, pause, resume, quick feed, confirmed restart, swipe without a second food purchase, accelerated growth and render comparison. |
| Blender | Passed visual prototype checks | Source reopened. Outer fan Z rotation at frames 1, 7, 13, 19, 25 was 0, +0.384, 0, −0.384, 0 radians. Blender counted 2,732 triangles. Unity combined the imported mesh into 2,416 triangles with 4,986 painted vertices and corrected reversed X. |

The initial shader used a reserved argument name. The color pass also needed the explicit URP core color include. The first virtual-device runs hit the water rectangle but the click action read zero. The scene now binds the shared project actions, and the runner routes simulated devices to the game view, advances input updates and restores settings afterward. Both tests exercise actual UI event delivery.

## Captures

These are Play Mode camera renders of a seeded gameplay test with real HUD, a juvenile and an adult. The test advances the fixed clock and holds the tank still for matched views. They are desktop render targets. Hardware performance and physical touch accuracy remain unmeasured.

- [Sunlit Cove · native sprites at 1600 × 900](Screenshots/SunlitCove.png)
- [Same instant · orthographic mesh](Screenshots/GoldieMesh.png)
- [Wide · 2200 × 900](Screenshots/Wide.png)
- [Small · 848 × 477](Screenshots/Phone.png)
- [Pickup feedback](Screenshots/Pickup.png)
- [Pause and development controls](Screenshots/Paused.png)

The written palette, quiet center and sparse amphora and arch guided comparison with [the gameplay sheet](References/GameplayMockup.png). The juvenile remains distinguishable at approximately 64 pixels wide, with softer facial detail. The background stretches horizontally on ultrawide screens. The mesh lacks the drawn outline. A subjective review of the sprite view rates palette and readability 4/5, composition 4/5, character expression 3/5, animation 3/5 and HUD finish 3/5. These are internal observations, independent of user playtesting.

## Android build

The batch Editor returned success and logged `Build Finished, Result: Success.` The local development artifact is `AquaHaven/Builds/AquaHaven.apk` (45,973,868 bytes, intentionally ignored by Git). Android SDK build-tools 36.0.0 reported package `com.aquahaven.prototype`, version 0.1.0, minimum API 25, target API 36 and `arm64-v8a`. The app is debuggable. APK Signature Scheme v2 verification exited 0 with one signer.

SHA-256 `58604D374143C6BF4D586A80D95257A3708F2BE0E8DFC33C693693724F398AE2`

Unity warned about stripped unused terrain shader passes and rate limiting on an Editor build event. The sprite, UI and Goldie shaders compiled. The development manifest includes INTERNET permission. Review diagnostics and permissions before distributing any release.

## Open checks

No physical phone or iOS run, mobile frame-time trace, long thermal test, 30-fish stress run, analytics cohort or D1 measurement. Offline growth, threats, audio and a level-ending victory were outside this pass.
