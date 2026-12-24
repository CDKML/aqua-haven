using System.IO;
using UnityEditor.Android;

namespace AquaHaven.Editor
{
    // The fish beside the notification (#366). Android wants a plain white shape; as a vector it is sharp on every phone.
    // The name is the one PhoneNotices asks for.
    public sealed class NoticeIcon : IPostGenerateGradleAndroidProject
    {
        const string Tail = "M9,12.6 C7,10.4 4.6,8.6 1.4,8.9 C2.4,10.2 2.6,11.2 2.4,12.6 C2.7,14 2.4,15.2 1.6,16.6 C4.8,16.8 7.2,14.8 9,12.6 Z",
            Fin = "M10,8.6 C9.9,6.6 9.2,5.2 7.4,4.2 C11.4,3.2 15,4.4 16.8,6.4 C14.2,6.3 12,7 10,8.6 Z",
            // The eye is a hole.
            Body = "M7.9,12.6 C10,8.8 13.6,7.2 16.8,7.5 C20,7.8 22,10 22.6,12.6 C21.8,15.6 19.4,17.8 16.4,17.9 C13,18 9.8,16 7.9,12.6 Z " +
                "M19.8,11.4 A1.5,1.5 0 1,0 16.8,11.4 A1.5,1.5 0 1,0 19.8,11.4 Z";

        public int callbackOrder => 0;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string folder = Path.Combine(path, "src/main/res/drawable");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "notice_fish.xml"),
                "<vector xmlns:android=\"http://schemas.android.com/apk/res/android\" android:width=\"24dp\" android:height=\"24dp\"" +
                " android:viewportWidth=\"24\" android:viewportHeight=\"24\">\n" + Shape(Tail) + Shape(Fin) + Shape(Body) + "</vector>\n");
        }

        static string Shape(string path) =>
            $"    <path android:fillColor=\"#FFFFFFFF\" android:fillType=\"evenOdd\" android:pathData=\"{path}\" />\n";
    }
}
