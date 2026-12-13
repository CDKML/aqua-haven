# Retention strategy

Goal: >40% D1 retention. Define D1 as proportion of new eligible players who return on the next calendar day in a consistently defined timezone (UTC for analytics); exclude internal/test accounts; report cohort size and uncertainty. If using a rolling 24–48h definition, label separately. Target is aspirational, not validated or guaranteed by visuals. D7 and D30 secondary measures, establish baselines first.

## First session hypotheses
| Time | Desired experience |
|---|---|
| 0–15 s | See Goldie, tap food, get immediate visible reaction and first reward (tutorial coin may be needed) |
| 15–60 s | Collect, understand reinvestment, feed again |
| 60–90 s | First evolution with distinct visual feedback |
| 2–3 min | First meaningful species unlock or preview; encounter a telegraphed threat |
| 3–8 min | Complete first objective, visible tank improvement |
| 8–12 min | Optional continued play; clear return goal |

The first reward timing and evolution target must be reconciled with prototype balance via tutorial-specific rewards and testing. Do not force session duration. Teach through one contextual prompt at a time; no upfront shop/currency overload. Preserve fish during offline periods. Return greeting and collection goals later; no punitive streak loss or coercive notifications.

## Telemetry (implement local logging first)
Events: session_start/end, tutorial_step_started/completed, food_dropped/eaten, coin_spawned/collected, fish_purchased/evolved, threat_started/cleared, level_completed/failed, return_session. Include anonymous install id, session id, event id, UTC timestamp, build/version, level, tutorial step, variant and relevant species/currency deltas; no names, location or unnecessary personal data. Use consent and applicable privacy requirements before production analytics. Handle offline events and deduplication.

## Evaluation
Measure onboarding funnel, time to first action/reward, D1/D7, session length distribution, level completion, failure and exit points, touch misfires and performance. Conduct small qualitative usability tests first; then cohort experiments with adequate sample sizes. Report confidence intervals; don't declare success on a tiny sample. Compare variants one variable at a time (e.g. tutorial guidance, first reward timing, fish expressiveness). Guardrails: crash rate, frame time, player complaints, no excessive monetization. Art is one hypothesis; core loop and progression matter more.

## Competitive differentiation experiments (v2)
Measure first synergy discovery (target 2–3 min, provisional), first threat (3–4 min), first restoration (4–6 min), branch preview (6–8 min, once implemented). Log synergy_first_seen, aura_enter/exit (aggregate rather than spam), collector_pickup, restoration_completed, evolution_choice, touch_misfire and experiment_variant. Track whether players can explain the synergy and choose it deliberately. Compare classic baseline against ecosystem variant with matched artwork and onboarding; restoration/evolution variant is a separate experiment. See COMPETITIVE_ANALYSIS.md for cohort assumptions, acquisition tests and evidence limits. D7 15% and D30 5% are initial targets, not benchmarks established by competitor data.
