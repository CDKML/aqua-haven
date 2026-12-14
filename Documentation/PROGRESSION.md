# Upgrade progression (#53)

**Status: proposal.** The owner asked for these upgrades on 2026-12-13. The values and prices below are starting points, to be tuned in the phone playtest. Once upgrades are built, the `ProgressionTable` ScriptableObject becomes the source of truth and this page mirrors it.

## Rules

- **Per tank, per mode.** Upgrades are bought with coins in that tank and saved with it. The Cove and Adventure (#29) each keep their own.
- **One level at a time,** in order. Each row shows the value *after* buying that level. Level 0 is what you get with the purchase or at the start.
- **Prices roughly double per level,** so upgrades keep pace with income without flooding the early game. For scale, one adult Goldie makes 15 coins every 8 s, about 2 coins a second, and six adults make about 11 coins a second.
- **Unlocks:** an upgrade appears only once its helper is owned and the earlier level is bought. Nothing is shown before it can be bought.
- **Ceilings:** a fully upgraded helper must not play the tank for the player (#25). The last level is the ceiling.
- **No timers, no premium currency.** All upgrades cost coins earned in the tank.

## Koro, collector

At level 0 Koro waits until a coin touches the sand, then swims to it and spends a moment picking it up. Coins fall straight down, so where a coin will land is known as soon as it drops.

| Upgrade | Level | Value | Price | Unlock |
|---|---|---|---|---|
| **Landing sense** | 0 | Moves only once a coin is on the sand | — | Buy Koro (125) |
| | 1 | Swims to where a falling coin will land and waits under it | 400 | Koro owned |
| **Swim speed** | 0 | 4 units/s | — | Buy Koro |
| | 1 | 5 units/s | 150 | Koro owned |
| | 2 | 6.25 units/s | 300 | Speed 1 |
| | 3 | 7.5 units/s | 600 | Speed 2 |
| **Pickup time** (per coin) | 0 | 1 s | — | Buy Koro |
| | 1 | 0.75 s | 150 | Koro owned |
| | 2 | 0.5 s | 300 | Pickup 1 |
| | 3 | 0.3 s | 600 | Pickup 2 |

The tank is about 13 units wide, so at level 0 Koro crosses it in about 3 s, and at level 3 in under 2 s.

## Food

The player can only have a limited number of pellets in the water at once. A new drop is refused with *Wait for a free spot* until one is eaten or vanishes (see #52).

| Upgrade | Level | Value | Price | Unlock |
|---|---|---|---|---|
| **Food limit** (pellets in the water at once) | 0 | 3 | — | Start |
| | 1 | 4 | 50 | First Goldie grown up |
| | 2 | 6 | 150 | Food 1 |
| | 3 | 8 | 400 | Food 2 |

Today the limit is the 16-pellet pool, so level 0 is a real change and the early game becomes more deliberate. Free food when the player has no coins still works at every level.

## Lumi, booster (from #25)

The playtest found the base ring too big, so level 0 shrinks it and upgrades grow it back.

| Upgrade | Level | Value | Price | Unlock |
|---|---|---|---|---|
| **Ring radius** | 0 | 3.4 units (today 4.6) | — | Buy Lumi (100) |
| | 1 | 4 units | 120 | Lumi owned |
| | 2 | 4.6 units | 240 | Radius 1 |
| | 3 | 5.2 units | 480 | Radius 2 |
| **Coin boost** | 0 | +20% (today +25%) | — | Buy Lumi |
| | 1 | +25% | 120 | Lumi owned |
| | 2 | +30% | 240 | Boost 1 |
| | 3 | +35% | 480 | Boost 2 |

## Totals

| Group | Levels | Total price |
|---|---|---|
| Koro | 7 | 2,500 |
| Food | 3 | 600 |
| Lumi | 6 | 1,680 |
| **All** | **16** | **4,780** |

At about 11 coins a second from six adults, buying everything takes about 7 minutes of income, on top of the Goldies. That is likely too fast for an endless Cove; the playtest decides whether prices rise or more levels are added.

## Later (not priced)

- Koro: prefers coins that are about to vanish over the nearest one.
- Food: richer pellets that fill a fish more (`nutrition`).
- Tank: more room for Goldies, depending on #8.
- Bloo (M3): repel radius and cooldown. The rules exist now (#48: price 200, radius 1.8, cooldown 4 s); upgrades wait for the encounter playtest (#50).
