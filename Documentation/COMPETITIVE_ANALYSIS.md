# Competitive analysis — December 2026 strategy baseline

## Evidence and limits
This document records the preceding conversation's storefront research claims and design interpretation. The figures below are historical reported snapshots, not independently reverified for this handover. Google Play thresholds are cumulative installs, not active users; Apple does not publish installs. Ratings vary by territory and date. No competitor revenue, retention, acquisition cost, representative review sample or hands-on testing is available. Success drivers are hypotheses, not causal findings. Recheck listings and sample recent reviews before investment decisions.

| Game | Reported Android installs / rating | Product lesson | Store source |
|---|---|---|---|
| Fishdom | 100M+ / 4.6 | Clear goals and persistent decoration progression; match-3 rather than tank management | [Play](https://play.google.com/store/apps/details?id=com.playrix.fishdomdd.gplay) |
| Tap Tap Fish: Abyssrium | 10M+ / 3.9 | Relaxation, atmosphere and collection; avoid excessive ad friction | [Play](https://play.google.com/store/apps/details?id=com.idleif.abyssrium) |
| Fish Tycoon 2 | 5M+ / 3.6 | Breeding and discovery; avoid opaque management | [Play](https://play.google.com/store/apps/details?id=com.ldw.fishtycoon2) |
| Splash | 1M+ / 4.5 | Habitat restoration gives collection a purpose | [Play](https://play.google.com/store/apps/details?id=com.runawayplay.splash) |
| Chillquarium | 500K+ / 4.8 | Rare variants, anticipation, low-pressure return loop | [Play](https://play.google.com/store/apps/details?id=com.snapbreak.chillquarium) / [iOS](https://apps.apple.com/us/app/chillquarium/id6748637348) |
| Tiny Aquarium | 10K+ / 4.3 | Individual ownership, genetics and customization | [Play](https://play.google.com/store/apps/details?id=com.lunheim.tinyaquarium) |
| Aqua Chaos | 10K+ / 4.6 | Direct arcade competitor; nostalgia alone is not differentiation | [Play](https://play.google.com/store/apps/details?id=com.holova.aquachaos) / [iOS](https://apps.apple.com/us/app/aqua-chaos-fish-aquarium-king/id6477532180) |

## Direct competitor: Aqua Chaos
Reported features: feeding, growth, coins, alien attacks, weapons, pets, adventure, Zen and rush modes. The previous analysis reported 20+ pets, 50+ rare fish and 7 weapon types; verify these claims before external use. Selected review themes reported in the conversation: nostalgia, optional spending, difficulty tapping coins, accidental feeding, fish ignoring food and combat frustration. These themes are directional, not a representative review analysis. Convert them into usability tests: generous pickup hitboxes, deterministic target priority, drag collection without food placement, reachable food reservation, readable enemy warnings and predictable counterplay.

## Positioning
**Raise them. Discover them. Protect them.** A living underwater sanctuary where the creatures you raise become the heroes that protect it. Target players who like active aquarium gameplay but want more meaningful species relationships, visible restoration and low-pressure ownership. Do not copy competitors' assets, names, UI, code or branding. Goldie and Aqua Haven remain working names; check naming/trademark availability before release.

Design emphasis (proposed): ecosystem strategy 45%, attachment/collection 35%, arcade defense 20%. Not a measured market segmentation. The differentiator must be evident in gameplay: a support creature boosts nearby producers, a collector catches the resulting resources, a defender protects the setup. Show the causal link visually, not through hidden stat bonuses alone. Do not require extensive menus or wiki knowledge.

## Acquisition and validation
- Store creative: actual gameplay, recognizable silhouettes, before/after restoration, one visible synergy, funny reactions, branching evolution, defense. Test a cozy restoration hook versus a strategy hook versus a nostalgia hook with comparable creative quality.
- Prototype A: classic feed/grow/collect/defend baseline. B: same foundation plus ecosystem interactions. C: restoration/collection/evolution emphasis. Reuse art and controls; compare matched session lengths and avoid conflating polish with mechanics. Randomize/counterbalance qualitative order; use independent cohorts for retention comparisons.
- Start with 20–30 qualitative testers: observe unassisted play, mis-taps, ability comprehension, spontaneous strategy discovery, what they remember, and whether they would choose this over alternatives. Record behavior separately from stated intent.
- Soft launch: D1 >40% target, D7 15%, D30 5% initial hypotheses; tutorial completion 85%, time to reward <15s. Approximately 369 eligible installs yields a normal-approximation 95% margin of ±5 percentage points at p=.4 for one cohort; not sufficient by itself for powered A/B comparisons. Report cohort counts, confidence intervals, acquisition source and build. Use Wilson intervals and predefine sample size for comparisons.
- Fair monetization: no forced interstitials, energy gates, paid survival or pay-to-win; consider cosmetics, expansions or permanent premium unlock only after validating the loop. Optional rewarded ads are a later experiment, not MVP.

## Next research tasks
Verify current Android/iOS storefronts by locale, record dates, review counts, update histories and screenshots. Code a transparent sample of recent positive/negative reviews by theme; distinguish prevalence from anecdote. Playtest direct competitors on real devices, measure onboarding time, touch errors and progression friction. Do not invent missing analytics. Update this document with evidence and explicitly label revised hypotheses.
