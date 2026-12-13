# Unity technical architecture (proposed)

Unity 6, URP, C#, Input System, uGUI. Android first. Choose exact editor version based on existing project or installed compatible LTS; record packages and versions. Do not require external paid assets. Rendering decision pending: sprite-based URP 2D versus orthographic 3D URP with matte toon materials. Keep simulation independent of rendering so both can be tested.

## Structure
```
Assets/AquaHaven/
  Runtime/{Core,Simulation,Creatures,Economy,Input,Presentation,Persistence,UI}
  Editor/
  Content/{Species,Levels,Prefabs,Art,Audio}
  Scenes/
  Tests/{EditMode,PlayMode}
```
Use assembly definitions where useful. One bootstrap composition root; scene-local services. No uncontrolled singleton proliferation. ScriptableObjects immutable runtime definitions: SpeciesDefinition (id, cost, hunger, growth, speed, production, role), LevelDefinition (bounds, starting population, objectives, events), balance settings. Runtime state plain serializable types with stable IDs.

## Systems
- AquariumSimulation: explicit tick, bounds, spawn registry, game state. Separate authoritative state from visual transforms. Pause stops game simulation.
- FishAgent: FSM Swim -> SeekFood -> Eat -> Swim; Hungry/Starving flags; Flee threat override; dead/removed terminal. Food reservation prevents double consumption; deterministic tie-breaker. Steering via target velocity, soft bounds and optional separation. No rigidbody requirement for fish.
- FoodSystem: pooled pellets, expiration, reservations; spatial grid if profiling justifies. EconomyService: integer coin balance, validated atomic spend/earn, event notifications. CoinSystem: pooled pickups, fall, expiration, collect exactly once. Shop/UI delegates to economy, never mutates balance directly.
- ThreatDirector: scripted wave timing, spawn warning, target selection, tap damage, defender cooldown; level objective and victory/defeat states.
- InputRouter: touch/mouse, UI hit-test first, world hit priority enemy/coin/food placement, drag pickup without duplicate triggers. Convert screen to world consistently for selected camera. Safe-area HUD.
- Presentation: view adapters for sprite or 3D mesh, animation states, pooling reset, audio/VFX triggered by domain events. Orthographic camera fits bounds at different aspects.
- Persistence: versioned JSON under persistentDataPath, stable species IDs, atomic temp-file replacement with backup, validated load/migration. Save at milestones and application pause. MVP local only. Do not punish offline absence; cap offline reward if introduced and handle clock changes.

## Performance targets (proposed)
60 FPS on representative mid-range Android at 30 fish + 50 pickups; 30 FPS fallback if necessary. Profile real device before scaling. Avoid per-frame LINQ/allocations, repeated Find calls, excessive physics contacts and transparent overdraw. Pool food/coins/VFX, atlas sprites or reuse materials, cap particles. No optimization claims until measured.

## Tests
EditMode: spend insufficient funds, exact-once collection, hunger/growth, food reservation, bounded movement, save/load roundtrip and invalid data. PlayMode: touch routing, fish purchase, first feeding/coin, pause, win/lose, pool reset, aspect/safe area, restart. Device: frame pacing, memory, thermal behavior, visibility and touch accuracy. Record actual results.

## M2–M6 additions (v2)
- Add local AuraSystem with configurable radius, strongest modifier per type, and deterministic simulation tick ordering. Production progress accumulates at adjusted rate; no duplicate payouts on aura transition. Keep presentation indicators event-driven. Koro calls CoinSystem.TryCollect using the same stable pickup ID and atomic validation as touch.
- Tests: aura enter/exit, strongest modifier, pause, pooled state reset, Koro/player same-tick collection, no duplicate food, unchanged baseline when synergy disabled. Profile spatial queries before introducing a grid.
- Add bounded ThreatDirector encounter and defender cooldown in M3; restoration objective state in M4; evolution branch stable IDs in M5; persistence migration and telemetry in M6. Save restoration and branch state; never simulate offline starvation.
- Keep experiment variant configurable and logged. No backend required until privacy and analytics design is reviewed.
