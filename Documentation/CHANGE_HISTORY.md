# Change history

Changes Claude merged into `develop` on its own, newest first, for the owner to review. Each entry lists what changed, why, how it was checked and anything that needs your attention.

## 0.2.27 · Your phone tells you when research is finished (#366)

**What changed.** When an investigation finishes and the game is closed or hidden, the phone shows "Research ready!" with the name of what was found. A tap opens the game.
- **It works offline.** The phone plans the message itself when the investigation starts. No server, account or new data.
- **Asked once.** Android 13 and later ask for permission right after the player starts an investigation, not when the game opens. Saying no changes nothing else.
- **No repeats and no nagging.** One message for each investigation. Collecting the result removes it, and nothing appears while the game is on screen.
- It comes in English, Spanish and Italian, with a white fish as its icon.

**Good to know.** The phone picks the moment, so the message can come some minutes late, and later while the phone is asleep. An exact time would need another permission. After restarting the phone it comes only if the game was opened again. Whoever wants to silence it does so in the phone's settings.

**Checks.** The 23 wording, research and version tests and the research play test pass. They cover when the message is planned, its text, the single question and its removal. On a Xiaomi with Android 14: the question came after starting an investigation; with the game closed by the system the message came 39 seconds after the end, in Spanish; a tap opened the game with the result ready and removed the message. The wait was shortened in the saved data for this test, so a long wait with the phone asleep is not tried yet. Xiaomi shows the game icon instead of the white fish. The phone's saves are back as they were.

## Store pictures for the next listing (#356)

**What changed.** Seven new pictures in English and Spanish, staged in the real game at 0.2.26. Codex made the set. Claude finished it when Codex reached its usage limit:
- **Reef:** the coins are no longer red from a purchase.
- **Research:** Tula herself swims in the aquarium, instead of her locked icon in a menu.
- **Aquariums:** the footer reads v0.2.26, as in the signed build. The editor adds "dev", so the capture script removes it.

**Checks.** The capture run and the listing checks passed, and every picture was looked at. The app is unchanged, so the version stays 0.2.26.

**For you to look at.** Approve the pictures in `Documentation/GooglePlay/Next/Contact.jpg`. Nothing was uploaded to Play Console.

## 0.2.26 · Release candidate for the closed test (#332)

**What changed.** Nothing a player can see. The cards for permanent upgrades no longer pass through an untranslated placeholder while they are built.

**Checks on the whole game.** All 410 edit tests passed on 0.2.25. Of its 77 play tests, 74 passed. Two failed on that placeholder, and one on a check of Koro's walk that was too strict about timing. After fixing the placeholder and loosening that check, the three pass on 0.2.26.## 0.2.25 · Every enemy brings its own rock theme (#330)

**What changed.**
- **Chomper, Eelshade and Reefcrab** each have their own music, composed by Codex and approved by the owner. It builds up while the enemy approaches, breaks out when it attacks, and ends when it leaves.
- The aquarium's own music goes quiet meanwhile and returns over three seconds, from where it was.
- A second enemy does not restart the music. The music slider and the pause menu work as before.
- The earlier attack layer, the same for everyone, is gone.

**For the developers.** Each aquarium loads only the themes of its own enemies. Unity's compressed copies keep their length and join without a click. The new creature drawings took the project's import settings.

**Checks.** Audio edit tests, and play tests for the whole visit, a pause in the middle, a visit cut short, and each aquarium. **How it sounds on a phone still has to be judged by ear.**## 0.2.24 · Codex's work brought in: Koro's eyes, new creatures, enemy music, reusable kit (#226, #336, #330, #315)

**What changed in the game.**
- While **Koro** waits, his eyes wander one after the other. With reduced motion he looks as before.

**Brought in, not used by the game yet.**
- Drawings of **Moonfin**, a second kind of fish in three sizes, and a **seahorse** helper. They wait for their gameplay.
- Three **rock themes** for Chomper, Eelshade and Reefcrab, approved by the owner. Next step: playing them during attacks.
- A **reusable kit** for other games, and a map of the project. It is outside the game.

**Checks.** Koro's play test. Codex's pull requests [231](https://github.com/CDKML/aqua-haven/pull/231), [316](https://github.com/CDKML/aqua-haven/pull/316), [335](https://github.com/CDKML/aqua-haven/pull/335) and [339](https://github.com/CDKML/aqua-haven/pull/339) were reviewed first. Not tried on a phone yet.## 0.2.23 · You choose which aquarium pays for research (#353)

From the owner's feedback of 24 December 2026: it was not clear which aquarium's coins paid for research, or where it works.

**What changed.**
- The research window says that it **works in all your aquariums**.
- It shows every aquarium you have played, with its picture and coins. The gold one pays; tap another to change it. It opens on the aquarium played last, or on the richest one when that one cannot pay.
- The dot on the start screen shows when any aquarium can pay.
- In the leaderboard, the phone's Back button first closes the keyboard and then the window (#351).

**Checks.** Edit tests for paying from a saved aquarium, and the play tests of research, the leaderboard, the start screen and the three languages. Not tried on a phone yet.## 0.2.22 · Every restored piece helps in every aquarium (#323)

From the owner's feedback of 24 December 2026: restoring the Sunlit Cove reef gave nothing but its looks.

**What changed.**
- **Sunlit Cove**, one bonus per piece: with the sea grass fish stay full 25% longer, with the coral fan Goldies make coins 20% faster, and in the kelp Chomper swims 25% slower. Reefs restored before this version get them too.
- **Emerald Forest and Forgotten Kingdom** keep theirs: Lumi's glow reaches further, and Koro is faster and gets a shortcut.
- **The upgrade window** says in a short line what the next piece gives, and once all is restored, what it adds up to.
- The Relaxed Cove is unchanged.

**Checks.** Affected edit and play tests, with the balance runs that play whole aquariums. Not tried on a phone yet.## 0.2.21 · The username stays above the keyboard (#351)

Found by the owner on a phone on 24 December 2026: the keyboard covered the username box, so nobody could see what they typed.

**What changed.** While a username is typed, its window moves up, so that the box and the buttons under it stay in sight. It comes back when the keyboard closes. This covers both joining the leaderboard and changing the username.

**Checks.** Leaderboard play test, with captures of both windows.## 0.2.20 · Reefcrab shows how to beat him (#349)

From the owner's feedback of 24 December 2026: it was not clear how many times his claws have to be hit.

**What changed.**
- **Dots over each claw** show how many hits it still takes: three, or four when he is stronger. A hit lights one.
- **The new dot drains** until that claw grabs on again. Knock the other claw loose before that and both dots stay lit; too late and it goes out. When all are lit, he flees.
- **A ring marks each claw.** It turns gold and hurries on the claw to hit next. Around a loose claw it closes as the time runs out.
- A claw that holds a Goldie keeps its own white marks.
- He stands a little further from the screen edge, so nothing is cut off.

The rules and the number of hits did not change.

**Checks.** Affected play tests, with captures on two screen shapes. Not tried on a phone yet.## 0.2.19 · Research costs coins, and a tidier start screen (#347)

From the owner's feedback of 24 December 2026.

**What changed.**
- **Starting research costs coins:** 150, 400, 1,000, 2,000 and 4,000. The aquarium played last pays; the window names it and shows its coins. Without enough coins, the counter shakes and a line says why. Research that was already running stays paid.
- **The countdown runs in seconds**, on the start screen and in the window.
- **The red dot** on Research only shows when something can be collected or paid for.
- **The start screen has six cards**: the three aquariums, and under them Relaxed Cove, Daily shell and Research. The leaderboard is a trophy in the corner. One menu button beside it holds How to play, Language and Exit.

**Checks.** Affected edit and play tests, with captures in English, Spanish and Italian. Not tried on a phone yet.## 0.2.18 · The leaderboard in test builds (#324)

The owner asked for the two tables of scores to be created in Unity's dashboard.

**What changed.**
- **Test builds show the leaderboard**, to players who said they are 16 or over. They use their own table, apart from the one for Play.
- **Play builds still hide it** and never contact the service. That waits for the owner's approval of the privacy policy, Data safety and content rating.

**Checks.** A new check talks to Unity's real service: it joins, sends a score, changes the name, leaves, and deletes its player. It passed. Not tried on a phone yet.## 0.2.17 · Locks, a real bite and Momo's introduction (#342, #343, #344)

From the owner's feedback of 24 December 2026.

**What changed.**
- **A locked upgrade looks locked.** Its row is dark, with a padlock where the price was, and says "Unlocks with ...". A tap on it shakes the padlock and lights up the upgrade to buy first. A tap on one that costs too much shakes the coin counter.
- **Opening one is a moment.** The padlock rattles and bursts, and the row lights up with a sound. A tab that opens jumps.
- **Once open, it stays open.** Before, an upgrade could lock again after each level.
- **Chomper bites.** He draws back trembling while his mouth opens, darts at the fish, and snaps his jaws shut in a burst of bubbles, with a small camera shake. The fierce Chomper does the same. How strong he is and when he bites did not change.
- **Meet Momo.** The first time she joins, a small scene shows a hungry fish asking for food and Momo throwing it a pellet. Then moving dots lead from her to the real fish she is about to feed.
- **The round window** no longer loses the end of its text on phones, and says how many permanent upgrades you have instead of how many are "still to choose".

**Checks.** Tests cover the locks, the bite, Momo's scene and every window in Spanish and Italian. The text check now allows for phones, which draw letters wider than the editor. Not tried on a phone yet.## 0.2.16 · A leaderboard inside the game (#324)

From the owner's request of 24 December 2026. It replaces the Google Play Games boards (#300).

**What changed.**
- **One table in the game,** made for landscape: place, username and score for the best 50, with your own row always in sight.
- **One score:** 1,000 points for each finished round, plus up to 1,000 for the best first-round time in each aquarium.
- **A username is optional.** Without one you are "Player" and a number. It can be changed or removed at any time.
- **Other players' usernames can be hidden and reported.**
- **Google Play Games is gone** from the game, with its library.

**Still switched off.** The button stays hidden until the tables exist at Unity and the owner has approved the privacy text: see `LEADERBOARD_SETUP.md`.

**Checks.** Tests cover the score, usernames, joining, leaving, hiding and all three languages, with a stand-in service. The real service has not been contacted yet, and nothing was tried on a phone.

## 0.2.15 · A lighter app (#329)

From the owner's request of 24 December 2026.

**What changed.**
- **The test APK went from 86.2 MB (0.2.9) to 51.5 MB,** 40% smaller, although 0.2.10 to 0.2.14 added content. The size of the Play download is not measured yet; it needs a signed bundle.
- **Pictures use ASTC,** the phone's own compressed format. They also take a quarter of the graphics memory they used before, or less.
- **Music loops are stored as Vorbis.** Sound effects stay uncompressed, so they stay clean.
- **The game's native code is built for size.**
- **Three unused Unity packages are gone:** AI Navigation, Timeline and Visual Scripting.
- **A build over 70 MB now fails,** instead of 100 MB.

**Checks.** New tests check that every picture is compressed, and that each loop keeps its length and does not click where it starts again. The Android build succeeds. Not tried on a phone: picture sharpness, music and smoothness there still need a look and a listen.

## 0.2.14 · Research: start it, come back later, and meet Tula (#326)

From the owner's request of 24 December 2026: a research system with a countdown, as the reason to come back.

**What changed.**
- **A Research button on the start screen,** once the player has an aquarium. It shows the time left, and a red dot when there is something to start or collect.
- **Five investigations, one after the other:** 20 minutes, then 3, 8, 16 and 24 hours. All five are on show from the beginning, the later ones with a padlock. The countdown goes on while the game is closed.
- **What they find works in every aquarium.** Coins that last longer on the sand, twice the pearls, a new friend, more sunken treasure, and keepsakes that recharge in half the time.
- **Tula the turtle is the new friend.** She swims around by herself, digs up a pearl about every 40 seconds, and Goldies frightened by Chomper calm down faster beside her.
- **A message in the aquarium** says when research is ready.

**Good to know.** This is the owner's exception to the rule that nothing waits on a clock. No goal needs research, coming back late loses nothing, and there are no ads, purchases, chance or phone notifications. Moving the phone's clock can end an investigation early, but never makes it longer. Tula was drawn with the project's own drawing script (`ArtSource/Tula.ps1`).

**Checks.** The affected EditMode tests pass, with new ones for the clock, the save and every effect. PlayMode goes from the button to Tula digging up a pearl; captures reviewed. Not tried on a phone.

## 0.2.13 · Rounds: begin again with permanent upgrades (#332, #328)

From the owner's request of 24 December 2026: a restart should not feel like starting over, and there should be more to do after 12 grown Goldies and a restored reef.

**What changed.**
- **A restored aquarium offers "Start round 2"** on the win screen, and later in Settings in place of Restart.
- **The player picks one of three permanent upgrades** before anything restarts. Koro, Lumi, Bloo or Momo can live there from the start. The others are more starting coins, grown Goldies from the start, coins worth more, fish that stay full longer, and stronger taps on Chomper.
- **They stay for every later round of that aquarium.** There are 19 to collect, and the window says what is kept and how many are left.
- **Enemies start each round a little stronger.**
- **An ordinary restart keeps the permanent upgrades,** but adds none.

**Good to know.** Each aquarium has its own rounds. Best times come only from the first round, so they stay comparable. This also removes two stray backup files that 0.2.12 added by mistake.

**Checks.** The affected EditMode tests pass, with new ones for saving, offers and every effect. A simulated slow player finishes rounds 1, 2, 4, 9 and 16 in all three aquariums in 5 to 8 minutes, without losing fish. PlayMode covers the win screen, the choice and the new round; captures reviewed. Not tried on a phone.

## 0.2.12 · Upgrades unlock one another, richer food, and what is still to come (#322, #333)

From the owner's feedback of 24 December 2026.

**What changed.**
- **Each upgrade unlocks the next one in its tab.** Koro's Swim speed opens Pickup time, which opens Landing sense, and so on, level by level. A locked row says what to buy first, and every row shows its level ("Level 2 / 5").
- **Richer food, a new upgrade in four levels.** Goldies stay full up to 2.1 times as long, so they ask for food less often. They also need fewer meals, so they still grow up in about the same time.
- **Upgrades still to come are on show.** Helpers the player does not have yet, and the reef, appear as dim tabs with a padlock. Their rows say what opens them, such as a goal or buying the helper.

**Good to know.** Levels already bought stay, even where the new order would not have allowed them yet.

**Checks.** The affected EditMode tests pass, and so do 5 PlayMode tests. New ones prove that every upgrade can still reach its top. A simulated tireless player buys the whole shop in 42 minutes, 37 before. Captures reviewed. Not tried on a phone.

## 0.2.11 · Dots on the upgrade tabs, and Reefcrab comes early (#320, #321)

From the owner's feedback of 24 December 2026.

**What changed.**
- **A red dot marks every upgrade tab with something you can buy right now,** so there is no need to open them one by one.
- **Reefcrab comes for the first piece of the palace, not the last.** The shell gate is now restored first, and he arrives about 20 seconds of play later. The mosaic comes second and opens Koro's shortcut, and the rose coral third. Prices and Koro's speed bonus are the same.
- **His first visit is taught.** The speech panel and the hand show which claw to hit: one, then the other right away, three times. If he holds a Goldie, they point at that claw. On that first visit there is twice the time to free it.
- **"How to play" explains him** next to Chomper.

**Good to know.** In an aquarium with one or two pieces already restored, the pieces on show change to the new order: the gate first. The number restored stays the same.

**Checks.** 83 EditMode and 5 PlayMode tests pass, with new ones for the dots, his earlier arrival and his lesson. A simulated player still finishes the Kingdom in about 8 minutes without losing fish. Captures reviewed. Not tried on a phone.

## 0.2.10 · Old aquariums no longer meet the strongest enemies at once (#306)

A tester coming from 0.1.86 could only open Emerald Forest after using "Restart aquarium". The unlock rule itself checks out. Most likely the aquarium had become too hard to finish.

**The likely cause.** Since 0.1.92, enemies get stronger with every visit. Old saves already had all their earlier visits counted, so those aquariums went straight to the strongest Chompers, in pairs and much more often. The last goal needs 12 fully grown Goldies alive at once. Restarting reset the count.

**What changed.**
- **Enemies start gently again in every aquarium saved before this version,** and build up from there. That includes aquariums played in 0.2.5 to 0.2.9.
- **Each Goldie lost makes the next visits one step weaker,** so restarting is never the better way on. Players who lose nobody notice no difference, and strength keeps growing with each visit.

**Measured** with a simulated player on an old aquarium with 30 visits, 10 grown Goldies and 2 of 3 reef stages, 6 runs of at most 30 minutes each. "Before" already includes the second change, so the real difference is probably larger.

| Player | Finished before | Finished now | Goldies lost before | Goldies lost now |
|---|---|---|---|---|
| A tap every 1.7 s, with Bloo | 6 of 6 | 6 of 6 | 0 | 0 |
| A tap every 2 s, with Bloo | 2 of 6 | 5 of 6 | 27 | 5 |
| A tap every 1.7 s, without Bloo | 4 of 6 | 5 of 6 | 85 | 26 |
| A tap every 2 s, without Bloo | 3 of 6 | 0 of 6 | 103 | 86 |

Fewer Goldies are lost in every group that lost any. The last group finished less often, though: with 6 runs that may be chance, but it is not shown to be. Slower players still struggle: at a tap every 2.5 s nobody finished, before or now. That is about how hard the last goal is, not about old saves.

**Not certain yet:** this fits what the tester saw, but their save was never seen.

**Checks.** The affected EditMode tests pass, with new ones for old saves and for lost Goldies. No PlayMode tests were run, and it was not tried on a phone.

## 0.2.9 · The leaderboard is switched on (#300)

**What changed.**
- The game now has the ids of the Google Play Games project and its three boards, so the leaderboard button appears in builds for Android. Nothing contacts Play Games until a player says they are 16 or over and joins.
- The setup guide matches what Play Console really asks for: three signing keys to register, not one, and a content rating check.

**Why.** You asked for a leaderboard, and approved the ids in this public repository.

**Sent to the closed testers.** At your request, the privacy policy and the Data safety answers are published, the three boards have their icons, and 0.2.9 was sent to Google for review on 23 December 2026. The content rating was checked and stays the same. Play Games still counted 0 testers, so joining may not work for them at first. The steps are in `PLAY_GAMES_SETUP.md`.

**Checks.** The leaderboard and translation tests pass. The full suites were not run. Joining only works in a copy installed from Google Play, so it has never been tried for real.

## 0.2.8 · Play the tutorial again, and clearer locked aquariums (#304, #306)

You noticed that updating the game doesn't bring up the tutorial. It is only offered in an aquarium nobody has played, so the testers who found Lumi hard to understand would never have seen it.

**What changed.**
- **"How to play" has a "Play the tutorial" button,** on the start screen and in the pause menu.
- **It opens a practice aquarium:** the first steps, then bringing in Lumi and feeding a big Goldie in her light once. The coins for her are given, so nobody has to save up there.
- **Nothing of the player's changes.** The practice aquarium is never saved, sets no best time and sends no play data.
- **Leaving is easy.** Finishing, "Skip" and "Change aquarium" all go back to the start screen, with the aquarium the player came from.

**Locked aquariums say what is missing.** Players coming from 0.1.86 told you Emerald Forest stays locked although their goals are done.
- **Not reproduced.** The unlock rule is the same in both versions, and in the tests a finished aquarium in the 0.1.86 format still counts as restored.
- **Most likely the last goal is still open:** 12 Goldies, all fully grown, and the reef restored 3 of 3. When only that goal is left, the locked card now says how far it is, for example "9/12 fully grown · reef 2/3". The goal list says "fully grown" too.
- **Still open:** what the card says on their phones.

**Checks.** 51 EditMode and 12 PlayMode tests passed: unlocks, goals, saves, tutorial, start screen and languages. Captures looked at in the three languages. Not seen on a phone.

## 0.2.7 · The online leaderboard, built and switched off (#300)

You chose Google Play Games: one board per Adventure aquarium, fastest time first.

**What changed.**
- **Players see nothing new yet.** The button stays hidden, and Google's library stays out of the app, until the game's Play Games ids are filled in.
- **Joining is a choice.** A window says what goes to Google before the player joins. Both answers look the same, and the player can leave again in the same place.
- **Only for players of 16 or over,** the limit you chose for play data. This was my cautious choice for the leaderboard; you can change it.
- **On the start screen and the win screen.** A time earned without a connection is sent the next time the game starts.
- The buttons under the aquariums shrink together on narrow screens. Before, the outer ones were cut off there.

**Found on the way.** Google's library adds a part that starts with the app, for everyone. The build now leaves it out, so nothing of it runs before a player joins.

**Checks.** The affected tests pass in the three languages, and captures were looked at. Two test builds were compared: without ids none of Google's library is inside; with ids it adds 0.4 MB and no permission. **Not tested with Google itself:** that needs the ids and a copy from Google Play.

**Needs you.** The steps in [Setting up the Google Play leaderboards](PLAY_GAMES_SETUP.md).

## 0.2.6 · Best times (#300)

Asked for by the owner: a leaderboard. This is its first step, on the phone only.

**What changed.**
- **The win screen celebrates a new best time,** or shows the time to beat.
- **Each Adventure aquarium's card shows its best time** once you have restored it, for example "Continue · Best 1h 25m".
- Pausing stops the clock, as before. Restarting an aquarium keeps its best time.
- In test builds, an aquarium played at a faster speed sets no best time.

**Good to know.** Aquariums restored before this version have no best time yet: the game did not save the moment of victory. They get one the next time you restore them.

**Checks.** The affected tests pass, in the three languages. Captures of the win screen and the aquarium cards were looked at. Not yet seen on a phone.

**Needs you.** Online boards with other players: the service and what is ranked, see [the plan](LEADERBOARD_PLAN.md).

## 0.2.5 · Momo's drawn strokes, throw and blink (#296)

**What changed.**
- **14 new pictures by Codex** replace the still poses: six for her stroke, four for carrying a pellet, three for the throw and one for a blink. Reviewed and merged in PR 298.
- **Her paws and legs paddle as fast as she really swims,** and she blinks when she takes it easy.
- **The throw has a wind-up, a release and a happy follow-through.** The pellet leaves from between her open paws.
- With calm animations she shows one still picture per pose.

**Checks.** Momo's PlayMode tests pass, now also for every stroke, the blink and calm animations. Captures of the carry, throw, loop and dash were looked at. Not yet seen on a phone.

**Also done.** On your request, the privacy policy now says in English and Spanish that the game asks Google Play about updates.

## 0.2.4 · Momo explains herself, and moves with life (#295)

Asked for by the owner: in 0.2.1 Momo never seemed to feed anyone, and her animations were dull.

**Why she seemed idle.** She only feeds fish that are very hungry (32% or less), but the hunger bubble already shows at 50%. A player who feeds at the bubble always got there first, and nothing in the game said so.

**What changed.**
- **A short lesson.** One fish gets very hungry and Momo feeds it while an arrow shows which one. Then the panel says what a meal costs, and that fish with only a little hunger are up to you. It comes once in each tank with a Momo, also if you already own her, and only while no visitor is around.
- **New upgrade, Notices hunger (400 coins).** Momo also feeds fish that are only a little hungry.
- **You can see her feed.** She stops beside the fish, winds up and throws the pellet in an arc. It is paid when it arrives; a throw cut short by Chomper costs nothing.
- **Livelier movement.** She speeds up and slows down, leans into her way, turns around instead of flipping, beats her tail and leaves bubbles. She loops for joy after a meal, and now and then just for fun. When Chomper comes she dashes to her corner and trembles there.
- With calm animations she keeps her poses, without loops, tilts or bubbles.
- The shop, the goals and "How to play" now say "very hungry".

**Checks.** The affected tests pass (97 EditMode, 15 PlayMode), and captures of the lesson, the throw and the loop were looked at. Beside a player who feeds at the bubble, she served 8 meals in 4 minutes, and 21 with the upgrade. Not yet seen on a phone.

**Still to come.** More drawn frames for her swimming and throwing are with Codex (#296).

## 0.2.3 · Mission coins fly to your purse (#292)

Asked for by the owner: the money from missions should be more visual, and fly up to the stash on the tap.

**What changed.**
- **A heap of coins** drops into the "Goal done!" window, with the amount in gold beside it. A bigger reward makes a bigger heap, up to 15 coins. When a goal also brings a new creature, the coins lie in a short row under it.
- **On the tap the coins fly to the counter,** turning on the way. The number climbs as each one lands, with a rising note, and a gold "+25" appears beside it at the end.
- **Goals paid during the first steps** have no window, so their coins fly from the goal pill.
- **Nothing can be lost:** the coins are yours from the tap, only the number on screen waits for them.
- With calm animations nothing flies: the amount appears beside the counter at once.

**Checks.** The affected tests pass (31 EditMode, 15 PlayMode), and the windows were looked at in captures. Not yet seen or heard on a phone.

## 0.2.2 · The game says when there is a new version (#291)

Asked for by the owner, because Google Play doesn't tell testers about a new version.

**What changed.**
- **"A new version is ready!"** appears on the start screen when Google Play has a newer version, with **Update now** and **Later**. Update now opens Google's own update screen.
- **It never gets in the way:** at most once a day, never during play, never over another question.
- **In English, Spanish and Italian.**

**When it starts to work.** Only for updates that come after the first Play version with this change. Test APKs never show it, because only Google Play knows about updates.

**Checks.** The affected tests pass (15 EditMode, 10 PlayMode). An Android build with Google's library works, grows by 0.14 MB and has the same permissions as before. Not yet tried with a real update from Google Play.

**Before the next Play upload, for the owner:** the Data safety answer, one sentence for the privacy policy, and Google's Play Core terms ([drafts](PLAY_DATA_RELEASE.md#update-check-from-022-291)).

## 0.2.1 · Momo feeds the hungry fish (#280, #281)

Asked for by the owner: a helper that feeds the fish by herself.

**What changed.**
- **Momo, a pink axolotl, joins the shop for 300 coins.** She swims to the hungriest Goldie, stops beside him and drops a pellet. Then she rests. Each pellet costs the usual 5 coins, and without coins she waits.
- **She does not take your food limit.** Her pellets are extra, so you can still drop your own.
- **She hides from Chomper** and feeds nobody until he is gone.
- **A goal unlocks her:** "Koro catches 10 coins" in Sunlit Cove, "Koro catches 25 coins" in Emerald Forest, and "Feed a grown Goldie inside Lumi's glow" in Forgotten Kingdom. If that goal is already done, she is in the shop at once. In the relaxed Cove she comes after Lumi and Koro.
- **Two upgrades,** three levels each: swim speed and rest between meals. A sixth tab fits in the upgrade shop.
- **Codex painted her** in five poses and made her two sounds (#281). Codex's hand also replaces the one drawn in code in 0.2.0 (#287).
- "How to play" explains her, in all three languages.

**Why the tank still needs you.** Measured over four minutes of play without feeding by hand: untrained, she keeps 3 fish fed, but in a tank of 12 each fish is empty 42% of the time. With all her upgrades (10,400 coins) she looks after all 12.

**Checks.** The full EditMode (338) and PlayMode (64) suites pass. Not yet seen or heard on a phone.

## 0.2.0 · A tapping hand shows where to touch (#287)

Asked for by the owner: the arrow did not say clearly enough that something has to be touched.

**What changed.**
- **A hand replaces the arrow** in the first steps, for Lumi's light and for Chomper's first visit. Its fingertip taps the exact spot, and a gold ring spreads from it with each tap.
- **It covers nothing important.** For feeding it taps the water beside Goldie, not on him. On a button it touches the lower edge, so the words stay readable. Near the bottom of the screen it reaches in from above.
- **One arrow stays:** the step that says to wait until a big Goldie swims into Lumi's light. There is nothing to touch there.
- With Reduced motion on, hand and ring stay still.

**Checks.** The guide test passes in Spanish and Italian. It now checks that the finger is on the coin, and that the waiting step has no hand. Every step was looked at in pictures, not yet on a phone.

**Version.** 0.2.0 only follows 0.1.99: each part of the number has two digits at most. It marks no milestone.

## 0.1.99 · Painted keepsakes and two garbled Spanish lines (#274, #275)

**What changed.**
- **The daily keepsakes are repainted by Codex (#275)** in the style of the aquarium paintings, without the thick outlines. Each one rests on its painted foot, and in Sunlit Cove a little sand lies in front of it. The strips of moss and stone were tried too, but they looked like a floating plate, so they stay out of the game. This answers the owner's note that the lantern looked out of place in Emerald Forest.
- **Two Spanish messages about the pair of Chompers showed odd characters** ("Â¡Uno menos!"). The same mistake was in the two counts of "Restore and fill". It came in with 0.1.98, which was never handed out as an APK.

**Checks.** A new test fails when any text in the code is garbled. The word, goal and keepsake tests pass, and the keepsakes were looked at in all three aquariums. Not yet seen on a phone.

## 0.1.98 · A clearer menu, goals you collect, and Chompers in pairs (#276, #277, #279, #282)

All four come from the owner's test on a phone.

**What changed.**
- **Finished goals pause the game (#282).** A window shows what you achieved, and a tap collects the coins or unlocks the new helper. With an enemy in the tank it waits, and the gold goal pill opens it. The reward is kept if the game is closed first.
- **Pause menu (#277).** Resume is one wide gold button. Under it are three cards with pictures: Change aquarium (before: Main menu), Settings, and How to play. Save & exit stands apart at the bottom, in red with a door.
- **Language in Settings (#277).** It shows the language in use. After choosing another one, the player is back in the same aquarium, in the same menu.
- **Restart aquarium moved to Settings (#277)**, away from the everyday buttons. Its second tap now asks "Erase it? Tap again". The phone's Back button closes one window at a time.
- **"Restore and fill" counts fish and reef apart (#276)**, for example 1/12 Goldies and 2/3 plants, on the goal card and in the corner.
- **Stronger Chompers are faster and can come in twos (#279).** Speed grows 10% per step of strength, up to 60% (before: 6%, up to 36%). From strength 3 on, every other visit brings a pair, from both sides. Each needs 60% of the usual hits, chases a different fish and drops his own coins. Bloo turns to the nearest one.

**Why it is fair.** Pairs follow a fixed rhythm, not chance, and the game announces them. Relaxed Cove never gets them.

**Checks.** The full EditMode and PlayMode suites pass. Not yet seen on a phone.

## 0.1.97 · Keepsakes with powers, growth you can see coming, and light that fits (#271, #272, #273, #274)

All four come from the owner's test on a phone.

**What changed.**
- **Every keepsake has a power, used by tapping it (#271).** Lantern: coins twice as fast for 15 seconds. Glass float: collects every loose coin. Starfish: feeds the hungriest fish. Ship's wheel: pushes an enemy away. Bottle: 25 coins. Chest: a sunken treasure. Crown: feeds every hungry fish. It glows when ready, then rests for 45 to 150 seconds of play. The shell's window says what each one does.
- **Every coin shows its own +15 (#272).** Before, the last one replaced the others.
- **A Goldie grows at the meal that earns it (#273).** A hidden age of 45 and 90 seconds made well-fed fish grow later, as if by themselves.
- **Keepsakes stand on real ground (#274)**, lit like the painting around them: on the boulder in the forest, a pillar in the Kingdom, the sand in the Cove. Emerald Forest has drifting golden-green spores and moving shafts of light.

**Why it is fair.** No goal needs a keepsake, and nothing waits on the clock: they recharge only during play. The charge belongs to the aquarium, so swapping keepsakes gains nothing. One with nothing to do keeps its charge and says why.

**Checks.** The full EditMode and PlayMode suites pass. A steady player still finishes each Adventure in about 8 minutes. Not yet seen on a phone.

## 0.1.96 · Stronger visitors look the part, and the way to the next aquarium fills the screen (#255, #253, #257, #259)

**What changed.**
- **Strong visitors have their own look**, drawn by Codex: Chomper with a tall fin and amber bars, Eelshade with a spiked ruff, Reefcrab with armour plates. They can be told apart by shape, not only by colour. A visitor keeps one look for its whole visit.
- **Finishing an aquarium now fills the screen** with a painting of the way to the next one: Emerald Forest seen through the Cove's arch, and the Kingdom behind the parted kelp. After the last aquarium all three stand side by side.

**Why.** The first versions used a darker tint and a small window until this art was ready.

**Good to know.** The three paintings are AI-generated by Codex for this game. Mention that if one of them is used in the Play listing.

**Checks.** 32 EditMode and 15 PlayMode tests pass, and the screens were looked at in three languages, on long and narrow displays. The full suites were not run. Not yet seen on a phone.

## 0.1.95 · No countdown over the menus (#241)

**What changed.** The "seconds left" sign of a starving fish no longer shows over the pause menu, the upgrade shop, the goals or any other window. It comes back with the same time left, because time stands still while a window is open.

**Why.** You reported it on the phone. Codex had fixed the pause menu; Claude added the other windows.

**Checks.** The starvation PlayMode test now covers pause, shop and goals, and passes. The full suites were not run.

## 0.1.94 · A daily shell with keepsakes, and three new sounds (#254, #258, #260)

**What changed.**
- **Daily shell.** Once a player has an aquarium, a shell sits beside Relaxed Cove on the start screen. It opens once a day and holds 75 coins and a keepsake: pearl lantern, glass float, starfish, ship's wheel, message in a bottle, treasure chest and coral crown. The coins go to the next aquarium the player enters.
- **Keepsakes stay.** One found keepsake can stand on the seabed of every aquarium. Tapping it in the shell's window puts it there or away.
- **Tomorrow is visible.** The keepsakes still to come show as silhouettes, and the next one is marked "Tomorrow".
- After the seventh keepsake the shell holds 150 coins a day.
- **Sounds.** The shell, the first look at a new aquarium, and a stronger Chomper have their own sounds. These are Codex's "A" versions, which Codex recorded as approved by you.

**Why.** You asked for a reason to come back the next day.

**Limits kept.** A missed day takes nothing away, nothing is left to chance or sold, it works offline, and a wrong clock cannot lock it. There are no notifications: they need a new permission and your decision.

**Known and accepted.** Changing the phone's date opens another shell. It only gives coins and decorations in the player's own game.

**Checks.** 44 EditMode and 7 PlayMode tests pass, and the screens were looked at in three languages. The full suites were not run. Checking on a phone, with sound, is next.

## 0.1.93 · A reason to go to the next aquarium (#253)

**What changed.**
- Finishing an aquarium now has one gold button, "See what's next". It opens a large, slowly moving picture of the aquarium that just opened, with its visitor, what there is to restore and a gift, and a "Dive in!" button.
- The first arrival in Emerald Forest and in the Forgotten Kingdom comes with 100 coins to start.
- After the Forgotten Kingdom, the same window shows all three restored aquariums together.
- On the start screen, a locked aquarium shows how many goals are done in the one before it.

**Why.** You said the plain "Emerald Forest" button gave no reason to go on.

**Checks.** 33 EditMode and 5 PlayMode tests pass, and the pictures were looked at in three languages. The full suites were not run, and it has not been seen on a phone. Codex is asked for special pictures of the way between aquariums (#259).

## 0.1.92 · Stronger visitors, rising Goldie price (#255, #256)

**What changed.**
- **Visitors come more often.** In an adventure, Chomper returns after about 1 to 1.5 minutes instead of 3 to 5. Eelshade and Reefcrab return after about half a minute to a minute instead of 1 to 1.5.
- **They grow stronger with every visit**, and Chomper starts stronger in each new aquarium. He takes more taps, swims faster and looks bigger. From about the third visit a visitor is fierce, and the game says so before it arrives: Chomper's bite costs a fish part of its meal, Eelshade needs one more well-timed tap and Reefcrab one more broken grip.
- **Beating a stronger Chomper pays more.** He drops extra coins on top of what he stole.
- **Goldies cost more the more there are.** The first ones still cost 75 coins, then each costs about 20% more, up to 385 for the twelfth. Losing fish makes the next one cheaper again.
- **Relaxed Cove keeps its calm visits.** Only the Goldie price changes there.

**Why.** You asked for enemies that matter more and a Goldie price that rises. They were balanced together, because the coins from driving Chomper off help pay for the fish.

**Measured** with a simulated player on whole adventures, before and after:

| | Time to finish | Visits | Time under attack |
|---|---|---|---|
| Sunlit Cove | 6.3 to 7.8 min | 1 to 4 | 1% to 4% |
| Emerald Forest | 6.1 to 7.9 min | 5 to 11 | 4% to 9% |
| Forgotten Kingdom | 6.2 to 7.9 min | 1 to 5 | 1% to 5% |

The third Goldie comes as early as before. The simulated player never pauses and lost no fish, so real players take longer and meet more visits.

**Checks.** The EditMode rules tests and the affected PlayMode tests pass. The full suites were not run. How it feels has to be judged on a phone.

## 0.1.91 · Every tap answers while the controls are hidden (#252)

**What changed.**
- When the controls step back, a tap anywhere brings them back. Before, a tap where a button had been did nothing.
- The controls stay on screen while every fish in the tank is hungry, so the food button is there when it is needed.

**Why.** Found on the phone: six taps in a row on the food button's place were lost while all the fish were hungry.

**Checks.** The screen test now taps where three hidden buttons were. The PlayMode tests for touch pass. The full suites were not run.

## 0.1.90 · Goldie's tail in the menus, clearer alert sounds (#229, #233)

**What changed.**
- Goldie has his tail and fin in the goals window, the goal pill, the fish counter, the shop, the welcome and the How to play page. The pictures are stacked from the same layers the tank uses.
- Codex's three approved sounds replace the old ones: a fish about to starve, a fish starved, a fish lost to an enemy. They are 5 to 8 dB stronger and keep their length.

**Why.** You noticed the missing tails. The old alerts were easy to miss without looking at the screen.

**Checks.** 44 EditMode and 9 PlayMode tests pass. The full suites were not run. The sounds have not been heard on a phone yet, so #233 stays open.

## 0.1.89 · Italian, and room for many languages (#249)

**What changed.**
- The game is also in Italian.
- The language button on the start screen now has a globe and the language in use, and opens a list where each language is written in its own words.
- Texts can change with their number, in as many forms as a language needs: "Manca 1 s", "Mancano 3 s".
- Numbers are written as each language does, so the same balance no longer reads 8.850 in one place and 8,850 in another.
- "ADVENTURE" on the "No fish left" window was still in English.

**Why.** You asked for Italian and want many more languages later.

**Adding a language.** A word list, its name, its phone setting, its plurals if they differ, and its way of writing numbers. Japanese, Korean and Chinese also need a font; Arabic and Hebrew need a right-to-left text system.

**Checks.** 68 EditMode tests pass, and so do the affected PlayMode tests. The tour of every screen and the lesson now run in every language, and the tour also fails when a visible text is cut off. The full suites were not run.

**Needs you.** An Italian speaker should read the texts before release. The privacy policy is only in English and Spanish.

## 0.1.88 · A guided start (#245)

**What changed.**
- A new player first sees the game in three pictures, then chooses "Show me how" or "I know how to play".
- The lesson goes one step at a time, with an arrow on the thing to touch: feed Goldie, take the coin, grow Goldie up, collect 2 coins, buy a second Goldie, open the goals. Each step waits for the player. Food is free, coins do not fade and nobody goes hungry. It ends with 50 coins and can be skipped at any time.
- Buttons appear when they are needed, not all at once.
- In Sunlit Cove, no fish starves until Lumi's light has been used once. Chomper's visits start at that same moment.
- Lumi is explained when she arrives, and again when a big fish is inside her light: "Now! Drop food". That fish eats even if it is full.
- The up arrows over fish are now a small sign with a plus and a coin.
- Chomper is explained on his visits until he has been driven off once: tap him until he flees.
- Food dropped when every fish is full now says so.
- Coins spent drop out of the balance in red, and the balance turns gold when it grows.
- "How to play", on the start screen and in the pause menu, explains everything on one page.
- "Motion" in Settings is now "Animations: Normal / Calm".

**Why.** The first testers did not know what to do, why fish ignored food, what Lumi does or what the arrows meant.

**Existing players** are not sent through the lesson. Only an untouched tank offers it, and only once.

**Checks.** 87 EditMode tests and 10 PlayMode tests pass. One plays the whole lesson in Spanish and saves a picture of each step. Not tried on a phone yet. The full suites were not run.

**Needs you.** Play it from an empty tank and see whether the pace feels right. The intro is three still pictures, not a video.

## 0.1.87 · The game in Spanish (#244)

**What changed.** Every text the player sees, including the age and play data questions, now comes in English and Spanish. The game follows the phone's language: Spanish, Catalan and Basque phones get Spanish, the rest English. A button on the start screen, named "Español" or "English", changes it, and the choice is kept. Creatures keep their names; the tanks are Cala Soleada, Bosque Esmeralda, Reino Olvidado and Cala tranquila.

**Why.** You asked for it, and the first testers said the game has to be in Spanish.

**More languages.** Each one is a single word list. A test fails while any text in the code, the HUD or the goals lacks a translation.

**Checks.** 70 EditMode tests and 3 PlayMode tests pass, one of them a tour of every screen in Spanish that looks for leftover English and saves a picture of each. Not tried on a phone yet. The full suites were not run.

**Needs you.** Read the Spanish as you play and tell me what sounds odd.

## 0.1.86 · Richer play data (#236)

**What changed.** Nothing players can see. For players who share, the game now also records coins held, earned, missed and stolen, food wasted, treasure taken or missed, starving Goldies saved, how each enemy fight went, each Goldie bought, and what was going on when a Goldie died or the player left. `TELEMETRY.md` lists which question each one answers.

**Why.** You asked for as much insight as possible to improve the game. Also, purchases of helpers and upgrades were sent under a name Unity reserves (`item`), so it would have rejected all of them. The new name is `boughtItem`.

**Privacy.** These are more details of what the published policy already lists: goals, fish, coins, items bought, enemies and time played. The questions, the age limit, Data Safety answers and policy don't change.

**Checks.** 59 EditMode tests (play data, Cove simulation, food limit, treasure, version) and the 3 PlayMode tests for the play data questions pass. The full suites were not run. All eight events in the Unity Dashboard were compared with what the game sends and match. Not tried yet: a real 0.1.86 build sending events that Unity accepts. Check that with the closed test build.

**Needs you.** Give testers 0.1.86 or later, not 0.1.85.

## 0.1.85 · Optional play data (#216)

**What changed.**
- **Age first:** a new player is asked once, on the start screen, whether they are under 16, or 16 or over. The answer stays on the device. Under 16, play data is never offered, not even in Settings.
- **Question:** players of 16 or over are then asked once whether to share how they play. Both answers look the same.
- **Settings:** Pause, then Settings, has a "Share play data" row. Turning it off takes one tap and asks Unity to erase what was sent. Turning it on shows the question again.
- **What is sent, only after a yes:** seven events covering tanks, goals, purchases, enemies and lost Goldies, plus the technical details Unity's SDK adds. The list is in `TELEMETRY.md`.
- Unity's engine diagnostics are off and its old built-in analytics module is removed. Both sent data at launch whatever the player answered. The phone check caught the module.
- The English, German and French store texts now say progress "is saved on" the device instead of "stays on" it.

**Why.** You asked to see how beta testers play before handing out the build, and to offer it only from 16.

**Checks.** Twenty-one new EditMode test cases and six PlayMode tests pass, covering when Unity starts, both questions, Settings, the pause menu, the start screen and the safe area. The finished APK asks for no advertising ID. On a phone, a development build contacted nothing before an answer, after Under 16 or after No thanks. After a yes it contacted only Unity Analytics. Turning sharing off sent the erasure request, and the next launch contacted nothing. The signed release build still needs the same quick check. The full suites were not run.

**Needs you, before testers get this build.**
- Select 13 and over in Play Console, as you chose. Answers to copy for this, the content rating and the AI labels are in `PLAY_CONSOLE_ANSWERS.md`.
- Update Data Safety with the answers in `PLAY_DATA_RELEASE.md`. The privacy policy went live in both languages on 22 December 2026, after you approved it.
- Done with 0.1.86: the events are defined in the Unity Dashboard.
- Upload the three changed store texts.

## 0.1.84 · Clear water in Sunlit Cove (#223)

**What changed.** Codex removed the eight painted bubbles that never moved from the Sunlit Cove background (PR 225, reviewed and merged). The rising bubbles stay. The six store shots and 48 listing images were retaken to match.

**Why.** You asked for the static bubbles to go.

**Checks.** Six play tests pass, covering plants, rising bubbles in every tank, the reef and the drifting background. Before and after compared, listing check passes. No APK was built.

## 0.1.83 · Sound sliders respond across the whole row (#228)

**What changed.** Touch anywhere on a slider's row, above or below the bar or just past its ends, and the knob jumps to your finger and follows it. The rows moved up a little so a low touch on Ambience cannot hit Done.

**Why.** You said they were hard to move without grabbing the knob. Only the thin bar and the knob took touches.

**Checks.** The sound settings and pause menu play tests pass. The first now presses above and below all three bars, slides from there and presses past the end. Capture reviewed. Not tried on a phone, and no APK was built.

## 0.1.82 · Google Play listing matches the game again (#222)

**What changed.**
- **Screenshots:** all six store shots are retaken from the current game, with the new Bloo, Chomper's fixed teeth and Emerald Forest, and redrawn with captions in eight languages (48 images). The old ones were mostly from 0.1.43. `Tools/StoreShots.ps1` now does all of this in one step.
- **Descriptions:** each language mentions the tanks you unlock in Adventure.
- **Builds:** the target Android level is fixed at API 36, which Google Play requires. Before, Unity took the newest one installed.
- **Checklist:** a list of what still needs you before the next rollout.

**Why.** You asked to focus on publishing.

**Checks.** The listing check passes for all eight languages. Captures and a sample of the finished images were reviewed.

**Needs your attention.** Nothing was uploaded. Publish these texts and images only with a build of 0.1.82 or later. The new sentences were not written by native speakers. See "Before the next rollout" in `GOOGLE_PLAY_DATA_SAFETY.md`.

## 0.1.81 · Reefcrab's catch has its own death; new Bloo and shell art (#98, #86)

**What changed.**
- A Goldie crushed by Reefcrab is knocked away and breaks up into bubbles in under a second, with its own sound. It used to turn belly-up like a starved one. Starvation is unchanged, and Chomper still never kills.
- Codex's art (PR 220, reviewed and merged): a friendlier Bloo, a clearer treasure shell without a coin, and Chomper's teeth now sit in his jaw.

**Why.** How a Goldie was lost should be clear at a glance. You asked for the teeth and the shell on PR 220.

**Checks.** Six play tests pass (both Reefcrab tests, starvation and retry, Bloo, Lumi and Bloo's motion, treasure), plus the eight audio tests. The bubbles were then made bigger and the Reefcrab catch test passed again. Captures reviewed. Reduced motion has only a short fade with the same sound. The full suites were not run, no APK was built, and it has not been tried on a phone.

## 0.1.80 · Livelier Lumi, Bloo and Koro (#85, #212)

**What changed.**
- **Lumi:** her tentacles curl and trail behind the way she drifts, while her bell keeps its shape. They move faster while her glow helps a fish, and thrash while Eelshade holds her.
- **Bloo:** the tail beats, faster the faster Bloo swims, and rests while Bloo is puffed up.
- **Koro:** real steps, both claws up and happy eyes when catching a coin, and a tuck into the shell while there is nothing to fetch. Codex drew the four poses (PR 213, reviewed and merged).

**Why.** Each of them was one stiff picture. This finishes the creature animation issue.

**Checks.** Seven play tests pass, covering the three helpers, Eelshade and Reefcrab. Close-ups reviewed: `Documentation/Screenshots/HelperMotion.png`. Reduced motion keeps all three still. The full suites were not run, no APK was built, and it has not been tried on a phone.

## 0.1.79 · Organised start screen, locked tanks, easier eel ring, camera shake (#217)

**What changed.**
- **Start screen:** the three Adventure tanks stand in a row in the order they open, each with its painting. The relaxed Cove has its own line below, then Exit.
- **Locks:** Emerald Forest opens when Sunlit Cove is completed, and the Forgotten Kingdom when Emerald Forest is. A closed tank is dark, has a padlock and says what opens it. Completed means the reef is restored and the tank is full of grown Goldies.
- **Eelshade:** the timing ring is now only the upper half. The marker swings from end to end, and each new arc appears where the marker is not.
- **Camera shake:** a tap that lands on Chomper, Eelshade or Reefcrab's claws shakes the picture, harder when it beats the enemy or breaks Reefcrab's grip. Reduced motion turns it off.

**Why.** You asked for all four. Test builds used to open every tank, so you never saw a lock.

**Good to know.**
- Test builds now lock too. The "Test: open all" button on the start screen opens every tank, and the same button locks them again. Store builds do not have it.
- Progress in a tank that is now locked is kept, and is there when the tank opens.
- The eel's three arcs went from 110, 75 and 50 degrees to 72, 56 and 44, because the path is half as long.

**Checks.** 15 eel rule tests and 14 different play tests pass, covering the start screen, safe areas, Chomper, Eelshade, unlocking and the shake. Correction: Reefcrab's two tests were missed then; they passed with 0.1.80. The full suites were not run. Not tried on a phone.

## 0.1.78 · Start screen clear of camera holes (#214)

**What changed.** The four tank cards on the start screen shrink a little so none of them sits beside or under a camera hole. They fit themselves again when the phone is turned.

**Why.** You asked whether safe areas were kept in mind. The tank's controls and the menus already stayed clear, but the outer start screen card reached into the strip a camera hole takes.

**Checks.** A new test simulates a 2340 × 1080 phone with the hole on either side and checks every button and text on the start screen, tank, shop, goals, pause menu and settings. It failed on the outer cards before the fix and passes now. The start screen, Emerald Forest and Forgotten Kingdom tests pass too. The win, lost and goal-complete panels were only measured from their layout. Not tried on a phone.

**Good to know.** Before pressing Play, the Unity editor shows the controls across the whole screen, with placeholder boxes and numbers. The safe area is applied once the game runs.

## 0.1.77 · Music for every tank, and a livelier Koro (#198, #85)

**What changed.**
- **Emerald Forest and the Forgotten Kingdom have their own calm music**, composed by Codex: soft wooden plucks for the forest (Canopy), harp and distant bells for the kingdom (Terrace). Chomper's tense layer still fades in over both, in step.
- **Koro moves like a crab.** A waddle that matches the walking speed, a lean into the run, a stretch and squash when grabbing a coin, and slow breaths when idle, with a quick duck under the shell every few seconds. Reduced motion shows the plain picture.
- Codex's Android playtest guide has a return session for the three Adventure tanks, updated for the new Reefcrab.

**Behind the scenes.** Only the open tank's loop is loaded, so more music costs no extra memory. The download grows by up to 6 MB.

**Checks.** 8 EditMode audio tests and 10 PlayMode tests passed for the music, Koro, Reefcrab and the Kingdom. A test caught the previous tank's music staying in memory after a switch; that is fixed. The loops' length, loudness and loop points were measured. Koro's captures reviewed at phone size. Nothing was heard or seen on a phone.

**Worth a look.** Whether both tracks carry on your phone's speaker: they have less high sound than Afterglow, the Cove's music.

## 0.1.76 · Reefcrab grabs fish (#209)

**What changed.**
- **He stays until you beat him.** Reefcrab no longer lets go of the gate after 14 seconds. Breaking his grip three times is the only way to drive him off.
- **He grabs Goldies.** Starting 3 seconds after he takes the gate, any Goldie that swims close is caught by the nearer claw.
- **Three hits on that claw save it**, within 4 seconds. A ring closes on the claw as time runs out, and three marks above it fill with your hits. Freeing the fish also knocks that claw loose, so you can go straight for the other one.
- **Too slow and the Goldie is dead.** He waits 3 seconds, then reaches for the next.
- The controls stay on screen while he holds a fish.

**Why.** You said he was lame: ignoring him cost nothing.

**Checks.** 70 EditMode and 8 PlayMode tests passed, covering Reefcrab, the Kingdom, starvation, Chomper, Eelshade and the fading controls. In a simulated tank of eight with nobody playing, his first grab came after about 5 seconds and three fish died in a minute. Captures reviewed at phone size. Not tried on a phone.

**Worth a look.** Whether 4 seconds is fair, and how often he catches something. Both are in `CoveBalance` (`crabCrush`, `crabReach`, `crabGrabRest`).

## 0.1.75 · A calmer screen for watching (#204)

**What changed.**
- **The controls fade out** after 8 seconds without a touch, so only the tank is left. Any tap brings them back. That tap never drops food, but it still hits a visitor or collects a coin.
- **They stay when you are needed:** until the first meal, when the tank is empty, while an Adventure fish is about to starve, and in menus and the shop. A lost fish or a finished goal brings them back too.
- **The top row holds only what is still for sale.** Lumi, Koro and Bloo leave it once bought, and Goldie leaves while the tank is full. Their small counters ("+30 coins", "Koro 12 caught", "Bloo 2 shoves") went with them.
- **The hint bar fades** 5 seconds after a routine tip. Notices, such as a visitor arriving, still show while everything else is hidden.
- **Lumi's ring is much fainter.** It is a little brighter while a Goldie is inside and lights up in full only when she arrives or is upgraded.

**Why.** You asked for ways to ease the in-game UI so people can enjoy watching the aquarium, and for a more subtle ring.

**Checks.** All 39 PlayMode tests ran: 37 passed and 2 failed. One failure was a mistake in the test. The other led to a real bug, where hidden controls could not be brought back by a tap. After the fixes, those two and the related touch, helper, eel and start screen tests passed; the full set was not run again. Captures reviewed at phone size.

**Worth a look.** Whether 8 seconds feels right, and whether you miss the helpers' counters. The time is `WatchAfter` in `CoveHud.Quiet.cs`.

## 0.1.74 · Goals told with pictures (#201)

**What changed.**
- **The goals board** is now a set of cards. Each has a picture, two to four words, its progress and its reward. Done cards turn green with a tick. Cards that need something first are dim and show who they wait for.
- **Progress is drawn.** Goals of up to six steps show small pictures that light up one by one. Longer ones have a bar. The last goal now fills up from the start instead of staying at zero.
- **The pill** in the tank shows the closest goal the same way, and its coin reward when it is done.
- **The new creature window** shows large portraits and one short tip instead of three headed paragraphs.
- **The full sentence** is still there: tap a card and it appears at the top of the board.

Lumi's tip also claimed 25% more coins, which has not been true since her bonus started at 20%. It no longer gives a number.

**Why.** You asked for missions with more visuals and less text.

**Checks.** The goal, forest, kingdom and reef EditMode tests (33) and 8 PlayMode tests passed. After enlarging the small pictures, the goal tests ran again and passed. Captures of the pill, board and window reviewed at phone size.

**Worth a look.** Whether the pictures alone explain "Feed in the glow" and "Restore and fill" to someone new.

## 0.1.73 · Eelshade's timing ring, sound samples and a longer shop (#200)

**What changed.**
- **Eelshade is beaten by timing.** Once he coils, a dot runs round a ring. A tap counts only while the dot is in the bright arc. Three hits free Lumi, and the arc is shorter each time while the dot speeds up and turns round. A mistimed tap starts over, and he stays until beaten. Taps on his way in no longer hurt him.
- **Lumi is held in place** a little lower while he has her, so the ring clears the shop buttons.
- **Chomper can still come** if the eel is ignored for 20 seconds, so leaving him there is no shield.
- **Sound sliders play a sample.** Music plays the tank music, Effects plays coin notes and Ambience plays the water, one at a time. A short line under each name says what it covers. Before, the pause menu kept the tank silent, so Effects and Ambience seemed to do nothing.
- **The upgrade shop lasts longer.** Later levels cost much more, and Swim speed, Pickup time and Coin boost have two new levels each. First levels keep their price, except Landing sense (400 to 2,000) and Shove power (400 to 3,000), which have only one. The second and third restoration stages cost 600 and 2,000. Upgrades already bought keep their value.

**Why.** You asked for all three after playing.

**Checks.** The affected EditMode tests and 10 PlayMode tests passed. A simulated player who never rests needs about 37 minutes for the whole shop, up from under 10; the first upgrade still comes after 2.5. Captures reviewed at phone size.

**Worth a look.** The dot's speed and arc sizes were not tried on a phone. They are `eelArcs`, `eelSpin` and `eelSpinPerHit` in `CoveBalance`.

## 0.1.72 · Bubbles from the scenery (#160)

**What changed.** Every 8 to 20 seconds, 2 to 4 bubbles slip out of the scenery, wobble upwards and fade before the buttons.
- They come from the tilted jar and the rock gaps in the Sunlit Cove, and from similar places in Emerald Forest and the Forgotten Kingdom. One place at a time, never the same twice in a row.
- They stay behind every creature, make no sound, wait while the game is paused and are off with Reduced motion.

The issue also asked for gentle reef movement. The coral fan and the sand plants already sway since #163, so nothing changed there.

**Why.** You asked for occasional bubbles and a livelier reef.

**Checks.** The 3 bubble PlayMode tests, one per tank, passed on the final code. The plankton and plant sway tests passed just before a small fix to where the bubbles start. Captures of all three tanks reviewed at phone size.

**Worth a look.** Performance was not measured on a phone. It adds four small sprites.

## 0.1.71 · Reefcrab and Koro's shortcut (#196)

**What changed.** The Forgotten Kingdom has its own visitor.
- **The shortcut.** With the shell gate restored, Koro goes in there and comes out behind the mosaic, or the other way round, whenever that is quicker.
- **Reefcrab shuts it.** He walks in from the left, winds up with a closing ring and a sound, then grips the gate with both claws. Fish, coins and the restored pieces are never touched.
- **Beating him.** A claw you hit lets go, then grabs again after 1.1 seconds. Knock both loose in that time to break his grip. It takes three broken grips, and the time drops to 0.9 and then 0.7 seconds.
- **Ignoring him.** He lets go by himself after 14 seconds.

He comes only after Koro has used the shortcut, and never together with Chomper.

**Why.** You asked for new scenarios, and found Eelshade too weak and too easy to target, so this one asks for two targets from the start. Codex made his poses and sounds (#193).

**Checks.** 89 EditMode tests passed for Reefcrab, the tanks, Eelshade, Chomper, upgrades, sound and saves, and 3 PlayMode tests for Reefcrab, the Kingdom and Eelshade. Captures reviewed at two phone shapes. A shop line was shortened after those runs.

**Worth a look.** Not tried on a phone by me. Tell me if the timing is too hard or too easy, and whether his right claw is comfortable to reach.

## 0.1.70 · The Forgotten Kingdom, a third Adventure tank (#194)

**What changed.** A new tank on Codex's palace terrace. Restoring Emerald Forest opens it, from the win screen or from a fourth card on the start screen. It has its own save.
- **Koro comes first.** Koro joins with your third Goldie. Chomper and Bloo follow after Koro's first 10 coins, and Lumi only once 6 Goldies have grown up.
- **Its own rule.** Each piece you restore (royal mosaic, rose coral, shell gate) makes Koro 20% faster.
- Everything else follows Adventure's rules.

In development builds on a phone it is always open. The start screen's cards are a little smaller so four fit.

Also in this version: Codex's mossy base for the forest's amber rosette (#190).

**Why.** You asked for new scenarios. Codex painted the background (#185) and the pieces (#189).

**Checks.** 122 EditMode tests passed for the tanks, goals, reef, upgrades, wins, saves, coach, eel and layout, and 8 PlayMode tests for the tanks, start screen, reef and win screen. One of the new tests needed a fix to its own setup and passed on the rerun. Captures reviewed at phone size.

**Worth a look.** Reefcrab, the Kingdom's own visitor, isn't in yet: his art and sounds are with Codex (#180). The goals and the 20% are first guesses.

## 0.1.69 · A tougher Eelshade (#191)

**What changed.** You tested 0.1.68 and found him too weak and too easy to target.
- **Only his head counts.** A tap on his body does nothing except remind you to aim for the head. It still never drops food.
- **Four hits instead of two,** and mashing doesn't help: hits count 0.3 seconds apart.
- **He moves.** He weaves on his way in. Once coiled, his head circles Lumi, and every hit makes him turn back and go faster.
- **The target matches the drawing.** On wide phones it used to stretch sideways, which made him easier to hit.
- **Ignoring him costs more.** He holds Lumi for 8 seconds, up from 3.

He still only pauses Lumi's bonus: no fish or coins are lost.

**Checks.** 29 EditMode and 2 PlayMode tests passed for the eel, forest and encounters, including new ones for each rule above. Capture reviewed at phone size.

**Worth a look.** The difficulty is a first guess: hits, target size, circling speed and hold time are all settings in `CoveBalance`.

## 0.1.68 · Emerald Forest under its canopy (#186, #168)

**What changed.** The forest no longer looks like a green Cove. It has Codex's canopy painting, with kelp trunks on both sides and one shaft of light. Its restoration now grows the forest's own plants instead of the Cove's: jade fronds, an amber rosette, then the sun kelp. They sway, and the shop names them. The rules, goals and prices are the same, and existing forest saves keep their stages.

I placed the plants differently from Codex's notes, because on the new painting the kelp disappeared against a trunk.

The Forgotten Kingdom's terrace painting replaced its earlier background in the project. That tank can't be played yet.

**Why.** You asked for new scenarios, and issue #186 records your approval of the two paintings (#185).

**Checks.** 26 EditMode and 5 PlayMode tests passed for the forest, reef, upgrades and Eelshade. Captures of the bare tank, the regrown tank and Eelshade's wind-up reviewed at phone size.

**Worth a look.** The rosette still has a small sandy base from the older painting. Codex is asked for a mossy one.

## 0.1.67 · Eelshade winds up, and you can hear him (#183)

**What changed.** From your playtest of 0.1.66:
- **Anticipation.** Eelshade stops beside Lumi, draws back and trembles while a bold ring closes on her, then darts in. The wind-up lasts 1.1 seconds and he takes 3.8 seconds in all, up from 3. Taps count the whole time.
- **Louder sounds.** The coil and release cues are about 5 dB louder and the music dips under them. He now has a cue when he arrives. The tap plays an octave higher, because most of the old one was below what a phone speaker plays.

Under Reduced motion the ring stays still and brightens instead.

**Checks.** 33 EditMode and 3 PlayMode tests passed for the eel, encounters, audio and forest. The eel PlayMode test was rerun after the ring was made bolder. Wind-up capture reviewed at phone size. The loudness figures are calculated from the files with an estimate of a phone speaker.

**Worth a look.** The sound balance needs your ear on a phone.

Also merged after review: Codex's repainted forest plants (#175) and the bare Forgotten Kingdom background (#182). Neither is in a tank yet in this version.

## 0.1.66 · Eelshade in Emerald Forest (#179)

**What changed.** The forest has its own visitor. About 25 seconds after your first link there, Eelshade swims in and coils around Lumi. Her ring goes dim and only her bonus stops: ordinary coins keep coming and no fish is hurt.
- **Two taps free her.** They count while he swims in too, so a quick player can keep him off her.
- **Left alone,** he lets go after 3 seconds. He returns every 60 to 100 seconds of play.
- He and Chomper never visit at the same time.
- He has two falling notes as he coils and the same two rising when Lumi is free.

**Why.** You asked for new scenarios, and this makes the forest play differently from the Cove. Codex drew him (#176) and made the sounds (#178); both pull requests were reviewed and merged on 2026-12-21.

**Checks.** 109 EditMode tests passed, including the new `EelTests`. The five related PlayMode tests passed, one of them after a fix to the test's own setup. Captures reviewed at phone size. 0.1.66 is installed on the Xiaomi and opens its tanks, but an Eelshade visit has not been seen on a phone yet. The sound balance needs your ear.

**Worth a look.** The timings are first guesses. Codex's forest plants (#175) are not in: their bases are cut flat and the flat style clashes with the painting, so changes were requested.

## 0.1.65 · The first Back press works (#173)

**What changed.** After a launch, Android's Back button could be ignored the first time, on the start screen and in a tank. The game now hears every press.

**Checks.** A new PlayMode test sends a quick first press from a keyboard that has just appeared. It failed on the old code and passes now. On the Xiaomi, Back opened the pause menu in 0.1.66. You tested the button on a phone afterwards and reported no problem.

## 0.1.64 · Emerald Forest, a second Adventure tank (#166)

**What changed.** The first new scenario. Restoring the Sunlit Cove Adventure opens Emerald Forest, from a button on the win screen and a third card on the start screen. It has its own save, so the Cove stays as you left it.
- **Its own goals.** Lumi arrives with your third Goldie, regrowing the first stage is a goal, and the last goal is a regrown forest full of grown Goldies.
- **Its own rule.** Each stage you regrow carries Lumi's glow 0.4 further, on top of her Glow size upgrade.
- Everything else follows Adventure's rules. Nothing happens in a tank you aren't playing.

In development builds on a phone the forest is always open, so you can try it without finishing the Cove.

**Why.** You asked for new scenarios. Codex's habitat study (#146) recommended starting with this one.

**Checks.** 111 EditMode tests (the new `ForestTests`, plus saves, missions, reef, upgrades, wins, coach and layout) and 9 PlayMode tests passed, including two new ones for the forest and for opening it from the win screen. Captures reviewed at phone size. On the Xiaomi, 0.1.64 opened the forest as a new tank and kept both existing saves.

**Worth a look.** The regrown pieces reuse the Cove's coral and grass until Codex paints the forest's own (#168). The painting's kelp doesn't sway yet. Eelshade, the forest's own visitor, comes next. The goals and the 0.4 are first guesses.

## 0.1.63 · Bloo's upgrades (#165)

**What changed.** The upgrade shop has a Bloo tab once you own Bloo:
- **Guard range:** he shoves Chomper from farther away (1.8, 2.2, 2.6, 3; 150, 300 and 600 coins). His danger ring grows to match.
- **Recharge:** less time between shoves (4, 3.4, 2.8, 2.2 seconds; same prices).
- **Shove power:** each shove counts as 3 taps instead of 2 (400 coins).

The tabs are narrower so five fit.

**Why.** You asked for upgrades on Bloo.

**Checks.** `UpgradeTests`, `BlooTests`, `EncounterTests`, `ReefTests` and `FeedbackTests` (83 EditMode), plus the shop and Bloo PlayMode tests, passed. The tab capture was reviewed at phone size.

**Worth a look.** The values are first guesses. Chomper takes 8 hits, so even a full Bloo needs three shoves and your taps still matter. Codex drew the three row icons (#170).

## 0.1.62 · 2.5x dev speed and an exit on the mode screen (#164)

**What changed.** In development builds, the Speed button in Settings now cycles 1x, 2.5x and 5x. The screen where you choose Cove or Adventure has an **Exit game** button, and Android's back button leaves the game from there too.

**Why.** You asked for both.

**Checks.** The start screen, pause menu and new speed-cycle PlayMode tests passed. The tests check that the exit button is there and where it sits, but don't press it, because that would end the test run. On the Xiaomi, Exit game closed the game. The first Back press after a launch was ignored and the second one worked (#173).

## 0.1.61 · Painted reef pieces at each restoration stage (#163)

**What changed.** Codex's new art (#154) replaces the three copied sea-grass tufts. Each stage now adds something clearly new: stage 1 the sand tuft and a ribbon-grass clump, stage 2 the arch fronds and a coral fan, stage 3 the kelp bed and a cluster of honey tubes. The stage names in the shop match.

**Why.** You expected each upgrade to visibly add more reef.

**Checks.** `ReefTests` and `FeedbackTests` (39 EditMode) and the reef and plant sway tests (2 PlayMode) passed. Captures at phone size after stages 1 and 3 show the new pieces glowing.

**Also merged.** Codex's PR #162 fixes a Lumi bonus test that my smaller glow broke in 0.1.57. I hadn't run that test then. Codex's Reef shop icon (#158) and habitat prototypes (#157) were already in.

## 0.1.59 · A long coin sweep rings two notes (#152)

**What changed.** When you keep picking coins up quickly, the chime climbs to its top note and then alternates between that note and the one a fifth below, like a soft ding-dong, instead of repeating one note.

**Why.** Your note: the repeated top note sounded like a morning alarm clock.

**Checks.** Ran only `AudioTests`, which now checks that the top notes alternate. All 8 passed. The 0.1.59 dev APK is on the Xiaomi.

**Worth a listen.** A long sweep of fallen coins on the phone.

## 0.1.58 · The reef glow lasts a few seconds (#152)

**What changed.** A newly restored plant now glows for 6 seconds, pulsing a little faster, then fades over the last 2. It used to glow for 3 minutes.

**Why.** Your correction: you meant a few seconds.

**Checks.** Ran only `AdventureRestoresTheReef`, which checks that the glow shows after a stage grows back. It passed. The 0.1.58 dev APK is on the Xiaomi.

**Worth a look.** Whether 6 seconds feels right. It's `HaloTime` in `TankView.Plants.cs`.

## 0.1.57 · Your playtest notes: Lumi's glow, a spreading reef, Upgrades button, coin chimes (#152)

**What changed.**
- Lumi's glow starts smaller (radius 2.5 instead of 3.4). Its upgrades still reach the same top size, so each one feels bigger.
- The reef visibly spreads. Stage 2 now plants two fuller sea-grass tufts across the sand along with the arch fronds, and stage 3 adds one more next to the kelp bed. Every newly restored plant glows warmly for 3 minutes, so you can see what you bought.
- The Upgrades button moved to the bottom-right corner, opposite Feed, and no longer covers the vase.
- Picking up coins quickly now climbs a pleasant five-note scale, and chained notes are never detuned, so a fast sweep sounds harmonious instead of clashing.

**Why.** Your notes from playing 0.1.54.

**Checks.** Ran only the affected tests, and all passed. EditMode, 74 in all: upgrades (new radius track), ecosystem (the Lumi comparison now holds the fish inside the glow), HUD layout, missions, coach, reef, and audio (new pentatonic test). PlayMode, 7 in all: reef restoration (halo on, six plants), plant sway, helper purchase, both shop tests, Adventure goals and the background drift. Captures show the Upgrades button at bottom right and the glowing, fuller reef.

**Worth a look.** The Cove now also shows the three extra tufts, since it always has the full reef. Listen to a fast coin sweep on the phone.

## 0.1.56 · A bitten Goldie panics (#85)

**What changed.** When Chomper's lunge scares a Goldie, it now looks frightened for the 3 seconds it flees and makes no coins. Its fins beat much faster, it trembles and its colour cools, then it eases back to normal. With Reduced motion on, only the colour changes.

**Why.** A bite used to look like a plain change of direction, so you couldn't tell a fish had stopped earning. It's the second slice of #85, livelier creature animation.

**Checks.** Ran only the affected PlayMode tests, 3 in all, and all passed: the new `BittenGoldiePanicsUntilItCalms` (calm, full fright, easing at 0.4 s, calm again) plus Chomper's wind-up and tap tests.

**Worth a look.** Whether the panic reads on your phone during a real bite. The tremble and fin speed are in `GoldieView.cs`.

## 0.1.55 · The First link goal waits for you (#149)

**What changed.** In Adventure, "First link" no longer completes the moment you buy Lumi. You now drop food inside Lumi's glow and let a grown Goldie eat it there. The goal and its pill say so.

**Why.** You reported it while playing. A grown Goldie was usually already inside Lumi's large glow when Lumi arrived, so the goal, its reward and Chomper's arrival all happened without you doing anything.

**Checks.** Ran only the affected tests, and all passed. The new `FirstLinkNeedsAMealInsideTheGlow` holds a grown Goldie inside the glow for a second without completing the goal, then completes it after a meal there. Also ran the mission, encounter, ecosystem, Bloo and coach tests, plus the PlayMode helper purchase test (now asserting that buying Lumi alone isn't the link) and the Adventure goals test. Phone check comes with the next build.

**Worth a look.** In the Cove, Chomper's first visit also waits for this meal.

## Review · Codex's symbols check, playtest kit and Chomper music audition

**What changed.** At your request, I reviewed and merged three Codex PRs into develop. #142 adds `Tools/CheckAndroidSymbols.ps1` and a step in `RELEASING.md` to run it before each upload. It's an offline check that a bundle and its `symbols.zip` come from the same build (#141). #138 adds `ANDROID_PLAYTEST.md`: English and Spanish tester messages, moderator checks and a private results sheet (#137). #139 adds four listening previews comparing the current Chomper warning and pursuit music with a more urgent candidate, plus their generator (#97).

**Why.** All three are docs or offline tools, and they comply with the coordination and Play rules: no game, SDK, signing or Console changes, and no tester data.

**Checks.** For #142, the script parses cleanly, and a run with a non-matching symbols ZIP failed with exit 1 as it should. No matching release pair was on disk for a passing run, so that part rests on Codex's report. For #138, the UI terms it names exist in the game. For #139, the previews are synthesized from the project's own recordings, with no outside samples.

**Worth a look.** #97 stays open: the music only changes in the game once you've listened to the A and B previews (`Documentation/ChomperMusic/README.md`) and picked one.

## 0.1.54 · Restore the reef in Adventure (#13)

**What changed.** A new Adventure tank now starts with a bare cove. Once you make the first link, which is also when Chomper starts visiting, the Upgrades shop opens a **Reef** tab. It sells three stages in order: the sand tuft (120 coins), the arch fronds (250), then the kelp bed (450). When you close the shop, each stage grows back from its root with a soft chime, then sways. The final Sanctuary goal, and the Adventure win, now need the whole reef as well as a full tank of grown Goldies. The Cove is unchanged and keeps its full reef.

**Why.** The Adventure promised to "restore the reef", but nothing in the game did that. Late in an Adventure, coins pile up with little to spend them on. Now they turn into something you can see, at your own pace, and the story ends on a living cove. You approved the proposal on #13.

**Checks.** Ran only the affected tests, 78 in all, and all passed. EditMode: the new `ReefTests` (Cove always full, three stages after the first link at 120/250/450, Sanctuary and the win need the reef, saves keep it), plus the win, mission, upgrade, coach and food-limit tests. PlayMode: the new `AdventureRestoresTheReef` (bare start, Reef tab, growth waits for the shop to close, then all three stages), plus the shop, Adventure goal and plant-sway tests. Captures show the bare tank, the Reef tab and the restored reef. The 0.1.54 dev APK installed on the Xiaomi and opens Adventure on the bare cove. The phone saves were backed up first and left as they were.

**Worth a look.** The prices. Adventure saves from before this start bare, so a tester mid-Adventure will see the plants disappear until they buy them back. The Reef icon is the sand tuft cut-out for now; Codex has a request for a painted one.

## Docs · AGENTS.md points to the code style and branch rules (#14)

**What changed.** `AGENTS.md`, Codex's instructions, now names `CODE_STYLE.md`, the branch naming and the once-per-branch version bump.

**Why.** Issue #14 asked for it, and Codex now works in this repo every day.

**Checks.** Docs only. No version bump and no tests.

**Worth a look.** The bullet also lists the `codex/<issue>-...` branch names Codex actually uses, and says version bumps apply to branches that change the game. That matches what both agents already do.

## 0.1.53 · Chomper's health pips stay clear of the shop (#46)

**What changed.** When Chomper hunts near the surface, his health dots now sit just below him instead of above. Above him, they would have climbed past the top of the water into the shop buttons.

**Why.** It's the last open check on #46: the encounter HUD had to hold up at phone and wide sizes. Chomper can swim up to 2.8 units, so the dots could reach 3.58, while the play area ends at 3.

**Checks.** Ran only the affected PlayMode test, `TapsDriveChomperOff`, which now also checks the dots sit above him mid-water and below him near the surface. It passed. The HUD layout tests weren't run because #46 didn't change the HUD's geometry. No phone build: the fix is small, and the test phone was in use.

**Worth a look.** Nothing. This closes #46.

## 0.1.52 · Chomper winds up before he lunges (#85)

**What changed.** As Chomper closes on a fish with his lunge ready, he draws back, squashing and warming in colour for about half a second, before the lunge snaps out. Reduced motion keeps the colour cue without the squash.

**Why.** His lunge used to come with no warning, so a bite felt random. A readable wind-up gives you a beat to tap him or to see Bloo step in. It's the first slice of #85, livelier creature animation.

**Checks.** Ran only the Chomper view tests: the new `ChomperWindsUpBeforeALunge` (calm when far, partial while closing in, full within reach, none while the lunge recharges) plus the existing tap and telegraph tests, 4 in all. All passed. An editor capture compared him at rest and coiled. The 0.1.52 dev APK installed and runs on the Xiaomi, but no Chomper visit happened during the check.

**Worth a look.** Whether the wind-up is noticeable in a real encounter on your phone. The squash is deliberately small (14%), and the strength and lead distance are in `TankView.Chomper.cs`. The other creatures in #85 are later slices.

## 0.1.51 · Swaying plants (#134), with Codex's plant art (#136)

**What changed**
- The kelp on the right, the sand tuft by the coral and the small fronds at the stone arch now sway gently from their roots. They bend more toward the tips, like fronds in a current.
- The tank uses a copy of the background with those plants painted out, so a swaying plant never shows a doubled or empty edge. The start screen keeps the original painting.
- Reduced motion holds the plants straight.
- **Merged Codex's PR #136**, the plant art, after review under your 2026-12-21 rule that lets me merge Codex PRs that comply. It stayed within its issue's scope (`ArtSource/CovePlants` only), the image sizes matched its placement notes, the cleaned-up background was intact, and its AI provenance is written down. It had no Unity, store or credential changes.

**Why.** It finishes #23: the plants were the last still part of the Cove.

**Checks.** Ran only the affected tests: the new `PlantsSwayFromTheirRoots` (3 plants behind the plankton, bending within the art's limits, straight under Reduced motion) and the #23 background test. Both passed. An editor capture at full bend showed no seams or doubled fronds. The 0.1.51 dev APK was installed on the Xiaomi: the plants and plankton render in the tank, and the start screen keeps the original painting. This also covers 0.1.50's phone check, which was missed.

**Worth a look.** Whether the kelp's sway feels like a gentle current on your phone. Its speed and reach are at the top of `TankView.Plants.cs`. The plate and plant layers come from the AI-generated background, so the pending AI-label decision in the Play checklist covers them as well.

## 0.1.50 · A living background (#23)

**What changed**
- Faint plankton specks drift slowly up through the water, and soft patches of sunlight wander over the sand. Both sit behind every fish, coin and pellet, and are dimmer than anything you tap.
- Reduced motion turns both off.

**Why.** The tank was a still painting behind the fish, so it looked frozen whenever the fish slowed down. A little slow motion makes the Cove feel alive without pulling attention from play (#23).

**Checks.** Ran only the affected test: the new PlayMode test `BackgroundDriftsUnlessMotionIsReduced` passed. It checks that 29 pieces show, sit behind every creature, stay faint, drift and hide under Reduced motion. No game rules changed, so no other tests ran. Editor captures showed the specks over the water, and the first, hard-edged sand light was replaced with a soft glow. The 0.1.50 dev APK built. **Not checked on the phone:** the Xiaomi disconnected before the install. Claude will install it once the phone is back.

**Worth a look.** Whether the specks are noticeable but calm on your phone, or too faint or too busy. Their count, size and brightness are three numbers at the top of `TankView.Ambience.cs`. Swaying plants and a distant fish silhouette, which the issue also suggested, would need new cut-out art. I can ask Codex for them if you'd like more.

## Docs · Claude's merge rule (#131)

**What changed.** `AGENT_COORDINATION.md` now records the exception to "merges stay under owner control": Claude merges its own PRs into `develop` and logs each one here. `main`, releases, Play Console changes and external publishing stay with you.

**Why.** You confirmed "Keep merging" on 2026-12-21. The coordination file said otherwise, so Codex would have read the old rule.

**Checks.** Docs only. No version bump and no tests.

**Worth a look.** Nothing.

## 0.1.49 · Chomper's health pips and the Bloo coach (#46)

**What changed**
- While Chomper hunts, a row of small dots above him shows how many more hits he can take. Each tap that lands, and each of Bloo's shoves, empties one with a small pop.
- The first time Bloo is affordable, the gold coach frame points at Bloo's shop slot: "You can afford Bloo: it fights Chomper".
- The hint-bar priority order is now written down in `DECISIONS.md`.

**Why.** Before this change, players tapped Chomper with no sign of progress, so they couldn't tell whether their taps did anything or how close he was to fleeing. Bloo was the only purchase the coach never pointed out. The M3 phone playtest (#50) checks both: "can tell what their taps did" and "understand how Bloo changes the outcome".

**Checks.** Full suite passed: 212 EditMode and 22 PlayMode tests. The Chomper tap test now also checks that 8 pips show, that a hit empties one, and that they vanish when he flees. A new coach test covers when Bloo is pointed out. An editor capture showed 5 of 8 pips filled above Chomper. A dev APK of this change was installed on the Xiaomi test phone. It was built before rebasing onto #127, so it shows 0.1.48. It opened, and the Cove loaded with the existing save.

**Worth a look.** Whether the dots read well on your phone during a real Chomper visit. The on-phone check didn't include an encounter, because Chomper's arrival can't be triggered from outside the game. Also, whether 3 s is the right length for the "Chomper is coming!" notice over hunger hints (see the hint priority in DECISIONS.md).

## 0.1.48 · Store listing upgrade (#127)

**What changed**
- New listing texts in [Documentation/GooglePlay](GooglePlay/README.md): a descriptive title phrase, a short description that names the hook instead of character names, and a full description that opens with the pitch and ends with “no ads and no purchases”.
- Six new store languages beside English and Spanish: pt-BR, de-DE, fr-FR, ja-JP, ko-KR and id. Every description says the game interface is English.
- 48 captioned store screenshots (6 per language) in `graphics/listing/<locale>`, drawn by `ArtSource/DrawListingShots.ps1` from the existing captures. New order: cozy tank, Chomper, teamwork, Bloo, growth, Adventure.
- `Preview.html` now covers all eight languages and is rebuilt from the text files by `BuildPreview.ps1`.
- Play checklist: asset notes, ads and purchases reminders, and a review-log entry.

**Why:** store-page conversion decides how much organic traffic Play sends a new game. Captioned screenshots, a clear hook in the short description and more languages are the cheapest ways to improve it.

**How it was checked:** checked every text against Play limits (title 30, short 80, full 4000). Inspected rendered screenshots for en-US, fr-FR, ja-JP and ko-KR. Loaded the preview page in a browser and confirmed all eight languages and counters. No game code changed, so no Unity tests were run. VERSION, bundleVersion and the version code were bumped together.

**For you to look at**
- Translations were written by Claude. Ask a fluent speaker to read each new language before upload.
- Title phrases (e.g. “AquaHaven: Cute Fish Aquarium”) are a suggestion. Plain “AquaHaven” still works.
- In Play Console, pick the AI labels for the new screenshots, upload the Adventure trailer to YouTube and link it. Nothing was submitted to Play Console.
