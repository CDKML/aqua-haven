using System.IO;
using UnityEditor.Android;

namespace AquaHaven.Editor
{
    // Google's Play Games library (#300), added in the same way as the update library. Until PlayBoards has its ids it only
    // helps PlayBoards.java compile: nothing of it goes into the app.
    public sealed class PlayGamesLibrary : IPostGenerateGradleAndroidProject
    {
        const string Library = "com.google.android.gms:play-services-games-v2:22.1.0";
        const string Tools = "xmlns:tools=\"http://schemas.android.com/tools\"";
        public int callbackOrder => 1;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string file = Path.Combine(path, "build.gradle");
            string gradle = File.ReadAllText(file);
            if (!gradle.Contains(Library))
                File.WriteAllText(file, gradle.TrimEnd() + "\n\ndependencies {\n    " +
                    (PlayBoards.SetUp ? "implementation" : "compileOnly") + " '" + Library + "'\n}\n");
            string values = Path.Combine(path, "src/main/res/values");
            string id = Path.Combine(values, "play_games.xml");
            if (!PlayBoards.SetUp)
            {
                if (File.Exists(id)) File.Delete(id);
                return;
            }
            Directory.CreateDirectory(values);
            // Google wants the number as text, which only a resource can say.
            File.WriteAllText(id, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<resources>\n    <string name=\"game_services_project_id\" " +
                "translatable=\"false\">" + PlayBoards.ProjectId + "</string>\n</resources>\n");
            string manifest = Path.Combine(path, "src/main/AndroidManifest.xml");
            File.WriteAllText(manifest, WithProject(File.ReadAllText(manifest)));
        }

        static string WithProject(string manifest)
        {
            if (manifest.Contains("com.google.android.gms.games.APP_ID")) return manifest;
            if (!manifest.Contains(Tools)) manifest = manifest.Replace("<manifest ", "<manifest " + Tools + " ");
            return manifest.Replace("</application>",
                "  <meta-data android:name=\"com.google.android.gms.games.APP_ID\" android:value=\"@string/game_services_project_id\" />\n" +
                // The library would start itself with the app. Only PlayBoards.java may start it, once the player joins.
                "  <provider android:name=\"com.google.android.gms.games.provider.PlayGamesInitProvider\" android:authorities=\"${applicationId}.playgamesinitprovider\" tools:node=\"remove\" />\n" +
                "  </application>");
        }
    }
}
