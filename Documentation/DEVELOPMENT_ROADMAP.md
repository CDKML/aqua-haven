# Development roadmap v2

Milestones are ordered by dependency. Acceptance criteria are proposed.

## Sunlit Cove in pictures

| M1 · Feed, grow, collect | M2 · Creature teamwork |
|---|---|
| ![Sunlit Cove gameplay with young and adult Goldies, food and a coin](Screenshots/SunlitCove.png) | ![Lumi's ring boosts Goldie while Koro collects a coin on the sand](Screenshots/Ecosystem.png) |
| Feeding grows Goldie. Adult fish produce coins to spend on the tank. | Lumi boosts nearby Goldies and Koro collects settled coins. |

| M3 · Bloo defends the tank | M3 · Adventure starvation mockup |
|---|---|
| ![Bloo repels Chomper while guarding Goldie in Sunlit Cove](Screenshots/BlooInGameShove.png) | ![Phone-size concept with a countdown above an at-risk Goldie](References/AdventureStarvationWarning.png) |
| In-game capture of Bloo's shove and protection ring. [Bloo presentation](https://github.com/CDKML/aqua-haven/issues/49) | Staged phone mockup of the feeding warning. The countdown illustrates the layout. [Adventure starvation](https://github.com/CDKML/aqua-haven/issues/7) |

## Milestones

| Milestone | Work | Acceptance |
|---|---|---|
| M0 | Inspect Unity/MCP, test scene, Goldie visual experiment | Compiles or blocker recorded; 2D/2.5D comparison plan |
| M1 | Feeding, swimming, growth, coins, purchase, HUD | Unassisted feed-grow-collect-buy loop; atomic economy; touch/mouse tests |
| M2 | Goldie + Lumi + Koro synergy | Visible support radius/boost; no stacking exploit; collector and player cannot double collect; compare classic baseline |
| M3 | Bloo + Chomper encounter | Clear warning, responsive taps, defense changes outcome, restart/recovery, no persistent fish loss |
| M4 | First habitat restoration and visual slice | Visible before/after; actual phone UI, audio/VFX, rendering decision and device profile |
| M5 | One branching evolution | Meaningful balanced choice with distinct appearance; comprehension test |
| M6 | Save, onboarding, return experience, analytics | Versioned save/reload; no offline punishment; funnel and D1 cohort instrumentation; privacy review |
| M7 | Android closed test/soft launch | Device stability, comparative playtests, store creative and retention baseline with uncertainty |
| M8 | Expand species/biomes | Only after evidence supports core differentiation and retention; prioritize observed needs |

## Next up

Finish the Adventure presentation and recovery work, then playtest the encounter on a phone. M4 follows with the first visible restoration of Sunlit Cove. [Encounter HUD](https://github.com/CDKML/aqua-haven/issues/46) · [Recovery](https://github.com/CDKML/aqua-haven/issues/6) · [Phone playtest](https://github.com/CDKML/aqua-haven/issues/50) · [Habitat restoration](https://github.com/CDKML/aqua-haven/issues/13)
