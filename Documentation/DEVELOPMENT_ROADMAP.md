# Development roadmap

Milestones are ordered by dependency rather than calendar estimates. Scope and thresholds are proposed. Do not advance to content production until the prototype is fun and stable.

| Milestone | Work | Acceptance |
|---|---|---|
| M0 — setup | Inspect repository/MCP; create project if needed; document versions; camera and test scene; Goldie visual experiment | Project opens/compiles or blocker documented; 2D vs 2.5D comparison plan; reference images accessible |
| M1 — core | Goldie movement, hunger, pellets, eating, growth, coin spawn/collect, purchase, HUD | Complete feed -> grow -> collect -> buy loop using touch and mouse; economy tests pass; no duplicate pickups |
| M2 — first level | Sunlit Cove background, simple Chomper, win/lose/restart, pause | Playable beginning-to-end level, clear warnings, no softlocks |
| M3 — visual slice | Finalize Goldie, basic VFX/audio, prototype Bloo, actual phone UI, one screenshot | Readable at phone scale, consistent art direction, device performance measured, rendering path confirmed |
| M4 — onboarding | Tutorial pacing, local persistence, analytics schema, small usability tests | New player can play without verbal help; measured funnel; save/reload works |
| M5 — closed test | Android build, retention cohort instrumentation and privacy review | Real device stability and cohort baseline; iteration priorities based on evidence |
| M6 — expand | Add remaining cast, collection, decor, next biome | Only after core loop validation; feature-specific acceptance tests |

## First work session checklist
1. Inventory files and git status; verify MCP tools and versions.
2. Create/locate project and scene; set landscape camera and input; use placeholder visuals if needed.
3. Implement minimal simulation and economy with tests.
4. Add Goldie and one pellet/coin prefab; verify loop.
5. Create or script one Blender Goldie visual prototype if possible; import and compare with reference.
6. Report changes, test results, screenshot if available, known limitations and next milestone.

## Explicit non-goals for first slice
No all-biome production, genetics, multiplayer, cloud backend, IAP, paid ads, full collection UI, elaborate offline economy, or six polished character rigs. No guaranteed retention claim. No automatic transfer of the original ChatGPT session; this pack is the handover.
