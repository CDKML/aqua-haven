using NUnit.Framework;
using UnityEditor;

namespace AquaHaven.Tests
{
    // Every picture ships compressed on Android (#329); the app icons stay exact.
    public sealed class ArtTests
    {
        const string Art = "Assets/AquaHaven/Content/Art";

        [Test] public void PicturesAreCompressedOnAndroid()
        {
            int checkedCount = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Art }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer) || path.StartsWith(Art + "/Icon/")) continue;
                var android = importer.GetPlatformTextureSettings("Android");
                Assert.True(android.overridden, path);
                Assert.True(android.format == TextureImporterFormat.ASTC_4x4 || android.format == TextureImporterFormat.ASTC_5x5, path);
                checkedCount++;
            }
            Assert.Greater(checkedCount, 80);
        }
    }
}
