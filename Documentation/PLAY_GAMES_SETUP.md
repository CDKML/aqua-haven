# Setting up the Google Play leaderboards

The owner chose Google Play Games on 23 December 2026 (#300): one board per Adventure aquarium, fastest time first. The game side is built and stays switched off until the four ids below are in `PlayBoards.cs`. Until then Google's library is not in the app and the button is hidden, so other releases can go out as usual.

Sources: Google's pages on [setup](https://developer.android.com/games/pgs/console/setup), [leaderboards](https://developer.android.com/games/pgs/leaderboards), [publishing](https://developer.android.com/games/pgs/console/publish) and [data collection](https://developer.android.com/games/pgs/data-collection), read on 23 December 2026. Menu names can differ a little in Spanish.

## 1. In Play Console (owner)

1. **Create the project.** Open AquaHaven, then Grow users > Play Games Services > Setup and management > Configuration. Choose "No, my game doesn't use Google APIs", name it AquaHaven and create it.
2. **Consent screen.** Follow the link to Google Cloud, make it available to everyone, with the scopes `games` and `games_lite`, and publish it.
3. **Credential.** Back in Play Console, Add credential > Android. Create the OAuth client with the package `com.cdkgames.aquahaven` and the SHA-1 of the **app signing key** (App integrity > App signing), not of the upload key. With the wrong one, joining fails in every copy from Google Play.
4. **Three leaderboards**, all with these settings:

   | Setting | Value |
   | --- | --- |
   | Format | Time, sent in milliseconds |
   | Order | **Smaller is better.** This can't be changed once published |
   | Tamper protection | On |
   | Lower limit | 300000 (5 minutes). Our estimate: nobody restores an aquarium faster |
   | Icon | 512 × 512 PNG or JPEG |

   | English | Spanish | Italian | 512 px upload |
   | --- | --- | --- | --- |
   | Sunlit Cove | Cala Soleada | Baia Assolata | [![Pearl shell](PlayBoards/SunlitCove-preview.png)](PlayBoards/SunlitCove.png) |
   | Emerald Forest | Bosque Esmeralda | Foresta Smeraldo | [![Leaves](PlayBoards/EmeraldForest-preview.png)](PlayBoards/EmeraldForest.png) |
   | Forgotten Kingdom | Reino Olvidado | Regno Perduto | [![Crown](PlayBoards/ForgottenKingdom-preview.png)](PlayBoards/ForgottenKingdom.png) |

   Click a preview for the full PNG. Use the same icon for all languages. Files ending in `-preview.png` are 48 px review samples only. These original AquaHaven drawings use no external assets. Rebuild them with [Draw.ps1](PlayBoards/Draw.ps1) in Windows PowerShell.

5. **Testers.** In Testers > Release tracks, add the closed Alpha track. Its testers are **not** included by themselves. Access can take a couple of hours.
6. **Do not publish the Play Games project yet.** Testers can use it before that.

## 2. What the game needs

The project number shown under the game's name in Configuration, and the id of each board. They are inside every installed copy, so they are not secret, but this repository is public: the owner says yes before they are committed.

## 3. Before any tester gets it

- **Policy** in English and Spanish, with the texts below.
- **Data safety**, with the table below.
- **Finished build:** compare its permissions and components with the last release, and check that nothing contacts Play Games before the player joins.
- **From Google Play:** join, send a time, open the boards, leave, and join without a connection. A copy installed by hand has another signature and can't join.

### Data safety, proposed

Google leaves the answers to the developer. This is our reading, to be confirmed by the owner in the form.

| Type | Why | Required? |
| --- | --- | --- |
| Personal info > Name, and User IDs | Player name and profile on the boards | Optional |
| Photos? | The profile picture belongs to the Google profile and the game never reads it. Check the form's own wording | To decide |
| App activity > Other actions | Best times | Optional |
| App info > Diagnostics | Google's own library, which works only after joining | Optional |

### Policy text, English

> **Leaderboard (optional).** If you say you are 16 or over and choose to join the leaderboard, the game connects to Google Play Games. Your best time for each aquarium is sent there and shown with your player name and picture, to the people your Play Games profile allows. Google also collects information about how its service is used and technical diagnostics. Nothing is sent before you join. You can leave in the game at any time, which stops new times from being sent. To delete times already sent, use your Google Play Games profile.

### Texto de la política, español

> **Clasificación (opcional).** Si indicas que tienes 16 años o más y decides unirte a la clasificación, el juego se conecta a Google Play Juegos. Tu mejor tiempo en cada acuario se envía allí y se muestra con tu nombre de jugador y tu imagen a las personas que permita tu perfil de Play Juegos. Google también recoge información sobre el uso de su servicio y diagnósticos técnicos. No se envía nada antes de unirte. Puedes salir desde el juego en cualquier momento, y dejarán de enviarse tiempos nuevos. Para borrar los tiempos ya enviados, usa tu perfil de Google Play Juegos.
