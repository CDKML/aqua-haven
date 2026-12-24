# Setting up the Google Play leaderboards

> **No longer used since 0.2.16 (#324).** The game has its own table now and does not contain Google's library. The Play Games project stays an unpublished draft; the owner decides whether to delete it. Kept for reference.

The owner chose Google Play Games on 23 December 2026 (#300): one board per Adventure aquarium, fastest time first. The four ids are in `PlayBoards.cs` since 0.2.9, so every build from then on contains Google's library and shows the button. **No build from 0.2.9 on may reach a tester before section 3 is done.** To release something else first, empty the ids for that build: the library and the button go away with them.

Sources: Google's pages on [setup](https://developer.android.com/games/pgs/console/setup), [leaderboards](https://developer.android.com/games/pgs/leaderboards), [publishing](https://developer.android.com/games/pgs/console/publish) and [data collection](https://developer.android.com/games/pgs/data-collection), read on 23 December 2026. Menu names can differ a little in Spanish.

## 1. In Play Console

Done on 23 December 2026 with the owner's authorization, all as drafts. The three icons were added the same day. The Spanish and Italian names and the publishing steps are still open.

1. **Create the project.** Open AquaHaven, then Grow users > Play Games Services > Setup and management > Configuration. It needs a Google Cloud project: create one, reload the page if it is not in the list, and link it.
2. **Consent screen.** In Google Cloud, choose external users and add the scopes `games` and `games_lite`. The support address must be the signed-in account or a group it manages. It is in test mode now; publish it before the public release.
3. **Three credentials.** Google Play signs this app with a classic key and a post-quantum key, and lists an earlier key too. Google asks for all three to be [registered](https://support.google.com/googleplay/android-developer/answer/9842756), because the phone's Android version decides which one counts. Create one Android OAuth client for each SHA-1 on the App signing page, with the package `com.cdkgames.aquahaven`, and add each as a credential in Play Console. Not the upload key: with the wrong key, joining fails in copies from Google Play.
4. **Three leaderboards** ("Marcadores" in Spanish), all with these settings:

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

5. **Testers.** In Testers > Release tracks, add the closed Alpha track. Its testers are **not** included by themselves. Access can take a couple of hours. The track is connected, but the page counted 0 testers right afterwards, although the track has an active list. It still counted 0 later that day, when 0.2.9 was sent. If a tester can't join, look here first.
6. **Do not publish the Play Games project yet.** Testers can use it before that.

## 2. What the game needs

The project number shown under the game's name in Configuration, and the id of each board. They are inside every installed copy, so they are not secret. The owner agreed on 23 December 2026 to have them in this public repository.

## 3. Before any tester gets it

- **Policy: done.** Both texts below were published on 23 December 2026 with the owner's authorization, in the [public policy](https://cdkml.github.io/aquahaven-privacy/).
- **Data safety: done.** The answers below were sent on 23 December 2026, with the owner's authorization, and Play Console lists them as published the same day.
- **Content rating: checked, no change needed.** See below.
- **Finished build:** checked for 0.2.9 in a development build. No new permission, and the part that would start Google's library with the app is absent. The signed bundle was checked too: same permissions, the ids inside, and that part absent. Still to check: that nothing contacts Play Games before the player joins.
- **From Google Play, still to do:** 0.2.9 was sent for review on 23 December 2026 with the owner's authorization. Once it is installed from there: join, send a time, open the boards, leave, and join without a connection. A copy installed by hand has another signature and can't join.

### Data safety, as sent

[Google's page](https://developer.android.com/games/pgs/data-collection) says its library handles the player name and avatar, scores, usage analytics and diagnostics. It does not mention an email address. Data is encrypted in transit, and players can delete it in their Play Games profile. Google leaves the form's answers to the developer, so this is our reading, approved by the owner.

| Type in the form | Why | New for us? | Required? |
| --- | --- | --- | --- |
| Personal info > Name | Player name on the boards | New | Optional |
| Personal info > User IDs | Google's player profile. Add App functionality to Analytics | Already declared | Optional |
| App activity > Other actions | Best times. Google's own example for this row is gameplay | New | Optional |
| App info > Diagnostics | Google's library, after joining. Add App functionality if the form allows it | Already declared | As it is now |

**Decided with the owner:**

- **Sharing.** Times go to Google and are shown to other players. The form exempts transfers the player starts and expects, and joining is one, but Google doesn't say that this covers leaderboards. Name, User IDs and Other actions are marked as shared, for app functionality, as the cautious answer. Diagnostics stayed shared for analytics only.
- **Photos.** The avatar belongs to the Google profile and the game never reads it. Google doesn't say whether it counts as a photo. Our reading: no, so it is not declared.

### Content rating

Checked on 23 December 2026 by filling in a new questionnaire, with the owner's authorization, up to the summary. It was **not submitted**: no answer changes, and all 11 ratings stay the same.

The question is whether players can interact or exchange content through voice, text, images or audio. [Google's help](https://support.google.com/googleplay/android-developer/answer/536) means content players make and exchange freely, and says multiplayer without communication is a no. It doesn't mention leaderboards. Ours only shows the Play Games name, picture and best time, so our answer is **No**. Ask again if the game ever gets chat, comments or anything players can upload.

### Policy text, English

> **Leaderboard (optional).** If you say you are 16 or over and choose to join the leaderboard, the game connects to Google Play Games. Your best time for each aquarium is sent there and shown with your player name and picture, to the people your Play Games profile allows. Google also collects information about how its service is used and technical diagnostics. Nothing is sent before you join. You can leave in the game at any time, which stops new times from being sent. To delete times already sent, use your Google Play Games profile.

### Texto de la política, español

> **Clasificación (opcional).** Si indicas que tienes 16 años o más y decides unirte a la clasificación, el juego se conecta a Google Play Juegos. Tu mejor tiempo en cada acuario se envía allí y se muestra con tu nombre de jugador y tu imagen a las personas que permita tu perfil de Play Juegos. Google también recoge información sobre el uso de su servicio y diagnósticos técnicos. No se envía nada antes de unirte. Puedes salir desde el juego en cualquier momento, y dejarán de enviarse tiempos nuevos. Para borrar los tiempos ya enviados, usa tu perfil de Google Play Juegos.
