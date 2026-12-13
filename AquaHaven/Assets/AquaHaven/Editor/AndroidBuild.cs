using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AquaHaven.Editor
{
    public static class AndroidBuild
    {
        // Repository-root VERSION file (MAJOR.MINOR.PATCH) is the single source of truth.
        const string VersionFile = "../VERSION";

        public static void Development()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Run the Editor with -buildTarget Android.");
            string version = ReadVersion(VersionFile, out int code);
            PlayerSettings.bundleVersion = version;
            PlayerSettings.Android.bundleVersionCode = code;
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false;
            string apk = $"Builds/AquaHaven-v{version}.apk";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/AquaHaven/Scenes/SunlitCove.unity" },
                locationPathName = apk,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Android build failed: " + report.summary.result);
            Debug.Log($"Built {apk} (version {version}, code {code})");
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
