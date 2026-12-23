# Play data

Since 0.1.85 (#216) the game can send play data through Unity Analytics, only for players who say yes. The aim is to see where testers stop, which goals take too long and what they buy.

## Consent

- **Age comes first.** The start screen asks "How old are you?" once, with two equal answers: Under 16, and 16 or over. Only 16 or over leads to the play data question. The answer stays on the device and is never sent.
- Under 16, the play data question and its Settings row never appear, and nothing is recorded. The answer can only be changed by clearing the app's data.
- A yes saved without an age doesn't count, so the player is asked again.
- The play data question also appears once, before the first tank. Both answers look the same.
- Before a yes, nothing is recorded and Unity's services are not started. Consent is set to denied before the first scene loads, because Unity treats a missing answer as permission.
- Pause → Settings → **Share play data** stops it with one tap. Turning it on shows the question again.
- Stopping sends the events already recorded while sharing was on, then asks Unity to erase that player's data. If the phone is offline, the game asks again at the next launch. Once Unity confirms the request, later launches don't start Unity's services at all.
- Engine diagnostics stay off in `UnityConnectSettings.asset`. They ignore the player's answer. A test checks this.
- Unity's old built-in module, `com.unity.modules.unityanalytics`, stays out of `Packages/manifest.json`. On a linked project it sent phone details and a player ID at launch, before any answer. A test checks this too.
- The Editor never sends anything.

## Events defined in the Unity Dashboard

Unity drops custom events it has no definition for, and rejects an event with a parameter that is not assigned to it. **Define a new event or parameter in the production environment before a build that sends it reaches players.** Go to Analytics → Event Manager and use exactly these names. Unity's own names are taken: `item`, for example, is an object there, so 0.1.85 sent `itemBought` events Unity cannot store. Every event also has `tank` and `tankSeconds`.

| Event | When | Other parameters |
| --- | --- | --- |
| `tankStarted` | Play starts or resumes in a tank | `fishCount`, `goalsDone`, `balance` |
| `tankLeft` | The app is hidden or closed, or the player goes elsewhere. Totals since `tankStarted` | `reason`, `playSeconds`, `meals`, `coins`, `fishBought`, `fishGrown`, `fishLost`, `fishCount`, `goalsDone`, `balance`, `coinsEarned`, `coinsMissed`, `koroCoins`, `foodWasted`, `treasures`, `treasuresMissed`, `fishSaved`, `hungryFish`, `enemy` |
| `goalCompleted` | An Adventure goal is done | `goal`, `goalsDone`, `fishCount`, `balance` |
| `goldieBought` | A Goldie is bought | `fishCount`, `balance` |
| `itemBought` | A helper or upgrade is bought | `boughtItem`, `level`, `balance` |
| `enemyVisit` | An enemy leaves | `enemy`, `beaten`, `visitSeconds`, `hits`, `misses`, `coinsStolen`, `blooOwned` |
| `goldieLost` | A Goldie dies | `reason`, `fishCount`, `fishStage`, `balance`, `enemy` |
| `tankFinished` | The tank is restored, or no fish are left | `result` |

| Parameter | Type | Values |
| --- | --- | --- |
| `tank` | String | Cove, Adventure, Forest, Kingdom |
| `tankSeconds` | Integer | Age of the tank in seconds of play |
| `reason` | String | For `tankLeft`: hidden, closed, home, switched, restarted. For `goldieLost`: starved, crushed |
| `boughtItem` | String | Lumi, Koro, Bloo, Momo, or an upgrade name |
| `enemy` | String | Chomper, Eelshade, Reefcrab. For `tankLeft` and `goldieLost`, the enemy in the tank at that moment, or none |
| `result` | String | restored, noFish |
| `beaten` | Boolean | Driven off, rather than leaving by himself |
| `blooOwned` | Boolean | Whether the tank has Bloo |
| `balance` | Integer | Coins held, after the purchase if there was one |
| `coinsEarned` | Integer | Value of what was collected, treasure included |
| `coinsMissed`, `coinsStolen` | Integer | Coins that faded on the sand, and coins Chomper took during the visit |
| `koroCoins` | Integer | Coins Koro collected, out of `coins` |
| `foodWasted` | Integer | Pellets nobody ate |
| `treasures`, `treasuresMissed` | Integer | Shells taken, and shells that faded |
| `fishSaved` | Integer | Starving Goldies fed in time |
| `hungryFish` | Integer | Hungry Goldies when the player left |
| `fishStage` | Integer | Size of the lost Goldie, 1 to 3 |
| `hits`, `misses` | Integer | Taps that hurt the enemy, and mistimed or misplaced taps on Eelshade and Reefcrab. Chomper has no misses |
| `goal` | Integer | Position in that tank's goal list, from 1 |
| `level`, `playSeconds`, `visitSeconds` | Integer | |
| `meals`, `coins`, `fishBought`, `fishGrown`, `fishLost`, `fishCount`, `goalsDone` | Integer | |

## Questions they answer

| Question | Look at |
| --- | --- |
| Where do players give up? | The last `tankLeft` per player: `goalsDone`, `tankSeconds`, `enemy`, `hungryFish`, `balance` |
| Is the start too slow? | `tankSeconds` of the first `goldieBought` and of goal 1 |
| Which goal takes too long? | `tankSeconds` between one `goalCompleted` and the next |
| Are prices right? | `balance` on `itemBought` and `tankLeft`: near 0 is tight, a large pile means nothing worth buying |
| Why do Goldies die? | `goldieLost`: a low `balance` means no money for food; a high one means the player didn't notice. Compare with `fishSaved` |
| Is an enemy too hard or too easy? | `beaten`, `visitSeconds`, `misses` and `coinsStolen` by `enemy` |
| Is Bloo worth it? | `coinsStolen` and `visitSeconds` for Chomper, by `blooOwned` |
| Does Koro take over the game? | `koroCoins` against `coins` |
| Is there too much to tap? | `coinsMissed`, `foodWasted`, `treasuresMissed` |
| Do players come back? | Unity's own Retention page |

With 12 to 20 testers these are hints, not proof. Ask the testers too.

`tankSeconds` 0 on `tankStarted` means a new tank. Seconds are game time, so the 2.5x and 5x speeds in test builds inflate them.

## What Unity's SDK adds

Read from the source of Analytics 6.3.0: an installation ID, a device ID, session ID, game version, platform, battery level, volume, language and region, Android version, phone model, processor, graphics chip, memory and screen size. Unity also derives a rough location from the IP address. On Android the device ID comes from the phone and can outlast a reinstall, so do not call this data anonymous.
