# Game design

## Pillars
1. A living tank: creatures have visible needs, personality, growth and meaningful roles.
2. Satisfying active loop: feed, collect, reinvest, defend, unlock.
3. Cozy between threats: calm environment, controlled bursts of chaos.
4. Visible progress: richer tanks and a collection worth returning to.

## Core loop
Tap empty water to drop food; fish detect and seek it. Feed to sustain hunger and advance growth. Mature producers periodically spawn coins that fall; tap or drag to collect. Spend coins to buy fish, improve feeding and unlock the next objective. Periodic enemies interrupt the loop; tap to repel, with defenders assisting. Complete a tank-specific objective to progress. A persistent collection and decor layer is a later feature.

Touch priority: UI > enemy > collectible > empty water. Long press inspect is optional; do not make basic interactions depend on it. No pinch-to-zoom in MVP. Provide enlarged touch targets and avoid accidental food drops when swiping coins.

## Prototype balance (proposals, tune in playtests)
| Parameter | Initial value |
|---|---:|
| Starting coins | 100 |
| Initial Goldie | 1 juvenile |
| Food pellet | 5 coins |
| Goldie purchase | 75 coins |
| Food lifetime | 12 s |
| Hunger drain full-to-empty | 75 s |
| Food restore | 35% |
| Juvenile to adult | 3 successful feeds, minimum 45 s |
| Adult coin spawn | every 8 s, worth 15 |
| Coin floor lifetime | 10 s |
| First enemy | after 150 s, telegraphed 3 s |
| Enemy health | 8 taps, with cooldown to prevent accidental bursts |
| Victory | survive first enemy and own 3 living Goldies |

Prevent softlocks: guarantee first food and early rewards; free recovery pellet if no coins and no reachable income; restart without penalty. Hunger initially causes reduced production and a clear warning; test whether starvation death belongs in adventure only. Offline tank never loses fish. Values above are hypotheses, not established design.

## Modes
MVP: one short adventure level. Later: campaign, persistent virtual aquarium, challenge, survival, sandbox. Breeding/genetics, rare variants, bosses and additional biomes are post-validation. No multiplayer in initial scope. Avoid forced ads, energy gates and pay-to-win; cosmetic or premium unlock options later, not implemented in MVP.
