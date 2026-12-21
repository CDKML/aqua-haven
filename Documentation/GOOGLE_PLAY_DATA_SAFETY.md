# AquaHaven Google Play compliance checklist

**Package** `com.cdkgames.aquahaven` · **Reviewed** 21 December 2026 (store listing)

The baseline is the signed internal release 0.1.43 (143). The Settings link was reviewed in source and Unity for 0.1.45 (145). No device network trace was taken. These recommendations do not confirm what was saved in Play Console.

## Review when a feature changes

Use the Spanish field names to find each declaration. Compare the changes with every version still in distribution. Record decisions and outstanding work in the review log below.

| Play Console area | Baseline or recommendation | When to revisit and what to do |
| --- | --- | --- |
| [Seguridad de los datos](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en) | **No** for collection or sharing. Progress and preferences stay on device. No reportable transmissions identified. | For analytics, diagnostics, cloud saves, network calls, permissions or SDK changes, inspect actual data flows. Record types, recipients, purposes, collection versus sharing, optionality, encryption and deletion where applicable. |
| [Acceso a la aplicación](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en) | **No** restricted areas. Tester invitations only control installation. | For login, region limits, paywalls or access codes, provide working reviewer access in Play Console. Keep credentials out of Git. |
| [Creación y eliminación de cuentas](https://support.google.com/googleplay/android-developer/answer/13327111?hl=en) | **No** account creation. Saves are local. | If players can create accounts, review deletion requirements, provide in-app and web request paths where required and document retention. |
| [Anuncios](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en) | **No** ads or ad SDK identified. | Before showing ads, including rewarded videos, select **Sí**. Check mediation partners, advertising ID, consent, child audiences, privacy and Data Safety. Remove the “no ads” closing line from every listing locale. |
| [Política de privacidad](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en) | [Public policy](https://cdkml.github.io/aquahaven-privacy/) published in English and Spanish. The reviewed page names 0.1.43. | Review both languages for changes to data use, recipients, retention, deletion or contact details. Coordinate updates in the [separate policy repository](https://github.com/CDKML/aquahaven-privacy). Confirm the live page, Console URL and in-game link agree. |
| [Contenido y audiencia objetivo](https://support.google.com/googleplay/android-developer/answer/9867159?hl=en) | **Owner confirmation pending** for the selected age groups. | Review intended players, reading difficulty, marketing and interactions. If children are included, review Families requirements, SDKs and ad eligibility. Record the age groups separately from the content rating. |
| [Clasificación de contenido](https://support.google.com/googleplay/android-developer/answer/9859655?hl=en) | **IARC responses and ratings pending confirmation.** | Reassess attacks, starvation, fish death, fear, violence, chat, purchases and randomized rewards. Retake the questionnaire if answers change. |
| [Compras en la aplicación](https://support.google.com/googleplay/android-developer/answer/10281818?hl=en) | **No** real-money purchases. The upgrade shop uses earned currency. | Before selling currency, paid upgrades, subscriptions or random items, check Play billing rules, price and odds disclosures where applicable, reviewer access, rating and data flows. Remove the “no purchases” closing line from every listing locale. |
| [Declaración de recursos de IA](https://support.google.com/googleplay/android-developer/answer/17262077?hl=en) | **Per-asset choices pending confirmation.** See the asset notes below. | Review each new or edited listing image, video and promotional asset. Record its origin and the actual label selected for each locale. |

## Store asset notes

- The [listing pack](GooglePlay/README.md) documents the ImageGen feature graphic and six staged Unity gameplay captures. Recommend labeling the feature graphic as AI-generated.
- The [icon script](../ArtSource/DrawIcon.ps1) composites Goldie layers over a drawn background. Review the source layers again if the artwork changes.
- The captures show gameplay with a [generated Sunlit Cove background](../ArtSource/SunlitCove.md). Google’s guidance does not explicitly settle this mixed case. Labeling captures and trailers showing that background is a conservative recommendation. Record the owner's decision separately from the source description.
- In-game since 0.1.51 (#134): the tank draws a plants-removed copy of that background plus three swaying plant layers. Codex made them with an ImageGen inpaint and extraction guide ([provenance](../ArtSource/CovePlants/README.md)). They come from the same generated background, so the pending AI-label decision for captures covers them. No declaration changes. Captures taken from 0.1.51 on show the plants in a bent pose, which is still the same artwork. From 0.1.54 (#13), Adventure starts on the bare plate and the player buys the same plant layers back; the Reef shop icon is cut from the sand tuft layer. No new artwork, SDK, permission or data, so no declaration changes.
- From 0.1.64 (#166) the game also ships the ImageGen painting of Emerald Forest as a background ([prompt and source](IMAGE_INDEX.md#future-habitat-concepts)). The current listing captures don't show it. If new captures or trailers do, the pending AI-label decision for gameplay captures applies to them too. No SDK, permission or data change, so no declaration changes. From 0.1.66 (#179) the forest also has Eelshade: three original vector sprites and two synthesized cues by Codex, with a non-lethal tap encounter. No SDK, permission or data change, so no declaration changes. 0.1.67 (#183) only adds a wind-up and louder cues to that encounter: no declaration changes. 0.1.68 (#186) replaces the forest background with another OpenAI-generated painting and adds three original vector plants. The same AI-label decision applies to new captures; no declaration changes. 0.1.69 (#191) makes that tap encounter harder. It stays non-lethal: no declaration changes. 0.1.70 (#194) adds the Forgotten Kingdom tank with an OpenAI-generated background and three OpenAI-generated pieces, and a fourth local save file. The same AI-label decision applies to new captures; no declaration changes. 0.1.71 (#196) adds Reefcrab, a tap encounter there that harms nothing: no declaration changes. 0.1.72 (#160) adds background bubbles drawn in code: no declaration changes.
- `03-teamwork.png` was recaptured from 0.1.46 (#121) to show the Upgrades button. It's a staged Unity capture over the same generated background, so the pending AI label decision for gameplay captures applies to it. Replace the third phone screenshot in both listings, and use the same label as the other captures.
- The store screenshots are now the captioned JPEGs in `GooglePlay/graphics/listing/<locale>` (#127), drawn by [DrawListingShots.ps1](../ArtSource/DrawListingShots.ps1) from the same six captures. The frame and caption are drawn locally, with no generative tool. The captures inside are unchanged, so the pending AI label decision for gameplay captures applies to all 48 images. Upload them in every locale in place of the raw captures.
- The listing now has eight languages (#127): en-US, es-ES, pt-BR, de-DE, fr-FR, ja-JP, ko-KR and id. The text claims “no ads and no purchases” and “progress stays on your device”. Those claims rest on the **No** answers above, so recheck all eight descriptions whenever those rows change. The privacy policy remains English and Spanish only. Google doesn't require translations, but a policy page for the new markets is worth considering.

## Evidence

- The signed bundle manifest contains INTERNET, VIBRATE and an app-specific signature permission for receiver handling. A permission alone does not establish data collection. No advertising ID permission appeared.
- CoveGame and TankStore keep progress on the device. PlayerPrefs holds preferences including mode and volume. No account, payment, ad, cloud save or analytics integration was found in the player code or package audit.
- Both projects have blank Unity Cloud project IDs. Unity Analytics and crash reporting are off. The serialized engine diagnostics flag is set, but [Unity 6.3 disables diagnostics for unlinked projects](https://docs.unity.com/en-us/engine/6000.3/manual/unity-editor/editor-settings-reference/comp-manager-group/diagnostics-settings). Check build profile overrides and the effective setting again if linking Unity Cloud.
- The new button uses [Application.OpenURL](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Application.OpenURL.html) with a fixed address. The game does not embed the page or send saved data to it.

## Release checks

Google exempts apps distributed exclusively through internal testing from the [Data Safety form](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en). Complete it before closed, open or production distribution. Review SDK behavior across distributed versions. Data processed only on the device is excluded.

- [ ] Identify the commit, version code and track. Compare the signed bundle's merged manifest, dependencies, permissions and Unity service settings against the baseline. Check any new Console declarations.
- [ ] Check outbound traffic on a device during startup, gameplay, backgrounding and resume. Investigate unexpected identifiers, crash reports, usage events or other transmissions before declaring no collection.
- [ ] Open Pause → Settings → Privacy Policy in Cove and Adventure on Android. Confirm the page loads without login and returning leaves gameplay paused. Check both policy languages and the version reference.
- [ ] Compare the actual release with the store text, screenshots, trailer and audience choices. Verify all affected declarations in Play Console before rollout.
- [ ] Add a dated entry below. Record verified submissions only after confirmation. Never include personal information or secrets.

## Review log

| Date | Build and track | Evidence and recommendation | Console confirmation and follow-up |
| --- | --- | --- | --- |
| 2026-12-17 | 0.1.43 (143), internal | Signed manifest, source and packages reviewed. See baseline above. | Saved answers unverified. Confirm audience, IARC, AI labels and device traffic. |
| 2026-12-17 | 0.1.45 (145), PR #119 | [Unity tests](TEST_RESULTS.md) and public URL checked. No new player data sent by the link. | Android browser round trip and policy version review pending. |
| 2026-12-21 | 0.1.48 (148), store listing only, #127 | No build, SDK, permission or data-flow change. New title phrases, descriptions and captioned screenshots in eight languages. No Data Safety, ads, purchases, account or access answer changes expected. | Not submitted. The owner should pick AI labels for the new screenshots in each locale, have native speakers review the six new translations, and choose the titles. |
