using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;

namespace AquaHaven.Tests
{
    // The repository-root VERSION file and the committed Player Settings must agree, so Unity's
    // Player Settings always show the version of the branch that is checked out.
    public sealed class VersionTests
    {
        [Test] public void PlayerSettingsMatchVersionFile()
        {
            string path = Path.GetFullPath("../VERSION");
            Assert.True(File.Exists(path), "Missing " + path);
            string version = File.ReadAllText(path).Trim();
            var match = Regex.Match(version, @"^(\d+)\.(\d{1,2})\.(\d{1,2})$");
            Assert.True(match.Success, $"VERSION must be MAJOR.MINOR.PATCH, got '{version}'");
            int code = int.Parse(match.Groups[1].Value) * 10000 + int.Parse(match.Groups[2].Value) * 100 +
                int.Parse(match.Groups[3].Value);
            Assert.AreEqual(version, PlayerSettings.bundleVersion,
                "Player Settings > Version must match VERSION; update both in the same commit");
            Assert.AreEqual(code, PlayerSettings.Android.bundleVersionCode,
                "Android Bundle Version Code must be MAJOR*10000 + MINOR*100 + PATCH");
        }

        // The Google Play package name is permanent after the first upload (#33).
        [Test] public void PackageNameIsThePermanentPlayIdentifier()
        {
            const string package = "com.cdkgames.aquahaven";
            Assert.AreEqual(package, PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android));
            Assert.AreEqual(package, PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS));
            Assert.AreEqual(package, PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone));
        }
    }
}
