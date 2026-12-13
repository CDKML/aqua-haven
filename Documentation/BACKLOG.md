# Backlog · 2026-12-13

## Next validation

1. On a mid-range Android phone, launch cold, feed once, swipe across two falling coins, buy, suspend, resume, force-close and reload. Check interruptions, notches, both rotations and touch target sizes. Repeat with low currency.
2. Run the same 30-fish, 50-pickup workload on both views with identical camera, resolution and warmed shaders. Log CPU and GPU frame times, sustained thermals, allocations, texture memory, draw calls and overdraw. Compare with the 16.67 ms budget. Profile the mobile preset at native scale as well.
3. Observe first-time players without instructions. Time first tap, first collection, evolution and purchase. Check whether immediate purchases distract from feeding, and whether a full fish should accept more food. Record recognition at 64 px. Explore a stronger tail silhouette, eye animation and a softer transition on direction changes.
4. Validate iOS on a Mac with the matching Unity iOS module, Xcode and hardware. Verify platform-specific save replacement and backup behavior.

## After the loop is validated

- M2 introduces a clearly signaled Chomper and win, loss and restart flows. Recheck UI priority, pause, recovery and saturation under threat.
- M3 decides the production renderer after profiling. Improve the background layers, edge clipping, crowded fish separation, audio feedback, Goldie's hungry expression and animation parity. Test a dedicated 2D renderer only if profiling warrants it.
- M4–5 add a reviewed local event schema, onboarding experiments, consent and cohort analysis. Report next-UTC-day returns among eligible first-time players with sample size and uncertainty. Exclude test accounts.
- M6 and later cover further cast and environments after validation. Keep backend and commercial systems outside this slice.
