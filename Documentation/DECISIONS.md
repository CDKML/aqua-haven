# Prototype decisions · 2026-12-13

## The phone says when research is finished (#366)

Asked for by the owner on 2026-12-24. It is the only notification in the game.

- **Only for research.** The player started it and chose to wait. No reminders to come back, no offers, no hungry fish.
- **Planned on the phone.** No push service or server, and it works offline.
- **Asked once, after starting an investigation,** where it is clear what it is for. A no is final and changes nothing else.
- **Not to the second.** An exact alarm needs a permission that Google keeps for clocks and calendars.

## The leaderboard is a table inside the game (#324)

Chosen by the owner on 2026-12-24. It replaces the Google Play Games boards of #300, which open in portrait over a landscape game and which few players use.

- **One table, one score.** 1,000 points for each finished round, plus up to 1,000 for the best first-round time in each aquarium. More play and better play both count.
- **Unity Leaderboards** keeps it. No account: the player gets a random number. A username is optional.
- **Nothing before a yes.** The service is contacted only after the player joins, and joining is offered from 16, like play data.
- **Usernames are other people's words.** They are filtered, can be hidden and reported, and hold at most 16 letters, digits, spaces, - or _.
- **The relaxed Cove gives no points.** It is meant to be endless.

## Momo starts with the very hungry fish (#295)

She feeds fish at 32% or less, below the 50% where the hunger bubble shows, so feeding stays the player's job at first. A lesson says so when she joins. The Notices hunger upgrade raises the limit to 50% for players who want her to take over. Decided by the owner on 2026-12-23.

## The game offers its own updates (#291)

The owner asked for this on 2026-12-23, because Google Play doesn't notify testers of a new version.

- **On the start screen only,** never during play and never over another question.
- **At most once a day.** "Later" leaves the player alone until tomorrow, and nobody is forced to update.
- **Google's own screen updates.** The game uses Google's small Android library directly, called from one Java file, instead of Google's larger Unity package.
- **Not for test APKs.** Only a copy installed from Google Play can learn about an update. Everywhere else nothing appears.

## Momo feeds for the price of food (#280)

The owner put a helper that feeds the fish next on the list on 2026-12-23.

- **She saves taps, not coins.** Each pellet costs the usual price, so owning her never makes the tank richer by itself.
- **Beside the food limit, not inside it.** Her pellets are marked as served and do not count. Otherwise buying her would block the player's own feeding.
- **A limit on what she can do.** Untrained she looks after about three fish. Only all her upgrades, 10,400 coins, cover a full tank. While Chomper hunts she hides.
- **Unlocked late,** by a goal after both Koro and Lumi, when a tank has more mouths than a player wants to feed by hand.

## A finished goal pauses, and a tap takes its reward (#282)

The owner asked for this on 2026-12-23. It replaces "When play stops" of #109, where coin goals only turned the pill gold while play carried on.

- **Every goal** opens a window: what was achieved, what it brings, and one button that says what the tap does ("Collect 25 coins", "Unlock Lumi"). Coins and unlocks come with the tap, not before.
- **Never lost:** the reward is saved as owed (`owed`, a bit per goal) and is offered again when the aquarium is opened.
- **Never in the way:** with an enemy in the tank or another window open, it waits. The pill stays gold meanwhile, and a tap on it opens the reward.
- **Exceptions:** the first steps pay at once, because the lesson needs the coins and Lumi. The last goal has the win screen.

## The first steps are played, not read (#245)

Each step waits for the player and shows one thing to touch. Free food, coins that stay and hidden buttons take away every way to fail or get lost while learning. Creatures are explained when they first matter, not all at the start. Starvation in Sunlit Cove begins with the goal that also brings Chomper, so the danger arrives once the player knows how to feed, collect and buy. A video was left out: it would teach less than doing, add size and need redoing for each language.

## Bloo and treasure · #86

At 848 × 477 the original round eye and pencil-thin spikes made Bloo look startled even at rest. The revised swim and inflated poses use Goldie's warm iris, a swept fin and curved gold tips. The treasure has an uninterrupted fan of pale ribs and a darker scalloped rim for contrast against sand. Chomper’s lower jaw now covers the roots of all three teeth. The ordinary coin, pearl and repel crescent stay unchanged. Compare [before](BlooComparison/Before.png) and [after](BlooComparison/After.png).

## 2026-12-17 · Privacy policy

Open the bilingual policy in the system browser only when the player taps Privacy Policy in Settings. Use a fixed HTTPS address without game state or player identifiers. Keep the existing pause behavior when switching apps.

## Each reef stage adds its own painted piece (#163)

The repeated sea-grass tufts of #152 made way for Codex's coral fan, ribbon grass and honey tubes (#154), one per stage, at the rectangles in `ArtSource/CovePlants/README.md`. Every plant now has its own cut-out, so `TankView.Plants` no longer reuses or mirrors art. The honey tubes are stiff and don't sway.

## Leaving the game from the mode choice (#164)

The start screen has an Exit game button under the mode cards, and Android's back button does the same there. As with Save & exit, iOS doesn't get it, because iOS apps must not close themselves. The developer speeds are 1x, 2.5x and 5x.

## Bloo's upgrades help without replacing taps (#165)

Three tracks, open once Bloo is owned: guard range 1.8 to 3, recharge 4 to 2.2 s, and shove power 2 to 3 taps. Level 0 keeps the values from #48. Chomper has 8 health, so a full Bloo still needs three shoves to drive him off alone.

## Emerald Forest is a tank of its own (#166)

The second scenario is a third `GameMode` with Adventure's rules (`IsAdventure()`), its own save file (`-forest`) and its own `MissionList`. It opens once the Sunlit Cove Adventure is won and stays open. Each regrown stage adds 0.4 to Lumi's radius, following the kelp idea in `HABITATS.md`: restoring the habitat helps feeding. Coins don't carry over between tanks; the shared economy of #26 stays separate until this tank is playtested.

## Eelshade pauses Lumi's bonus and nothing else (#179)

- He comes only after the player has seen a link in the forest, so losing the bonus means something.
- Taps count on his way in as well as while he coils. The habitat study only had taps on the coil; acting on the warning should pay off.
- He and Chomper take turns, so there is never more than one thing to fight.
- He gives no coins when driven off. Getting the bonus back is the reward, and nothing can be farmed.

## Eelshade winds up before he strikes (#183)

From the owner's playtest of 0.1.66. He used to glide onto Lumi and switch to the coil in one frame, with no sound on the way in.
- The approach is 3.8 s instead of 3, and its last 1.1 s is a wind-up: he waits beside Lumi, draws back, then darts in. Taps count throughout, so the wind-up is also the moment to stop him.
- A warm ring closes on Lumi and meets her as he strikes. Under Reduced motion it keeps its size and brightens.
- Three cues instead of two. His arrival plays the coil notes a fourth lower, and the music dips under each one.
- His tap sound is Chomper's an octave up, because most of the original sits below what a phone speaker plays.

## Emerald Forest uses the canopy painting and its own plants (#186, #168)

- `Canopy.png` replaces the contents of `Content/Art/EmeraldForest.png`, so its GUID and the prefab link stay. The painted canopy is permanent scenery.
- One plant per stage: jade fronds, amber rosette, sun kelp. They sit away from the rectangles in `ArtSource/ForestPlants/README.md`, which were made for the older plate: the kelp would have covered a painted trunk. `TankView.Plants` holds the current positions.
- `Terrace.png` replaces the contents of `ForgottenKingdomPlate.png`. The builder now keeps that file at 100 pixels per unit. Nothing loads it until the third tank exists.

## Eelshade's head is the target (#191)

From the owner's playtest of 0.1.68: too weak and too easy to target. More health alone would only have meant more tapping on a still target, so the challenge is aim.
- Only the head takes hits, four of them, at least 0.3 s apart. The rest of the body still absorbs taps, so a miss never buys food, and a notice says where to aim.
- The head circles Lumi at 100 degrees a second. Each hit reverses it and adds 30.
- Taps are measured in the art's units (`TankScale`), because the tank stretches on wide screens and the sprite doesn't.
- He holds Lumi for 8 s instead of 3. The rule from #179 stays: he pauses her bonus and nothing else.

## The Forgotten Kingdom puts Koro first (#194)

- The third scenario is a fourth `GameMode` with Adventure's rules, its own save file (`-kingdom`) and its own `MissionList`. It opens once Emerald Forest is restored, as the forest does after the Cove.
- Its own rule comes from `HABITATS.md`, where the repaired arch helps Koro. For now each restored piece makes Koro 20% faster. The shortcut through the shell gate waits for Reefcrab, who will grip that gate and close it.
- The helpers arrive in a different order: Koro with the third Goldie, then Chomper and Bloo after Koro's first 10 coins, and Lumi once 6 Goldies have grown up.
- The mosaic stands right of the place in `ArtSource/Kingdom/README.md`, clear of the Feed button.

## Reefcrab shuts only the shortcut (#196)

- `HABITATS.md` left two options: a miss pauses Koro, or Reefcrab closes just the shortcut. The second is in the game, so a miss never costs more than time.
- One tap per claw would repeat what made the first Eelshade too easy. Claws grab again, and he must lose his grip three times.
- He first comes after Koro has used the gate, as Eelshade first comes after Lumi's glow has been seen.
- The gate and mosaic positions come from the painting on the current screen, and he moves in where a notch would cover his right claw.

## Bubbles are scenery, not signals (#160)

- They are clear and silent, stay behind every creature and fade before the HUD, so they are not taken for hunger bubbles or coins.
- They use their own random numbers, so they never change what happens in a tank.
- All three tanks have them, although the issue named only the Cove.

## Eelshade is a timing challenge (#200)

A dot circles the coiled eel at 140 degrees per second, 15 faster after each hit. Taps count inside arcs of 110, 75 and 50 degrees, plus 6 degrees of forgiveness on each side. Where on the ring the finger lands does not matter, only when. A miss resets the count, and he never leaves unbeaten. The dot moves under Reduced motion too, because it is the game itself; the flash and shake go.

## The shop is priced for more than one sitting (#200)

Whole shop: 71,015 coins over 32 levels, from 7,615 over 26. `CurveTests` keeps the total time at more than 2.5 times the old one and the first upgrade as quick as before. Levels were only added at the top, so older saves keep what they bought.

## Goals are told with pictures (#201)

A goal's picture, its few words and the way its steps are counted come from its kind in `CoveHud.Missions`, so a new goal needs no new text. `Mission.goal` keeps the full sentence, shown only when a card is tapped. `Mission.unlocks` is gone: the window shows portraits of whoever `grants` brings.

## The interface steps back for the aquarium (#204)

Controls hide after 8 seconds without a touch, unless the player is needed. In the Cove a hungry tank does not count as needing the player, because nothing can be lost there; in Adventure a starvation countdown does. The tap that brings the controls back never feeds, so watching costs nothing. The shop row shows only what is for sale, and hints fade once read.

## Reefcrab is dangerous (#209)

This replaces two choices from #196: that a miss never costs more than time, and that he leaves by himself. The owner found him harmless. He now stays until beaten and kills a grabbed Goldie unless its claw is hit three times within 4 seconds. Persistent favourites are never grabbed, as they never starve. He holds one fish at a time and pauses between grabs, so a loss can always be prevented.

## One calm loop per tank, loaded on demand (#198)

The calm loops are stored as Vorbis since #329. `AudioTests` checks that their length still matches, so they stay in step with Undertow. They do not preload: `CoveAudio` loads the open tank's loop and releases the others. The 8 MB limit in `AudioTests` now counts what one tank holds in memory. Vorbis remains the option if the download size becomes a problem.

## Centred screens and camera holes (#214)

Tank controls live inside the safe area, which follows the phone as it turns. Full-screen menus stay centred on the whole screen, because their backgrounds should reach the edges; anything wide on them, such as the start screen cards, must fit between the wider side strip on both sides. `EverythingStaysInTheSafeArea` checks this.

## Tanks are earned, also in test builds (#217)

Each Adventure tank opens when the one before it is completed. Having a save in a tank no longer opens it. Test builds keep the locks, so what testers see is what players get, and carry a switch that opens every tank without recording it as earned.

Timing games keep what the player must watch above the finger: Eelshade's ring uses only its upper half. Camera shake moves only the picture, never the controls or where taps land, and Reduced motion turns it off.

## Bending part of a picture (#85)

Creatures drawn as one picture move their loose parts with the `CreatureSway` shader: it bends the picture past a chosen line and leaves the face and body alone. Use it before asking for extra poses. Ask for poses when limbs have to change shape, as Koro's legs and claws do.

## A Goldie lost to an enemy (#98)

Reefcrab's catch follows Codex's [study](GOLDIE_LOSS.md): a recoil away from him over 105 ms, a fade from 140 to 630 ms, and three clusters of bubbles at 92, 235 and 422 ms, gone within a second. EnemyLoss.wav plays once in place of FishLost, never with it. The bubbles are larger than the first try, which was too small to read on a phone. They use a fixed pattern, so the effect is the same every time. With reduced motion there is only the 340 ms fade and the cue. Nothing is saved, so a reload never replays it. Chomper stays nonlethal.

## Store captures come from a script (#222)

The Google Play captures are staged by `StoreShots`, a PlayMode fixture that is skipped unless `AQUAHAVEN_STORE_SHOTS` is 1. Every shot is the real game with its own HUD at 1920 × 1080. The Adventure shot shows Emerald Forest in play instead of a goal card, because the card hid the game. The release target is fixed at API 36 in `AndroidBuild`, so installing a newer SDK cannot change it unnoticed.

## Slider touch areas (#228)

Each volume slider has an unseen touch area 104 units high in rows 112 apart, reaching 44 units past both ends. The bar keeps its thin look. The rows sit 22 units higher to stay clear of Done.

## Playtest polish: Lumi's glow, a spreading reef, the Upgrades button and coin chimes (#152)

From the owner's playtest of 0.1.54:
- **Lumi's starting glow** is radius 2.5, down from 3.4. Its three upgrades now go 3.4, 4.3 and 5.2, so the top level is unchanged and each purchase widens it more.
- **The reef spreads.** Stage 2's arch fronds were too faint to notice. Each later stage now also plants copies of the sea-grass tuft on open sand: two with stage 2 and one with stage 3. The full reef, which the Cove always shows, is the three painted plants plus three tufts. Stage 2 reads "spread sea grass across the sand".
- **Restored plants glow.** A warm halo pulses behind each newly restored plant for 6 seconds and fades over the last 2, so it's clear what the purchase changed. That's the owner's correction in 0.1.58: the first version glowed for 3 minutes. It's steady under Reduced motion.
- **The Upgrades button** mirrors Feed in the bottom-right corner, where the hint bar already leaves room. It used to sit over the vase.
- **Coin chimes.** A quick chain climbs a major pentatonic scale (root, 2nd, 3rd, 5th, 6th, octave) instead of semitones. Only a lone pickup gets the random detune, so overlapping chain notes stay consonant and in tune. Once a chain reaches the top, the octave and the fifth below it take turns. That's the owner's note in 0.1.59: a repeated top note sounded like an alarm clock.

## The first link needs a meal inside Lumi's glow (#149)

The link used to be recorded when any grown Goldie was inside Lumi's glow. The glow covers much of the tank, so "First link" completed on the tick after Lumi was bought, with no action from the player. Now a grown Goldie has to eat a pellet inside the glow, as the coach already said. The goal reads "Feed a grown Goldie inside Lumi's glow" and the pill "Drop food in Lumi's glow". The "Coins +x% in the ring" notice shows once per session instead of on every entry. In the Cove, Chomper's first visit also waits on the link, so it now follows the same meal. Saves that already have the link keep it.

## Reef restoration in Adventure (#13)

Approved by the owner on 2026-12-21. A new Adventure tank starts bare: it shows the plants-removed plate, while the Cove always keeps its full reef. After the "First link" goal, which also starts Chomper's visits, the Upgrades shop opens a **Reef** tab with one row that sells three stages in order: the sand tuft (120), the arch fronds (250), then the kelp bed (450). A bought stage grows up from its root with a small overshoot and fades in once the shop closes, with a soft chime, then sways like the Cove's plants. Under Reduced motion it only fades in. Saves keep the stages, and older Adventure saves start bare. The final "Sanctuary" goal, and Adventure's win, now need the whole reef as well as a full tank of grown Goldies. The coach points at the first stage once it's affordable, and at the reef when a complete tank is still waiting on it. The art is Codex's plant cut-outs from #134, so nothing new was needed. A painted Reef icon is requested from Codex; the current one is the sand tuft cut-out.

## Chomper's wind-up before a lunge (#85)

When Chomper's lunge is ready and his target comes within 1.1 units of his reach, he draws back: up to 14% narrower and 8% taller, warming toward coral. Then the existing lunge stretch snaps out. At his 2.2 units per second, that's about half a second of tell, enough for a tap or for Bloo. Only the view changes: lunge timing, reach and damage are untouched. Under Reduced motion the warm tint remains and the squash doesn't.

## Living background (#23)

The painted Cove now has two restrained motion layers drawn in code. Plankton motes are 26 small cream specks that drift slowly up through the water, sway a little and fade at the sand and the surface. Three very soft patches of sunlight wander and breathe over the sand. Both sit just above the painted background (sorting order -50) and below every creature and pickup. The motes peak at 30% opacity, so they never compete with fish, food or coins. Reduced motion hides both. There are no per-frame allocations, and the 29 sprites share two textures generated once.

**Swaying plants (#134).** Codex separated the arch fronds, the sand tuft and the right-hand kelp from the painted background, and painted a plate with them removed (`ArtSource/CovePlants`). The tank draws that plate, and the start screen keeps the original. Each plant is a small mesh on the background's transform, so it stretches with the plate on any screen shape. Each sways from its root and bends more toward the tip, by at most 3, 4 and 12 plate pixels. The kelp is pinned at the right screen edge, where its painting is cut off. A rigid rotation would show that cut. The plants sit at sorting order -60, above the plate and behind the plankton and every creature. Reduced motion holds them straight. A distant fish silhouette is still an idea for later.

## Encounter HUD: Chomper's health and the Bloo coach (#46)

**Health pips.** While Chomper hunts, a row of small dots floats above him, one per hit he can take (8 by default). Each tap that lands, and each of Bloo's shoves, empties a dot, and the emptied dot pops briefly. The player can see that taps count and how close Chomper is to fleeing. The dots stay small and warm-toned instead of forming a big bar, so they never compete with the fish. They disappear when he leaves. With Reduced motion on, the pop is skipped. Near the surface, where the row would reach past the top of the play area into the shop row, it flips below him.

**Bloo coach.** Bloo unlocks once Chomper has appeared. The first time the player can afford Bloo, the gold coach frame points at Bloo's shop slot and the hint reads "You can afford Bloo: it fights Chomper". This follows the same rule as the other purchases (#35). Lumi and Koro are still pointed out first.

**Hint priority.** The hint bar shows the first of these that applies:
1. A timed notice, such as "Chomper is coming! Tap him to drive him off" (3 s). Each notice announces something that just happened, and the fish's own bubbles keep showing hunger meanwhile.
2. An Adventure starvation countdown.
3. "Collect a coin to buy food" when the player can't afford food.
4. First-time steps: the first meal, then the first coin.
5. "Starving! Feed now", then "Hungry! Tap to feed".
6. The coach: the next purchase to make, in the order Goldie, Lumi, Koro, Bloo.
7. Creature tips and growth progress.

Hunger stays above the coach, so the game never asks the player to shop while a fish needs food.

## Upgrade shop, and food from one pellet (#114, #25)

![The upgrade shop on its Food tab](Screenshots/UpgradeShopFoodPhone.png)

The owner asked for an upgrade shop and clearer food upgrades on 2026-12-17. Food should start slow, one pellet at a time, so the player feels a little struggle and then improves step by step. This replaces the food chip of #54.

**Food limit.** You start with one pellet in the water at a time. The limit then rises one step per level:

| Level | Pellets at once | Price |
|---|---|---|
| Start | 1 | – |
| 1 | 2 | 25 |
| 2 | 3 | 50 |
| 3 | 4 | 90 |
| 4 | 5 | 150 |
| 5 | 6 | 240 |
| 6 | 8 | 380 |

The food upgrade opens as soon as the tank has more than one mouth to feed: a second Goldie, or a grown one. With the starting coins, buying the second Goldie leaves 20 coins, just short of the first upgrade, so the first coin a fish makes goes toward more food. A refused drop says why and what to do: "One pellet at a time. Get more in Upgrades".

**Seeing the limit.** Pellet pips along the bottom of the Feed button show one pip per pellet allowed. A bright pip is a pellet you can still drop, and a faded one is in the water. You can see the limit before a drop is refused.

**The shop.** It follows `References/UpgradeShopConcept.png`.
- The **Upgrades** button (boost chevrons) sits above Feed. It appears once anything is on sale and shows a gold dot while you can afford something.
- The panel has the balance and a close button, plus a tab for each group with something open: **Food**, **Koro** once owned, and **Lumi** once owned.
- Each row shows what the next level changes, now → next, and a mint price pill. A dim pill can't be afforded yet, and "Max" means the top level.
- The tank holds still while the shop is open, so shopping never costs a fish a meal. Back or Escape closes it, and it reopens on the last tab.

**Helper upgrades (#25).** These use the values and prices from `PROGRESSION.md`.
- **Koro:** swim speed 4 → 7.5 units/s, pickup time 1 → 0.3 s, and landing sense (it waits where a falling coin will land).
- **Lumi:** ring radius 3.4 → 5.2 and coin boost +20% → +35%. Lumi now starts at the proposed smaller ring (3.4, was 4.6) and +20% (was +25%), which the playtest asked for.

The values are in `CoveBalance`: `foodLimits`, `foodUpgradePrices` and one `UpgradeTrack` per helper upgrade. Every level is saved per tank and validated. Older saves start at level 0.

## Food limit with upgrades (#54)

*Superseded by the upgrade shop (#114): the limit now starts at one pellet and the chip became the shop.*

![The food upgrade chip above Feed](Screenshots/FoodUpgradePhone.png)

This follows `PROGRESSION.md` (#53): you can only have so many pellets in the water at once, and upgrades raise the limit.

| Level | Pellets at once | Upgrade price |
|---|---|---|
| Start | 3 | – |
| 1 | 4 | 50 |
| 2 | 6 | 150 |
| 3 | 8 | 400 |

The values are `foodLimits` and `foodUpgradePrices` in `CoveBalance`.

- **A drop over the limit:** it's refused with no charge, and the message names the limit and points to the upgrade, for example "3 pellets at a time. Upgrade Food for more". Free food when you have no coins works at every level.
- **The upgrade chip:** it sits right above Feed and shows the limit now and next, plus the price, for example "Food 3 → 4 · 50". It appears once a Goldie has grown up, when the tank first needs more food than a single fish. It dims while you can't afford it and leaves at the top level. The top shop row stays as it is.
- **Saving:** the level is saved per tank and validated.

## Sunken treasure: a reward for attention (#28)

![A treasure shell on the sand beside a coin](Screenshots/TreasurePhone.png)

A reward for paying attention. Settings are in `CoveBalance`.

- **When:** once a Goldie has grown up, a peach scallop shell drifts down every 75–150 seconds of play (`treasureGap`).
- **How long:** it rests on the sand for 8 seconds (`treasureLife`). Then it flashes like an expiring coin and fades.
- **Reward:** a tap or swipe near it pays **120 coins** (`treasureCoins`). Taps get a little extra reach (`treasureReach`), since the shell is larger than a coin.
- **Only the player takes it:** Koro and Chomper ignore it, so it rewards the player's own attention.
- **Never during Chomper:** none arrives during a Chomper visit, so it never competes with defending the tank.
- **Timing and saving:** the countdown only runs while you play, and the gap comes from the saved seed. The shell, its countdown and a count of shells taken are saved and validated.
- **Cues:** "Treasure! Tap it before it fades" appears as it arrives, with a soft shimmer sound. Taking it plays a bright chime.
- **Art:** `AquaHaven ▸ Install Treasure` draws `Content/Art/Treasure.png` reproducibly.

## Rare pearls from happy, fully grown Goldies (#27)

![Pearls beside coins](Screenshots/PearlsPhone.png)

Good care now pays off with a surprise.

- **Who drops them:** a fully grown Goldie that is not hungry, starving or frightened makes a **pearl** instead of a coin 1 time in 8 (`pearlChance`, `CoveBalance`).
- **Value:** 4 coins (`pearlCoins`), so 60.
- **How it looks:** round, cream, with a single glint and the coin's warm brown outline, so it reads by shape, not just tint. It shimmers instead of spinning and draws a little larger than a coin. `AquaHaven ▸ Install Pearls` draws it reproducibly as `Content/Art/Pearl.png`.
- **Pickup:** taps, swipes and Koro all collect pearls. The "+60" popup shows its worth, and the pickup rings a fourth higher with a soft chime over it.
- **Chomper:** steals a pearl at its full worth, and spills it back as coins.
- **Lumi:** speeds up coin making but doesn't change the pearl chance, as the issue asked.
- **Rolls and saving:** the roll comes from the saved seed, and only for fully grown, content fish. The drop's `tier` is saved and validated, and older saves load as plain coins.
- **One tier:** pearls are the only rare drop for now. More tiers wait until a playtest shows they're wanted.

## Adventure goals: an open board instead of a chain (#109)

| Coin goal | New creature | The board |
|---|---|---|
| ![Celebration](Screenshots/GoalCelebratePhone.png) | ![Introduction](Screenshots/MissionCompletePhone.png) | ![Board](Screenshots/MissionListPhone.png) |

A playtest of v0.1.39 rejected the chain. Unrelated goals blocked each other, and "Let Bloo shove Chomper" could only finish by waiting three to five minutes for his next visit. The rule we follow from now on: **progress comes from building the cove, never from waiting**.

- **Open board:** every goal is open at once and completes in any order, one per tick. A goal that needs something says so ("Needs Lumi", "Needs Koro", "After the first link").
- **Unlocks:**
  - Lumi: grow a Goldie up.
  - Koro: Busy cove, 5 grown-up Goldies.
  - Chomper's visits, with **Bloo** in the shop at the same moment: the first link. The answer arrives with the threat.
- **Chomper as a bonus:** "Drive Chomper off" (+50) pays whenever it happens, and nothing depends on it. "Let Bloo shove Chomper" is gone.
- **When play stops:** a coin goal turns the pill gold for 2.6 s ("Goal done!  Raise 3 Goldies / +25 coins") while play carries on. Only goals that bring a new creature open the window: what you achieved, what joined, and a tip on using it. The window waits until Chomper has left and nothing else is on screen.
- **Pill:** shows goals done and the goal closest to done. Goals that can progress come first, then the largest share done.
- **Board:** each row shows its reward. Goals that need something are dimmed.
- **Goals:** Raise 3 Goldies +25, Grow up → Lumi, First link +40 → Chomper and Bloo, Drive Chomper off +50 (bonus), Busy cove → Koro, Helping claw +75, Sanctuary → win screen.
- **Saving:** a bit per goal (`goals`) and `goalVersion`. Chain saves from v0.1.38–v0.1.39 catch up once, quietly. Goals already met, or passed in the shared start of the chain, are marked done, with no rewards or celebrations.

## Adventure shop follows the missions; Koro gets its own mission (#107)

![Mission list](Screenshots/MissionListPhone.png)

A playtest of v0.1.38 found that the shop unlocked helpers on its own rules, ahead of the missions that announced them:
- Lumi and Koro appeared as soon as a Goldie grew.
- Bloo appeared the moment Koro was bought, because buying Koro started Chomper's first visit.

Approved list, replacing #84's seven missions:

| # | Mission | Goal | Unlocks or reward |
|---|---|---|---|
| 1 | Raise 3 Goldies | Own 3 Goldies | +25 coins |
| 2 | Grow up | A Goldie grows up | Lumi in the shop |
| 3 | First link | A grown Goldie in Lumi's glow | Chomper starts visiting |
| 4 | Hold the line | Drive Chomper off | Bloo in the shop |
| 5 | Guardian | Buy Bloo and let it shove Chomper | +50 coins |
| 6 | Busy cove | 5 grown-up Goldies | Koro in the shop |
| 7 | Helping claw | Buy Koro and let him catch 10 coins | +75 coins |
| 8 | Sanctuary | A full tank of fully grown Goldies | Adventure complete |

- **Unlock data:** each mission names what it grants (`MissionUnlock`: Lumi, Koro, Bloo or Chomper). In Adventure a helper joins the shop, and Chomper starts visiting, only once that mission is done.
- **Owned helpers:** a tank that already owns a helper keeps it in the shop.
- **Cove:** keeps the original rules. Helpers appear after a grown Goldie; Chomper comes after a link with Koro owned; Bloo after Chomper's first visit.
- **Koro:** he arrives when there are coins to catch. He no longer gates Chomper.
- **First link:** "Lead a grown Goldie into Lumi's glow". The window explains why it matters: Goldies in the glow make coins 25% faster.
- **Shop row:** lays out only the slots that are open.
- **List layout:** the rows are tighter so eight fit above Close.
- **Existing tanks:** mission progress is kept by position. The first five missions are unchanged, so existing tanks carry on.

## Adventure missions (#84)

| Mission complete | The list |
|---|---|
| ![Mission complete](Screenshots/MissionCompletePhone.png) | ![Mission list](Screenshots/MissionListPhone.png) |

Approved list for Sunlit Cove Adventure, in order:

| # | Mission | Goal | Unlocks or reward |
|---|---|---|---|
| 1 | Raise 3 Goldies | Own 3 Goldies | +25 coins |
| 2 | Grow up | A Goldie reaches its second stage | Lumi and Koro in the shop |
| 3 | First link | Own Lumi and Koro, feed a Goldie in Lumi's ring | Chomper starts visiting |
| 4 | Hold the line | Drive Chomper off once | Bloo in the shop |
| 5 | Guardian | Buy Bloo and let it shove Chomper | +50 coins |
| 6 | Thriving cove | 8 Goldies, 3 fully grown | +75 coins |
| 7 | Sanctuary | A full tank of fully grown Goldies | Adventure complete (the win screen) |

- **Unlocks:** the unlocks are the game's existing rules, so balance doesn't change. Missions name the progress rather than gate it. The coin rewards stay below one Goldie's price.
- **Data:** the list is a `MissionList` asset, `Content/Levels/Sunlit Cove Missions.asset`, with editable titles, goals, counts, rewards and unlock text. The simulation measures each goal kind.
- **Pacing:** one mission at a time, and at most one completes per tick, so each gets its own window.
- **Saving:** progress and the drive-off count are saved with the Adventure tank. A tank saved before #84 skips the missions it already met, with no rewards or windows.
- **HUD:** in Adventure a pill under the fish counter replaces the goal chip ("3/7  First link", with progress). Tapping it opens the list: done, current and later missions, with play paused. The Cove keeps its goal chip and has no missions.
- **Completion window:** play pauses behind it. It shows what you achieved, what it unlocked and what comes next. One tap on Continue closes it.
- **Final mission:** the win screen shows it instead. If a full tank completes Thriving cove in the same tick, the win screen takes precedence.
- **No failure:** missions cannot be failed. If Chomper leaves on his own, mission 4 waits for his next visit.

## Pause menu: primary actions first, settings apart (#89)

| Pause | Settings |
|---|---|
| ![Pause menu](Screenshots/PauseMenuPhone.png) | ![Settings panel](Screenshots/PauseSettingsPhone.png) |

The old menu put eight buttons in one grid, and Save & exit got lost among them.

- **Main panel:** Resume (gold), Save & exit and Main menu are stacked and large. Below a gap, Settings and Restart share a row of smaller buttons.
- **Restart:** muted red, and it still asks for a second tap.
- **Settings panel:** opens in the same place, one panel at a time. It holds Sound (which opens the existing sound panel), Motion with its one-line note, and Back.
- **Developer row:** Speed and Goldie 2D/3D appear only in development builds.
- **Two taps:** every action is at most two taps from pausing. Every pause opens on the main panel.
- **iOS:** Save & exit is hidden there, as before, and Main menu moves up into its place.
- **No prefab rebuild:** the layout is built at runtime from the HUD prefab's existing buttons, like the earlier exit button.
- **Mockup step:** the issue asked for a mockup first. The phone captures served as the mockup, reviewed before merging.

## Fish counter under the balance (#92)

| Counting | A loss |
|---|---|
| ![Counter shows 2](Screenshots/FishCounterPhone.png) | ![Counter flashes red with -2](Screenshots/FishLossCounterPhone.png) |

- **Counter:** a dark pill under the balance shows a Goldie and the number of fish. It's visible in both modes and correct after buys, deaths and reloads.
- **Why a separate pill:** the "Raise 3 Goldies" goal chip hides once the creature shop opens, so it couldn't serve as the counter. It stays as it is.
- **A loss:** the counter drops at once, flashes red and shakes briefly. A "-1" rises inside the pill. Losses within the 1.2 s flash add up ("-2").
- **Sound:** the existing Fish Lost sound plays with it.
- **Reduced motion:** keeps the red flash and the number, without the shake or the rise.
- **Prefab:** the counter goes into the existing HUD prefab with `AquaHaven/Install Fish Counter`.

## Goldie's starvation death plays out (#93)

![Two lost Goldies mid-death](Screenshots/StarveDeathPhone.png)

Built from Codex's [GoldieLoss study](GOLDIE_LOSS.md).
- **Timing:** the simulation still removes the fish at once. Its view leaves the row and plays the last pose out, starting on the same frame as the existing Fish Lost sound, which plays once per loss:
  - the fish stops swimming;
  - it turns belly-up by 0.69 s;
  - it drains to grey by 0.77 s;
  - it drifts up about one body length, never above tank y 2.3, clear of the HUD;
  - it fades from 0.82 to 1.5 s.
- **Reduced motion:** a 0.34 s grey fade in place, with the same sound and notice.
- **Real time:** the death runs on real time, so it finishes while the tank is paused.
- **Last fish lost:** the No fish left panel waits until every death has finished.
- **Pooling:** finished views go back to a pool for the next Goldie bought.
- **Never triggers a death:** a rescue, a reload or a Chomper bite.
- **Not done:** the study's closed eye. The Goldie sprite has its eye painted in, so closing it needs new art.

## Adventure shares the win screen for now (#101)

Playtest: every Goldie grown in Adventure, but no end screen. The #80 win was Cove-only, because Adventure is meant to end with restoration (M4), which isn't built yet.

- **Temporary rule:** Adventure now wins under the Cove rule: `capacity` (12) Goldies, all at their final stage. It shows the same screen with Keep playing or Restart.
- **Later:** this gives way to the real Adventure ending, which comes with missions (#84) and the restoration finale.

## Chomper's coin theft is visible and fairer (#95)

| Theft | Driven off |
|---|---|
| ![Coins fly into Chomper, loot badge 3](Screenshots/ChomperTheftPhone.png) | ![Loot spills in a fan](Screenshots/ChomperSpillPhone.png) |

Playtest: Goldies seemed to stop producing during an attack, then a row of coins appeared when Chomper left. In fact he pocketed each coin the moment it appeared next to the Goldie he hunted, invisibly, and spilled them all in a straight line when driven off.

- **Rule change (approved):**
  - A new coin is safe from Chomper for `chomperStealGrace` (0.8 s).
  - A coin a Goldie makes within twice his steal radius pops sideways away from him (`coinPopSpeed` 2.6, easing to a stop), so the player gets a real chance at it.
  - Coins carry a saved `drift`.
- **Theft:** a stolen coin flies into his mouth with a hop over 0.3 s (0.12 s with Reduced motion). He puffs as he swallows it, with a low "gulp" (the nibble cue, pitched down).
- **Loot badge:** a dark pill with a coin and the count follows him while he carries loot, and pops when the count rises.
- **Driven off:** the loot bursts out in a fan, with sideways speeds up to `lootSpillSpeed` (2.4) and staggered pops. The notice reads "Chomper dropped N coins!".
- **Leaves on his own (Cove):** he still keeps the loot, and the notice reads "Chomper got away with N coins".

## Bloo's knockback is a slide, not a jump (#88)

![Chomper mid-slide in his recoil pose](Screenshots/BlooKnockbackSlide.png)

- **Simulation:** when Bloo repels Chomper, the hit, damage, stun and events commit on the same tick as before. Only the movement changes: Chomper eases out (cubic ease-out) from where he was hit to the pushed point over `blooKnockTime` (0.25 s), and does nothing else while sliding.
  - Reduced motion shortens the slide to 0.12 s.
  - The slide (`knockFrom`, `knockTo`, `knockTime`, `knockSpan`) is saved with the encounter, so a reload mid-slide finishes it.
  - A defeating shove slides first, then retreats.
- **View:** while sliding, Chomper keeps facing Bloo instead of turning to his direction of travel. He tips nose-up by up to 22° and squashes slightly, easing back to his swim pose as the slide ends. Reduced motion skips the pose.

## Special creatures draw above the Goldies (#87)

![Crowded tank at phone size](Screenshots/CrowdedTankPhone.png)

Goldies outnumber the special creatures and covered them up. New draw order, back to front:

| Order | What |
|---|---|
| −100 | Background |
| −4, −3 | Bloo's and Lumi's rings |
| 1–3 | Goldie tail, body, wing |
| 5 | Koro |
| 6 | Lumi (was −2) |
| 7 | Bloo (was −1) |
| 10, 11 | Goldies' hunger or heart bubble and Lumi boost mark |
| 14 | Chomper's ripple |
| 15 | Chomper |
| 16 | Bloo's shove crescent |
| 20 | Food |
| 30 | Coins |

This reverses the #49 choice to keep Bloo behind the fish. Bloo's guard gap (1.8 units) still keeps it off the Goldie it guards.

## Adventure starvation: warning, rescue and retry (#7)

Built from Codex's phone mockups, with in-game captures matching their three states:

| Warning | Rescued | No fish left |
|---|---|---|
| ![Countdown above the starving fish](Screenshots/AdventureStarveWarningPhone.png) | ![Heart and confirmation after the rescue bite](Screenshots/AdventureStarveRescuePhone.png) | ![Retry Adventure panel](Screenshots/AdventureStarveStrandedPhone.png) |

- **Who can die:** only in Adventure, and only fish that are not `persistent` (the flag reserved for favourites). The Cove keeps the soft starving state. Nothing advances offline, because the clock only runs in play.
- **Timing:** a fish is warned when it starves (`starvingAfterSeconds`, 10 s empty) and dies at `adventureStarveDeathSeconds` (30 s empty). That gives a 20 s countdown, and death always comes at least 1 s after the starve point.
  - The countdown replaces that fish's hunger bubble, and the hint bar says "Tap water above Goldie to feed".
  - A rescue bite clears it, shows the usual heart and "Goldie ate and is safe".
- **A death:**
  - The fish is removed, and later fish ids shift down. Food reservations and Chomper's target follow them, and a pellet the dead fish had reserved is freed.
  - The fish views shift with the ids, and a hidden view comes back fresh for the next Goldie bought.
  - Sounds: the Codex auditions Starvation Warning (countdown start) and Fish Lost (death, music ducked).
- **Empty tank:** "No fish left" opens only when no fish remain and the balance plus every coin still in the water cannot buy a Goldie. Otherwise the tank keeps playing and the hint says to buy or collect.
  - Retry Adventure is the mode's own restart (the Adventure save only). It plays the Adventure Retry cue once the fresh tank loads.
- **Still locked:** Adventure stays "Coming soon" on the start screen, so this is reachable in tests but not yet on the phone. Unlocking Adventure is a separate decision.

## Cove win screen and play stats (#80)

![You win at phone size](Screenshots/WinScreenPhone.png)

- **Win rule:** a Cove tank wins when it holds `capacity` Goldies (12) and every one has reached its final stage. Adventure keeps its own ending: restoration (M4). The check runs on the simulation clock after each tick, and the tank pauses behind the screen.
- **Choices:**
  - **Keep playing:** sets `won`, so that tank never shows the screen again and plays on indefinitely.
  - **Restart tank:** reuses the pause menu's restart, with a confirm tap.
  - **No choice yet:** closing the app before choosing shows the screen again on the next launch.
- **Stats:** saved with the tank.
  - Totals: play time (simulation seconds, so pauses and the start screen don't count) and coins earned. Coins earned rises on every credited pickup and never falls when coins are spent.
  - Samples, every 30 s: coins earned, Goldies, grown Goldies.
  - Size limit: when the history reaches 120 samples, every other sample is dropped and the interval doubles. Any length of game fits in at most 120 points per series, and the save stays small.
  - Saves from before #80: coins earned starts at collected × coin value, and the graphs start from the moment of the update.
- **Graphs:** a small uGUI `LineGraph`, rebuilt only when the screen opens.
  - Coins earned has a soft fill.
  - Goldies has two lines, all (teal) and grown (gold), on a 0–capacity scale.
  - Axis labels show the start and end time. The top value is rounded to 1, 2 or 5 × 10ⁿ.
- **Sound and layout:** the growth flourish plays louder, with the music ducked. The panel is installed into the existing HUD prefab by `AquaHaven/Install Win Screen`; new builds include it.

## Bloo art, shop slot and protection radius (#49)

Proposal, built from the Bloo concept sheet (swim, inflate, repel), which stays a local reference like Chomper's.
- **Art:** `ArtSource/Draw.ps1` redraws Bloo as vector sprites in the helpers' style: cornflower body, ivory belly, blunt muted-gold spikes and a worried brow. `Bloo` is the swim pose, with spikes tucked and a small smile. `BlooPuff` is about 25% larger with spikes raised all round, a braced "o" mouth and a puffed cheek. Both share one canvas, so the swap reads as inflating. The swim body is about 1.6 tank units across, tail included.
- **Poses:**
  - **Swim:** Bloo bobs gently while following the fish.
  - **Inflate:** Bloo puffs up, with a short pop, once it is ready and Chomper is within 1.8 radii. The rules raise `BlooBracing` for this.
  - **Repel:** on the shove, Bloo stays puffed and leans in. One pale-blue crescent of water (`BlooShove`) travels toward Chomper and fades over 0.45 s. There is no shield dome.
  - **Recharging:** Bloo is dimmed slightly, the same cue as Chomper's tap cooldown.
  - **Reduced motion:** keeps the pose changes and drops the pop, bob, lean and crescent travel.
- **Protection ring:** `BlooRing` is drawn in Bloo's blue, restrained like Lumi's ring and sized to the 1.8-unit radius. It fades in only while Chomper is warning or attacking, is brighter when Bloo is ready, and stays faint while Bloo recharges.
- **Shop:** a fourth slot after Goldie, Lumi and Koro appears once Chomper has shown up. It reads "Bloo 200", then "Bloo guarding" and "Bloo N shoves" once owned. The row is now centred between the balance and the pause button and shrinks only when the slots would touch them. Four slots keep full size on a 20:9 phone and shrink to about 87% at 16:9. Three slots keep their old layout at 16:9 and now also fit 4:3 without overlapping the balance.
- **Sounds:** `BlooInflate` and `BlooRepel` come from the audio auditions (`AUDIO_CUE_LIST.md`). Inflate plays when Bloo braces. Repel plays on the shove and ducks the music. A Chomper tap impact waits one frame, so a shove in the same frame replaces it, and taps stay silent for 0.2 s after a shove.
- **Existing prefabs:** *AquaHaven > Install Bloo* adds Bloo to the Tank, HUD and Sunlit Cove prefabs without regenerating them. Fresh builds get Bloo from `CoveBuilder` directly.
- **Guard position (changes #48):** in the first captures Bloo sat on the Goldie it guarded and hid it. Bloo now keeps `blooGuardGap` (1.8, about an adult Goldie plus puffed Bloo) from that fish, on Chomper's side, and floats the same distance above the school when there is no attack. Bloo is also drawn just behind the fish, above Lumi and the rings, so the Goldie it guards always stays visible when they briefly overlap.
- **Builder fix:** `CoveBuilder` now sets the company name to CDKGames, so a scene rebuild no longer undoes #73.

## Bloo defender rules (#48)

Proposal, built as pure simulation rules; art, the shop slot and the danger-only radius come with #49.
- **Unlock:** Bloo can be bought once Chomper has appeared (his first warning counts), for `blooPrice` (200). One Bloo per tank. Ecosystem tanks only.
- **Position:** Bloo swims at `blooSpeed` toward the middle of the school. During an attack it heads for the fish Chomper is targeting instead, so the defence follows the danger.
- **Inflation:** when Chomper is attacking, within `blooRadius` (1.8) of Bloo, and Bloo is ready, Bloo inflates. Chomper is pushed out to `blooRadius + blooKnockback`, can't lunge for `blooStun` (1.5 s), and loses `blooDamage` (2) of his 8 health. Bloo then waits `blooCooldown` (4 s).
- **Driving him off:** if an inflation takes Chomper's last health, he retreats and drops what he stole, exactly as with taps.
- **No stacking:** one Bloo, one inflation per cooldown. Taps and Bloo both count toward the same health, so the player and Bloo cooperate without multiplying each other.
- **Order:** Bloo acts before Chomper hunts in each tick, so an inflation can stop a lunge that would have landed in that tick.
- **Measured effect:** the EditMode comparison runs the same seeded attack on three Goldies with and without Bloo, with no taps. With Bloo, fewer fish are scared, Chomper leaves sooner, and Bloo alone drives him off in both Cove and Adventure.

All seven numbers are in `CoveBalance` (*Bloo defender*). Saves gain `bloo`, `blooPos`, `blooCooldown` and `blooRepels`; older saves load with no Bloo.

## Editor automation through Unity Pipeline (#71)

Approved by the user: the project includes Unity's free `com.unity.pipeline` 1.1.0 from the Unity registry. It lets the `unity` CLI drive the open editor (compile, run tests, enter Play Mode, capture the Game view and build) without taking over the screen. It also adds `com.unity.nuget.newtonsoft-json` and `com.unity.nuget.mono-cecil` to the lock file. The editor server listens only on localhost (port 7800). The runtime driver for development Player builds is opt-in under *Project Settings > Pipeline > Runtime* and stays off. Batch runs on an isolated copy (`Tools/Validate.ps1`) remain the way to test a branch other than the one open in the editor.

## Chomper hit feedback: vibration and wave (#67)

- **Vibration:** each damaging tap on Chomper gives a 28 ms buzz at medium strength; the tap that drives him off gives 70 ms at full strength. Taps during the cooldown don't buzz.
  - `Haptics` asks Android's vibrator for a one-shot of that length and strength. `Handheld.Vibrate` was rejected because it buzzes for about half a second.
  - On other platforms it does nothing and only counts requests, for tests.
  - Unity adds the VIBRATE permission because the code references `Handheld.Vibrate` on a branch that never runs.
- **Wave:** Chomper's sprite uses `AquaHaven/Chomper wave`, which is URP's unlit sprite shader plus a ring that spreads from the tap point and bends his body as it passes.
  - The ring travels 1.5 sprite-widths a second and fades over 0.6 s.
  - The bend is 0.08 of his width, about 8 px at phone size. The tap point is stored in sprite coordinates, so the wave stays on the spot that was hit as he swims.
  - A small ring also spreads on the water at the tap point for 0.4 s.
- **Reduced motion:** no wave and no ring. The vibration, the cooldown dim and the words stay.
- **Proposal:** a vibration on/off setting in the pause menu, next to Sound.

## Chomper sound effects (#47)

The warning plays on its own SFX source during the on-screen telegraph. Leaving the warning stops its remaining audio. Resuming a paused or saved warning seeks to the current encounter timer. The warning and retreat cues briefly duck both music layers using the existing notification mix.

Entrance plays when the attack begins. Tap audio follows accepted damage and has a 75 ms audio limit on top of the simulation's hit cooldown. The lunge plays when Chomper scares a fish. The encounter-clear cue marks the start of retreat, whether Chomper was driven off or left on his own.

## Undertow adaptive music (#47)

Afterglow and Undertow loop together on the Music group. The two clips share the same 32-second timeline and begin on the same DSP clock time. Undertow starts silent. Its gain follows Chomper's warning timer, holds through the attack, and fades over four seconds from the start of retreat. Afterglow dips to 68% at full intensity and then returns to its Cove level. Neither playhead changes on a phase change.

The tank pause freezes the fade. The pause menu pauses both sources together, and the Music slider and existing notification ducking apply to both layers. The first pass uses the audition's blend levels. Final balance still needs a phone-speaker check.

## Chomper art and telegraph (#45)

The in-game Chomper is a vector redraw in `ArtSource/Draw.ps1` based on the generated Chomper concept. He uses the same broad outlines and flat fills as the helpers, with a coral-plum body, a curved amber lure and a cream lower jaw. His sprite is 2.1 tank units wide at rest, inside the 2.4-unit hit diameter.

The three-second warning shows a dark silhouette and a ripple on his entry side. During play he faces his travel direction, stretches on a lunge, and briefly flashes cream and recoils when hit. The cooldown holds a softer dim until the next tap can land. Reduced motion holds still and keeps the dim cue. Encounters are enabled in the Cove now that the warning, visible enemy and tap feedback are present.

## Tapping Chomper (#44)

- **Touch priority** (GAME_DESIGN): UI, then Chomper, then coins, then empty water. The HUD sits above the water, so buttons already win. On the water, a press first tries Chomper, then coins; only an unused tap drops food.
- **Hits on press:** a press on Chomper counts as a hit at once. The gesture is then used up: no coin and no food, even while the tap cooldown runs.
- **Drags** only ever collect coins and never damage him, including a drag that starts elsewhere and passes over him.
- **Hitbox:** a circle of 1.2 units (`ChomperHitRadius` on the balance asset). His art (#45) must stay inside it, so the hitbox is always larger than the body.
- **Feedback:** the simulation raises `ChomperHit` on each hit, and `ChomperCooldown` runs from 1 to 0 while the next tap can't land yet. #45 draws both, with his art.

## Chomper's encounter rules (#43)

Pure rules on the fixed 60 Hz clock, in `AquariumSimulation.Encounter.cs`, saved with the tank. A save made mid-encounter resumes the same hunt. All values are on the Sunlit Cove balance asset.

- **Phases:** Idle → Warning (3 s, cannot be hit) → Active → Retreating off screen → Idle. Each change raises `ChomperChanged`, which the telegraph (#45) and the Undertow music layer (#47) will follow.
- **When:** the first visit comes after the first synergy (a Goldie in Lumi's ring with Koro owned). After that, a random 180–300 s after each visit. Ecosystem only; Classic has no threat.
- **Target:** the most vulnerable fish, re-chosen every second. Hungriest first, then smallest, then lowest id; fish already fleeing come last.
- **Cove bite:** Chomper lunges within 0.9 units, then waits 2.5 s. The bitten fish flees at chase speed for 3 s, drops any pellet it claimed and makes no coins meanwhile. It loses no fullness and is never lost.
- **Theft:** pellets and coins within 0.7 units of Chomper vanish. Each stolen coin adds its value to his loot.
- **Taps:** 8 hits drive him off, at most one per 0.12 s, and he drops his loot as coins. A tap on him never also feeds or collects.
- **Leaving:** in the Cove he leaves on his own after 20 s and keeps the loot. In Adventure he stays until driven off.
- **Off for now:** `EncountersEnabled` stays false in the game until Chomper has art (#45) and tap input (#44), so nothing vanishes without a visible cause.
- **Not built yet:**
  - Adventure bites with real stakes wait for adventure-scoped fish (#7).
  - Bloo (#46) and the encounter audio (#47) will hook into these events.

## Sound settings (#9)

The pause menu gains **Sound**, which opens a panel with three sliders over the paused tank. **Done** returns to the pause menu.

| Slider | Mixer channels it drives |
|---|---|
| Music | Music |
| Effects | SFX, plus UI taps and buttons |
| Ambience | Ambient |

- **Range:** each slider runs from 0 to 1 and maps to decibels as 20·log10(level), so the steps sound even. Below 1% the channel mutes (−80 dB).
- **Mixer:** the mixer exposes `MusicVolume`, `SfxVolume`, `UiVolume` and `AmbientVolume`. Levels apply from `CoveGame.Start`, because the mixer ignores changes made during `Awake`.
- **Where they're kept:** levels are app-wide, in PlayerPrefs (`AquaHaven.Volume.<channel>`), not in a tank save. Since #29 each mode has its own tank, and volume should not change between them. They are written on **Done**, or when the menu closes.
- **Ducking still works:** the in-game trims and music ducking still run on the audio sources, under these mixer faders.
- **Tests** never read or write the player's settings, apart from one check that restores the previous value.

## Uneaten food vanishes on the sand (#52)

The owner asked on 2026-12-13 for uneaten food to disappear once it reaches the sand, instead of lying there until its 12 s lifetime ends.

How it works:
- **Grace period:** a pellet vanishes after lying on the sand for `foodOnSandSeconds` in `CoveBalance`, default 0.5 s, so a fish already swimming to it can still eat it.
- **Fade:** the pellet fades out over that time. Reduced motion keeps it steady until it goes.
- **No new sound.**
- **Still the same:** the 12 s lifetime still applies to pellets that never land. Free food when the player is broke returns as soon as the pellet is gone. A fish that owned the pellet goes back to wandering or takes another pellet.
- **Old saves:** pellets already on the sand count their grace from when the save loads.

## Start screen (#29)

On launch, a start screen sits over the paused tank, with the game controls hidden. It shows the title and two mode cards, each with a one-line description:
- **Cove** reads *Continue* when a Cove save exists, otherwise *New tank*.
- **Adventure** shows *Coming soon* and can't be tapped until the M3 encounter lands.

How it works:
- **Saves:** each mode keeps its own file. The Cove keeps the original names (`sunlit-cove.json`, `classic.json`), so existing tanks open as the Cove. Adventure uses `sunlit-cove-adventure.json`.
- **Switching:** choosing the mode already loaded just resumes. Choosing the other mode saves, then reloads the scene with that mode's tank.
- **Last choice:** remembered in `PlayerPrefs`, and that mode's tank waits behind the start screen on the next launch.
- **Back to the start screen:** the pause menu gains *Main menu*. The visible menu buttons now sit two per row, with a lone last button centred, so the hidden debug buttons no longer leave gaps.

**Classic and Ecosystem** were never a player choice. They stay the `CoveBalance` *Variant* field, a developer setting (the #42 proposal), so nothing changed for them.

**Not yet:** Adventure has no rules of its own until #7 and #43, so its *Coming soon* card stays disabled.

## Cove and Adventure modes; what Chomper does (#42)

The owner chose this on 2026-12-13, before the M3 encounter work. The game gets two modes, chosen on a start screen (#29), which is now built first:
- **Cove:** cozy and endless. Chomper scares fish (they flee and pause coin production for a few seconds) and steals floor coins and sinking pellets. It never hurts a fish, and taps drive it off.
- **Adventure:** the short Sunlit Cove story with real stakes: Chomper and Bloo, starvation (#7) and restoration (M4).

**Dealing with Chomper:** 8 taps, or Bloo, drive him off. He retreats and never dies on screen.
- **Cove:** he also leaves on his own after about 20 s with whatever he stole, so ignoring him only costs a few coins. Driving him off sooner makes him drop everything he stole, a small reward for fighting back.
- **Adventure:** he stays until driven off, and surviving the encounter counts toward restoration.

Rejected: building M3 into the current Cove first and splitting Adventure out later. That would have meant removing stakes from the Cove again for the cozy mode.

**Proposals,** tunable and open to change in review:
- In Adventure, a bite can take an adventure-scoped fish, never a persistent one.
- Chomper first comes after the first synergy (a Goldie boosted by Lumi while Koro is owned), then every 3–5 minutes.
- Classic and Ecosystem become a developer setting.

**Build order:** #29, then #43 (rules), #44 (taps), #46 (HUD), #45 (art), #48 and #49 (Bloo), #6 (recovery), #47 (audio) and #50 (playtest).

## Cove music and sound effects (#20, #21)

The owner approved the Cove audio audition on 2026-12-13. This is the first pass of the hand-off in `AUDIO_INTEGRATION.md`; the cues that need new hooks (coin spawn, hunger alert, Lumi and Koro joining, helper unlock and later milestones) are follow-ups. The clips are original, generated by `node ArtSource/cove-auditions.mjs` (24 kHz PCM16), and copied into `Content/Audio` under shorter names:
- **Music:** *Afterglow*, a calm 32-second loop of soft mallets. It's on its own Music channel at the hand-off's proposed 0.25, under the effects at 0.76, and dips to 55% for about 2 s on growth and purchases. Adjust by ear on the phone.
- **Pellet:** *PelletPloop*.
- **Bite:** *GoldieNibble*, which keeps the 90 ms shared limit.
- **Coin:** *PearlCollect*. It's quieter (0.34 instead of 0.48), slightly detuned on each pickup, and rises a semitone per quick pickup up to five. Bursts are still limited to one chime per 75 ms.
- **Growth:** *GoldieGrowth*.
- **Lumi's ring:** *LumiLink*.
- **Koro:** *ShellSnap*, which replaces the Kenney glass placeholder.

**Source and licence:** every clip is AI-generated for this project by the owner. This set was synthesized procedurally by `cove-auditions.mjs`, with no samples. Replacements made with ChatGPT are covered by OpenAI's terms, which assign the output to the user, including for commercial use. Purely AI-generated audio may not be copyrightable, which is acceptable for game cues. Replace any clip that turns out to resemble an existing work. To swap a clip, overwrite the file of the same name in `Content/Audio`: references and import rules carry over.

The old clips stay in the project for comparison. Unity packs only referenced clips, so they add nothing to the APK.

**Performance:**
- **Format:** every clip is *Decompress on load*, so playback costs no decoding CPU. Effects are PCM, which keeps soft tonal chimes clean (ADPCM would add hiss). Loops are Vorbis since #329; `AudioTests` checks their length and seam. Effects are mono; the two loops are stereo and load in the background.
- **Size:** the Cove's referenced clips total about 4.2 MB at source size, most of it the two stereo loops. `AudioTests` fails above 8 MB.
- **Applied automatically:** `AudioImportRules` sets all of this on import. *AquaHaven → Reimport Cove Audio* re-applies it.
- **Voice pool:** the builder creates three coin voices once and they're used in turn, so the game creates no audio objects while running. `CoveAudio.Update` runs only while the music is ducked.

**Size budget:** an APK or AAB over **70 MB** fails the build (`AndroidBuild.SizeBudgetMB`), so the game stays installable over mobile data without a Wi-Fi prompt.

Player volume controls arrived in #9 (see "Sound settings").

## Hidden appetite (#10)

Approved by the owner on 2026-12-13, replacing the off-by-default "sated fish ignore food" proposal. Goldies eat only when their fullness is below a hidden threshold:
- **Just fed:** pellets sink past the fish and expire as before, so overfeeding wastes coins. The player learns the rhythm and decides how much food to drop.
- **Threshold:** `CoveBalance.eatsBelow` 0.65, kept above the Peckish line (0.5), so a fish eats again before its hunger bubble shows. It is never shown on screen.
- **Per fish:** each fish's threshold is shifted by up to ±0.05 (`appetiteSpread`) using a hash of its id. This draws nothing from the simulation's random numbers, so replays and saves are unchanged.
- **Switch:** `fullFishIgnoreFood` (on) can turn the rule off for comparison.

Pacing effect, with no other numbers changed: a new Goldie (0.55 full) takes its first pellet, then ignores food for about 19 s; after later meals it waits about 26 s. The third meal lands around 45 s, matching the adult age gate. The sixth meal lands around two minutes, so Evolved now comes about 30 s later than its 90 s age gate. Tune `eatsBelow` or `nutrition` if that feels slow.

## Starving colour (#22)

In a playtest, a fish about to starve was hard to spot: its grey-blue tint blended into the water. The body tint now runs through three warm stages, which contrast with the blue tank:
- **Peckish:** the same muted, cool tint as before.
- **Hungry:** a coral wash. It stays faint while the fish still has food in its belly, then deepens through the empty-belly grace period (`Hunger.Warning`).
- **Starving:** a slow pulse between coral and red. With Reduced motion on, it holds a steady red.

Colour is never the only cue: the droop, the slower fins and the hunger bubble stay. The three colours and the pulse rate are in `CoveBalance` (*Hunger cue*), so they can be tuned in the Inspector. Starving is still the sandbox consequence; fish don't die.

## Readable starving fish (#69)

An editor check on develop showed starving fish still looked like hungry ones. The red tint from #22 blended with the orange Goldies, and the 15° droop was too small to notice. The cue now relies on darkness, pose and the bubble rather than hue alone:
- **Body:** the starving tint pulses between coral and a dark, dull brick (`.62, .34, .28`). It is darker than any healthy or hungry fish and stays warm against the blue water, so it avoids both earlier failures.
- **Pose:** the fish tips 35° nose-down and sags by 30% of its size (was 15° and 14%).
- **Bubble:** the starving food bubble turns red and keeps its quicker bob; the hungry bubble stays white.

`starvingDroop`, `starvingSag` and `starvingBubble` join the *Hunger cue* fields in `CoveBalance`. Fish still never die in the Cove; starvation death stays adventure-only (#7).

## First-time coach and shop row (#35)

In a playtest, a first-time player did not notice she could buy more fish: + Goldie sat alone in the bottom-right corner.

**Shop row.** + Goldie now sits in the top shop row as **Goldie 75**, in the same style as Lumi and Koro, with a picture and price. Until the helpers unlock, the goal bar sits beside it; after that, Lumi and Koro take its place. The bottom bar keeps only Feed and the hint. The hint mirrors Feed's width on both sides, so it never overlaps a button.

**Coach.** `Coach.Next` points out each purchase once, the first time it is affordable: a second Goldie, then Lumi, then Koro. A thin gold frame pulses around that button (still under Reduced motion), and the hint names it. The coach is worked out from the saved tank, so it needs no extra settings and stops after the purchase. Hunger alerts still come first. Restart counts as a new player.

**Builder.** `CoveBuilder.RebuildLayout` (menu *Rebuild Cove Layout*) regenerates only the Sunlit Cove, camera, Tank and HUD prefabs and keeps Goldie, Coin and Pellet. In this change, only `HUD.prefab` differed; the others came out identical, with stable internal IDs.

## Scene built from prefabs (#30)

The owner asked for prefabs, so the scene no longer has to change all the time. The Cove scene now holds only an instance of `Sunlit Cove.prefab`. Inside it, the camera, Tank and HUD are nested prefabs, and the links between them (the HUD's camera, the tank's safe area and water input) are saved on the root prefab.

`CoveBuilder.Build` is now non-destructive: it reuses every existing prefab. Regenerating from code is a separate, confirmed menu item, `RebuildAll`. The same split is how `ApplyIcons` avoids hand-edited settings, which become the source of truth only where intended.

## Release signing (#19)

Release builds are signed with one upload key, and Google Play distributes them with Play App Signing. The key lives outside the repository. Its path and password reach Unity only through `AQUAHAVEN_KEYSTORE`, `AQUAHAVEN_KEYSTORE_PASS` and, optionally, `AQUAHAVEN_KEY_ALIAS` and `AQUAHAVEN_KEY_PASS`.

`AndroidBuild.Release` writes two files:
- an App Bundle, for Play
- a release APK, for sharing directly

It then clears the custom keystore from Player Settings, so nothing about the key is saved in `ProjectSettings.asset`. The existing IL2CPP / ARM64 configuration already meets Play's 64-bit requirement.

**Package name (#33, owner decision):** `com.cdkgames.aquahaven`. It replaces `com.aquahaven.prototype` and is permanent after the first Play upload. `CoveBuilder.PackageName` holds it, and `VersionTests` guards it. Android treats a different package as a separate app, so the old prototype install and its save stay separate: uninstall it from test phones. Steps are in `RELEASING.md`.

## App icon (#17)

The icon is composed from the in-game adult Goldie layers (body, fan tail, fin, at the scene offsets) over the Cove's calm water, soft light shafts, three bubbles and the sand bank. It's original art with no new style. `ArtSource/DrawIcon.ps1` regenerates 1024 px PNGs in `Content/Art/Icon/`:
- `AppIcon`: the full icon, used as the default, legacy and round icon.
- `AppIconBackground` and `AppIconForeground`: the Android adaptive layers. Goldie stays inside the 66% safe zone that launchers never mask.

`AndroidBuild.ApplyIcons` sets the uncompressed, mip-free import settings and assigns every Android icon kind at build time, like the version, so hand-edited Player Settings are never the source.

**Saved in Player Settings (#39).** Applying the icons only at build time left Player Settings showing *Default Icon: None*, and builds from Unity's own Build button got Unity's default icon. The icons are now saved in `ProjectSettings.asset`: the default icon plus every Android legacy, round and adaptive slot. *AquaHaven → Apply App Icons* (`AndroidBuild.SaveIcons`) reapplies them after `ArtSource/DrawIcon.ps1` redraws the art; commit `ProjectSettings.asset` afterwards. The build still reapplies them, and `IconTests` fails if any slot is empty.

## HUD hint layout (#2)

The bottom hint was scaled by screen width alone, `clamp((width − 860) / 570, 0.55, 1)`, and never checked the Feed and + Goldie buttons beside it. On views narrower than about 1.3:1 it overlapped them. `HudLayout.HintScale` now measures both buttons:
- The hint shrinks to fit the gap between them, keeping a 12-unit margin.
- If it would drop below 55%, it sits just above the button row at up to full size instead.

Layout re-runs only when the safe-area width changes. At 16:9 to 22:9 the hint stays full size, in the row. Feed and + Goldie themselves still overlap below about 0.8:1, which is outside the supported landscape range.

## Playtest feedback round

- **Lumi drifts.** Lumi was pinned to the constant `TankState.LumiPosition`, with only a scale pulse, so it looked static. It now drifts in a slow figure-eight around that point. The drift spans ±3.2 × ±0.55 tank units, takes 30 s per lap and peaks at about 0.67 units/s. The aura ring travels with it. The path is a pure function of a saved, lap-wrapped clock (`lumiTime`), so it is deterministic and restores exactly. The farthest drift is 3.25 units, inside the 4.6 radius, so a fish at the centre point never leaves the ring. Setting `lumiRoam` to zero restores the fixed Lumi. *Reversible; confirm in playtest that a moving ring still reads clearly.*
- **Hunger cue.** Fullness has four bands, configured in `CoveBalance`:
  - Hungry, at or below 22% (the existing production throttle): a full-size food bubble with a slow bob.
  - Peckish, below 50%: a faint, smaller food bubble.
  - Content, from 50% to under 90%: no cue.
  - Sated, at 90% or more: no cue.

  Below 50% the body also tints toward a muted, cooler colour. Player rule: feed fish that show a bubble and stop when the bubbles are gone.
- **Full fish and food: proposal, not a bug.** Any fish that is not chewing and holds no pellet can reserve one, full fish included. Fuller fish lose ties to hungrier ones (score + fullness × 16). GAME_DESIGN asks that reachable food not be ignored, and M1 decided meals count toward growth when full. **Proposal:** sated fish (≥ 90%) ignore pellets, leaving them to hungry fish or letting them expire. Implemented and tested behind `satedFishIgnoreFood`, **off by default**, for a playtest A/B test.
- **Coin expiry warning.** Floor coins pulse for the last `coinWarningSeconds` (3 s) of their 10 s floor life:
  - Opacity follows a cosine between 1 and `coinDimAlpha` (0.25).
  - The pulse starts at `coinPulseRate` (2.5 per second) and doubles by expiry.
  - Reduced motion replaces the pulse with a steady fade.
  - Falling coins never warn.

  The view only writes `SpriteRenderer.color` on the pooled renderers, so it allocates nothing.
- **Ambience.** The old Shallows was filtered white noise with a few tonal blips, which reads as wind or static. It is now a 20 s seamless loop, generated by `ArtSource/audio.py` with the standard library only (original, no licence needed). Its layers, all under a soft 2.6 kHz low-pass:
  - muffled low-passed water with slow swells
  - a quiet 100 Hz filter-pump hum with weak harmonics
  - an air-stone stream of 13–31 tiny rising-pitch bubbles per second
  - occasional larger glugs

  Routing is unchanged: Ambient mixer group, trim 0.32.
- **Helper clarity.** One Lumi and one Koro per tank, already enforced (GAME_DESIGN: one modifier of each type). The simulation now accumulates `lumiBonus`, the coins' worth of production Lumi has added. After purchase the Lumi button shows `+N coins`. Koro's button counts its catches (limit: one pickup per second). Tapping an owned helper says "One Lumi per tank" or "One Koro per tank".
- **Pause menu.** The motion button names its state (`Motion: Full` / `Motion: Reduced`), and a caption explains it. Reduced motion is an accessibility setting that removes fish wobble, coin spin, bobbing and pulses. **Save & exit** saves, then quits. In the editor it stops Play Mode. It is hidden on iOS, where apps should not quit themselves. Both items are built at runtime from existing menu pieces, so the scene needs no rebuild.
- **Lumi reads visually, with less text.** GAME_DESIGN defines Lumi as a +25% **rate** bonus within a fixed radius, so the cues show strength, never size. On purchase the ring keeps its size but flashes bright, and Lumi hops and tints mint. Each new link flashes the ring briefly. While any Goldie is linked the ring glows brighter and Lumi pulses faster. Linked Goldies beat their fins 25% faster, matching the production boost. Text is cut to "Lumi joined!", "Coins +25% in the ring" on the first link, and `+N coins` on the button. Tapping the owned Lumi replays the flash with "One Lumi per tank".
- **Starving state, soft consequence.** GAME_DESIGN says "hunger slows production; test starvation only in adventure, never offline", and M1 decided "no deaths". So the Cove sandbox has no death.
  - **Stages:** Content, then Peckish, then Hungry (the warning, with production at 35%), then Starving once the belly has been empty for `starvingAfterSeconds` (10 s). Draining from Hungry to empty takes about 16 s, so the warning lasts about 26 s.
  - **Starving fish:** tip nose-down, sag, beat their fins slowly, turn grey, bob their food bubble quickly and wander at `starvingSwimFactor` (50%) speed. Chasing food stays at full speed, so rescue is quick. The hint reads "Starving! Feed now". One meal clears the state.
  - **Approved by the user: starvation death is adventure-only.** Fish never die in the Cove sandbox or offline. In a future adventure mode a starving fish may die after a longer, clearly telegraphed grace period. This applies only to adventure-scoped fish: per GAME_DESIGN, a player's favourite persistent fish is never lost. Not built yet, because no adventure mode exists.
- **Tank full.** At capacity (12) the buy button reads "Full", the goal bar (while shown) says `Tank full 12 / 12`, and tapping buy explains why. Longer-term options are proposals in BACKLOG.

## Audio starter mix

Use the native Unity mixer and four scene-local 2D sources. The simulation owns rewards. Presentation listens to events and limits repeated pickup, bite and aura cues to one per 75 ms, 90 ms and four seconds respectively. Pausing suspends the loops and stops current effects while leaving UI feedback available. Source trims set initial relative levels. Player-facing settings and a soundtrack remain open.

These are reversible implementation choices for the first playtest. The design documents still define the approved direction.

## M2 · Ecosystem experiment

The v2 roadmap supersedes the earlier encounter order. Ecosystem is the default and extends the existing save with optional fields. Classic isolates its balance and progress in `classic.json`. The Inspector choice applies on scene load and is logged locally. Use fresh tanks for comparisons.

Prototype assumptions are one of each helper after any Goldie reaches adulthood, a fixed Lumi in the upper center, and Koro starting at floor center. Prices are 100 and 125. The 4.6-unit radius approximates two adult body lengths and projects with the tank coordinates. Each tick evaluates mature Goldies after movement. Only the strongest applicable bonus adjusts future progress. A transition updates the chevrons. The first activation displays an explanation.

Koro targets the nearest settled coin after expiry checks, breaking ties by pool order. Travel speed is four tank units per second and the minimum pickup interval is 60 ticks. The player and Koro both claim a slot and generation ID on the simulation thread. The slot retires before reward callbacks. New drops get fresh IDs, including when a pooled slot is reused.

## M0 · Rendering comparison

Use **layered native sprites provisionally** in an orthographic URP Universal Renderer. The same camera can draw the alternative mesh. The measured comparison here is of character assets on that renderer. A dedicated URP 2D Renderer and hardware frame costs remain untested.

| Question | Native sprites | Orthographic mesh |
|---|---|---|
| Fidelity | Warm outline, cream belly, brow, blush and curved fins are clear against the muted water. Three drawings distinguish the forms. | Stronger three-prong silhouette. The polygonal crest and planar bands look stiffer. The eye and lip lose contrast without a full outline. |
| Movement | Hinged fan and side fin with phase offset, direction squeeze, body bob, growth, meal and coin reactions. | Direction squeeze and shared reactions plus slight body yaw. The source has a looping fan animation. The combined Unity mesh is rigid and omits the Blender clip. |
| Rendering work | Three full-rect quads per fish plus a conditional cue. Roughly 6.7 MiB for five 512² uncompressed RGBA layers including mip chains before platform overrides. Alpha overdraw and texture switches need measurement. | One mesh and matte vertex-color material, 2,416 imported triangles. Opaque depth writes avoid transparent fin layers. Geometry and an eventual rig cost more vertex work. |
| Production effort | Two reusable fin layers and three body paths. Fast to revise the face. More angles and expressions cost additional drawings. | Required mesh generation, axis correction, color conversion, export and a custom shader. A reusable rig could amortize that work across variations. No time trial was run. |
| Evolution and upkeep | Shared pivots and event timing make side-view shape swaps cheap. Keep a single art source and atlas later if justified. | Current test scales one body. Changing silhouettes needs new geometry or shape keys, deformation checks and a tested export contract. |

Compare the [sprite](Screenshots/SunlitCove.png) and [mesh](Screenshots/GoldieMesh.png) at the same simulated instant. The sprite captures Goldie's expression better in this view. The current mesh lacks equivalent animation, so this is not a final verdict on 3D. Revisit after a device profile, player recognition tests and a rigged motion comparison.

## M1 · Rules and ownership

- The scene owns the composition root. A fixed 60 Hz simulation consumes tank-space commands. A saved random seed controls destinations. View updates, camera layout and animations cannot issue rewards. Single-species tuning lives in one ScriptableObject until a second species justifies splitting it.
- Pool limits are 16 pellets and 64 coins, with lazily reused renderers. The proposed playtest cap is 12 fish. The higher 30-fish target is a stress case. Input uses the project Input System actions and uGUI raycasts. Food is committed on tap release so a swipe that starts in empty water can collect safely.
- Keep the proposed prices, 45-second adult minimum and 8-second production interval. Add **one** first-meal coin per tank to test the early reward hypothesis. Evolution requires six total meals and 90 seconds. Meals still count when full. Hunger below or at 22% throttles production to 35%. No deaths or offline drain. A player below food cost can drop one free pellet when no food or coin remains.
- Three Goldies is a sandbox goal. The victory rule with a threat belongs to M2. Local JSON v1 includes currency, fish, active drops, reservations and timing. Save on pause and quit, every 20 seconds and after changes with a one-second write throttle. Invalid data falls back to a backup, then to a fresh tank. No accounts, cloud saves, backend, monetization or game analytics were added.
- The package identifier `com.aquahaven.prototype` is temporary (superseded by `com.cdkgames.aquahaven` in #33). Keep the final name and store identifiers open. Android and iOS allow landscape rotations. The mobile URP preset uses 0.8 render scale. The 60 FPS frame-rate request and >40% D1 objective are targets only.

## Mobile Kit (#315)

Keep Mobile Kit 0.1.0 outside the live Unity project. Its new save keys require explicit migration before AquaHaven can adopt it.

## Koro’s wandering eyes · #226

While he waits, one pupil slips out of line, then the other wanders too. They return separately and switch who leads on the next idle cycle. The 1.25-second glance fits between footsteps and the existing shell duck. The [close-up](Koro/Glance.gif) shortens the waits between glances. Reduced Motion keeps the original pose.
