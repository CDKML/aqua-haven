# Releasing to Google Play internal testing

Development APKs are signed with Unity's debug key, which belongs to one machine. Anyone installing them sees "unknown app" and Play Protect warnings, and an update can fail if that key ever changes. Release builds use a single **upload key** instead, and Google Play re-signs what testers download (Play App Signing).

## Development APK for your own phone

In Unity, use **AquaHaven → Build Android APK**, not File → Build. It writes `Builds/AquaHaven-v<version>.apk` with the version from `VERSION` and the Goldie icons reapplied, checks the 100 MB budget, and opens the folder. Unity's own Build button only uses whatever Player Settings hold at that moment, which once produced an APK with Unity's default icon (#57).

If the phone still shows an old icon after installing, uninstall the app first: many launchers keep the cached icon when an app is reinstalled over itself.

## One-time setup (owner)
1. **Create the upload key.** Run `powershell -File Tools/NewUploadKey.ps1` and choose a strong password when `keytool` asks. It writes `%USERPROFILE%\.aquahaven\aquahaven-upload.jks`, outside the repo. Back up the file and its password together, for example in a password manager. Never commit or share either.
2. **Open a Google Play Console developer account.** There is a one-time fee and identity checks. Only the owner can do this.
3. **Create the app.** Choose the name and default language, mark it as a game, and say whether it's free. The package name is `com.cdkgames.aquahaven`. It's permanent on Play, so never change it.
4. **Review the [Google Play checklist](GOOGLE_PLAY_DATA_SAFETY.md).** Internal-only testing is exempt from the Data Safety form. Complete it before moving to closed testing or wider distribution.
5. **Set up internal testing.** Under *Testing → Internal testing*, create an email list of testers (up to 100) and accept Play App Signing.

## Each release

Use the [Android playtest kit](ANDROID_PLAYTEST.md) for English and Spanish tester messages, first-encounter checks and an update-in-place results sheet.

Review the [release checks](GOOGLE_PLAY_DATA_SAFETY.md#release-checks) against the signed build and record any outstanding Play Console actions before rollout.

1. Branch as usual. Bump PATCH in `VERSION`: Play rejects a repeated version code.
2. In a fresh PowerShell session, with Unity closed:
   ```powershell
   $env:AQUAHAVEN_KEYSTORE = "$env:USERPROFILE\.aquahaven\aquahaven-upload.jks"
   $env:AQUAHAVEN_KEYSTORE_PASS = Read-Host 'Keystore password'
   powershell -File Tools/Validate.ps1 -Release
   ```
   Set `AQUAHAVEN_KEY_ALIAS` and `AQUAHAVEN_KEY_PASS` only if you didn't use the defaults: alias `upload`, and a key password equal to the keystore password.
3. Run `powershell -File Tools/CheckAndroidSymbols.ps1` from the repository root. Resolve any [symbol errors](#native-symbol-check) before upload.
4. Upload `AquaHaven/Builds/AquaHaven-v<version>.aab` to the internal testing track. Then, on the bundle's ⋮ menu, choose **Upload native debug symbols** and pick `AquaHaven-v<version>.symbols.zip`, so crash reports show function names (#123). Roll it out.
5. Testers open the opt-in link once, then install and update from the Play Store with no warnings.

`AquaHaven-v<version>-release.apk` is signed with the same upload key, for sharing directly. It still shows the unknown-app prompt, but successive versions update cleanly over each other.

## Native symbol check

The checker accepts Unity's `.so.sym` and `.so.dbg` names as well as `.sym.so`, `.dbg.so` and plain `.so`. Two entries for the same ABI and library are an error. Both archives stay read-only. Allow temporary space for the largest uncompressed library. The checker gives Windows LLVM a seekable file with a system-generated name and deletes it after each inspection.

The checker reads the AAB and matching `.symbols.zip` for `VERSION` in `AquaHaven/Builds`. It uses the project editor's Windows Android NDK. Pass `-ReadElf` with the full path to `llvm-readelf.exe` for a custom installation. To check a different pair, run

```powershell
powershell -File Tools/CheckAndroidSymbols.ps1 -Bundle .\build.aab -Symbols .\symbols.zip
```

For each ABI in the base module, Unity and IL2CPP symbols are required. Every supplied library must have a symbol table and the same ELF build ID as its bundle counterpart. A failure exits nonzero. Recover the ZIP from the exact build or rebuild both files together. Renaming a ZIP cannot fix a mismatch.

Review any "No symbols supplied" lines. These are other libraries whose frames may remain unresolved even when the check passes. This offline check does not verify signing or Play acceptance.
