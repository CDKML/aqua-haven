# The in-game leaderboard

Built in 0.2.16 (#324). Since 0.2.18 **test builds have it, Play builds do not**: there the button is hidden and the service is never contacted, until the steps in section 2 are done.

## 1. Tables in Unity's dashboard

In the AquaHaven project, Leaderboards has two, in the production environment. Created on 24 December 2026, without buckets or tiers:

| Setting | `scores` (Play builds) | `scores_test` (test APKs) |
| --- | --- | --- |
| Sort | Descending, highest first | The same |
| Submission | Keep best | The same |
| Reset | Never | Never |

The check `RealLeaderboard` talks to the test table from the editor. It runs only when asked for by its full name, and leaves a score without a name there. The test table can be emptied from the dashboard at any time.

When section 2 is done, set `OpenToPlayers` to `true` in `UnityScoreboard.cs`.

## 2. Before any player gets it

All of these need the owner's authorization.

1. Publish the policy paragraphs below, in English and Spanish.
2. Change Data safety as below.
3. Recheck the content rating questionnaire: players now see usernames written by others. The answers about users interacting or sharing content may change.
4. Try it on a phone with a test build: join, rename, score, hide, report, leave.

## 3. Drafts, not published

**Policy, English.** Replaces the paragraph "Leaderboard (optional)".

> **Leaderboard (optional).** If you are 16 or over you can join a table of scores inside the game. If you join, the game sends Unity a random player number, your score and, only if you write one, a username. Unity also receives your IP address. Everyone on the leaderboard can see your username and score. Unity runs the service for us; see [Unity's privacy policy](https://unity.com/legal/privacy-policy). We use this only to show the leaderboard. Please don't use your real name. You can change or remove your username, or leave, at any time in the game. Leaving removes your username and stops sending scores; to delete your score and player number too, write to us with the player number shown in the game. If you never join, nothing is sent.

**Policy, Spanish.**

> **Clasificación (opcional).** Si tienes 16 años o más, puedes unirte a una tabla de puntuaciones dentro del juego. Si te unes, el juego envía a Unity un número de jugador aleatorio, tu puntuación y, solo si lo escribes, un nombre de usuario. Unity también recibe tu dirección IP. Todas las personas de la clasificación pueden ver tu nombre de usuario y tu puntuación. Unity presta el servicio por nosotros; consulta la [política de privacidad de Unity](https://unity.com/legal/privacy-policy). Lo usamos solo para mostrar la clasificación. No uses tu nombre real. Puedes cambiar o quitar tu nombre de usuario, o salir, en cualquier momento desde el juego. Al salir se quita tu nombre de usuario y se dejan de enviar puntuaciones; para borrar también tu puntuación y tu número de jugador, escríbenos con el número que muestra el juego. Si no te unes, no se envía nada.

**Data safety.** Recommended additions to the current answers, following Unity's pages for [Leaderboards](https://docs.unity.com/en-us/leaderboards/privacy-and-consent/google-play-data-safety) and [Authentication](https://docs.unity.com/en-us/authentication/privacy-and-consent/google-data-safety).

| Data type | Collected | Required or optional | Purpose |
| --- | --- | --- | --- |
| User IDs (player number, username) | Yes | Optional: only after joining | App functionality; Unity also lists analytics |
| Approximate location (from the IP address) | Yes | Optional | App functionality; Unity also lists analytics |
| Other user-generated content (username shown to others) | To decide with the owner | Optional | App functionality |
| App interactions or other actions (score) | Yes | Optional | App functionality |

Encrypted in transit: yes. Players can ask for deletion: yes, by writing to us; a score can only be deleted from Unity's dashboard. Unity handles the data on our behalf, but the username and score are shown to other players, and Unity's page lists identifiers as shared. Decide that answer with the owner.

## Looking after it

- **A reported username:** find the player number in Unity's dashboard, then clear the name or delete the score.
- **A deletion request:** delete the score, then the player under Player Authentication.
