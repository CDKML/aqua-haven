# Change history

Changes Claude merged into `develop` on its own, newest first, for the owner to review. Each entry lists what changed, why, how it was checked and anything that needs your attention.

## 0.1.48 · Store listing upgrade (#127)

**What changed**
- New listing texts in [Documentation/GooglePlay](GooglePlay/README.md): a descriptive title phrase, a short description that names the hook instead of character names, and a full description that opens with the pitch and ends with “no ads and no purchases”.
- Six new store languages beside English and Spanish: pt-BR, de-DE, fr-FR, ja-JP, ko-KR and id. Every description says the game interface is English.
- 48 captioned store screenshots (6 per language) in `graphics/listing/<locale>`, drawn by `ArtSource/DrawListingShots.ps1` from the existing captures. New order: cozy tank, Chomper, teamwork, Bloo, growth, Adventure.
- `Preview.html` now covers all eight languages and is rebuilt from the text files by `BuildPreview.ps1`.
- Play checklist: asset notes, ads and purchases reminders, and a review-log entry.

**Why:** store-page conversion decides how much organic traffic Play sends a new game. Captioned screenshots, a clear hook in the short description and more languages are the cheapest ways to improve it.

**How it was checked:** checked every text against Play limits (title 30, short 80, full 4000). Inspected rendered screenshots for en-US, fr-FR, ja-JP and ko-KR. Loaded the preview page in a browser and confirmed all eight languages and counters. No game code changed, so no Unity tests were run. VERSION, bundleVersion and the version code were bumped together.

**For you to look at**
- Translations were written by Claude. Ask a fluent speaker to read each new language before upload.
- Title phrases (e.g. “AquaHaven: Cute Fish Aquarium”) are a suggestion. Plain “AquaHaven” still works.
- In Play Console, pick the AI labels for the new screenshots, upload the Adventure trailer to YouTube and link it. Nothing was submitted to Play Console.
