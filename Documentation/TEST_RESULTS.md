# Validation · 2026-12-13

## Bloo and treasure · #86

Repeated ArtSource/Draw.ps1 -HelpersOnly renders matched by SHA-256 for both poses, all three badges and the shell. All six retain their original dimensions and transparent borders. Compared static 848 × 477 compositions using the same placements. Unity import, moving repel, shop and expiry pulse on a phone remain unchecked.

## 2026-12-17 · Privacy link

Unity 6000.3.15f1 in an isolated local copy with Tools/Validate.ps1 passed 210/210 EditMode and 22/22 PlayMode tests. The pause test checks the Privacy Policy label, interactability and position beside Back. The 848 × 477 development capture showed both labels in full. The HTTPS page returned 200 with the app name and support address. Browser launch and return on Android remain untested. See the [release review](GOOGLE_PLAY_DATA_SAFETY.md).

## Koro takes landed coins first (#117)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1 -Android`): **211/211 Edit Mode**, **22/22 Play Mode**. The dev APK `AquaHaven-v0.1.45.apk` (54.6 MB, built with no player cache) installed and opened on the Android phone.

The new `LandingSenseTakesCoinsOnTheSandFirst` test checks that, with landing sense, a coin on the sand beats a closer falling coin, and that Koro collects it first. Koro waits under a falling coin only when none is on the sand.

## Upgrade shop (#114, #25)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1 -Android`): **210/210 Edit Mode**, **22/22 Play Mode**. The dev APK `AquaHaven-v0.1.44.apk` built and installed on the Android phone (2407FPN8EG).

`FoodLimitTests` (12) covers:
- The ramp, 1, 2, 3, 4, 5, 6 and 8 pellets, at 25 to 380 coins.
- A drop over the limit is refused with no charge.
- An eaten pellet, or one left on the sand, frees its spot.
- Free food works at every level.
- The upgrade opens with a second Goldie or a grown one.
- Each level charges its price, up to the top.
- Nothing is bought when short of coins or while paused.
- The refusal message.
- The level is saved and validated.

`UpgradeTests` (13) covers:
- The Koro and Lumi tables follow `PROGRESSION.md`.
- Helper upgrades open only once the helper is owned, and never in Classic tanks.
- Levels are bought one at a time.
- Swim speed, pickup time and landing sense change Koro: it waits under a falling coin and takes it once it lands.
- Glow size and coin boost change Lumi's ring.
- Levels are saved, validated and default to 0 in older saves.
- The row texts.

`UpgradeShopRaisesTheFoodLimit` checks the Feed pips, the Upgrades button and badge, that the tank holds still while shopping, and a food purchase. `UpgradeShopSellsHelperUpgrades` checks the helper tabs, row texts, "Max", the dim pill when short of coins, and that the shop reopens on the last tab. Two older Lumi tests now expect the new +20% starting boost.

Captures: [Upgrades button](Screenshots/UpgradesButtonPhone.png), [Food](Screenshots/UpgradeShopFoodPhone.png), [Koro](Screenshots/UpgradeShopKoroPhone.png), [Lumi](Screenshots/UpgradeShopLumiPhone.png).

## Food limit (#54)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **194/194 Edit Mode**, **21/21 Play Mode**.

`FoodLimitTests` (8) covers:
- Limits and prices for each level.
- A drop over the limit is refused with no charge.
- An eaten pellet frees a spot.
- Free food works at every level.
- The upgrade opens once a Goldie grows.
- Each upgrade charges its price and raises the limit, and there is no level past the top.
- Too few coins buy nothing.
- The level is saved and validated.

`FoodUpgradeChipRaisesTheLimit` checks three things:
- The chip is hidden until a Goldie grows.
- It then shows "Food 3 → 4 | 50".
- A press raises the limit to 4 and charges 50.

The chip was enlarged after the first capture and the test was rerun.

Capture: [food upgrade](Screenshots/FoodUpgradePhone.png).

## Sunken treasure (#28)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **186/186 Edit Mode**, **20/20 Play Mode**.

`TreasureTests` (8) checks the following:
- None arrives before a Goldie grows up.
- It arrives within the configured gap.
- It sinks, rests, fades and reschedules.
- A tap pays 120 coins, and a missed tap leaves it.
- Koro ignores it.
- None arrives during a Chomper visit.
- It is saved and validated.

`TreasureReadsAndPaysOnTap` captures the shell beside a coin at gameplay scale and taps it.

Capture: [treasure](Screenshots/TreasurePhone.png).

## Rare pearls (#27)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **178/178 Edit Mode**, **19/19 Play Mode**.

`PearlTests` (7) covers the following:
- The rate from fully grown, content Goldies matches `pearlChance` (2,000 coins, within ±30%).
- Never from young Goldies, or from hungry, starving or frightened ones.
- A pearl pays four coins in one pickup.
- A reused slot is a coin again.
- Koro catches pearls.
- The tier is saved and validated.

`PearlsReadApartFromCoins` captures pearls beside coins in the water and on the sand, and checks that a tap pays 60.

Capture: [pearls](Screenshots/PearlsPhone.png).

## Adventure goal board (#109)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **171/171 Edit Mode**, **18/18 Play Mode**. `AdventureMissionsCompleteAndList` was rerun after the celebration text colour fix and passed.

`MissionTests` (15) covers the following:
- The approved seven goals.
- Every goal is open from the start, with its needs shown.
- Goals complete in any order, one per tick, each paying its reward once.
- Nothing completes while paused.
- First link needs Lumi, then brings Chomper and Bloo.
- Chomper visits only after the first link.
- The bonus drive-off.
- Busy cove brings Koro, then Helping claw.
- Sanctuary completes the board.
- The pill picks the closest goal that can progress.
- Owned helpers stay in the shop.
- The Cove keeps its rules.
- A chain save catches up quietly.
- Saving and validation.

`AdventureMissionsCompleteAndList` covers the following:
- The pill celebrates a coin goal while play carries on.
- Grow up pauses behind the Lumi introduction until Continue.
- The pill then points at Busy cove.
- The board lists seven goals, including "Needs Lumi".

## Mission-gated shop (#107)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **174/174 Edit Mode**, **18/18 Play Mode**.

`MissionTests` covers the following:
- The approved eight missions and what each grants.
- Lumi only after Grow up, and Koro not until Busy cove.
- Chomper's first visit follows First link without Koro.
- Bloo only after Hold the line.
- Koro only after Busy cove.
- Helpers already owned stay in the shop.
- The Cove keeps the original unlocks.
- Busy cove, Helping claw and Sanctuary progress.

`AdventureMissionsCompleteAndList` checks the eight-mission pill and list.

Capture: [list](Screenshots/MissionListPhone.png).

## Adventure missions (#84)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **168/168 Edit Mode**, **18/18 Play Mode**.

`MissionTests` (12) covers the following:
- The approved seven missions, in order.
- Each goal kind's progress.
- One completion per tick, with its reward.
- Nothing completes while paused.
- No missions in the Cove.
- An older save catches up without rewards or windows.
- Progress is saved and validated.

`AdventureMissionsCompleteAndList` covers the following:
- The pill replaces the goal chip.
- A third Goldie opens Mission complete, with play paused.
- Continue resumes and moves the pill on.
- The pill opens the list of seven missions, which pauses play until Close.

Captures: [complete](Screenshots/MissionCompletePhone.png), [list](Screenshots/MissionListPhone.png).

## Pause menu redesign (#89)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **156/156 Edit Mode**, **17/17 Play Mode**.

`PauseMenuExplainsMotionAndOffersExit` checks the following:
- Resume, Save & exit and Main menu stack in order, above Settings and Restart.
- Settings and Restart share a row and are narrower than the primary actions.
- Restart reads red.
- Motion is not on the main panel.
- Settings opens its own panel, one panel at a time.
- Motion toggles there.
- Back returns to the main panel.

`SoundSettingsDriveTheMixer` reaches Sound through Settings.

Captures: [pause](Screenshots/PauseMenuPhone.png), [settings](Screenshots/PauseSettingsPhone.png).

## Fish counter (#92)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **156/156 Edit Mode**, **17/17 Play Mode**. The Adventure starvation PlayMode test checks the following:
- The counter reads "2" with two Goldies.
- It drops to "0" on the same frame both fish starve.
- It signals the loss with "-2", still showing mid-death.

Captures: [counting](Screenshots/FishCounterPhone.png), [loss](Screenshots/FishLossCounterPhone.png).

## Starvation death animation (#93)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **156/156 Edit Mode**, **17/17 Play Mode**. `AdventureStarvationWarnsRescuesAndRetries` now checks the following:
- A rescue plays no death.
- Two simultaneous losses each play a death.
- The ghost starts fully visible, turns belly-up and drifts up, then fades.
- The No fish left panel appears only after both deaths finish.

[Mid-death capture](Screenshots/StarveDeathPhone.png).

## Adventure win screen (#101)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **156/156 Edit Mode**, **17/17 Play Mode**. `AdventureNeverShowsTheCoveWin` is replaced by `AdventureWinsWithAFullGrownTankToo`: an Adventure tank does not win while full of young Goldies, and wins once all are grown.

## Chomper loot readability (#95)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **156/156 Edit Mode**, **17/17 Play Mode**.

New `LootTests` (8):
- Grace period before a coin can be stolen.
- Theft event position.
- A coin made next to Chomper pops away and clears his reach.
- A coin made far from him doesn't pop.
- Driven off, the loot spills in a fan, wide and staggered.
- Leaving on his own reports the escaped loot.
- No loot, no report.
- Drift saved and validated.

`StealsCoinsAndFoodInItsPath` now uses a coin past the grace period.

PlayMode `ChomperLootIsReadable`:
- Stolen coins fly into Chomper.
- The badge shows "3" and hides with the loot.
- The notice says "Chomper dropped 5 coins!" and the spill is scattered.

Captures: [theft](Screenshots/ChomperTheftPhone.png), [spill](Screenshots/ChomperSpillPhone.png).

## Bloo knockback slide (#88)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **148/148 Edit Mode**, **16/16 Play Mode**.

New `BlooTests`:
- The slide covers the full push with no jump in any tick, moves away every tick, eases out and lands on the pushed point.
- Reduced motion shortens it.
- It survives a save.
- A defeating shove slides before retreating.

The existing repel test now waits out the slide before checking the position. `BlooGuardsWithPosesRingAndShove` checks, one frame after the shove, that Chomper is still sliding, in the recoil pose and not teleported, then back to normal after the slide. [Capture](Screenshots/BlooKnockbackSlide.png).

## Special creatures above the Goldies (#87)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **144/144 Edit Mode**, **16/16 Play Mode**. `SpecialCreaturesDrawAboveGoldies` piles eight grown Goldies onto Lumi, Koro and Bloo. It checks that Lumi, Koro, Bloo and Chomper draw above every Goldie part and below food and coins, and that Lumi, Koro and Bloo stay under the Goldies' bubbles. [Capture](Screenshots/CrowdedTankPhone.png).

## Adventure unlocked on the start screen (#90)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **144/144 Edit Mode**, **15/15 Play Mode**. `StartScreenChoosesModeAndReturns` now checks that the Adventure card is interactable and reads "New adventure". It then goes Pause → Main menu → taps the Adventure card, and checks that the scene reloads in Adventure without the start screen. The card reads "Continue" once an Adventure save exists.

## Adventure starvation (#7)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **144/144 Edit Mode**, **15/15 Play Mode**.

`StarvationTests` covers:
- Fish never die in Cove, and persistent fish never die.
- Death always comes after the starve point.
- The warning starts only once a fish starves, fires once, and the fish dies at the end of the grace period.
- An empty tank is a valid save.
- Feeding in time rescues the fish.
- After a death, fish ids, food reservations and Chomper's target shift correctly.
- A tank that cannot afford a Goldie is stranded, raised once. Coins still in the water keep it playable.
- A countdown survives a save without warning twice.

`AdventureStarvationWarnsRescuesAndRetries` recreates Codex's three mockup states in Adventure:
- It checks the "8 s left" pill on the fish's bubble point and the feeding hint.
- It feeds the fish for the rescue.
- It starves both fish to "No fish left", then clicks Retry Adventure and checks for a fresh Adventure tank.

## Cove win screen (#80)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **135/135 Edit Mode**, **14/14 Play Mode**.

`WinTests` covers:
- The win fires only for a full tank of grown Goldies, only once and only in Cove.
- Keep playing is remembered across a save, while an unanswered win shows again after a reload.
- Play time and coins earned count correctly, and the samples come at fixed intervals.
- Two hours of play stay within 120 samples that still span the whole game, and stay valid.
- Saves keep the stats, and older saves without stats load.
- Durations read correctly, graph tops round correctly, and the graph series end at the present.

`FullGrownTankWinsWithStatsAndKeepsPlaying` seeds 40 minutes of history and fills the tank. It checks that the screen opens with both graphs and that Keep playing resumes the tank for good. Captures: [desktop](Screenshots/WinScreen.png), [phone](Screenshots/WinScreenPhone.png).

Two problems found and fixed on the way:
- Summing 1/60 s steps fell just short of 30 s, so a sample came a tick late. Sampling now allows half a tick of slack.
- That slack could make the stats timer slightly negative, which failed the existing save-validity replay test. The timer is now clamped at zero.

## Installed version label (#78)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **114/114 Edit Mode**, **13/13 Play Mode**. `StartScreenChoosesModeAndReturns` now checks that "v0.1.27 dev" shows in small text inside the start screen and inside the pause menu plate. The Start and PauseMenu captures at 1600 × 900 show it at the bottom centre and in the plate's top-right corner. Release builds drop "dev".

## Bloo art, shop slot and protection radius (#49)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **114/114 Edit Mode**, **13/13 Play Mode**.
- `BlooTests` adds a brace case: Bloo braces once as Chomper closes in, not while too far or recharging, and the shove follows.
- `HudLayoutTests` adds 10 shop row cases. Three and four slots clear the balance and pause button from 1000 to 2400 wide. Three slots keep their old layout at 16:9, and four keep full size on a 20:9 phone.
- `AudioTests` checks the Bloo cue links.
- `BlooGuardsWithPosesRingAndShove` (Play Mode) runs in the real scene:
  - the Bloo slot appears once Chomper warns, clear of Koro's slot, and buying works by mouse click;
  - the ring shows during danger and fades after Chomper leaves;
  - the swim pose shows before the attack, the inflate pose as Chomper closes in, then the shove and its crescent;
  - a tap and a shove in the same frame play only the shove, while a lone tap still sounds;
  - the label reads "Bloo 2 shoves".

Captures at 1600 × 900: [brace](Screenshots/BlooInGameBrace.png) and [shove](Screenshots/BlooInGameShove.png). The first runs showed Bloo covering the Goldie it guards, which led to the guard gap and to drawing Bloo behind the fish. Not checked yet: the sounds by ear and the look on the phone (#50).

## Bloo defender rules (#48)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **103/103 Edit Mode**, **12/12 Play Mode**. `BlooTests` adds 12 cases:
- unlock once Chomper appears, price, one per tank, Ecosystem only;
- inflation within the radius: damage, push out of the radius, lunge stun, recharge signal;
- no inflation outside the radius or outside an attack;
- one inflation per cooldown;
- a final inflation drives Chomper off and drops his loot;
- Bloo moves toward the fish Chomper is targeting;
- identical runs give identical states;
- saves keep Bloo, and older saves load with none;
- the acceptance comparison in Cove and Adventure: the same seeded attack on three Goldies, with no taps. With Bloo, fewer fish are scared, Chomper leaves sooner, and Bloo alone drives him off.

Nothing shows Bloo on screen yet (#49), so there is no visual check.

## Readable starving fish (#69)

Unity 6000.3.15f1, branch worktree (`Tools/Validate.ps1`): **91/91 Edit Mode**, **12/12 Play Mode**. Two new Edit Mode tests check that the starving tint reads clearly darker than the hungry one and that the droop, sag and red bubble defaults are distinct. The Play Mode `Hunger` capture at 1600 × 900 shows the starving adult darker than the hungry baby, tipped nose-down, with a red bubble.

A temporary capture (not committed) checked baby and adult Goldies facing each way. The first full run showed an adult tilted nose-up: the tilt used the swim direction while the sprite used the smoothed turn, so they disagreed for a moment after a turnaround. The tilt now follows the drawn side, and the rerun shows it nose-down. Phone-size playtesting remains to be done.

## Chomper hit feedback: vibration and wave (#67)

`ChomperTelegraphsHuntsAndFlashes` now also checks:
- Chomper's material uses the wave shader;
- each hit requests one vibration;
- the wave is running 0.15 s after a hit, and the water ring shows;
- with reduced motion, there's no wave and no ring, but the vibration is still requested.

The mid-wave capture was compared with the frame before the hit, zoomed in.
- At a bend of 0.028 the wave was invisible at gameplay size, so it was raised to 0.08.
- A run at 0.3 confirmed the shader bends him outward from the tap point.

Unity 6000.3.15f1, isolated copy rebuilt: **89/89 EditMode**, **12/12 Play Mode**. Only the Tank prefab's Chomper material changed; the other rebuilt prefabs differed only in renumbered IDs and were left as they are. Not checked yet: how the vibration feels on a phone.

## Chomper sound effects (#47)

Unity 6000.3.15f1 passed **89/89 Edit Mode** and **12/12 Play Mode** tests in the isolated copy. The new encounter test checks warning playback and cancellation at entrance, seeking on resume, the entrance cue, accepted and cooldown-blocked taps, a committed lunge, and retreat with music ducking. The existing Undertow test still checks playhead continuity across pause, retreat and a loop boundary. The 17 referenced audio clips total 7.22 MiB at source size, within the 8 MiB clip budget.

The Android development build reached IL2CPP native compilation and exceeded its eight-minute limit. APK size and phone-speaker balance remain unverified.

## Undertow adaptive music (#47)

Unity 6000.3.15f1, isolated copy: **89/89 Edit Mode**, **11/11 Play Mode**. The prefab tests verify matched sample counts and rates, stereo PCM import, shared Music routing and the 8 MiB clip budget. The Play Mode run started a warning near the loop boundary, paused and resumed its fade, held the attack blend, checked Music mute and notification ducking, and verified the base playback position advanced through retreat and the next encounter. Phone-speaker balance remains to be checked.

## Chomper art and telegraph (#45)

The [848 × 477 Sunlit Cove render](Screenshots/ChomperLineupPhone.png) shows the vector redraw next to an adult Goldie, Lumi, Koro and a coin. The mouth, teeth and amber lure remain readable at that scale. Unity rendered the preview with the production tank camera and a seeded lineup. Chomper uses the configured width of 2.1 tank units, about 100 px at this resolution.

`ChomperTelegraphsHuntsAndFlashes` checks the entry ripple, active hunt, full-opacity sprite inside the hit diameter, and feedback after a tap. Only the rebuilt Tank prefab and the two new sprite import settings were carried into the branch. Physical phone playback remains to be checked.

Unity 6000.3.15f1, isolated copy with the selected branch assets: **89/89 EditMode**, **11/11 Play Mode** (10 project tests and one temporary lineup capture check).

## Tapping Chomper (#44)

New tests:
- **PlayMode, `TapsDriveChomperOff`:** with Chomper held at the centre, it checks that:
  - a mouse click hits him;
  - a click during the cooldown does no damage;
  - a touch tap near the edge of the hitbox hits;
  - no tap on him drops food or costs anything;
  - a touch drag through him collects a coin but does no damage;
  - six more taps drive him off.
- **EditMode, `CooldownSignalRunsFromOneToZero`:** the cooldown signal starts at 1 after a hit and falls to 0.

Unity 6000.3.15f1, isolated copy using its existing scene and prefabs: **89/89 EditMode**, **9/9 Play Mode**.

Test note: in the first run, mouse clicks sent after a touch drag in the same test did not reach the water, so the last taps use touch. A phone has no mouse, so this only affects the test.

## Chomper's encounter rules (#43)

10 new EditMode cases in `EncounterTests`:
- **First visit:** waits for synergy, and stays off when encounters are disabled or the tank is Classic.
- **Warning and entry:** Chomper waits off screen, can't be hit during the warning, and enters at full health.
- **Target choice:** hungriest, then smallest, then lowest id, with fleeing fish last.
- **Cove bite:** the fish is scared but not harmed, and its coins pause.
- **Theft:** coins and pellets in his path are taken, and a stolen coin can't also be collected.
- **Taps:** 8 hits with the tap cooldown drive him off, and his loot comes back as coins.
- **Leaving in the Cove:** he leaves on his own and keeps the loot.
- **Adventure:** he stays until driven off.
- **Later visits:** he returns after the gap.
- **Saves mid-encounter:** they resume the same hunt. Older saves load with Chomper idle, and an invalid phase is rejected.

Unity 6000.3.15f1, isolated copy using its existing scene and prefabs: **88/88 EditMode**, **8/8 Play Mode**. At this step encounters were disabled pending tap input and art.

## Sound settings (#9)

Adds 2 EditMode cases (level to decibels with mute at the bottom, and the mixer exposing every channel volume) and 1 Play Mode case: Pause, then Sound, opens the panel in place of the pause menu; Music at 0 mutes the Music group; Effects at 0.5 sets both SFX and UI to -6 dB; Done returns to the paused menu; and a saved level loads back, with the player's own setting restored afterwards. The panel capture at 1600x900 was checked, after fixing the slider knobs, which first drew as tall bars.

Unity 6000.3.15f1: **78/78 EditMode**, **8/8 Play Mode**. Still to check on the phone: dragging the sliders by touch, and that the levels survive closing the app.

## Uneaten food on the sand (#52)

Adds 4 EditMode cases:
- An uneaten pellet stays through the grace on the sand, then vanishes before its 12 s lifetime.
- A hungry fish reaching the pellet during the grace still eats it.
- Free food when broke returns once the pellet is gone.
- The fade rule, held steady under Reduced motion.

Unity 6000.3.15f1: **76/76 EditMode**, **7/7 Play Mode**. Still to check on the phone: whether 0.5 s feels right.

## Build menu (#57)

The menu item itself needs the open editor, so the isolated copy ran the build it calls (`AndroidBuild.Development`). It wrote `AquaHaven-v0.1.15.apk` (48.4 MB of 100 MB), and the APK holds the Goldie in `app_icon`, `app_icon_round` and the adaptive foreground. The earlier `Builds/AquaHaven.apk` from Unity's Build button held only the default Unity icon.

Unity 6000.3.15f1, before the start screen merge: **71/71 EditMode**, **6/6 Play Mode**. This change touches only an editor script and docs, not the start screen files. Still to check: clicking the menu in the editor.

## Start screen (#29)

Adds 1 EditMode case (each mode keeps its own save file, and the Cove keeps the pre-mode names) and 1 Play Mode case: the start screen shows on launch over the paused tank with the game controls hidden, Adventure cannot be tapped, choosing Cove starts play, *Main menu* in the pause menu returns to the start screen, and choosing Adventure reloads the scene with its own tank. Captures at 1600x900 and 848x477 checked; the pause menu now lays out its visible buttons two per row.

Unity 6000.3.15f1: **72/72 EditMode**, **7/7 Play Mode**. Still to check on the phone: the start screen, and that an existing Cove tank shows *Continue*.

## App icon saved in Player Settings (#39)

`IconTests` adds 2 EditMode cases: the default icon is `AppIcon`, and every Android icon slot is filled, with the adaptive slots holding the background and foreground layers. *Apply App Icons* in the isolated copy changed only the icon entries in `ProjectSettings.asset`: the default icon and 18 Android slots.

Unity 6000.3.15f1: **65/65 EditMode**, **6/6 Play Mode**. Still to check in the editor: Player Settings → Icon shows the Goldie.

## Cove music and sound effects (#20, #21)

`AudioTests` adds 6 EditMode cases:
- Every clip in `Content/Audio` is PCM, *Decompress on load*, with effects mono and loops stereo.
- The clips the Cove references stay under 8 MB.
- The prefab uses the new cues and Afterglow music, with music quieter than the effects and three SFX voices.
- Coin chains rise to their cap and reset after a pause.
- Pitch rises in semitones with a small detune.
- Music ducks, then recovers.

The Play Mode test `AudioRoutesAndCues` now expects the 7 sources (4 channels plus 3 coin voices). It checks Afterglow loops on Music below the SFX level, and that the music stops on pause.

Unity 6000.3.15f1, isolated copy, after *Reimport Cove Audio* and `RebuildLayout`: **69/69 EditMode**, **6/6 Play Mode**.

The development APK v0.1.10 is **48.6 MB of the 100 MB budget**. The build logs its size and fails above the budget. An earlier run with Vorbis and ADPCM audio was 44.6 MB; the hand-off's PCM setting costs about 4 MB.

The regenerated `HUD.prefab` only renumbers internal IDs; its content is unchanged. The camera and Tank prefabs are unchanged.

**Not yet heard on a phone:** the loop seam, pickup clarity over the music, and the ducking.

## Hidden appetite (#10)

`FeedbackTests` adds 5 EditMode cases, replacing `FullFishStillEatsByDefault`:
- A just-fed fish lets a second pellet sink past it.
- A fish takes a pellet that is still sinking as soon as it drops below its threshold.
- Every threshold stays above the Peckish line, within ±spread, and is the same every run, and fish differ.
- With the rule off, a full fish eats again.
- A new Goldie takes its first pellet.

The existing sated-fish tests now run with the rule's default. Two growth-gate tests, `MealsAndTimeGateBothTransitions` and the Play Mode growth test, set the fish hungry before each pellet, because they test growth rather than appetite.

Unity 6000.3.15f1, isolated copy: **63/63 EditMode**, **6/6 Play Mode**. Not yet playtested on the phone: does it feel strategic rather than unresponsive?

## Starving colour (#22)

`FeedbackTests` adds 5 EditMode cases:
- The warning ramp through Hungry and the grace period.
- Fed fish stay untinted.
- Hungry and starving tints are warm, with red well above blue.
- Starving pulses within the hungry-to-starving range.
- Reduced motion holds the starving tint steady.

The Play Mode test now also saves a `Hunger` capture with an adult starving and a juvenile hungry.

Unity 6000.3.15f1, isolated copy: **59/59 EditMode**, **6/6 Play Mode**. The first run failed to compile because a test helper was wrongly `static`; it was fixed and rerun.

In the 1600×900 capture, the starving adult reads clearly red against the water. The slightly hungry juvenile is only a little warmer, so its bubble is the main cue at that stage. Not yet checked on the phone.

## First-time coach and shop row (#35)

`CoachTests` adds 8 EditMode cases:
- The second Goldie is pointed out only once affordable, and never after it is bought.
- A full tank is never pointed out.
- Lumi and then Koro appear only when unlocked and affordable; Koro waits for Lumi.
- Every target has a hint.
- The pulse stays in range and holds still under Reduced motion.

Unity 6000.3.15f1, isolated copy, after `RebuildLayout`: **54/54 EditMode**, **6/6 Play Mode**.

The 1600×900 captures show **Goldie 75 · Lumi 100 · Koro 125** in the top row. The first capture showed the coach frame as a solid yellow plate. With a thinner sliced border, the second shows a gold outline with square corners around Goldie. Not yet tried on the phone.

## Scene built from prefabs (#30)

`CoveBuilder.Build` generated `Sunlit Cove.prefab` with nested `Aquarium camera`, `Tank` and `HUD` prefabs, and reused the existing Goldie, Coin and Pellet prefabs unchanged. `SunlitCove.unity` shrank from 6,057 to 183 lines: it is now one prefab instance. Unity 6000.3.15f1 passed **46/46 EditMode** and **6/6 Play Mode** in the isolated copy, and the builder made no other asset or ProjectSettings changes.

The first attempt failed 4 Play Mode tests because the UI input module's action references were runtime-only and were saved as empty in the prefab. The builder now stores the `.inputactions` asset's own references. It hasn't been opened in the live editor yet.

## App icon and v0.1.3 build (#17)

Unity 6000.3.15f1 passed **46/46 EditMode** and **6/6 Play Mode**, and built `AquaHaven-v0.1.3.apk` (46,638,135 bytes) in the isolated copy with no compile errors. The APK contains `app_icon`, `app_icon_round` and the adaptive `ic_launcher_background`/`ic_launcher_foreground` at every density from ldpi to xxxhdpi. The extracted xxxhdpi icon is the new Goldie art. Unity warns that round and legacy icons are deprecated in favour of adaptive ones; both are still filled for older launchers. Not yet seen on a phone's home screen.

## HUD hint layout (#2)

`HudLayoutTests` checks safe-area widths of 700, 1000, 1200, 1600, 1800 and 2200 canvas units. At each width the hint either clears both buttons by the 12-unit margin, or is lifted and fits the width. It also checks the RectTransform span and top helpers against the scene's + Goldie rect. Unity 6000.3.15f1 passed **46/46 EditMode** (9 new) and **6/6 Play Mode** in the isolated copy. Not checked by eye in the live editor or on a phone.

## Playtest feedback round

Unity 6000.3.15f1 passed **37/37 EditMode and 6/6 Play Mode** tests, with no C# errors. The run used an isolated copy under Local/AudioCheck because the editor had the project open. `FeedbackTests` added 23 EditMode cases:

- appetite bands across all five states
- Peckish → Hungry → Starving after 10 s, with one meal recovering and no fish lost
- starving fish wandering at half speed, with the empty timer saved
- full fish still eating by default, and the sated-ignore proposal routing food to a hungry fish or letting it expire
- coin pulse timing: start bright, first dim point, acceleration, reduced-motion fade, falling coins exempt, floor coin warning from 7 s and gone at 10 s
- Lumi staying home until bought, drifting more than 1 unit in 5 s within its roam over a full lap, the aura following Lumi, and save/restore
- the measured Lumi bonus (40 s × 25% / 8 s ≈ 1.25 coins) and the one-per-tank limit for Lumi and Koro

The versioned Android development build succeeded in the same copy and wrote `Builds/AquaHaven-v0.1.1.apk` (46.3 MB, version 0.1.1, code 101). It was not installed on a phone.

The new Play Mode test opens the pause menu and checks Save & exit, the motion label and caption, and the toggle.

Ambience: the regenerated 20 s loop has a seam jump of 0.0034 and an RMS of 0.185 at 0.82 peak. The other cue WAVs regenerated byte-identical. Not covered: how the tank sounds or looks to a player. Nobody listened to the audio or watched the hunger and coin cues at phone scale.

## Audio starter mix

Unity 6000.3.15f1 passed 14 EditMode and 5 Play Mode tests in an isolated copy under Local/AudioCheck. AudioRoutesAndCues checked four output assignments, mixer identity, loop length, pause and gameplay balance while invoking playback. The offline preview peaked at 0.344 before WAV scaling. These checks do not measure perceived loudness, device latency or speaker playback.

## M2 · Ecosystem

Unity 6000.3.15f1 on Windows passed **14/14 EditMode and 4/4 Play Mode** tests. The first helper click test ran before the new buttons registered with the canvas. Waiting for the canvas pass fixed the timing. The rerun passed the full Play Mode suite without C# or shader errors.

- A controlled 2,520-tick run held one well-fed adult in range for 42 simulated seconds. Classic produced 5 coins, Ecosystem produced 6 and Koro caught 5 by the cutoff. The configured 25% progress bonus is continuous. Counts depend on the observation window.
- Covered range boundary, entry, exit, retained progress, strongest-only overlaps, frozen pause and cooldown, airborne exclusion, one-second pickup limit, both player/Koro claim orders and stale IDs after reuse.
- The [1600 × 900 Play Mode capture](Screenshots/Ecosystem.png) uses a seeded adult and 300 coins. Virtual mouse clicks purchased Lumi and Koro for 225 total. Koro's pickup credited 15 once, bringing the wallet to 90 before another feed. The test accelerated simulation ticks and held the scene for capture. Existing touch and mouse regressions passed.
- All ten installed handover Markdown files were hash-checked against v2. The Android package below predates M2. Physical device behavior, unassisted discovery time and retention remain unmeasured.

## M0/M1 · Editor and gameplay

Unity 6000.3.15f1 on Windows. The final scene generation and both test runs completed with no reported C# compilation or shader errors. `Tools/Validate.ps1` runs the full suites and regenerates local NUnit XML. Reports and raw machine logs stay out of Git.

| Run | Result | Coverage |
|---|---|---|
| EditMode | 8 passed, 0 failed | Exact-once pickup, insufficient funds, meals and age gates, hunger, reservation tie, recovery after expiry, floor coin reuse, deterministic movement and bounds over 6,000 steps, pause, JSON round-trip, invalid data and backup recovery. |
| PlayMode | 3 passed, 0 failed | Real scene and Input System virtual mouse and touchscreen. Food tap, 100 → 95 → 110 → 35 coin sequence, purchase, HUD priority, pause, resume, quick feed, confirmed restart, swipe without a second food purchase, accelerated growth and render comparison. |
| Blender | Passed visual prototype checks | Source reopened. Outer fan Z rotation at frames 1, 7, 13, 19, 25 was 0, +0.384, 0, −0.384, 0 radians. Blender counted 2,732 triangles. Unity combined the imported mesh into 2,416 triangles with 4,986 painted vertices and corrected reversed X. |

The initial shader used a reserved argument name. The color pass also needed the explicit URP core color include. The first virtual-device runs hit the water rectangle but the click action read zero. The scene now binds the shared project actions, and the runner routes simulated devices to the game view, advances input updates and restores settings afterward. Both tests exercise actual UI event delivery.

## Captures

These are Play Mode camera renders of a seeded gameplay test with real HUD, a juvenile and an adult. The test advances the fixed clock and holds the tank still for matched views. They are desktop render targets. Hardware performance and physical touch accuracy remain unmeasured.

- [Sunlit Cove · native sprites at 1600 × 900](Screenshots/SunlitCove.png)
- [Same instant · orthographic mesh](Screenshots/GoldieMesh.png)
- [Wide · 2200 × 900](Screenshots/Wide.png)
- [Small · 848 × 477](Screenshots/Phone.png)
- [Pickup feedback](Screenshots/Pickup.png)
- [Pause and development controls](Screenshots/Paused.png)

The written palette, quiet center and sparse amphora and arch guided comparison with [the gameplay sheet](References/GameplayMockup.png). The juvenile remains distinguishable at approximately 64 pixels wide, with softer facial detail. The background stretches horizontally on ultrawide screens. The mesh lacks the drawn outline. A subjective review of the sprite view rates palette and readability 4/5, composition 4/5, character expression 3/5, animation 3/5 and HUD finish 3/5. These are internal observations, independent of user playtesting.

## Android build

The batch Editor returned success and logged `Build Finished, Result: Success.` The local development artifact is `AquaHaven/Builds/AquaHaven.apk` (45,973,868 bytes, intentionally ignored by Git). Android SDK build-tools 36.0.0 reported package `com.aquahaven.prototype`, version 0.1.0, minimum API 25, target API 36 and `arm64-v8a`. The app is debuggable. APK Signature Scheme v2 verification exited 0 with one signer.

SHA-256 `58604D374143C6BF4D586A80D95257A3708F2BE0E8DFC33C693693724F398AE2`

Unity warned about stripped unused terrain shader passes and rate limiting on an Editor build event. The sprite, UI and Goldie shaders compiled. The development manifest includes INTERNET permission. Review diagnostics and permissions before distributing any release.

## Open checks

No physical phone or iOS run, mobile frame-time trace, long thermal test, 30-fish stress run, analytics cohort or D1 measurement. Offline growth, threats, audio and a level-ending victory were outside this pass.

## 0.1.60 · Reef shop icon (#148)

Original vector sprout drawn by Codex with the project’s WPF drawing helpers. No third-party art. Run `pwsh -Sta -File ArtSource/Draw.ps1 -ReefOnly` to recreate the transparent 256 × 256 Reef.png. The existing importer and GUID are unchanged.

[Unity shop capture at 848 × 477](Screenshots/UpgradeShopReefPhone.png) shows the sprout on the selected tab and dark badge. All 27 PlayMode tests passed. EditMode passed 217 of 218. LumiBonusIsMeasuredAndHelpersCapAtOne also failed on the original game files at 7499c62. No simulation changes.

## 2026-12-21 · Continuous Lumi bonus (#161)

Lumi travels 3.2 units horizontally with a starting radius of 2.5. The stationary test Goldie lost coverage for part of the lap. The fixture now tracks Lumi each tick for 40 seconds. Expected bonus, tolerance and helper limits unchanged.

Unity 6000.3.15f1 on 2979ea6 with the test fix passed 218/218 EditMode and 27/27 PlayMode tests via Tools/Validate.ps1.

## Sunlit Cove · #223

Compared all three 1672 × 941 backgrounds with their originals. All pixels outside the eight water patches and all alpha values matched. Source and runtime plant plates have identical hashes. Reviewed [the 848 × 477 comparison frame](Aquariums/CoveClearWater.png). Unity and device checks pending.

## Android symbols · #242

PowerShell 7 and Unity 6000.3.15f1 NDK llvm-readelf matched all six arm64-v8a build IDs and symbol tables from the existing 0.1.86 AAB and symbols ZIP. Temporary fixtures passed with .so.sym, .so.dbg, .sym.so, .dbg.so and .so names. Duplicate, mismatched and missing core entries failed as expected. No temporary library remained. Windows PowerShell blocked unsigned scripts before execution. Signing and Play upload were outside this check.

## Pause during starvation · #241

Unity 6000.3.15f1 PlayMode AdventureStarvationWarnsRescuesAndRetries passed (1/1). A warning with eight seconds left disappears immediately on pause and stays hidden across a HUD refresh. The same warning returns with eight seconds left on resume. Rescue and retry still pass. Full suites and physical phone checks pending.

## Mobile Kit (#315)

Unity 6000.3.15f1 imported the embedded package in a clean project. All 15 checks passed, including repeated claims, best times, fade interruption, source volume and editor haptics. Repeated from the extracted archive with the RaceFeedback example compiled. Android hardware and physical audio output remain unchecked.

## Research art (#336)

Eleven distinct 512 px RGBA renders, transparent perimeter and identical repeated hashes. Compared at 848 × 477 across three aquarium paintings. Unity import and device playback pending.

## Koro glance · #226

Unity 6000.3.15f1 PlayMode KoroWalksGrabsAndRests passed (1/1, D3D11) on the 0.1.96 base after #270. Covers the idle sequence, tuck, walk, catch and Reduced Motion pose. The initial headless graphics run crashed during RenderTexture capture. Pixel comparison found 507 changed pixels in the left eye, 713 in the right and none outside the eyes. Reviewed the [phone-size pose strip](Koro/GlancePhone.png). Device and full suites pending.
