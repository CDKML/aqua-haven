using UnityEditor;
using UnityEngine;

namespace AquaHaven.Editor
{
    // Android's texture format for everything in Content/Art (#329): ASTC takes a quarter of the memory of plain RGBA, or
    // less, and every phone the game supports in practice reads it directly. Sprites use the finest blocks, so outlines
    // stay crisp; the large opaque paintings, which are soft, use slightly larger ones. App icons stay exact.
    public sealed class ArtImportRules : AssetPostprocessor
    {
        public const string Folder = "Assets/AquaHaven/Content/Art/";
        const int PaintingWidth = 1200;

        public override uint GetVersion() => 1;

        public static bool Compresses(string path) => path.StartsWith(Folder) && !path.StartsWith(Folder + "Icon/");

        void OnPreprocessTexture()
        {
            if (!Compresses(assetPath)) return;
            var importer = (TextureImporter)assetImporter;
            importer.GetSourceTextureWidthAndHeight(out int width, out _);
            var android = importer.GetPlatformTextureSettings("Android");
            android.overridden = true;
            android.maxTextureSize = importer.maxTextureSize;
            android.format = width >= PaintingWidth ? TextureImporterFormat.ASTC_5x5 : TextureImporterFormat.ASTC_4x4;
            android.compressionQuality = 100;
            importer.SetPlatformTextureSettings(android);
        }
    }
}
