using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AquaHaven.Editor
{
    public static class AndroidBuild
    {
        // Repository-root VERSION file (MAJOR.MINOR.PATCH) is the single source of truth.
        const string VersionFile = "../VERSION";

        static readonly string[] Scenes = { "Assets/AquaHaven/Scenes/SunlitCove.unity" };

        // Upload key, read from the environment so no path or password is ever stored in the project.
        // Create the key once with Tools/NewUploadKey.ps1.
        const string KeystoreVar = "AQUAHAVEN_KEYSTORE", StorePassVar = "AQUAHAVEN_KEYSTORE_PASS",
            AliasVar = "AQUAHAVEN_KEY_ALIAS", KeyPassVar = "AQUAHAVEN_KEY_PASS", DefaultAlias = "upload";

        // Debug-signed development APK for installing over USB: Builds/AquaHaven-v<version>.apk.
        public static void Development() => BuildDevelopment();

        static string BuildDevelopment()
        {
            string version = Prepare(out int code);
            string path = $"Builds/AquaHaven-v{version}.apk";
            Build(path, false, BuildOptions.Development);
            Debug.Log($"Built development APK {version} (code {code})");
            return path;
        }

        // Use this instead of Unity's Build button (#57): it sets the version, reapplies the icons
        // and names the APK by version, then shows it in Explorer.
        [MenuItem("AquaHaven/Build Android APK")]
        static void DevelopmentFromMenu()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                if (!EditorUtility.DisplayDialog("Build Android APK", "Switch the project to Android first? This can take a few minutes.",
                    "Switch to Android", "Cancel")) return;
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                {
                    EditorUtility.DisplayDialog("Build Android APK", "Could not switch to Android. Is Android Build Support installed?", "OK");
                    return;
                }
            }
            try
            {
                EditorUtility.RevealInFinder(Path.GetFullPath(BuildDevelopment()));
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorUtility.DisplayDialog("Build Android APK failed", e.Message, "OK");
            }
        }

        // Upload-key-signed release builds: an App Bundle for Google Play and an APK for sharing directly.
        public static void Release()
        {
            string version = Prepare(out int code);
            string keystore = Environment.GetEnvironmentVariable(KeystoreVar);
            string storePass = Environment.GetEnvironmentVariable(StorePassVar);
            if (string.IsNullOrEmpty(keystore) || string.IsNullOrEmpty(storePass))
                throw new InvalidOperationException($"Set {KeystoreVar} and {StorePassVar}; see Tools/NewUploadKey.ps1");
            if (!File.Exists(keystore)) throw new InvalidOperationException("Keystore not found: " + keystore);
            string alias = Environment.GetEnvironmentVariable(AliasVar);
            string keyPass = Environment.GetEnvironmentVariable(KeyPassVar);
            var symbolLevel = UnityEditor.Android.UserBuildSettings.DebugSymbols.level;
            var symbolFormat = UnityEditor.Android.UserBuildSettings.DebugSymbols.format;
            try
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = Path.GetFullPath(keystore);
                PlayerSettings.Android.keystorePass = storePass;
                PlayerSettings.Android.keyaliasName = string.IsNullOrEmpty(alias) ? DefaultAlias : alias;
                PlayerSettings.Android.keyaliasPass = string.IsNullOrEmpty(keyPass) ? storePass : keyPass;
                BuildBundle($"Builds/AquaHaven-v{version}.aab", BuildOptions.None);
                UnityEditor.Android.UserBuildSettings.DebugSymbols.level = Unity.Android.Types.DebugSymbolLevel.None;
                Build($"Builds/AquaHaven-v{version}-release.apk", false, BuildOptions.None);
            }
            finally
            {
                UnityEditor.Android.UserBuildSettings.DebugSymbols.level = symbolLevel;
                UnityEditor.Android.UserBuildSettings.DebugSymbols.format = symbolFormat;
                // Leave Player Settings as they were: no keystore path or password survives the build.
                PlayerSettings.Android.useCustomKeystore = false;
                PlayerSettings.Android.keystoreName = PlayerSettings.Android.keystorePass = "";
                PlayerSettings.Android.keyaliasName = PlayerSettings.Android.keyaliasPass = "";
                EditorUserBuildSettings.buildAppBundle = false;
                AssetDatabase.SaveAssets();
            }
            Debug.Log($"Built release bundle and APK {version} (code {code})");
        }

        // Google Play has asked for API 36 since 31 August 2026. Fixed here, or Unity takes the newest SDK installed.
        const int TargetApi = 36;

        static string Prepare(out int code)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Run the Editor with -buildTarget Android.");
            string version = ReadVersion(VersionFile, out code);
            PlayerSettings.bundleVersion = version;
            PlayerSettings.Android.bundleVersionCode = code;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)TargetApi;
            // Smaller native code; the game is far from needing the faster kind (#329).
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSize);
            ApplyIcons();
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Builds");
            return version;
        }

        // An App Bundle plus its native symbol table, <name>.symbols.zip, for readable crash reports in Play Console (#123).
        public static string BuildBundle(string path, BuildOptions options)
        {
            UnityEditor.Android.UserBuildSettings.DebugSymbols.level = Unity.Android.Types.DebugSymbolLevel.SymbolTable;
            UnityEditor.Android.UserBuildSettings.DebugSymbols.format = Unity.Android.Types.DebugSymbolFormat.Zip;
            string symbols = SymbolsPath(path);
            string folder = Path.GetDirectoryName(path);
            // Unity writes <name>-<version>-v<code>-IL2CPP.symbols.zip; rename it to sit beside the bundle.
            string pattern = Path.GetFileNameWithoutExtension(path) + "-*.symbols.zip";
            foreach (var old in Directory.GetFiles(folder, pattern)) File.Delete(old);
            File.Delete(symbols);
            Build(path, true, options);
            var written = Directory.GetFiles(folder, pattern);
            if (written.Length != 1) throw new InvalidOperationException($"Expected one {pattern} in {folder}, found {written.Length}");
            File.Move(written[0], symbols);
            Debug.Log($"Wrote {symbols} ({new FileInfo(symbols).Length / 1048576f:0.0} MB)");
            return symbols;
        }

        public static string SymbolsPath(string bundle) => Path.ChangeExtension(bundle, null) + ".symbols.zip";

        static void Build(string path, bool bundle, BuildOptions options)
        {
            EditorUserBuildSettings.buildAppBundle = bundle;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes, locationPathName = path, target = BuildTarget.Android, options = options
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Android build {path} failed: {report.summary.result}");
            long bytes = new FileInfo(path).Length;
            if (!WithinBudget(bytes))
                throw new InvalidOperationException(
                    $"{path} is {bytes / 1048576f:0.0} MB, over the {SizeBudgetMB} MB download budget");
            Debug.Log($"Built {path} ({bytes / 1048576f:0.0} MB of {SizeBudgetMB} MB)");
        }

        // Download budget: small enough to install over mobile data without a Wi-Fi prompt.
        public const int SizeBudgetMB = 70;
        public static bool WithinBudget(long bytes) => bytes <= SizeBudgetMB * 1048576L;

        // Icons drawn by ArtSource/DrawIcon.ps1. They are saved in ProjectSettings (#39), so Unity's own
        // Build button and Player Settings show them too, and reapplied at build time in case they drift.
        const string IconFolder = "Assets/AquaHaven/Content/Art/Icon/";

        // Reapply after redrawing the icon, then commit ProjectSettings.asset.
        [MenuItem("AquaHaven/Apply App Icons")]
        public static void SaveIcons()
        {
            ApplyIcons();
            AssetDatabase.SaveAssets();
            Debug.Log("App icons saved to Player Settings");
        }

        public static void ApplyIcons()
        {
            Texture2D full = Icon("AppIcon"), back = Icon("AppIconBackground"), front = Icon("AppIconForeground");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { full }, IconKind.Any);
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
                bool adaptive = kind.ToString().Contains("Adaptive");
                foreach (var icon in icons)
                {
                    // Adaptive layers: 0 = background, 1 = foreground. Round and legacy use the full icon.
                    if (adaptive) icon.SetTextures(back, front);
                    else icon.SetTexture(full);
                }
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
            }
        }

        static Texture2D Icon(string name)
        {
            string path = IconFolder + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!importer) throw new InvalidOperationException("Missing icon " + path + "; run ArtSource/DrawIcon.ps1");
            if (importer.textureType != TextureImporterType.Default || importer.mipmapEnabled ||
                importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.textureType = TextureImporterType.Default;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // Version code grows with every release: MAJOR*10000 + MINOR*100 + PATCH.
        static string ReadVersion(string path, out int code)
        {
            if (!File.Exists(path)) throw new InvalidOperationException("Missing " + Path.GetFullPath(path));
            string version = File.ReadAllText(path).Trim();
            var match = Regex.Match(version, @"^(\d+)\.(\d{1,2})\.(\d{1,2})$");
            if (!match.Success) throw new InvalidOperationException($"VERSION must be MAJOR.MINOR.PATCH, got '{version}'");
            code = int.Parse(match.Groups[1].Value) * 10000 + int.Parse(match.Groups[2].Value) * 100 +
                int.Parse(match.Groups[3].Value);
            return version;
        }
    }
}
