using System.IO;
using UnityEditor.Android;

namespace AquaHaven.Editor
{
    // Adds Google's in-app updates library (#291) to the Android project Unity writes, so no Gradle template of Unity's has
    // to be copied and kept up to date. Gradle downloads it from Google's Maven repository, which Unity already lists.
    public sealed class PlayUpdateLibrary : IPostGenerateGradleAndroidProject
    {
        const string Library = "com.google.android.play:app-update:2.1.0";
        public int callbackOrder => 0;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string file = Path.Combine(path, "build.gradle");
            File.WriteAllText(file, WithLibrary(File.ReadAllText(file)));
        }

        static string WithLibrary(string gradle) => gradle.Contains(Library) ? gradle
            : gradle.TrimEnd() + "\n\ndependencies {\n    implementation '" + Library + "'\n}\n";
    }
}
