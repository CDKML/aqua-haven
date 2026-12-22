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

## Events to define in the Unity Dashboard

Unity drops custom events it has no definition for. **Until these are added in the dashboard, only Unity's standard events (sessions, players, device) will show up.** Go to Analytics → Event Manager and add them with exactly these names. Every event also has `tank` and `tankSeconds`.

| Event | When | Other parameters |
| --- | --- | --- |
| `tankStarted` | Play starts or resumes in a tank | `fishCount`, `goalsDone` |
| `tankLeft` | The app is hidden or closed, or the player goes elsewhere. Totals since `tankStarted` | `reason`, `playSeconds`, `meals`, `coins`, `fishBought`, `fishGrown`, `fishLost`, `fishCount`, `goalsDone` |
| `goalCompleted` | An Adventure goal is done | `goal`, `goalsDone` |
| `itemBought` | A helper or upgrade is bought | `item`, `level` |
| `enemyVisit` | An enemy leaves | `enemy`, `beaten`, `visitSeconds` |
| `goldieLost` | A Goldie dies | `reason`, `fishCount` |
| `tankFinished` | The tank is restored, or no fish are left | `result` |

| Parameter | Type | Values |
| --- | --- | --- |
| `tank` | String | Cove, Adventure, Forest, Kingdom |
| `tankSeconds` | Integer | Age of the tank in seconds of play |
| `reason` | String | For `tankLeft`: hidden, closed, home, switched, restarted. For `goldieLost`: starved, crushed |
| `item` | String | Lumi, Koro, Bloo, or an upgrade name |
| `enemy` | String | Chomper, Eelshade, Reefcrab |
| `result` | String | restored, noFish |
| `beaten` | Boolean | Driven off, rather than leaving by himself |
| `goal` | Integer | Position in that tank's goal list, from 1 |
| `level`, `playSeconds`, `visitSeconds` | Integer | |
| `meals`, `coins`, `fishBought`, `fishGrown`, `fishLost`, `fishCount`, `goalsDone` | Integer | |

`tankSeconds` 0 on `tankStarted` means a new tank. Seconds are game time, so the 2.5x and 5x speeds in test builds inflate them.

## What Unity's SDK adds

Read from the source of Analytics 6.3.0: an installation ID, a device ID, session ID, game version, platform, battery level, volume, language and region, Android version, phone model, processor, graphics chip, memory and screen size. Unity also derives a rough location from the IP address. On Android the device ID comes from the phone and can outlast a reinstall, so do not call this data anonymous.
