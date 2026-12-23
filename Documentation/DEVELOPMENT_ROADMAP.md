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

## Milestones at a glance

| Milestone | Scope | Where it stands |
|---|---|---|
| M0 | Unity setup and Goldie rendering comparison | Prototype built. Rendering choice is provisional pending device profiling. |
| M1 | Feed, grow, collect and buy | Playable in Sunlit Cove. First-time phone usability still needs validation. |
| M2 | Goldie, Lumi and Koro teamwork | Playable. The Classic versus Ecosystem phone comparison is open. |
| M3 | Chomper, Bloo and Adventure recovery | Chomper and Bloo play in the Cove. Adventure starvation, recovery and encounter validation are the remaining focus. |
| M4 | First habitat restoration | Planned after the first encounter and recovery pass. |
| M5 | One branching evolution choice | Proposed after the ecosystem and restoration checks. |
| M6 | Save, onboarding, return and analytics | Local saves and onboarding are in place. Funnel and return measurement are planned. |
| M7 | Android closed test and soft launch | Planned once the build is stable on phones and the first-session flow is measurable. |
| M8 | More species and biomes | Scope depends on what the earlier playtests show. |

## M0–M2 · Validate the playable Cove

- **M0 · Rendering and tooling.** Keep the same Cove camera for the layered-sprite and Goldie mesh comparison. Sprites are the current default. Record a final rendering decision after the Android profile in M4. [Rendering decisions](DECISIONS.md)
- **M1 · Core loop.** A new player should be able to feed, grow a Goldie, collect a coin by tap or swipe, and spend coins on another fish. Verify the flow unaided on a phone, including low funds, pause, and save reload. [Game design](GAME_DESIGN.md)
- **M2 · Creature teamwork.** Compare fresh Classic and Ecosystem runs in both orders. Record time to first helper purchase and first visible boost. Check whether players can explain Lumi’s ring, guide a Goldie into it, and understand when Koro collected a coin. Keep the existing check that a coin can only pay out once. [Android comparison](https://github.com/CDKML/aqua-haven/issues/3)

## M3 · Finish the first Adventure encounter

The Cove already has Chomper’s warning and tap feedback, Bloo’s defense, and the Undertow transition. Use those mechanics as the starting point for Adventure, where Chomper stays until driven off and each mode keeps its own save. [Bloo presentation](https://github.com/CDKML/aqua-haven/issues/49) · [Prototype decisions](DECISIONS.md)

- **Encounter HUD.** Finish health pips, the first affordable Bloo prompt, and the priority between urgent hunger and encounter hints. Check the layout at standard and wide phone sizes. [Encounter HUD](https://github.com/CDKML/aqua-haven/issues/46)
- **Starvation and rescue.** Give Adventure-scoped fish an escalating warning and a configurable grace period. A successful bite can rescue the fish. Persistent fish remain safe, and the timer advances only during play. [Adventure starvation](https://github.com/CDKML/aqua-haven/issues/7)
- **Recovery.** Show the retry screen only when no fish remain and the player cannot afford another Goldie. Otherwise keep the tank playable. Check free food when the existing recovery rule applies, and verify that save and reload mid-encounter restores a usable state. [Encounter recovery](https://github.com/CDKML/aqua-haven/issues/6)
- **Phone playtest.** Verify that players notice the warning with sound muted, can tell what their taps did, understand how Bloo changes the outcome, and know how to recover. Listen for the key cues on the phone speaker and record the results. [Phone playtest](https://github.com/CDKML/aqua-haven/issues/50) · [Audio checks](https://github.com/CDKML/aqua-haven/issues/47)

## M4–M5 · Give the first Adventure a payoff

- **M4 · Restore Sunlit Cove.** Choose the first restoration trigger after the encounter and resolve how a full tank affects progression. Build one before-and-after scenery stage that adds plants or ruins at the edges while keeping roughly 65–75% of the tank open for swimming. Check that the reveal is obvious at phone size and survives a reload. [Restoration](https://github.com/CDKML/aqua-haven/issues/13) · [Full-tank decision](https://github.com/CDKML/aqua-haven/issues/8)
- **M4 · Profile the tank.** Compare the same 30-fish, 50-pickup workload on Android with the same camera and resolution. Record CPU and GPU frame times, memory, thermals and draw calls against the 16.67 ms frame budget. Use the results to settle the rendering path. [Android device profile](https://github.com/CDKML/aqua-haven/issues/11)
- **M5 · Test one adult evolution choice.** Choose a small branch experiment from the Royal, Swift and Guardian proposals. Explain the trade-off before the player commits, give the result a distinct appearance, and check that the choice persists on reload. Observe whether players can explain why they picked it. [Evolution design](GAME_DESIGN.md#evolution-and-ownership-after-synergy-validation) · [Progression proposals](PROGRESSION.md)

## M6–M8 · Measure and expand

- **M6 · First session and return.** Validate save migration and recovery, especially through app interruptions. Observe first feed, first coin, first synergy, first encounter and restoration. Start with local event logging and review consent and privacy before collecting production analytics. Use the established definitions for return metrics. [Retention strategy](RETENTION_STRATEGY.md)
- **M7 · Test on Android.** Distribute a versioned test build, confirm installs and updates work, and compare sessions on target devices. Track crashes, frame pacing, touch errors and where players stop. Report D1 and D7 with cohort sizes and uncertainty. Treat the existing retention targets as hypotheses. [Android release workflow](RELEASING.md) · [Validation results](TEST_RESULTS.md)
- **M8 · Extend the ecosystem.** Choose the next species or biome based on the playtest findings. Momo joined in 0.2.1. Sera is a candidate, alongside later habitats. Prioritize an addition that gives players a new reason to combine creatures or restore a tank. [Character design](CHARACTER_DESIGN.md) · [Backlog](BACKLOG.md)
