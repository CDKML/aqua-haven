# Backlog · 2026-12-13

## Next validation

- Before the next Play rollout, check the browser round trip from Settings in both modes on Android and review the [Data safety checklist](GOOGLE_PLAY_DATA_SAFETY.md) against the release bundle.

1. On a mid-range Android phone, launch cold, feed once, swipe across two falling coins, buy, suspend, resume, force-close and reload. Check interruptions, notches, both rotations and touch target sizes. Repeat with low currency.
2. Run the same 30-fish, 50-pickup workload on both views with identical camera, resolution and warmed shaders. Log CPU and GPU frame times, sustained thermals, allocations, texture memory, draw calls and overdraw. Compare with the 16.67 ms budget. Profile the mobile preset at native scale as well.
3. Observe first-time players without instructions. Time first tap, first collection, evolution and purchase. Check whether immediate purchases distract from feeding. A/B the `satedFishIgnoreFood` proposal: do players waste fewer pellets, and does growth slow? Check that the hunger bubble and coin pulse read at 64 px, and that the moving Lumi ring stays easy to use. Record recognition at 64 px. Explore a stronger tail silhouette, eye animation and a softer transition on direction changes.
4. Validate iOS on a Mac with the matching Unity iOS module, Xcode and hardware. Verify platform-specific save replacement and backup behavior.

## M2 validation and v2 order

- Next build an M2 APK. Compare matched fresh Classic and Ecosystem sessions on phones. Counterbalance order. Time the first helper purchase and first visible boost. Check whether players can explain the ring and deliberately lead Goldie into it. Observe missed taps when Koro arrives.
- M3 introduces Bloo and Chomper after the synergy test. M4 covers restoration and device profiling. M5 tests a single branching evolution.
- M6–7 cover onboarding, analytics, privacy and cohort analysis. M8 expands content if supported by the evidence.

## Proposal · A livelier tank (not approved)

A full tank (12 Goldies) is currently a dead end: buying stops, and income only grows through evolution. Candidates, roughly in order of fit with the roadmap:

1. **A full tank becomes a goal, not a wall.** Reaching capacity unlocks the M4 restoration objective. Spending coins on a scenery stage (plants, light, sand) raises capacity by 2–4 and visibly changes the tank.
2. **Release to the reef.** Release an evolved Goldie for a one-off reward and a small permanent bonus. This frees a slot, keeps buying meaningful and never takes a favourite fish without consent.
3. **Telegraphed events (M3).** Chomper visits, a current that pushes coins sideways, or a feeding frenzy where pellets count double. Each is bounded and recoverable.
4. **Ecosystem rhythm.** Lumi's lap already moves the hotspot. Next: a day/night cycle where Lumi's ring grows at night, or drifting plant food that competes with pellets.
5. **Fish personality.** Presentation first, per GAME_DESIGN: schooling near Lumi, resting on the sand when sated, chasing bubbles.

Pick one of 1–2 before M4. Item 3 is already M3.

## Adventure mode starvation (approved rule, not built)

Starvation death applies only in adventure mode and only to adventure-scoped fish. It comes after a longer, telegraphed grace period than the Cove's 10-second starving threshold. Persistent favourite fish are never lost. Build it with the M3 bounded encounter, with its own config values and EditMode tests for the warning-to-death timing.

## Mobile Kit (#315)

Proposed next step when a second game needs it — separate safe-area geometry and language fallback from the HUD. Verify Android vibration on hardware before adopting it.
