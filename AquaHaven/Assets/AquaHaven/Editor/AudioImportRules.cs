using UnityEditor;
using UnityEngine;

namespace AquaHaven.Editor
{
    // Import settings for every clip in Content/Audio, applied automatically so a re-import can't drift.
    // Everything is decompressed on load, so playback costs no decoding CPU. Effects are PCM and mono: soft tonal chimes
    // stay clean (ADPCM adds hiss). Loops are stereo and stored as Vorbis (#329), a tenth of the size; AudioTests checks
    // that their length and seam are unharmed. Each tank's
    // calm loop loads only when its tank opens (#198), so more tanks cost storage but no extra memory.
    public sealed class AudioImportRules : AssetPostprocessor
    {
        public const string Folder = "Assets/AquaHaven/Content/Audio/";
        static readonly string[] Loops = { "Afterglow", "Canopy", "Terrace", "Shallows" };
        // One of these plays per tank; CoveAudio loads it.
        static readonly string[] TankLoops = { "Afterglow", "Canopy", "Terrace" };

        public static bool IsLoop(string path) =>
            System.Array.IndexOf(Loops, System.IO.Path.GetFileNameWithoutExtension(path)) >= 0;

        // The attack themes (#330) are music too: stereo, compressed, and loaded in the background by the tanks that need them.
        public static bool IsTheme(string path) => System.IO.Path.GetFileNameWithoutExtension(path).StartsWith("Rock");

        public static bool IsTankLoop(string path) =>
            System.Array.IndexOf(TankLoops, System.IO.Path.GetFileNameWithoutExtension(path)) >= 0;

        // Raise when a rule changes, so every clip is imported again.
        public override uint GetVersion() => 3;

        // High enough that the soft pads keep their air.
        const float LoopQuality = .7f;

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Folder)) return;
            Apply((AudioImporter)assetImporter, assetPath);
        }

        public static void Apply(AudioImporter importer, string path)
        {
            bool loop = IsLoop(path) || IsTheme(path);
            importer.forceToMono = !loop;
            // A tank's calm loop must be ready when it opens.
            importer.loadInBackground = IsTheme(path) || loop && System.IO.Path.GetFileNameWithoutExtension(path) == "Shallows";
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = loop ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
            settings.quality = loop ? LoopQuality : 1;
            settings.preloadAudioData = !IsTankLoop(path) && !IsTheme(path);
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
