# AquaHaven · Google Play

## Next release · owner review

[Compare the seven English and Spanish pairs](Next/Contact.jpg). Each folder has seven 1920 × 1080 JPEGs in upload order. The four fields in each manifest are capture filename, upload filename, caption and alt text.

- [English captions and alt text](Next/en-US/shots.txt)
- [Spanish captions and alt text](Next/es-ES/shots.txt)

Staged in Unity 6000.3.15f1 at 0.2.26, the version sent to the closed test. The start screen footer reads as in the signed build: the script removes the "dev" the editor adds. Each language uses its own in-game UI. The border and caption sit outside the scaled capture. No paint-over or generated screenshot pixels. Existing aquarium artwork includes AI-assisted assets. Review all 14 for the same disclosure treatment as #318. No new Console declarations have been submitted.

To recapture in an isolated checkout on Windows, run `powershell -Sta -File Tools/StoreShots.ps1 -NextRelease`. To redraw the captions only after capturing, run `powershell -Sta -File ArtSource/DrawListingShots.ps1 -NextRelease`. Inspect the contact sheet after any change. Recapture changed screens before release and verify the trophy stays hidden.

## Submitted 0.2.5 · reference

[English](Submitted-0.2.5/en-US) and [Spanish](Submitted-0.2.5/es-ES) contain the original local submission texts and pictures for #318. These files are a snapshot of the submission package. Play Console was not queried. The [icon](Submitted-0.2.5/graphics/icon.png) and [feature graphic](Submitted-0.2.5/graphics/feature.png) are AI-assisted. Keep both. Momo feeding Goldie under Lumi still represents the game and shows no outdated interface. #318 records AI labels for both graphics and all 14 earlier screenshots.

## Earlier multilingual pack
Open **Preview.html** locally to switch languages, copy the texts and check the screenshot order. It is generated: edit the locale files, then run `powershell -File Documentation/GooglePlay/BuildPreview.ps1`. This page is for review only.

## Check the pack before upload

Run this from the repository root in Windows PowerShell 5.1. The check works offline, leaves the pack unchanged and exits with a nonzero status on the first failure.

```powershell
powershell -NoProfile -File Documentation/GooglePlay/BuildPreview.ps1 -Check
```

- Checks each locale's title, short description and full description against the [Play field limits](https://support.google.com/googleplay/android-developer/answer/9859152) of 30, 80 and 4,000. The script counts UTF-16 units after trimming and normalizing newlines. This can count some emoji twice.
- Checks the icon, feature graphic, raw captures and localized JPEGs for the project’s expected formats and dimensions. Caption and alt-text filenames must follow the six-shot order in the upload checklist. Each entry must have text.
- Compares the preview with the template and current listing text. If stale, run the command again without `-Check`, then repeat the check.

After changing a caption, regenerate the JPEGs with [DrawListingShots.ps1](../../ArtSource/DrawListingShots.ps1). Inspect the preview for clipping, translation quality and gameplay accuracy. The check cannot read lettering inside images or confirm which files are live in Play Console.

## Locales

| Folder | Play Console language | Notes |
| --- | --- | --- |
| `en-US` | English (United States) | Default language |
| `es-ES` | Spanish (Spain) | |
| `pt-BR` | Portuguese (Brazil) | New in 0.1.48 (#127) |
| `de-DE` | German (Germany) | New in 0.1.48 (#127) |
| `fr-FR` | French (France) | New in 0.1.48 (#127) |
| `ja-JP` | Japanese | New in 0.1.48 (#127). Character names in katakana, English name at first mention |
| `ko-KR` | Korean | New in 0.1.48 (#127). Character names in Hangul, English name at first mention |
| `id` | Indonesian | New in 0.1.48 (#127) |

Every full description ends by saying the game interface is in English. Keep that line while the game is English only. The new translations were written by Claude, not a native speaker. Have a fluent player read each one before relying on it.

## Upload checklist

1. In Play Console, open the main store listing for `com.cdkgames.aquahaven`. Keep English (United States) as the default. Add the other languages under translations. Choose **add your own translations**, not machine translation.
2. Paste `title.txt`, `short-description.txt` and `full-description.txt` from the matching folder. The title adds a descriptive phrase after AquaHaven (for example “AquaHaven: Cute Fish Aquarium”), which helps search. If you prefer the plain name, keep **AquaHaven** in every language.
3. For every language, upload `graphics/icon.png` (512 × 512) and `graphics/feature.png` (1024 × 500).
4. Upload the six JPEGs in `graphics/listing/<locale>` in numerical order. Use that language’s `alt-text.txt` for the image descriptions. The first two screenshots carry the hook (a cozy tank, then Chomper), so keep that order.
5. **Video:** the 30 second Adventure trailer is already listing-ready. Gameplay starts at the first frame, beats are captioned, and it ends on the logo card. Upload it to YouTube as public or unlisted, with ads off, and paste the link into **Vídeo de YouTube**. The trailer source is kept outside Git, alongside the local Documentation folder.
6. Check the draft preview against the release build before publishing. If the HUD, art or gameplay changed, close Unity, run `powershell -Sta -File Tools/StoreShots.ps1` and look at every image. It stages the six captures again and redraws all 48.
7. The texts and images describe 0.1.82, including Emerald Forest and the Forgotten Kingdom. Publish them together with a build of 0.1.82 or later, not before.

Store policy reminders for any future edits: no rank or price claims in screenshots or titles (“#1”, “best”, “free”), no calls to action such as “Download now”, and the screenshots must show the real game.

## Source and scope

`graphics/phone` holds the raw Unity 6000.3.15f1 PlayMode captures from AquaHaven 0.1.82 (#222), staged by `Tests/PlayMode/StoreShots.cs`. `06-adventure.png` shows Emerald Forest, which opens once Sunlit Cove is completed in Adventure. All are rendered at 1920 × 1080 with the game’s camera, UI and sprites. The scenes use staged gameplay states.

`graphics/listing` holds the store screenshots (#127). `ArtSource/DrawListingShots.ps1` draws them from those captures. Each capture is scaled to 78 %, given rounded corners on the icon’s water gradient, and topped with a caption from the locale’s `captions.txt`. Nothing inside the capture is changed. Captions use Arial Rounded MT Bold, with Yu Gothic UI and Malgun Gothic covering Japanese and Korean.

The icon is a size export of the project’s Goldie app icon. The feature illustration uses built-in ImageGen with the existing AquaHaven itch banner as reference.

[Google Play graphics guidance](https://support.google.com/googleplay/android-developer/answer/9866151) · [Store listing fields](https://support.google.com/googleplay/android-developer/answer/9859152) · [Translations](https://support.google.com/googleplay/android-developer/answer/9844778)

<details>
<summary>Feature artwork prompt</summary>

Recompose this AquaHaven game banner into new polished Google Play feature art in 2.048:1 landscape ratio, full bleed. Preserve the exact lettering, creature designs, palette, matte gouache and hand inked 2D shapes of the supplied artwork. Make a fresh intimate scene: at upper center the large, single cream wordmark "AquaHaven" with dark navy ink outline, perfectly legible with ample headroom. Just below the title, a happy orange Goldie with cream belly and flowing fan tail, the largest character, swimming right toward a single small golden star-stamped coin dropping through the water. To the right of that coin little coral Koro with his spiral shell reaching a claw upward from a mossy rock. A sleepy mint Lumi floating to Goldie's upper left following him. Give each character room, eyes clear and expressive, bold graphic silhouettes easily read at thumbnail size. Dynamic composition but tranquil aquarium. Group title and creatures within middle 76% width and middle 80% height. Soft rays through turquoise water. Frame extreme sides in painterly muted kelp, small terracotta amphora and worn shell stone arch, warm sandy floor at bottom. Restrained soft brushwork and depth, clean uncluttered negative space behind cast, few bubbles. No UI, no hard gloss, no neon, no device frame, no extra lettering, no other characters, no border.

</details>
