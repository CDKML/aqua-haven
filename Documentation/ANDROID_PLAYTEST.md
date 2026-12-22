# Android playtest kit

Use this for the [M7 Android test](DEVELOPMENT_ROADMAP.md) and [first encounter study](https://github.com/CDKML/aqua-haven/issues/50). This is a blank protocol. It contains no player results.

## Before inviting players

Let players answer the age and sharing questions privately. Never ask them to pick a particular answer, report their choice or reset their data. If someone gets stuck, record only the screen and what was unclear. Keep both sharing choices eligible for the same playtest.

- Confirm the build name, version code and track in Play Console. Check the [release checklist](GOOGLE_PLAY_DATA_SAFETY.md) and try the opt-in link from an eligible test account. Replace both bracketed fields below. Send only the relevant language and the assigned first-session message.
- Alternate **speaker first** and **muted first** across new players. Replace the sound instruction with the selected phrase. If they cannot use that setup, record what they used. Keep returning players in a separate group. Never ask anyone to clear their save.
- Keep the follow-up and expected behavior private until after the first run. If a player gets stuck, record the step and any help given. Let them stop whenever they want.

## English

**First session** · Choose “phone speaker at a comfortable volume” or “sound off”.

> Thanks for trying AquaHaven! Open [test link] with the Google account you used to join, accept the invitation and install the game from Google Play. The game is in English.
>
> If the game asks your age, choose your age group privately. If you see “Help improve AquaHaven?”, sharing play data is optional. You can choose “No thanks” and still take part.
>
> Tap “Sunlit Cove”, the first Adventure card. Play however you like for about five minutes with [sound setting]. If you stop early, tell me where you stopped and why. Please send feedback privately. No screenshots or personal details needed.

**Send after play**

> What did you try first? When did you first feel unsure what to do?
>
> Did anything surprise you? If so, what did you notice first, what did you do, and how could you tell it worked?
>
> Was anything hard to read, hear or tap? If something went wrong, what happened just before it, what did you expect, and could you make it happen again?

## Español

**Primera partida** · Elige «el altavoz del móvil a un volumen cómodo» o «el sonido desactivado».

> ¡Gracias por probar AquaHaven! Abre [enlace de la prueba] con la cuenta de Google con la que te apuntaste, acepta la invitación e instala el juego desde Google Play. El juego está en inglés.
>
> Si el juego te pregunta la edad, elige tu grupo de edad en privado. Si aparece «Help improve AquaHaven?», compartir datos de juego es opcional. Puedes pulsar «No thanks» y seguir participando en la prueba.
>
> Toca «Sunlit Cove», el primer acuario de Adventure. Juega a tu ritmo unos cinco minutos con [ajuste de sonido]. Si lo dejas antes, cuéntame en qué momento y por qué. Envíame tus comentarios por privado. No hace falta que mandes capturas ni datos personales.

**Enviar después de jugar**

> ¿Qué intentaste hacer al principio? ¿En qué momento dudaste por primera vez sobre qué hacer?
>
> ¿Te sorprendió algo? Si es así, ¿qué notaste primero? ¿Cómo reaccionaste y cómo supiste si había funcionado?
>
> ¿Hubo algo difícil de leer, oír o tocar? Si algo falló, ¿qué hiciste justo antes, qué esperabas que pasara y pudiste repetir el fallo?

## Moderator checks

After collecting the unaided answer, ask about any encounters the player actually reached. Record **not reached** separately from **missed**. Distinguish direct observation from player recall.

| Check | What to record |
| --- | --- |
| First warning | Did they notice a cue before Chomper entered? Which cue came first? Count only the first unprompted encounter per player when comparing sound setups. |
| [Tap feedback and layout](https://github.com/CDKML/aqua-haven/issues/46) | Did the player see the health pips change? Note missed taps, the perceived effort to drive Chomper off, and any clipped or overlapping hints. Compare standard and wide phones. |
| [Audio](https://github.com/CDKML/aqua-haven/issues/97) | If the player wants another run, switch the sound setting. Can they distinguish calm, warning, pursuit and retreat on the speaker? Keep this learned run separate. |
| Bloo | If unlocked, ask what changed after buying Bloo. Record whether the player noticed the shove and its effect without prompting. |
| Recovery | If the last fish is lost naturally, record the coins remaining and whether the next action was clear. Expect **Retry Adventure** only when another Goldie is unaffordable. Do not induce a loss. |
| Pause and return | In both modes, check Pause → Settings → Privacy Policy. Confirm that returning from the browser leaves play paused. Check that the selected sound settings persist after relaunch. |
| Update in place | On an existing test install, record both modes’ progress and version. Pause and exit, update through Play without uninstalling, verify the new version, and reopen each save. Report loss, duplication or a blocked resume immediately. |

## Optional return session · Adventure

Finish the first-session notes before offering this round. Use an existing save at normal speed. Pick one tank the player has reached and repeat on another visit if useful. Keep the moderator table private until the player answers.

**English**

> Go back to a tank you know. Take a moment to watch, then play as usual. What caught your eye first? What did you try, and what happened? Was anything hard to see, hear or tap?

**Español**

> Vuelve a un acuario que ya conozcas. Dedica un momento a observarlo y luego juega como siempre. ¿Qué te ha llamado la atención primero? ¿Qué has intentado hacer y qué ha pasado? ¿Te ha costado ver, oír o tocar algo?

### Moderator follow-up

After the unaided attempt, check only the situations available on that save. Mark any coached attempt separately. Stop to feed hungry fish. Never reset a save to trigger a visitor.

| Situation | What to check on the phone |
|---|---|
| Sunlit Cove · wake | After the first meal, close menus and wait for the controls to fade fully (8 seconds idle plus 1.5 seconds of fading). Tap empty water once. Controls should return without dropping food. On separate fades, try a coin and a hittable Chomper if available. The first tap should still collect or hit. Record any second tap needed. |
| Emerald Forest · Eelshade | Once he coils around Lumi, look for ordinary coins while her bonus pauses. Ask the player to show when a tap counts. Watch for three hits inside the bright arc, a direction change between hits and Lumi’s return. If a miss occurs, note whether the player understands the streak reset. |
| Forgotten Kingdom · Reefcrab | With the shell gate restored, watch for the grip. Check whether the player spots both claws and frees both before either regrips, three times. Record how the encounter ended using the build rules below. Koro can use the passage again when it saves time. |

**Reefcrab from [0.1.76](https://github.com/CDKML/aqua-haven/pull/210) onward.** There is no automatic release. After three seconds at the gate, Reefcrab can catch a passing Goldie. If this happens, help the player rescue it immediately and mark any assistance. Never wait for a loss.

- **Rescue.** Tap the claw holding the fish three times within four seconds. Check whether each hit fills a mark before the ring closes. With sound off, note if the player can identify the claw. Controls should stay visible.
- **Gate.** A rescue loosens that claw. Tap the other before the first regrips to break one grip. Three broken grips drive Reefcrab away. Score this separately from rescue. If no fish was caught, mark rescue as unobserved.

For **0.1.75 only**, skip rescue checks and record a 14-second automatic release separately from a player victory.

Use one row per attempt in the private sheet below. Count only observed attempts when comparing outcomes. Keep "tank locked" and "event not seen" separate from failed taps.

```text
Build | tank | sound on/off | unaided/coached | situation | first action | outcome | cue missed or unclear
```

## Results to keep

Copy this sheet into a private, untracked location per build. Use one tally per condition. Never commit tester contact details, account identifiers, raw messages, recordings or device IDs.

```text
Build / code / track / dates:
Fresh installs attempted / succeeded:
Updates attempted / succeeded / both saves verified (old → new):
First encounter  | started | not reached | reached | noticed before entry | unsure
Speaker first    |         |             |         |                      |
Muted first      |         |             |         |                      |
First point of confusion or exit / count:
Tap response, HUD overlap, Bloo and recovery / observed or recalled:
Slowdowns or crash / screen class / Android major version / steps / repeats:
Expected vs actual / impact / follow-up issue / fix build / retest:
```

For each row, started = not reached + reached. Report noticed / reached alongside the unsure count. For example, if 6 started, 2 never reached Chomper and 3 noticed the warning, report **3/4 reached players noticed**, with **2/6 not reaching the encounter**. State the actual sample size and avoid conclusions from tiny differences.

Summarize anonymized observations in [TEST_RESULTS.md](TEST_RESULTS.md) after real sessions. Link reproducible defects to their issues and record what changed and how it was retested. Test enrollment and prompted repeat visits cannot establish [D1 or D7 retention](RETENTION_STRATEGY.md).
