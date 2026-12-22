using UnityEditor;
using UnityEngine;

namespace AquaHaven.Editor
{
    // Import settings for every clip in Content/Audio, applied automatically so a re-import can't drift.
    // Everything is PCM, decompressed on load: playback costs no decoding CPU, soft tonal chimes stay clean
    // (ADPCM adds hiss) and the music loop seam is exact. Effects are mono, loops stereo. Each tank's
    // calm loop loads only when its tank opens (#198), so more tanks cost storage but no extra memory. If the
    // download grows too large, move loops to Vorbis and recheck the seam on Android.
    public sealed class AudioImportRules : AssetPostprocessor
    {
        public const string Folder = "Assets/AquaHaven/Content/Audio/";
        static readonly string[] Loops = { "Afterglow", "Canopy", "Terrace", "Undertow", "Shallows" };
        // One of these plays per tank; CoveAudio loads it.
        static readonly string[] TankLoops = { "Afterglow", "Canopy", "Terrace" };

        public static bool IsLoop(string path) =>
            System.Array.IndexOf(Loops, System.IO.Path.GetFileNameWithoutExtension(path)) >= 0;

        public static bool IsTankLoop(string path) =>
            System.Array.IndexOf(TankLoops, System.IO.Path.GetFileNameWithoutExtension(path)) >= 0;

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Folder)) return;
            Apply((AudioImporter)assetImporter, assetPath);
        }

        public static void Apply(AudioImporter importer, string path)
        {
            bool loop = IsLoop(path);
            importer.forceToMono = !loop;
            // Both music layers must be ready for the same scheduled start.
            importer.loadInBackground = loop && System.IO.Path.GetFileNameWithoutExtension(path) == "Shallows";
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.PCM;
            settings.preloadAudioData = !IsTankLoop(path);
            settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
            importer.defaultSampleSettings = settings;
        }

        // Re-imports every clip in the folder with the rules above.
        [MenuItem("AquaHaven/Reimport Cove Audio")]
        public static void ReimportAll()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { Folder.TrimEnd('/') }))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(guid), ImportAssetOptions.ForceUpdate);
        }
    }
}
