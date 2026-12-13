# Releasing to Google Play internal testing

Development APKs are signed with Unity's debug key, which belongs to one machine. Anyone installing them sees "unknown app" and Play Protect warnings, and an update can fail if that key ever changes. Release builds use a single **upload key** instead, and Google Play re-signs what testers download (Play App Signing).

## One-time setup (owner)
1. **Create the upload key.** Run `powershell -File Tools/NewUploadKey.ps1` and choose a strong password when `keytool` asks. It writes `%USERPROFILE%\.aquahaven\aquahaven-upload.jks`, outside the repo. Back up the file and its password together, for example in a password manager. Never commit or share either.
2. **Open a Google Play Console developer account.** There is a one-time fee and identity checks. Only the owner can do this.
3. **Create the app.** Choose the name and default language, mark it as a game, and say whether it's free. **Decide the package name before the first upload:** it's permanent on Play. The project currently uses `com.aquahaven.prototype`.
4. **Fill in the minimum store details** that internal testing asks for: privacy policy, content rating, target audience and data safety.
5. **Set up internal testing.** Under *Testing → Internal testing*, create an email list of testers (up to 100) and accept Play App Signing.

## Each release
1. Branch as usual. Bump PATCH in `VERSION`: Play rejects a repeated version code.
2. In a fresh PowerShell session, with Unity closed:
   ```powershell
   $env:AQUAHAVEN_KEYSTORE = "$env:USERPROFILE\.aquahaven\aquahaven-upload.jks"
   $env:AQUAHAVEN_KEYSTORE_PASS = Read-Host 'Keystore password'
   powershell -File Tools/Validate.ps1 -Release
   ```
   Set `AQUAHAVEN_KEY_ALIAS` and `AQUAHAVEN_KEY_PASS` only if you didn't use the defaults: alias `upload`, and a key password equal to the keystore password.
3. Upload `AquaHaven/Builds/AquaHaven-v<version>.aab` to the internal testing track and roll it out.
4. Testers open the opt-in link once, then install and update from the Play Store with no warnings.

`AquaHaven-v<version>-release.apk` is signed with the same upload key, for sharing directly. It still shows the unknown-app prompt, but successive versions update cleanly over each other.
