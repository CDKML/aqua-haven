# Upgrade progression (#53)

**Status: built (#114), values still to tune.** The owner asked for these upgrades on 2026-12-13 and for the shop on 2026-12-17. The upgrade shop sells everything below. The values and prices are starting points for the phone playtest. `CoveBalance` is the source of truth (`foodLimits`, `foodUpgradePrices` and one `UpgradeTrack` per helper upgrade), and this page mirrors it.

## Rules

- **Per tank, per mode.** Upgrades are bought with coins in that tank and saved with it. The Cove and Adventure (#29) each keep their own.
- **One level at a time,** in order. Each row shows the value *after* buying that level. Level 0 is what you get with the purchase or at the start.
- **First levels are cheap, later ones climb steeply** (#200), later levels cost about two to seven times the level before, so the shop lasts beyond one sitting. For scale, one adult Goldie makes 15 coins every 8 s, about 2 coins a second, and six adults make about 11 coins a second.
- **Each upgrade unlocks the next** (#322): level n of the second one in a tab needs level n of the first, and so on (`CoveBalance.UpgradeNeeds`). Food limit, then Richer food. Koro: Swim speed, Pickup time, then Landing sense (needs Pickup time 2). Lumi: Ring radius, then Coin boost. Bloo: Guard range, Recharge, then Shove power (needs Recharge 2). Momo: Notices hunger, Swim speed, then Rest between meals. Where the one before has fewer levels, its top level is enough. Levels bought before this rule stay.
- **What is still to come shows** (#333): tabs of helpers not owned yet are dim with a padlock, and their rows say what opens them.
- **Ceilings:** a fully upgraded helper must not play the tank for the player (#25). The last level is the ceiling.
- **No timers, no premium currency.** All upgrades cost coins earned in the tank.

## Koro, collector

At level 0 Koro waits until a coin touches the sand, then swims to it and spends a moment picking it up. Coins fall straight down, so where a coin will land is known as soon as it drops.

| Upgrade | Level | Value | Price | Unlock |
|---|---|---|---|---|
| **Landing sense** | 0 | Moves only once a coin is on the sand | — | Buy Koro (125) |
| | 1 | Swims to where a falling coin will land and waits under it | 2,000 | Koro owned |
| **Swim speed** | 0 | 4 units/s | — | Buy Koro |
| | 1 | 5 units/s | 150 | Koro owned |
| | 2 | 6.25 units/s | 500 | Speed 1 |
| | 3 | 7.5 units/s | 1,500 | Speed 2 |
| | 4 | 8.75 units/s | 4,000 | Speed 3 |
| | 5 | 10 units/s | 9,000 | Speed 4 |
| **Pickup time** (per coin) | 0 | 1 s | — | Buy Koro |
| | 1 | 0.75 s | 150 | Koro owned |
| | 2 | 0.5 s | 500 | Pickup 1 |
| | 3 | 0.3 s | 1,500 | Pickup 2 |
| | 4 | 0.2 s | 4,000 | Pickup 3 |
| | 5 | 0.1 s | 9,000 | Pickup 4 |

The tank is about 13 units wide, so at level 0 Koro crosses it in about 3 s, and at level 5 in about 1.3 s.

## Food

The player can only have a limited number of pellets in the water at once, one at the start (#114), so feeding a growing tank is a small struggle that each upgrade eases. Pips on the Feed button show the pellets left to drop. A drop over the limit is refused with no charge until a pellet is eaten or vanishes (see #52).

| Upgrade | Level | Value | Price | Unlock |
|---|---|---|---|---|
| **Food limit** (pellets in the water at once) | 0 | 1 | — | Start |
| | 1 | 2 | 25 | Second Goldie, or one grown up |
| | 2 | 3 | 50 | Food 1 |
| | 3 | 4 | 200 | Food 2 |
| | 4 | 5 | 600 | Food 3 |
| | 5 | 6 | 1,500 | Food 4 |
| | 6 | 8 | 3,500 | Food 5 |

**Richer food** (#322) keeps a Goldie full 1, 1.2, 1.45, 1.75, then 2.1 times as long, for 100, 450, 1,800 and 5,000. It needs fewer meals to grow, so growing up takes about as long.

Free food when the player has no coins still works at every level.

## Lumi, booster (from #25)

The playtest found the base ring too big, so level 0 shrinks it and upgrades grow it back.

| Upgrade | Level | Value | Price | Unlock |
|---|---|---|---|---|
| **Ring radius** | 0 | 2.5 units | — | Buy Lumi (100) |
| | 1 | 3.4 units | 120 | Lumi owned |
| | 2 | 4.3 units | 800 | Radius 1 |
| | 3 | 5.2 units | 3,500 | Radius 2 |
| **Coin boost** | 0 | +20% (+25% before #114) | — | Buy Lumi |
| | 1 | +25% | 120 | Lumi owned |
| | 2 | +30% | 500 | Boost 1 |
| | 3 | +35% | 1,500 | Boost 2 |
| | 4 | +40% | 4,000 | Boost 3 |
| | 5 | +45% | 9,000 | Boost 4 |

## Momo, feeder (#280)

| Upgrade | Levels | Prices | Opens |
| --- | --- | --- | --- |
| **Swim speed** | 1.8, 2.6, 3.6, 5 units/s | 200, 1,000, 4,000 | Momo owned |
| **Rest between meals** | 5, 3.5, 2, 0.8 s | 200, 1,000, 4,000 | Momo owned |
| **Notices hunger** (#295) | feeds at 32%, then 50% fullness | 400 | Momo owned |

## Bloo, guardian (#165)

| Upgrade | Values from level 0 | Prices | Unlock |
|---|---|---|---|
| **Guard range** | 1.8, 2.2, 2.6, 3 units | 150, 1,000, 4,000 | Bloo owned |
| **Recharge** | 4, 3.4, 2.8, 2.2 s | 150, 1,000, 4,000 | Bloo owned |
| **Shove power** | 2, 3 taps | 3,000 | Bloo owned |

## Restoring the tank

The three stages cost 120, 600 and 2,000 (2,720 in all) in every tank.

## Permanent upgrades (#332)

A restored adventure aquarium can begin again. The player picks one of three permanent upgrades, and all those chosen are there from the first second of every later round. Each aquarium has its own. The offer follows a fixed order, so nothing is left to chance, and what is passed over comes round again.

| Upgrade | Levels | Each level |
|---|---|---|
| Koro, Lumi, Bloo, Momo | 1 each | In the aquarium from the start |
| Savings | 3 | 250 more coins at the start |
| First shoal | 3 | One more Goldie at the start, already grown |
| Golden scales | 4 | Coins are worth 20% more |
| Big bellies | 3 | Fish stay full 25% longer |
| Strong taps | 2 | Each tap on Chomper counts as one more |

That makes 19 rounds with something to choose. Visitors start each round one step stronger, up to their usual limit, and Chomper takes up to 10 more hits. A plain restart keeps every upgrade and adds none. Rounds after the first set no best time.

`BalanceTests` plays them with a slow, tireless player: about 8 minutes for the first round, 7 for the fourth and 5 for the ninth, with no Goldie lost.

## Totals

| Group | Levels | Total price |
|---|---|---|
| Koro | 11 | 32,300 |
| Food | 10 | 13,225 |
| Lumi | 8 | 19,540 |
| Bloo | 7 | 13,300 |
| **All** | **36** | **78,365** |

The old prices came to 7,615 for 26 levels. `CurveTests` plays a steady, tireless player in the Cove: the whole shop takes 42 minutes (37 before #322), against under 10 before, while the first upgrade still comes in the first minutes (2.5). Real players are slower. Levels already bought keep their value.

## Later (not priced)

- Koro: prefers coins that are about to vanish over the nearest one.
- Tank: more room for Goldies, depending on #8.
