# Android playtest kit

Use this for the [M7 Android test](DEVELOPMENT_ROADMAP.md) and [first encounter study](https://github.com/CDKML/aqua-haven/issues/50). This is a blank protocol. It contains no player results.

## Before inviting players

- Confirm the build name, version code and track in Play Console. Check the [release checklist](GOOGLE_PLAY_DATA_SAFETY.md) and try the opt-in link from an eligible test account. Replace both bracketed fields below. Send only the relevant language and the assigned first-session message.
- Alternate **speaker first** and **muted first** across new players. Replace the sound instruction with the selected phrase. If they cannot use that setup, record what they used. Keep returning players in a separate group. Never ask anyone to clear their save.
- Keep the follow-up and expected behavior private until after the first run. If a player gets stuck, record the step and any help given. Let them stop whenever they want.

## English

**First session** · Choose “phone speaker at a comfortable volume” or “sound off”.

> Thanks for trying AquaHaven! Open [test link] with the Google account you used to join, accept the invitation and install the game from Google Play. The game is in English.
>
> Pick Adventure and play for about five minutes with [sound setting]. Play however you like. If you stop early, tell me where you stopped and why. Please send feedback privately. No screenshots or personal details needed.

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
> Elige Adventure y juega unos cinco minutos con [ajuste de sonido]. Juega a tu ritmo. Si lo dejas antes, cuéntame en qué momento y por qué. Envíame tus comentarios por privado. No hace falta que mandes capturas ni datos personales.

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
