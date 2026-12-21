using System.Linq;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Cove music and sound effects (#20, #21): mobile import settings, wiring, and the pure sound rules.
    public sealed class AudioTests
    {
        const string Folder = "Assets/AquaHaven/Content/Audio";
        const string Cove = "Assets/AquaHaven/Content/Prefabs/Sunlit Cove.prefab";

        static bool IsLoop(string path) =>
            Path.GetFileNameWithoutExtension(path) is "Afterglow" or "Undertow" or "Shallows";

        // PCM decompressed on load: no decoding while playing, clean chimes, exact loop seam.
        // Effects mono, loops stereo.
        [Test] public void EveryClipUsesTheMobileImportRules()
        {
            var guids = AssetDatabase.FindAssets("t:AudioClip", new[] { Folder });
            Assert.IsNotEmpty(guids);
            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                var settings = importer.defaultSampleSettings;
                Assert.AreEqual(AudioClipLoadType.DecompressOnLoad, settings.loadType, path);
                Assert.AreEqual(AudioCompressionFormat.PCM, settings.compressionFormat, path);
                Assert.AreEqual(!IsLoop(path), importer.forceToMono, path);
            }
        }

        // Every clip the Cove references, summed at its source size: a small share of the 100 MB budget.
        [Test] public void CoveAudioStaysSmall()
        {
            long bytes = 0;
            foreach (var dependency in AssetDatabase.GetDependencies(Cove, true))
                if (AssetImporter.GetAtPath(dependency) is AudioImporter)
                    bytes += new FileInfo(dependency).Length;
            Assert.Greater(bytes, 0);
            Assert.Less(bytes, 8 * 1048576L, "Cove audio should stay under 8 MB; move loops to Vorbis if it grows");
        }

        [Test] public void CoveUsesTheNewCuesAndAfterglowMusic()
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(Cove);
            var audio = root.GetComponentInChildren<CoveAudio>(true);
            Assert.NotNull(audio);
            var data = new SerializedObject(audio);
            void Expect(string field, string clip)
            {
                var value = data.FindProperty(field).objectReferenceValue;
                Assert.True(value, field);
                Assert.AreEqual(clip, value.name, field);
            }
            Expect("pellet", "PelletPloop");
            Expect("nibble", "GoldieNibble");
            Expect("pearl", "PearlCollect");
            Expect("growth", "GoldieGrowth");
            Expect("aura", "LumiLink");
            Expect("shell", "ShellSnap");
            Expect("chomperEntrance", "ChomperEntrance");
            Expect("chomperTap", "ChomperTap");
            Expect("chomperLunge", "ChomperLunge");
            Expect("encounterClear", "EncounterClear");
            Expect("blooInflate", "BlooInflate");
            Expect("blooRepel", "BlooRepel");
            var music = (AudioSource)data.FindProperty("music").objectReferenceValue;
            var effects = (AudioSource)data.FindProperty("effects").objectReferenceValue;
            var warning = (AudioSource)data.FindProperty("chomperWarning").objectReferenceValue;
            Assert.NotNull(warning);
            Assert.AreEqual("ChomperWarning", warning.clip.name);
            Assert.AreEqual(3, warning.clip.length, .001f);
            Assert.AreSame(effects.outputAudioMixerGroup, warning.outputAudioMixerGroup);
            Assert.False(warning.loop);
            Assert.False(warning.playOnAwake);
            Assert.AreEqual("Afterglow", music.clip.name);
            Assert.True(music.loop);
            Assert.Less(music.volume, effects.volume, "music sits under the effects");
            var undertow = (AudioSource)data.FindProperty("undertow").objectReferenceValue;
            Assert.NotNull(undertow);
            Assert.AreEqual("Undertow", undertow.clip.name);
            Assert.AreSame(music.outputAudioMixerGroup, undertow.outputAudioMixerGroup);
            Assert.True(undertow.loop);
            Assert.False(undertow.playOnAwake);
            Assert.Zero(undertow.volume);
            Assert.AreEqual(music.pitch, undertow.pitch);
            Assert.AreEqual(2, music.clip.channels);
            Assert.AreEqual(music.clip.channels, undertow.clip.channels);
            Assert.AreEqual(music.clip.samples, undertow.clip.samples);
            Assert.AreEqual(music.clip.frequency, undertow.clip.frequency);
            foreach (var source in new[] { music, undertow })
            {
                var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(source.clip));
                Assert.False(importer.loadInBackground, source.name);
                Assert.True(importer.defaultSampleSettings.preloadAudioData, source.name);
            }
            var voices = data.FindProperty("voices");
            Assert.AreEqual(3, voices.arraySize);
            for (int i = 0; i < voices.arraySize; i++)
            {
                var voice = (AudioSource)voices.GetArrayElementAtIndex(i).objectReferenceValue;
                Assert.NotNull(voice);
                Assert.AreEqual("SFX", voice.outputAudioMixerGroup.name);
                Assert.False(voice.playOnAwake);
            }
        }

        [Test] public void QuickPickupsChainUpToTheCap()
        {
            int chain = 0;
            for (int i = 0; i < 10; i++) chain = SoundRules.Chain(chain, .2f, .7f, 5);
            Assert.AreEqual(5, chain);
            Assert.Zero(SoundRules.Chain(chain, .8f, .7f, 5), "a pause resets the chain");
            Assert.AreEqual(1, SoundRules.Chain(0, .7f, .7f, 5));
        }

        [Test] public void ChainClimbsAPentatonicScaleInTune()
        {
            Assert.AreEqual(new[] { 0, 2, 4, 7, 9, 12, 14 }, new[] { 0, 1, 2, 3, 4, 5, 6 }.Select(SoundRules.Steps).ToArray());
            Assert.AreEqual(2, SoundRules.Pitch(5, .5f, 0), 1e-5f, "the cap is an octave above the first note");
            Assert.AreEqual(Mathf.Pow(2, 7 / 12f), SoundRules.Pitch(3, 0, .025f), 1e-5f, "chained notes are never detuned (#152)");
            Assert.AreEqual(1, SoundRules.Pitch(0, .5f, .025f), 1e-5f);
            // At the top, the octave and the fifth below it take turns, never one repeated note (#152).
            Assert.AreEqual(2, SoundRules.Pitch(5, .5f, 0, 0), 1e-5f);
            Assert.AreEqual(Mathf.Pow(2, 7 / 12f), SoundRules.Pitch(5, .5f, 0, 1), 1e-5f);
            Assert.AreEqual(2, SoundRules.Pitch(5, .5f, 0, 2), 1e-5f);
            Assert.AreEqual(.975f, SoundRules.Pitch(0, 0, .025f), 1e-5f);
            Assert.AreEqual(1.025f, SoundRules.Pitch(0, 1, .025f), 1e-5f);
        }

        [Test] public void MusicDucksThenRecovers()
        {
            Assert.AreEqual(1, SoundRules.Duck(-1, .6f, 1.2f, .55f));
            Assert.AreEqual(.55f, SoundRules.Duck(0, .6f, 1.2f, .55f));
            Assert.AreEqual(.55f, SoundRules.Duck(.6f, .6f, 1.2f, .55f));
            float mid = SoundRules.Duck(1.2f, .6f, 1.2f, .55f);
            Assert.Greater(mid, .55f);
            Assert.Less(mid, 1);
            Assert.AreEqual(1, SoundRules.Duck(1.8f, .6f, 1.2f, .55f), 1e-5f);
            Assert.AreEqual(1, SoundRules.Duck(.7f, .6f, 0, .55f));
        }

        // Player volume (#9): slider level to decibels, muted at the bottom, Effects carries the UI taps.
        [Test] public void VolumeLevelsMapToDecibels()
        {
            Assert.AreEqual(0, VolumeRules.Decibels(1), 1e-4f);
            Assert.AreEqual(-6.02f, VolumeRules.Decibels(.5f), .01f);
            Assert.AreEqual(-20, VolumeRules.Decibels(.1f), .01f);
            Assert.AreEqual(VolumeRules.Muted, VolumeRules.Decibels(0));
            Assert.AreEqual(VolumeRules.Muted, VolumeRules.Decibels(.005f));
            Assert.AreEqual(0, VolumeRules.Decibels(2), 1e-4f);
            CollectionAssert.AreEqual(new[] { "SfxVolume", "UiVolume" }, VolumeRules.Parameters(SoundChannel.Effects));
            Assert.AreEqual("AquaHaven.Volume.Music", VolumeRules.Key(SoundChannel.Music));
        }

        [Test] public void MixerExposesEveryChannelVolume()
        {
            var mixer = AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>("Assets/AquaHaven.mixer");
            Assert.NotNull(mixer);
            for (int i = 0; i < 3; i++)
                foreach (string parameter in VolumeRules.Parameters((SoundChannel)i))
                    Assert.True(mixer.GetFloat(parameter, out _), parameter + " is exposed");
        }
    }
}
