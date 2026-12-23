# Releasing play data: Play answers and policy drafts

For the first build with play data, 0.1.85 (#216). The policy text is published. The Data safety form is filled in, and its latest change was sent to Google on 23 December 2026 ([below](#update-check-from-022-291)). This is not legal advice.

## Before testers get the build

1. **Age groups: 13 and over**, chosen by the owner on 22 December 2026. Select it in Play Console ([answers to copy](PLAY_CONSOLE_ANSWERS.md)). Play data is offered only to players who say they are 16 or over, also the owner's choice, because the age for agreeing to data use is up to 16 in the EU. The game takes the player's word for it.
2. **Done on 22 December 2026, approved by the owner:** the policy text below is live from the [policy repository](https://github.com/CDKML/aquahaven-privacy).
3. **Done on 22 December 2026:** the events in [TELEMETRY.md](TELEMETRY.md) are defined in the Unity Dashboard. Use 0.1.86 or later: 0.1.85 sends purchases under a name Unity rejects.
4. Update the Data Safety form before any closed, open or production release. Google exempts internal testing. APKs sent directly don't use the form, but testers still need the updated policy.

## Seguridad de los datos

Based on [Unity's Data Safety page](https://docs.unity.com/en-us/analytics/privacy-and-consent/google-data-safety), the source of the SDK and the game's events. The form covers every version still in distribution.

| Question | Proposed answer |
| --- | --- |
| Collects or shares required data types | **Sí** |
| Encrypted in transit | **Sí** (HTTPS) |
| Way to request deletion | **Sí**: Settings → Share play data → Off, or by email |
| Processed ephemerally | **No** |
| Required or optional | **Optional**: the player chooses, and only players who say they are 16 or over are asked |

| Data type | Collected | Shared | Purpose |
| --- | --- | --- | --- |
| Approximate location (from the IP address) | Sí | No | Analytics |
| User IDs (random installation ID) | Sí | No | Analytics |
| App interactions (goals, purchases with coins, time played) | Sí | No | Analytics |
| Diagnostics, and other app performance data (phone model, memory, battery) | Sí | See note | Analytics |
| Device or other IDs | Sí | No | Analytics |

**Owner decision, sharing.** Unity acts as our processor, and Google does not count transfers to a service provider as sharing. Unity's own table still marks diagnostics and other performance data as shared. Following Unity's table for those two rows is the cautious choice.

**Other fields.** No change to ads, advertising ID, purchases, accounts or app access. The first check of the finished APK's permissions is recorded in the [checklist](GOOGLE_PLAY_DATA_SAFETY.md).

## Policy text, English

Change the version line to 0.1.85. Replace the paragraph starting "AquaHaven uses vibration" and the one after it:

> AquaHaven uses vibration for gameplay feedback. It does not ask for access to your location, contacts, camera or microphone. It has no advertising. CDK Games does not sell player data or share it for advertising.
>
> **Play data, only if you agree.** The game first asks whether you are 16 or over. That answer stays on your device. If you are, it asks whether you want to share how you play. If you are under 16 or say no, it sends no play data. If you say yes, Unity Analytics collects:
>
> - what happens in the game: tanks started, goals, fish, coins, items bought with coins, enemies and time played
> - identifiers: a random installation ID, a session ID and a device ID
> - technical details: game version, phone model, Android version, language and region, processor, graphics chip, memory, screen size, battery level and volume
> - your IP address, which gives an approximate location
>
> We use this only to understand how the game is played and improve it. Our legal basis is your consent. Unity Technologies processes the data for CDK Games and may do so outside your country. Unity describes its practices in its [privacy policy for players](https://unity.com/legal/game-player-and-app-user-privacy-policy).
>
> You can stop at any time in Pause → Settings → Share play data. The game then stops recording and asks Unity to erase the data linked to your installation. This doesn't affect your aquarium.
>
> **Age.** AquaHaven is intended for players aged 13 and over. Only players who say they are 16 or over can share play data. If you believe someone younger has shared it, email us and we will ask for it to be erased.
>
> Google Play handles distribution and updates and may provide CDK Games with installation statistics and technical reports about crashes and performance. We use these reports to find and fix problems. Google handles its services under the Google Privacy Policy.

Add to "Retention and deletion":

> Unity keeps play data for up to 13 months unless you ask for it to be erased sooner. Turn off Share play data **before** uninstalling, so the game can send the erasure request. You can also email us to ask for access to your data or its deletion, and you can complain to your data protection authority.

## Texto de la política, español

Cambiar la línea de versión a 0.1.85. Sustituir el párrafo que empieza por «AquaHaven utiliza la vibración» y el siguiente:

> AquaHaven utiliza la vibración durante la partida. No solicita acceso a tu ubicación, contactos, cámara ni micrófono. No incluye anuncios. CDK Games no vende datos de los jugadores ni los comparte con fines publicitarios.
>
> **Datos de juego, solo si aceptas.** El juego pregunta primero si tienes 16 años o más. Esa respuesta se queda en tu dispositivo. Si los tienes, te pregunta si quieres compartir cómo juegas. Si tienes menos de 16 o dices que no, no envía datos de juego. Si dices que sí, Unity Analytics recoge:
>
> - lo que ocurre en la partida: acuarios iniciados, objetivos, peces, monedas, artículos comprados con monedas, enemigos y tiempo de juego
> - identificadores: un ID de instalación aleatorio, un ID de sesión y un ID del dispositivo
> - detalles técnicos: versión del juego, modelo de teléfono, versión de Android, idioma y región, procesador, chip gráfico, memoria, tamaño de pantalla, nivel de batería y volumen
> - tu dirección IP, que indica una ubicación aproximada
>
> Usamos estos datos únicamente para entender cómo se juega y mejorar el juego. La base jurídica es tu consentimiento. Unity Technologies trata los datos por cuenta de CDK Games y puede hacerlo fuera de tu país. Unity explica sus prácticas en su [política de privacidad para jugadores](https://unity.com/legal/game-player-and-app-user-privacy-policy).
>
> Puedes dejar de compartirlos cuando quieras en Pausa → Settings → Share play data. El juego dejará de registrar datos y pedirá a Unity que borre los vinculados a tu instalación. Esto no afecta a tu acuario.
>
> **Edad.** AquaHaven está dirigido a jugadores de 13 años o más. Solo pueden compartir datos de juego quienes indican que tienen 16 años o más. Si crees que alguien menor los ha compartido, escríbenos y pediremos que se borren.
>
> Google Play gestiona la distribución y las actualizaciones y puede facilitar a CDK Games estadísticas de instalación e informes técnicos sobre fallos y rendimiento. Los utilizamos para detectar y resolver problemas. Google gestiona sus servicios según su Política de Privacidad.

Añadir a «Conservación y eliminación»:

> Unity conserva los datos de juego un máximo de 13 meses, salvo que pidas que se borren antes. Desactiva Share play data **antes** de desinstalar, para que el juego pueda enviar la solicitud de borrado. También puedes escribirnos para solicitar el acceso a tus datos o su eliminación, y presentar una reclamación ante tu autoridad de protección de datos.

## Update check, from 0.2.2 (#291)

**The policy sentence is published and the Data safety change is sent for review** (both 23 December 2026, authorized by the owner). Google's answer is pending.

The game now includes Google's in-app updates library, `com.google.android.play:app-update:2.1.0`. On the start screen it asks Google Play whether a newer version is out. This happens for every player, whatever they answered about age or play data. The game itself sends nothing and gets back only whether there is an update.

[Google says](https://developer.android.com/guide/playcore/in-app-updates#data-safety) the library collects the application version and the list of installed modules and asset packs, to find out whether there is an update and how big it is. The data is encrypted, not passed to third parties, and deleted after a fixed time. Google leaves it to the developer to decide how to answer the form.

**Data safety, sent.** In Play Console, "Otros datos de rendimiento de la aplicación" is now required instead of optional, and its collection purposes are app functionality and analytics. Sharing stayed as it was, for analytics. The preview showed every other data type unchanged: optional, for analytics. The reasoning was: the careful answer is to declare it. Google's form has no row called "app version", so check the wording in Play Console. The closest row is likely the one already proposed for diagnostics and other app performance data:

| Data type | Collected | Shared | Purpose | Required or optional |
| --- | --- | --- | --- | --- |
| Diagnostics, or other app performance data | Sí | See the note above | Add **App functionality** to Analytics | The update check can't be turned off, so this row would become **required** |

**Privacy policy, done.** The published text already said that Google Play handles updates. This sentence, in the same paragraph, makes the check explicit:

> On the start screen, the game asks Google Play whether a newer version is available. For this, Google Play uses the version of the game you have installed. This happens even if you don't share play data.

> En la pantalla de inicio, el juego pregunta a Google Play si hay una versión más reciente. Para ello, Google Play utiliza la versión del juego que tienes instalada. Esto ocurre aunque no compartas datos de juego.

**Terms.** The library comes under the [Play Core SDK terms](https://developer.android.com/guide/playcore/license). Using it in a release accepts them on behalf of CDK Games, so read them before uploading.

**How to test it for real.** Only Google Play can answer, so a test APK never shows the message. Use [internal app sharing](https://developer.android.com/guide/playcore/in-app-updates/test): install 0.2.2 or later from one link, open the link of a higher version without installing it, then open the game.
