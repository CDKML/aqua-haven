using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace AquaHaven.Editor
{
    public static class CoveAudioSetup
    {
        [MenuItem("AquaHaven/Install Cove Audio %#&g")]
        static void Install()
        {
            var scene = SceneManager.GetActiveScene();
            if (Application.isPlaying || scene.isDirty || scene.path != "Assets/AquaHaven/Scenes/SunlitCove.unity")
                throw new InvalidOperationException("Open a saved SunlitCove scene outside Play Mode.");
            var game = UnityEngine.Object.FindFirstObjectByType<CoveGame>();
            if (!game || game.gameObject.scene != scene) throw new InvalidOperationException("Missing CoveGame");
            if (game.GetComponentInChildren<CoveAudio>()) return;
            AddTo(game);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Save failed");
            Debug.Log("Cove audio installed and saved");
        }

        public static void AddTo(CoveGame game)
        {
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/AquaHaven.mixer");
            var root = new GameObject("Cove audio");
            root.transform.SetParent(game.transform, false);
            var controller = root.AddComponent<CoveAudio>();
            var data = new SerializedObject(controller);

            AudioSource Channel(string name, string field, float gain, bool loop)
            {
                var node = new GameObject(name);
                node.transform.SetParent(root.transform, false);
                var source = node.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = loop;
                source.spatialBlend = 0;
                source.volume = gain;
                source.outputAudioMixerGroup = Array.Find(mixer.FindMatchingGroups(name), g => g.name == name);
                if (!source.outputAudioMixerGroup) throw new InvalidOperationException(name);
                data.FindProperty(field).objectReferenceValue = source;
                return source;
            }

            AudioClip Clip(string name)
            {
                var path = "Assets/AquaHaven/Content/Audio/" + name;
                var audio = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (!audio) throw new InvalidOperationException(path);
                return audio;
            }

            Channel("Ambient","ambient",.32f,true).clip = Clip("Shallows.wav");
            Channel("Music","music",.35f,true);
            Channel("UI","ui",.5f,false);
            Channel("SFX","effects",.76f,false);
            void Link(string field, string name) => data.FindProperty(field).objectReferenceValue = Clip(name);
            Link("pellet","Pellet.wav");
            Link("nibble","Nibble.wav");
            Link("pearl","Pearl.wav");
            Link("growth","Growth.wav");
            Link("aura","Lumi.wav");
            Link("shell","glass_002.ogg");
            Link("click","click_002.ogg");
            Link("confirm","confirmation_001.ogg");
            Link("back","back_001.ogg");
            data.ApplyModifiedPropertiesWithoutUndo();
            var target = new SerializedObject(game);
            target.FindProperty("sound").objectReferenceValue = controller;
            target.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
