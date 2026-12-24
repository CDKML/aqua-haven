using System.Collections;
using System.Linq;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquaHaven.Tests
{
    // Cove music and sound effects (#20, #21): mobile import settings, wiring, and the pure sound rules.
    public sealed class AudioTests
    {
        const string Folder = "Assets/AquaHaven/Content/Audio";
        const string Cove = "Assets/AquaHaven/Content/Prefabs/Sunlit Cove.prefab";

        static bool IsLoop(string path) =>
            Path.GetFileNameWithoutExtension(path) is "Undertow" or "Shallows" || IsTankLoop(path);

        // The calm loops, one per tank (#198).
        static bool IsTankLoop(string path) =>
            Path.GetFileNameWithoutExtension(path) is "Afterglow" or "Canopy" or "Terrace";

        // Decompressed on load: no decoding while playing. Effects PCM and mono, loops Vorbis and stereo (#329).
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
                Assert.AreEqual(IsLoop(path) ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM, settings.compressionFormat, path);
                Assert.AreEqual(!IsLoop(path), importer.forceToMono, path);
                Assert.AreEqual(!IsTankLoop(path), settings.preloadAudioData, path);
            }
        }

        // Compression must not shorten a loop or leave a click where it starts again (#329): the step across the seam is no
        // larger than the steps the music makes anyway.
        [UnityTest] public IEnumerator CompressedLoopsKeepTheirLengthAndSeam([Values("Afterglow", "Canopy", "Terrace", "Undertow", "Shallows")] string name)
        {
            string path = Folder + "/" + name + ".wav";
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            // 44 bytes of header, 16-bit samples.
            Assert.AreEqual((new FileInfo(path).Length - 44) / 2 / clip.channels, clip.samples);
            clip.LoadAudioData();
            // Shallows loads in the background.
            double limit = EditorApplication.timeSinceStartup + 20;
            while (clip.loadState != AudioDataLoadState.Loaded && EditorApplication.timeSinceStartup < limit) yield return null;
            var data = new float[clip.samples * clip.channels];
            Assert.True(clip.GetData(data, 0));
            float largest = 0;
            for (int channel = 0; channel < clip.channels; channel++)
            {
                float seam = Mathf.Abs(data[channel] - data[data.Length - clip.channels + channel]), step = 0;
                for (int i = channel + clip.channels; i < data.Length; i += clip.channels) step = Mathf.Max(step, Mathf.Abs(data[i] - data[i - clip.channels]));
                Assert.LessOrEqual(seam, step, name + " clicks");
                largest = Mathf.Max(largest, step);
            }
            Assert.Greater(largest, 0, "there is sound");
        }

        // What one tank holds in memory, at source size: every clip the prefab references, but only one calm loop.
        [Test] public void AudioOfOneTankStaysSmall()
        {
            long bytes = 0, loop = 0;
            foreach (var dependency in AssetDatabase.GetDependencies(Cove, true))
                if (AssetImporter.GetAtPath(dependency) is AudioImporter)
                {
                    long size = new FileInfo(dependency).Length;
                    if (IsTankLoop(dependency)) loop = System.Math.Max(loop, size);
                    else bytes += size;
                }
            Assert.Greater(loop, 0);
            Assert.Less(bytes + loop, 8 * 1048576L, "a tank's audio should stay under 8 MB; move loops to Vorbis if it grows");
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
            Expect("forestMusic", "Canopy");
            Expect("kingdomMusic", "Terrace");
            // Every calm loop lines up with Undertow and is loaded in one go, ready for the shared start (#198).
            foreach (var clip in new[] { music.clip, undertow.clip, (AudioClip)data.FindProperty("forestMusic").objectReferenceValue,
                (AudioClip)data.FindProperty("kingdomMusic").objectReferenceValue })
            {
                var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
                Assert.False(importer.loadInBackground, clip.name);
                Assert.AreEqual(undertow.clip.samples, clip.samples, clip.name);
                Assert.AreEqual(undertow.clip.frequency, clip.frequency, clip.name);
                Assert.AreEqual(undertow.clip.channels, clip.channels, clip.name);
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
