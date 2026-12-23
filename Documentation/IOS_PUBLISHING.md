# Publishing AquaHaven on the App Store

Research from 23 December 2026 (#12). Nothing has been bought, registered or built yet. This is not legal advice.

## In short

- **It can be done from Windows.** A cloud Mac builds and signs the game. No Mac has to be bought.
- **An iPhone is needed** to test touch, notches, sound, saves and speed. The Android phones can't stand in for it.
- **The fixed cost is Apple's membership, 99 USD a year.** Cloud builds may fit in Unity's free minutes.
- **The game is mostly ready.** The Android-only parts already switch themselves off on other systems. No iOS build has ever been made, so expect surprises in the first one.

## What Apple requires

| Topic | Requirement | Where AquaHaven stands |
| --- | --- | --- |
| Membership | [Apple Developer Program](https://developer.apple.com/programs/enroll/), 99 USD a year, with two-factor sign-in | Not enrolled |
| Seller name | For an individual, the App Store shows the **personal legal name**. Showing "CDK Games" needs a legal entity with a D-U-N-S number; trade names are not accepted | Owner decision |
| Build tools | [Xcode 26 or later with the iOS 26 SDK](https://developer.apple.com/news/upcoming-requirements/), since 28 April 2026 | The cloud Mac must offer it |
| Trader status (EU) | [A declaration for every developer](https://developer.apple.com/help/app-store-connect/manage-compliance-information/manage-european-union-digital-services-act-trader-requirements). Traders have an address or P.O. box, phone and email shown publicly | Owner decision. Apple says a hobbyist with no commercial intent may not be a trader |
| Age rating | Apple's own questionnaire, updated in 2026 | To answer. Play's answers are a starting point, not a copy |
| Privacy label | What the app collects, by type | Unity Analytics must be declared, as on Google Play |
| Privacy manifest | [Reasons for certain system calls](https://docs.unity3d.com/Manual/apple-privacy-manifest-policy.html) | Unity adds the engine's own. Analytics includes one from 5.1.1; the game uses 6.3.0. Check the finished build |

## Building without a Mac

| Way | Good | Less good |
| --- | --- | --- |
| **Unity Build Automation** (recommended) | [Unity documents iOS releases without a Mac](https://support.unity.com/hc/en-us/articles/32998687849108). Same vendor as the engine | The finished file still has to be uploaded to App Store Connect, and Apple's usual upload app needs a Mac. Check for an upload step first |
| Codemagic | [Builds, signs and sends to App Store Connect](https://docs.codemagic.io/yaml-quick-start/building-a-unity-app/) | Its guide asks for a Unity Plus or Pro licence |
| GitHub Actions with a Mac runner | Most control, close to the repository | Most setup. The Unity licence and signing keys would be secrets of a **public** repository |
| Rented or borrowed Mac | Easiest place to find out why something fails | Rent, or a favour |

Unity's free allowance is reported as 100 Mac minutes a month, then about 0.07 USD a minute. These figures come from search summaries of Unity's page and third-party guides, so check them in the Unity Dashboard before adding a payment card.

The signing certificate can be made on Windows with OpenSSL according to community guides. Apple doesn't officially support that route. The certificate and its password stay with the owner and never go into the repository.

## What the game needs

**Already fine:** the bundle ID `com.cdkgames.aquahaven` is set for iPhone, the target is iOS 15, and Exit is hidden on iOS as Apple expects. Vibration and the update check only run on Android.

**To do:**

1. Add Unity's iOS module, on the cloud Mac or this computer. It is not installed here.
2. Make a first build and fix what breaks.
3. On an iPhone: saves and their backup file, notch and home bar, both landscape directions, sound with the silent switch, language, speed and heat.
4. Vibration for iPhone. Without it the game is silent to the touch there.
5. App icon, launch screen and screenshots in Apple's sizes, for iPhone and iPad. The project currently targets both; iPhone only would save testing and screenshots.
6. iOS wording in the privacy policy. It now speaks of Google Play and the Android version.
7. The App Store text in English, Spanish and perhaps Italian.
8. If the leaderboard ([plan](LEADERBOARD_PLAN.md)) is in the game, Game Center for iPhone.

## Order of work

1. **Owner:** decide the seller name (person or company), then enrol. Waiting for a D-U-N-S number can take the longest.
2. **Owner:** have an iPhone available for testing.
3. **Claude:** check the cloud build's Xcode version, price and upload step, then prepare the project.
4. **Owner:** create the certificate and connect it to the build service. Claude can guide this but never handles the keys.
5. **Claude:** first build and fixes.
6. **Both:** TestFlight, Apple's testing app, first for the owner and then for testers.
7. **Owner:** store page, questionnaires and submission.

**Recommendation:** finish the Google Play closed test first. Its feedback improves both versions, and the yearly fee only starts to pay off once the game is ready. The seller name is worth deciding now.
