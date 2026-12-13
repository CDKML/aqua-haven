using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace AquaHaven.Editor
{
    public static class AndroidBuild
    {
        public static void Development()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Run the Editor with -buildTarget Android.");
            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/AquaHaven/Scenes/SunlitCove.unity" },
                locationPathName = "Builds/AquaHaven.apk",
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Android build failed: " + report.summary.result);
        }
    }
}
