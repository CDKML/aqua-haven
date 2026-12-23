# Game design v2 — living ecosystem adventure

## Product promise
A cozy aquarium adventure in which creatures form useful relationships and protect a habitat the player restores. Inspired by Insaniquarium's immediate arcade loop, not a remake. Preserve approved painterly visuals and six core silhouettes. See COMPETITIVE_ANALYSIS.md for rationale. All new mechanics and numerical values are proposals to validate, not proven retention drivers.

## Pillars
1. Living ecosystem: visible, discoverable interactions between species, not merely independent generators.
2. Satisfying active loop: feed, grow, collect, reinvest, combine, defend, restore.
3. Attachment and discovery: individual expressions, meaningful evolution, persistent sanctuary.
4. Cozy between threats: optional peaceful play later; no punishment for offline absence.

## First playable loop
Tap empty water to drop food. Fish seek and consume it; feed to grow; mature producers spawn falling coins. Tap or drag to collect. Buy more fish, then unlock a support and collector; see production and collection change visibly. Introduce a telegraphed threat and a defender. Complete a restoration objective that changes the scenery. Save progress and show a clear next goal. M1 remains a Goldie-only baseline; introduce synergy at M2, not before the core works.

Touch priority: UI > enemy > collectible > empty water. A drag gesture collects but never drops food. Expand hitboxes beyond artwork; resolve overlapping targets deterministically; no basic action requires long press or pinch. Test on actual phones. Food reservations and expiry must avoid double consumption or ignored reachable food.

## Prototype balance (starting hypotheses)
| Parameter | Value |
|---|---:|
| Starting coins | 100 |
| Initial Goldie | 1 juvenile |
| Food pellet | 5 coins |
| Goldie purchase | 75 coins |
| Food lifetime | 12 s, or 0.5 s after it lands on the sand uneaten (#52) |
| Hunger drain full-to-empty | 75 s |
| Food restore | 35% |
| Hidden appetite (eats only below) | 65% full, ±5% per fish, never shown |
| Juvenile to adult | 3 successful feeds; it grows at the meal that earns it (#273) |
| Adult coin spawn | every 8 s, worth 15 |
| Coin floor lifetime | 10 s |
| Lumi purchase | 100 coins (tune unlock timing) |
| Koro purchase | 125 coins (tune unlock timing) |
| Lumi production modifier | +25% rate within radius 2 adult Goldie lengths |
| Koro floor pickup | one coin per second maximum initially; waits until a coin lands |
| Upgrades | see PROGRESSION.md (proposal, #53) |
| First threat (M3) | after first synergy, 3 s warning |
| Enemy health | 8 taps, configurable cooldown |
| First restoration objective | survive encounter, purchase support/collector, earn 100 cumulative coins after unlock |

Guarantee first food and early tutorial reward; recovery pellet if no coins or reachable income. Approved 2026-12-13 (#10): Goldies eat only below a hidden appetite threshold, so a just-fed fish lets pellets sink past it and overfeeding wastes coins; the threshold sits above the Peckish cue, so a fish eats again before its hunger bubble shows. Hunger slows production; test starvation only in adventure, never offline. Approved 2026-12-13: starvation can kill only in adventure mode, only adventure-scoped fish, and only after a clearly telegraphed grace period. The sandbox Cove uses a soft starving state: listless, slowed production, no death. Provide restart without penalty. Balance prices/timing to prevent softlocks; tutorial rewards must be excluded from economy exploits. Numbers are deliberately adjustable.

## Species interaction contract
| Species (working name) | Role | Interaction |
|---|---|---|
| Goldie | Producer | Well-fed fish produce coins; Lumi boosts local rate |
| Lumi | Support | Periodic production aura; show affected fish with restrained icon/pulse |
| Koro | Collector | Picks up floor coins; optional later streak speed boost |
| Bloo | Defender | Repels threat near allies with cooldown; show protection radius during danger |
| Sera | Rare producer | Later pearl production bonus for nearby distinct species |
| Momo | Food assistant | Throws food to the hungriest fish for the usual price, at first only when it is very hungry (an upgrade makes her notice sooner, #295), then rests; hides from Chomper (#280) |

M2 only: Goldie, Lumi, Koro. Use configurable radii, maximum one strongest modifier of each type, deterministic ordering, no multiplicative stacking. Apply production modifier to progress rate (not retroactive coin grants); preserve progress when leaving aura. Koro uses the same atomic collect operation as player input. Show a short, contextual explanation when the first link activates. Prototype with placeholders before production assets. Later test plant food production, energy and additional synergies independently; no general-purpose graph engine yet.

## Threats and defense
Chomper pursues vulnerable fish; Bloo repels or interrupts it. What a bite does depends on the mode (see Modes): in the Cove it scares fish and steals coins and food; in Adventure it has real stakes. Direct player taps remain responsive, but composition should matter. Adventure encounter is bounded, telegraphed and recoverable; no permanent loss of favorite persistent fish. Later concepts: Eelshade disrupts support, Bubble Thief steals uncollected coins, Inkling obscures tank, Reefcrab threatens habitat structures, Parasite Swarm reduces productivity. Not all are required; no upgradeable laser clone.

## Restoration and progression
Sunlit Cove starts sparse. First restoration adds visible plant/ruin detail at edges while preserving 65–75% open swim area. Later chapters: Emerald Forest (kelp), Forgotten Kingdom (ruins), Amethyst Caverns (rare evolution), Midnight Abyss (advanced defense). Restoration is a visible reward linked to objectives, not arbitrary decor purchases: in Adventure the reef is bought back in three stages after the first link, and the Sanctuary ending needs all of them (#13, DECISIONS). Narrative: revive abandoned marine sanctuaries. Keep story optional and brief.

## Evolution and ownership (after synergy validation)
Three visual growth stages remain; test one explicit adult branch choice at M5: Royal (higher coin value), Swift (higher frequency), Guardian (support/defense). Balance sidegrades rather than one dominant choice; communicate trade-offs before selection. Later environmental triggers and rare variants may add discovery. Optional personality traits affect animations first; small gameplay effects only after testing. No breeding, trading or multiplayer in MVP.

## Modes and commercial scope
Approved 2026-12-13 (#42): the player picks one of two modes on a start screen (#29), each with its own save.
- **Cove:** cozy and endless. No fish is ever lost, and starving stays soft. After the first synergy, Chomper visits now and then. It scares fish (they flee and pause coin production for a few seconds) and steals floor coins and sinking pellets. It leaves on its own after about 20 s with what it took; driving it off sooner with taps makes it drop everything it stole.
- **Adventure:** the short Sunlit Cove story with real stakes: Chomper and Bloo encounters, where Chomper stays until driven off by taps or Bloo, starvation after a telegraphed grace period (#7), and restoration at the end (M4). Proposal: a Chomper bite can take an adventure-scoped fish, never a persistent one.
- **Developer setting:** Classic and Ecosystem stay an experiment setting, not a player choice (proposal).

MVP: one short adventure in Sunlit Cove with persistent local restoration progress. Later: peaceful sanctuary mode, campaign, challenges, survival, sandbox. No forced ads, energy gates or paid survival; cosmetics/expansions/premium unlock are later business-model experiments. Target Android first, then iOS. See RETENTION_STRATEGY.md for measurement; >40% D1 is a target, not a guarantee.
