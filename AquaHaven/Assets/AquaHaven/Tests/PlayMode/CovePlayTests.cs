using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace AquaHaven.Tests
{
    public sealed class CovePlayTests
    {
        CoveGame game;
        TankView view;
        TankState State => game.Simulation.State;

        InputSettings.BackgroundBehavior previousFocus;
        InputSettings.EditorInputBehaviorInPlayMode previousRouting;

        [TearDown] public void Restore()
        {
            InputSystem.settings.backgroundBehavior = previousFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = previousRouting;
            CoveGame.IsolateSaves = false;
            CoveGame.Launched = false;
            CoveGame.Mode = GameMode.Cove;
            CoveGame.Telemetry = null;
            CoveGame.Updates = null;
            CoveGame.Notices = null;
            CoveGame.Boards = null;
            CoveGame.ForgetPractice();
            CoveGame.ForgetUpdateAsked();
            CoveGame.Guided = true;
            Words.Language = Language.English;
        }

        [UnitySetUp] public IEnumerator Load()
        {
            CoveGame.IsolateSaves = true;
            CoveGame.Launched = true;
            previousFocus = InputSystem.settings.backgroundBehavior;
            previousRouting = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            if (Application.isBatchMode) InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            Assert.NotNull(game);
            Assert.AreEqual(100,State.balance);
        }

        // #173: a keyboard that only appears with the first Back press, pressed and released before the next frame.
        [UnityTest] public IEnumerator TheFirstQuickBackPressPauses()
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
                yield return null;
                Assert.True(game.Simulation.Paused, "the first press pauses");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
                yield return null;
                Assert.False(game.Simulation.Paused, "the next one resumes");
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }

        [UnityTest] public IEnumerator AudioRoutesAndCues()
        {
            var audio = game.GetComponentInChildren<CoveAudio>();
            Assert.NotNull(audio);
            // Four mixer groups, three for attack music, the warning source and three pooled coin voices.
            var channels = audio.GetComponentsInChildren<AudioSource>();
            Assert.AreEqual(11, channels.Length);
            foreach (var channel in channels)
            {
                Assert.NotNull(channel.outputAudioMixerGroup);
                string group = channel.name.StartsWith("SFX voice") || channel.name == "Chomper warning" ? "SFX" :
                    channel.name.StartsWith("Attack") ? "Music" : channel.name;
                Assert.AreEqual(group, channel.outputAudioMixerGroup.name);
                Assert.AreEqual("AquaHaven",channel.outputAudioMixerGroup.audioMixer.name);
                Assert.False(channel.playOnAwake);
            }
            var water = audio.transform.Find("Ambient").GetComponent<AudioSource>();
            Assert.True(water.loop);
            Assert.Greater(water.clip.length, 10);
            // Afterglow loops on the Music channel, under the effects (#21).
            var music = audio.transform.Find("Music").GetComponent<AudioSource>();
            var effects = audio.transform.Find("SFX").GetComponent<AudioSource>();
            Assert.AreEqual("Afterglow", music.clip.name);
            Assert.True(music.loop);
            Assert.Less(music.volume, effects.volume);
            game.Drop(view.ToScreen(State.fish[0].pos));
            yield return null;
            game.Pause(true);
            Assert.False(water.isPlaying);
            Assert.False(music.isPlaying);
            game.Pause(false);
            audio.Purchase(true);
            yield return null;
            Assert.AreEqual(95,State.balance);
        }

        // #198: each tank plays its own loop, with the attack themes of its enemies (#330), and leaves the others out of memory.
        [UnityTest] public IEnumerator EveryTankPlaysItsOwnMusic()
        {
            var tracks = new[] { (GameMode.Forest, "Canopy"), (GameMode.Kingdom, "Terrace"), (GameMode.Adventure, "Afterglow"), (GameMode.Cove, "Afterglow") };
            foreach (var (mode, track) in tracks)
            {
                CoveGame.Mode = mode;
                yield return SceneManager.LoadSceneAsync("SunlitCove");
                yield return null;
                game = Object.FindFirstObjectByType<CoveGame>();
                var music = game.Sound.transform.Find("Music").GetComponent<AudioSource>();
                Assert.AreEqual(track, music.clip.name, mode.ToString());
                Assert.AreEqual(AudioDataLoadState.Loaded, music.clip.loadState, track);
                yield return new WaitForSecondsRealtime(.35f);
                Assert.True(music.isPlaying, track);
                int enemy = mode == GameMode.Forest ? 1 : mode == GameMode.Kingdom ? 2 : 0;
                string theme = "Rock" + new[] { "Chomper", "Eelshade", "Reefcrab" }[enemy];
                foreach (var clip in Resources.FindObjectsOfTypeAll<AudioClip>())
                    if (clip.name.StartsWith("Rock") && !clip.name.StartsWith("RockChomper") && !clip.name.StartsWith(theme))
                        Assert.AreNotEqual(AudioDataLoadState.Loaded, clip.loadState, $"{clip.name} is loaded in {mode}");
                if (enemy > 0)
                {
                    if (enemy == 1) State.eel.phase = (int)EelPhase.Approaching;
                    else State.crab.phase = (int)CrabPhase.Approaching;
                    game.Sound.enabled = true;
                    for (float t = 0; t < 3 && game.Sound.AttackTheme < 0; t += Time.unscaledDeltaTime) yield return null;
                    Assert.AreEqual(enemy, game.Sound.AttackTheme);
                    Assert.AreEqual(theme + "Loop", game.Sound.transform.Find("Attack loop").GetComponent<AudioSource>().clip.name);
                }
                foreach (var clip in Resources.FindObjectsOfTypeAll<AudioClip>())
                    if (clip != music.clip && clip.name is "Afterglow" or "Canopy" or "Terrace" && clip.name != track)
                        Assert.AreNotEqual(AudioDataLoadState.Loaded, clip.loadState, $"{clip.name} is loaded in {mode}");
            }
        }

        // #330: Chomper's warning leads into his theme, the aquarium's own music waits silent underneath, and returns after him.
        [UnityTest] public IEnumerator ChomperBringsHisOwnMusic()
        {
            var audio = game.Sound;
            AudioSource Part(string name) => audio.transform.Find(name).GetComponent<AudioSource>();
            AudioSource music = Part("Music"), start = Part("Attack start"), loop = Part("Attack loop"), end = Part("Attack end");
            var sim = game.Simulation;
            yield return new WaitForSecondsRealtime(.5f);
            float calm = music.volume;
            Assert.AreEqual(-1, audio.AttackTheme);
            Assert.False(start.isPlaying || loop.isPlaying || end.isPlaying);
            State.linkSeen = State.koro = true;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Warning, sim.Chomper.Phase);
            yield return new WaitForSecondsRealtime(.6f);
            Assert.AreEqual(0, audio.AttackTheme);
            Assert.AreEqual("RockChomperWarning", start.clip.name);
            Assert.True(start.isPlaying);
            Assert.Greater(start.volume, 0);
            Assert.False(audio.AttackLooping, "the loop waits for his entrance");

            game.Pause(true);
            int held = start.timeSamples;
            yield return new WaitForSecondsRealtime(.3f);
            Assert.False(music.isPlaying || start.isPlaying || loop.isPlaying);
            game.Pause(false);
            yield return new WaitForSecondsRealtime(.3f);
            Assert.True(start.isPlaying && music.isPlaying);
            Assert.Greater(start.timeSamples, 48000 / 4, "it goes on from where it stopped");
            Assert.False(audio.AttackLooping);

            for (float t = 0; t < 4 && !audio.AttackLooping; t += Time.unscaledDeltaTime) yield return null;
            Assert.True(audio.AttackLooping);
            Assert.That(sim.Chomper.Phase == ChomperPhase.Active || sim.Chomper.timer > 2.5f, "together with his entrance");
            yield return new WaitForSecondsRealtime(.7f);
            Assert.AreEqual("RockChomperLoop", loop.clip.name);
            Assert.That(loop.timeSamples, Is.InRange(48000 / 3, 48000 * 2));
            Assert.False(start.isPlaying);
            Assert.True(music.isPlaying, "the aquarium's music keeps its place");
            Assert.That(music.volume, Is.Zero.Within(.001f));
            Assert.Greater(loop.volume, 0);
            game.Pause(true);
            held = loop.timeSamples;
            yield return new WaitForSecondsRealtime(.2f);
            Assert.AreEqual(held, loop.timeSamples);
            game.Pause(false);

            sim.Chomper.timer = 999;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Retreating, sim.Chomper.Phase);
            yield return new WaitForSecondsRealtime(.4f);
            Assert.AreEqual(-1, audio.AttackTheme);
            Assert.False(loop.isPlaying);
            Assert.True(end.isPlaying, "his theme ends once");
            Assert.AreEqual("RockChomperRetreat", end.clip.name);
            yield return new WaitForSecondsRealtime(3.2f);
            Assert.That(music.volume, Is.EqualTo(calm).Within(.001f), "calm again");

            // He is gone before the loop: it never plays.
            sim.Chomper.nextIn = 0;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Warning, sim.Chomper.Phase);
            yield return new WaitForSecondsRealtime(.3f);
            Assert.AreEqual(0, audio.AttackTheme);
            sim.Chomper.timer = 999;
            sim.Tick();
            sim.Chomper.timer = 999;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Retreating, sim.Chomper.Phase);
            yield return new WaitForSecondsRealtime(.3f);
            Assert.False(start.isPlaying || loop.isPlaying);
        }

        [UnityTest] public IEnumerator ChomperCuesFollowWarningAndCommittedActions()
        {
            var audio = game.Sound;
            var warning = audio.transform.Find("Chomper warning").GetComponent<AudioSource>();
            var effects = audio.transform.Find("SFX").GetComponent<AudioSource>();
            var music = audio.transform.Find("Music").GetComponent<AudioSource>();
            var sim = game.Simulation;
            float calm = music.volume;
            Assert.False(warning.isPlaying);
            State.linkSeen = State.koro = true;
            sim.Tick();
            yield return null;
            Assert.AreEqual(ChomperPhase.Warning, sim.Chomper.Phase);
            Assert.True(warning.isPlaying);
            Assert.Less(music.volume, calm, "warning ducks the music");
            yield return new WaitForSecondsRealtime(.3f);

            game.Pause(true);
            Assert.False(warning.isPlaying);
            float elapsed = sim.Chomper.timer;
            yield return new WaitForSecondsRealtime(.12f);
            Assert.AreEqual(elapsed, sim.Chomper.timer);
            game.Pause(false);
            yield return null;
            Assert.True(warning.isPlaying);
            Assert.Greater(warning.time, elapsed - .1f, "resume seeks into the warning");

            // Advance the telegraph independently of the audio clock to exercise cancellation.
            sim.Chomper.timer = 999;
            sim.Tick();
            yield return null;
            Assert.AreEqual(ChomperPhase.Active, sim.Chomper.Phase);
            Assert.False(warning.isPlaying, "entrance stops a warning that is still audible");
            Assert.True(effects.isPlaying, "entrance");

            effects.Stop();
            sim.Chomper.lungeCooldown = 999;
            Assert.True(sim.HitChomper(sim.Chomper.pos));
            yield return null;
            Assert.True(effects.isPlaying, "a damaging tap plays the impact");
            effects.Stop();
            Assert.True(sim.HitChomper(sim.Chomper.pos));
            yield return null;
            Assert.False(effects.isPlaying, "a tap absorbed by the simulation cooldown is silent");

            var fish = State.fish[0];
            sim.Chomper.pos = fish.pos + Vector2.right * .2f;
            sim.Chomper.retarget = sim.Chomper.lungeCooldown = 0;
            sim.Tick();
            yield return null;
            Assert.Greater(fish.scared, 0);
            Assert.True(effects.isPlaying, "a committed lunge");
            effects.Stop();

            sim.Chomper.timer = 999;
            sim.Tick();
            yield return null;
            Assert.AreEqual(ChomperPhase.Retreating, sim.Chomper.Phase);
            Assert.True(effects.isPlaying, "retreat");
            Assert.That(music.volume, Is.LessThan(calm * .68f), "retreat also ducks music");
        }

        [UnityTest] public IEnumerator MouseLoopAndHudPriority()
        {
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                var fish = State.fish[0];
                var start = fish.pos;
                yield return null;
                yield return new WaitForSeconds(.12f);
                Assert.AreNotEqual(start,fish.pos);
                yield return Click(mouse,view.ToScreen(fish.pos));
                Assert.AreEqual(95,State.balance);
                yield return new WaitForSeconds(.2f);
                Assert.IsTrue(State.coins[0].active);
                yield return Click(mouse,view.ToScreen(State.coins[0].pos));
                Assert.AreEqual(110,State.balance);
                yield return Click(mouse,ScreenPoint("Buy Goldie"));
                Assert.AreEqual(35,State.balance);
                Assert.AreEqual(2,State.fish.Count);
                yield return Click(mouse,ScreenPoint("Pause"));
                float age = fish.age;
                yield return new WaitForSeconds(.1f);
                Assert.IsTrue(game.Simulation.Paused);
                Assert.AreEqual(age,fish.age);
                yield return Click(mouse,ScreenPoint("Resume"));
                Assert.IsFalse(game.Simulation.Paused);
                yield return Click(mouse,ScreenPoint("Feed cost"));
                Assert.AreEqual(30,State.balance);
                yield return Click(mouse,ScreenPoint("Pause"));
                yield return Click(mouse,ScreenPoint("Settings"));
                yield return Click(mouse,ScreenPoint("Restart"));
                Assert.AreEqual(30,State.balance);
                yield return Click(mouse,ScreenPoint("Restart"));
                yield return null;
                game = Object.FindFirstObjectByType<CoveGame>();
                Assert.AreEqual(100,State.balance);
                Assert.AreEqual(1,State.fish.Count);
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // #9: the Sound panel drives the mixer, and saved levels are read back on load.
        [UnityTest] public IEnumerator SoundSettingsDriveTheMixer()
        {
            var audio = game.Sound;
            var mixer = audio.GetComponentInChildren<AudioSource>().outputAudioMixerGroup.audioMixer;
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Click(mouse,ScreenPoint("Pause"));
                yield return Click(mouse,ScreenPoint("Settings"));
                yield return Click(mouse,ScreenPoint("Sound"));
                Assert.NotNull(GameObject.Find("Sound settings"));
                Assert.IsNull(GameObject.Find("Pause menu"), "the panel replaces the pause menu");
                yield return Capture("SoundSettings",1600,900);
                var music = GameObject.Find("Music volume").GetComponent<Slider>();
                var effects = GameObject.Find("Effects volume").GetComponent<Slider>();
                Assert.AreEqual(1, music.value);
                // A press well above or below the thin bar still moves the slider, and the finger can go on sliding.
                foreach (var slider in new[] { music, effects, GameObject.Find("Ambience volume").GetComponent<Slider>() })
                {
                    yield return Click(mouse, OnSlider(slider, .25f, 42));
                    Assert.AreEqual(.25f, slider.value, .03f, slider.name);
                    var from = OnSlider(slider, .5f, -42);
                    InputSystem.QueueStateEvent(mouse, new MouseState { position = from, buttons = 1 });
                    InputSystem.Update();
                    yield return null;
                    yield return null;
                    Assert.AreEqual(.5f, slider.value, .03f, "pressed below the bar");
                    var to = OnSlider(slider, .75f, -42);
                    InputSystem.QueueStateEvent(mouse, new MouseState { position = to, delta = to - from, buttons = 1 });
                    InputSystem.Update();
                    yield return null;
                    yield return null;
                    Assert.AreEqual(.75f, slider.value, .03f, "slides from there");
                    // Just past the end is full volume, not a miss.
                    yield return Click(mouse, OnSlider(slider, 1, 0) + Vector2.right * 40 * Screen.height / 900f);
                    Assert.AreEqual(1, slider.value, 1e-4f);
                }
                music.value = 0;
                effects.value = .5f;
                Assert.True(mixer.GetFloat("MusicVolume", out float musicDb));
                Assert.AreEqual(VolumeRules.Muted, musicDb, .01f);
                mixer.GetFloat("SfxVolume", out float sfxDb);
                mixer.GetFloat("UiVolume", out float uiDb);
                Assert.AreEqual(-6.02f, sfxDb, .05f);
                Assert.AreEqual(-6.02f, uiDb, .05f, "UI taps follow Effects");
                Assert.AreEqual(0, audio.Volume(SoundChannel.Music));
                // #200: each slider plays its own channel alone, and the tank goes quiet again.
                var water = audio.transform.Find("Ambient").GetComponent<AudioSource>();
                var tune = audio.transform.Find("Music").GetComponent<AudioSource>();
                Assert.AreEqual(SoundChannel.Effects, audio.Previewing);
                Assert.Greater(audio.PreviewNotes, 0);
                Assert.False(water.isPlaying || tune.isPlaying);
                GameObject.Find("Ambience volume").GetComponent<Slider>().value = .8f;
                Assert.AreEqual(SoundChannel.Ambience, audio.Previewing);
                Assert.True(water.isPlaying && !tune.isPlaying);
                music.value = .7f;
                Assert.True(tune.isPlaying && !water.isPlaying);
                for (float t = 0; t < 3 && audio.Previewing != null; t += Time.unscaledDeltaTime) yield return null;
                Assert.IsNull(audio.Previewing);
                Assert.False(water.isPlaying || tune.isPlaying, "quiet again behind the menu");
                GameObject.Find("Ambience volume").GetComponent<Slider>().value = 1;
                Assert.NotNull(GameObject.Find("Ambience hint"));
                yield return Click(mouse,ScreenPoint("Done"));
                Assert.IsNull(GameObject.Find("Sound settings"));
                Assert.NotNull(GameObject.Find("Pause menu"));
                Assert.True(game.Simulation.Paused, "Done returns to the pause menu, still paused");
                Assert.IsNull(audio.Previewing, "closing the panel ends the sample");
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
                audio.SetVolume(SoundChannel.Music, 1);
                audio.SetVolume(SoundChannel.Effects, 1);
            }
            // Saved levels load back; the player's own setting is restored afterwards.
            string key = VolumeRules.Key(SoundChannel.Ambience);
            bool had = PlayerPrefs.HasKey(key);
            float previous = PlayerPrefs.GetFloat(key, 1);
            try
            {
                PlayerPrefs.SetFloat(key, .25f);
                audio.LoadVolumes(true);
                Assert.AreEqual(.25f, audio.Volume(SoundChannel.Ambience), 1e-4f);
            }
            finally
            {
                if (had) PlayerPrefs.SetFloat(key, previous);
                else PlayerPrefs.DeleteKey(key);
                audio.LoadVolumes(false);
            }
        }

        // A screen point at `value` along the slider, `above` canvas units from the middle of its bar.
        static Vector2 OnSlider(Slider slider, float value, float above)
        {
            var travel = (RectTransform)slider.handleRect.parent;
            var at = new Vector3(Mathf.Lerp(travel.rect.xMin, travel.rect.xMax, value), travel.rect.center.y + above);
            return RectTransformUtility.WorldToScreenPoint(slider.GetComponentInParent<Canvas>().rootCanvas.worldCamera,
                travel.TransformPoint(at));
        }

        [UnityTest] public IEnumerator PauseMenuExplainsMotionAndOffersExit()
        {
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Click(mouse,ScreenPoint("Pause"));
                var quit = GameObject.Find("Quit");
                Assert.NotNull(quit, "pause menu has an exit button");
                Assert.AreEqual("Save & exit", quit.GetComponentInChildren<Text>().text);
                // #277: Resume first, three equal cards, then the exit, which looks like nothing else.
                float Y(string name) => GameObject.Find(name).transform.position.y;
                float W(string name) => ((RectTransform)GameObject.Find(name).transform).sizeDelta.x;
                Color Face(string name) => GameObject.Find(name).transform.Find("Face").GetComponent<Image>().color;
                Assert.Greater(Y("Resume"), Y("Main menu"));
                Assert.AreEqual(Y("Main menu"), Y("Settings"), .01f);
                Assert.AreEqual(Y("Main menu"), Y("How to play"), .01f);
                Assert.AreEqual(W("Main menu"), W("How to play"));
                Assert.Greater(Y("Main menu"), Y("Quit"));
                Assert.Greater(Face("Quit").r, Face("Quit").g + .15f);
                Assert.Less(Face("Quit").r, Face("Settings").r);
                Assert.IsNull(GameObject.Find("Restart"), "erasing is not next to everyday buttons");
                Assert.IsNull(GameObject.Find("Motion"), "settings live on their own panel");
                yield return Capture("PauseMenu",1600,900);
                yield return Capture("PauseMenuPhone",848,477);
                yield return Click(mouse,ScreenPoint("Settings"));
                Assert.True(Object.FindFirstObjectByType<CoveHud>().SettingsShowing);
                Assert.IsNull(GameObject.Find("Resume"), "one panel at a time");
                Assert.NotNull(GameObject.Find("Sound"));
                Assert.Greater(Face("Restart").r, Face("Restart").g + .15f, "Restart reads as a destructive action");
                var privacy = GameObject.Find("Privacy Policy").GetComponent<Button>();
                Assert.True(privacy.IsInteractable());
                Assert.AreEqual("Privacy Policy", privacy.GetComponentInChildren<Text>().text);
                Assert.AreEqual(Y("Back"), Y("Privacy Policy"), .01f);
                Assert.Less(ScreenPoint("Privacy Policy").x, ScreenPoint("Back").x);
                yield return Capture("PauseSettingsPhone",848,477);
                var note = GameObject.Find("Motion note").GetComponent<Text>();
                var label = GameObject.Find("Motion").GetComponentInChildren<Text>();
                Assert.AreEqual("Animations: Normal", label.text);
                StringAssert.StartsWith("If the movement", note.text);
                yield return Click(mouse,ScreenPoint("Motion"));
                Assert.True(State.reducedMotion);
                Assert.AreEqual("Animations: Calm", label.text);
                StringAssert.StartsWith("Less movement", note.text);
                yield return Click(mouse,ScreenPoint("Back"));
                Assert.False(Object.FindFirstObjectByType<CoveHud>().SettingsShowing);
                yield return Click(mouse,ScreenPoint("Resume"));
                Assert.IsFalse(game.Simulation.Paused);
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        sealed class FakeTelemetry : ITelemetry
        {
            public readonly System.Collections.Generic.List<string> names = new System.Collections.Generic.List<string>();
            public ShareChoice Choice { get; set; }
            public AgeAnswer Age { get; set; }
            public void AnswerAge(bool sixteenOrOver)
            {
                Age = sixteenOrOver ? AgeAnswer.SixteenOrOver : AgeAnswer.Under16;
                if (!sixteenOrOver) Choice = ShareChoice.No;
            }
            public void Choose(bool share) => Choice = share ? ShareChoice.Yes : ShareChoice.No;
            public void Record(string name, params (string key, object value)[] values) => names.Add(name);
            public void Flush() { }
        }

        IEnumerator LoadStart(FakeTelemetry telemetry)
        {
            CoveGame.Telemetry = telemetry;
            CoveGame.Launched = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
        }

        sealed class FakeUpdates : IUpdates
        {
            public int checks, begun;
            public bool Available { get; set; }
            public void Check() => checks++;
            public void Begin() => begun++;
        }

        // #291: a newer version is offered once a day, on the start screen only and never over another question.
        [UnityTest] public IEnumerator ANewVersionIsOfferedOnceADay()
        {
            var updates = new FakeUpdates();
            CoveGame.Updates = updates;
            yield return LoadStart(new FakeTelemetry());
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var settle = new WaitForSecondsRealtime(.7f);
            Assert.AreEqual(1, updates.checks);
            Assert.True(hud.AgeShowing);
            updates.Available = true;
            yield return settle;
            Assert.False(hud.UpdateShowing, "waits for the other question");
            game.AnswerAge(false);
            yield return settle;
            Assert.True(hud.UpdateShowing);
            yield return Capture("UpdatePhone",1067,480);
            GameObject.Find("Later").GetComponent<Button>().onClick.Invoke();
            Assert.False(hud.UpdateShowing);
            Assert.AreEqual(0, updates.begun);
            yield return settle;
            Assert.False(hud.UpdateShowing, "left alone for the day");

            CoveGame.ForgetUpdateAsked();
            yield return settle;
            Assert.True(hud.UpdateShowing);
            GameObject.Find("Update now").GetComponent<Button>().onClick.Invoke();
            Assert.False(hud.UpdateShowing);
            Assert.AreEqual(1, updates.begun);

            CoveGame.ForgetUpdateAsked();
            game.Choose(GameMode.Cove);
            yield return null;
            yield return settle;
            Assert.False(Object.FindFirstObjectByType<CoveHud>().UpdateShowing, "never during play");
        }

        // #304: the tutorial can be played again in an aquarium of its own, and leads back to where the player was.
        [UnityTest] public IEnumerator TheTutorialCanBePlayedAgain()
        {
            CoveGame.Mode = GameMode.Forest;
            CoveGame.Launched = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            State.reducedMotion = true;
            Object.FindFirstObjectByType<CoveHud>().ShowHelp(true);
            yield return Capture("HelpTutorialPhone",1067,480);
            GameObject.Find("Play the tutorial").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var sim = game.Simulation;
            Assert.True(CoveGame.Practicing);
            Assert.AreEqual(GameMode.Adventure, sim.Mode);
            Assert.True(State.reducedMotion, "calm animations stay calm");
            Assert.False(hud.AtStart || hud.StoryShowing, "straight into the first step");
            Assert.AreEqual(GuideStep.Feed, sim.Guide);
            for (int i = 0; i < 20000 && sim.Guide != GuideStep.Goals; i++)
            {
                if (sim.Guide == GuideStep.Buy && sim.CanBuy) game.Buy();
                else if ((sim.Guide == GuideStep.Feed || sim.Guide == GuideStep.Grow) && sim.FoodInWater == 0) game.QuickFeed();
                else sim.Sweep(new Vector2(-8, -3), new Vector2(8, 3), 9);
                sim.Tick();
            }
            hud.ShowMissionList(true);
            hud.ShowMissionList(false);
            for (int i = 0; i < 300 && !hud.MissionShowing; i++) yield return null;
            Assert.True(hud.MissionShowing, "Lumi's introduction");
            game.ContinueMission();
            yield return new WaitForSecondsRealtime(3.2f);
            Assert.True(sim.LumiUnlocked);
            Assert.GreaterOrEqual(State.balance, sim.State.lumi ? 0 : 1);
            Assert.AreEqual("Lumi is here! Tap to bring her in", hud.LessonText);
            yield return Capture("PracticeLumiPhone",1067,480);
            game.BuyHelper(true);
            Assert.True(State.lumi, "with the coins for her");
            yield return null;
            Assert.True(hud.LessonShowing, "how her light works");
            State.linkSeen = true;
            for (float t = 0; t < 5 && !hud.PractisedShowing; t += Time.unscaledDeltaTime) yield return null;
            Assert.True(hud.PractisedShowing && sim.Paused);
            Assert.False(hud.MissionShowing);
            yield return Capture("PracticeDonePhone",1067,480);
            GameObject.Find("To the aquariums").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            Assert.False(CoveGame.Practicing);
            Assert.True(Object.FindFirstObjectByType<CoveHud>().AtStart);
            Assert.AreEqual(GameMode.Forest, CoveGame.Mode, "the aquarium the player came from");

            // Skipping it leads back as well.
            game.Practice();
            yield return null;
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            Assert.True(CoveGame.Practicing);
            game.SkipGuide();
            yield return null;
            yield return null;
            Assert.False(CoveGame.Practicing);
            Assert.True(Object.FindFirstObjectByType<CoveHud>().AtStart);
        }

        sealed class FakeBoards : IScoreboard
        {
            public int joins, sent;
            public bool online = true, slow;
            public string name = "";
            long score;
            public bool Available => true;
            public System.Threading.Tasks.Task<string> Join()
            {
                joins++;
                return slow ? new System.Threading.Tasks.TaskCompletionSource<string>().Task : online ? System.Threading.Tasks.Task.FromResult("me") :
                    System.Threading.Tasks.Task.FromException<string>(new System.Exception("offline"));
            }
            public System.Threading.Tasks.Task Rename(string wanted) { name = wanted; return System.Threading.Tasks.Task.CompletedTask; }
            public System.Threading.Tasks.Task Send(long points) { sent++; score = points; return System.Threading.Tasks.Task.CompletedTask; }
            public System.Threading.Tasks.Task<System.Collections.Generic.List<ScoreRow>> Top(int count)
            {
                var rows = new System.Collections.Generic.List<ScoreRow>();
                for (int i = 0; i < 24; i++) rows.Add(i == 4 ? new ScoreRow(5, "me", name + "#40404", score) :
                    new ScoreRow(i + 1, "p" + i, (i % 5 == 3 ? "Player" : new[] { "Reef_Fan", "Marina", "WWWWWWWWWWWWWWWW", "Luca", "Pez_Volador" }[i % 5]) + "#" + (10101 + i), 60000 / (i + 1)));
                return System.Threading.Tasks.Task.FromResult(rows);
            }
            public System.Threading.Tasks.Task<ScoreRow?> Mine() => System.Threading.Tasks.Task.FromResult<ScoreRow?>(sent == 0 ? (ScoreRow?)null : new ScoreRow(5, "me", name + "#40404", score));
        }

        // #324: the leaderboard is offered to players of 16 or over, runs nothing before they join, shows its table inside
        // the game, and can be left again.
        // The upper 45% of the screen is what a landscape keyboard leaves free.
        IEnumerator AboveKeyboard(string button, string capture)
        {
            foreach (string name in new[] { "Username field", button })
            {
                var corners = new Vector3[4];
                var box = (RectTransform)GameObject.Find(name).transform;
                box.GetWorldCorners(corners);
                var canvas = (RectTransform)box.GetComponentInParent<Canvas>().rootCanvas.transform;
                float bottom = canvas.InverseTransformPoint(corners[0]).y, top = canvas.InverseTransformPoint(corners[1]).y;
                Assert.Greater(bottom, canvas.rect.yMin + canvas.rect.height * .55f, name);
                Assert.Less(top, canvas.rect.yMax, name);
            }
            yield return Capture(capture,1067,480);
        }

        [UnityTest] public IEnumerator TheLeaderboardIsJoinedAndLeft()
        {
            var boards = new FakeBoards();
            CoveGame.Boards = boards;
            yield return LoadStart(new FakeTelemetry());
            var settle = new WaitForSecondsRealtime(.7f);
            game.AnswerAge(false);
            yield return settle;
            Assert.Null(GameObject.Find("Leaderboard"), "not under 16");

            CoveGame.Mode = GameMode.Adventure;
            yield return LoadStart(new FakeTelemetry { Age = AgeAnswer.SixteenOrOver, Choice = ShareChoice.No });
            var hud = Object.FindFirstObjectByType<CoveHud>();
            game.Best.Record(GameMode.Adventure, 600);
            yield return settle;
            yield return Capture("StartLeaderboardPhone",1067,480);
            yield return Capture("StartLeaderboardNarrow",640,480);
            Press("Leaderboard");
            Assert.True(hud.LeaderboardShowing);
            Assert.False(hud.StartIsQuiet);
            yield return Capture("LeaderboardJoinPhone",1067,480);
            Press("No thanks");
            yield return settle;
            Assert.False(hud.LeaderboardShowing);
            Assert.Zero(boards.joins + boards.sent, "nothing runs without a yes");

            Press("Leaderboard");
            var field = GameObject.Find("Username field").GetComponent<InputField>();
            // #351: with a keyboard on screen the window moves up, and comes back after.
            CoveHud.ScreenKeyboard = true;
            field.ActivateInputField();
            yield return settle;
            yield return AboveKeyboard("Join", "LeaderboardTypingPhone");
            hud.BackFromLeaderboard();
            yield return settle;
            Assert.True(hud.LeaderboardShowing, "Back closes the keyboard first");
            Assert.False(field.isFocused);
            Assert.AreEqual(0, ((RectTransform)field.transform.parent).anchoredPosition.y, .1f);
            field.text = "ab";
            Press("Join");
            Assert.Zero(boards.joins, "too short");
            boards.online = false;
            field.text = "Coral King";
            Press("Join");
            yield return settle;
            Assert.False(game.Leaderboard.Joined);
            yield return Capture("LeaderboardProblemPhone",1067,480);
            boards.online = true;
            Press("Join");
            yield return settle;
            Assert.True(game.Leaderboard.Joined);
            Assert.AreEqual(1, boards.sent);
            Assert.AreEqual(24, hud.RowsShown);
            Assert.AreEqual("1 | Reef Fan | 60,000", hud.RowText(0));
            Assert.AreEqual("4 | Player 10104 | 15,000", hud.RowText(3));
            Assert.AreEqual("5 | Coral King  ·  You | 1,500", hud.OwnRowText);
            yield return Capture("LeaderboardPhone",1067,480);
            yield return Capture("LeaderboardNarrow",640,480);
            hud.PressReport(0);
            yield return Capture("LeaderboardReportPhone",1067,480);
            Press("Hide");
            yield return settle;
            Assert.AreEqual("1 | Player 10101 | 60,000", hud.RowText(0));
            Press("Username");
            yield return Capture("LeaderboardNamePhone",1067,480);
            field = GameObject.Find("Username field").GetComponent<InputField>();
            field.ActivateInputField();
            yield return settle;
            yield return AboveKeyboard("Save", "LeaderboardRenamingPhone");
            CoveHud.ScreenKeyboard = null;
            field.text = "Nemo";
            Press("Save");
            yield return settle;
            Assert.AreEqual("Nemo", boards.name);
            Object.FindFirstObjectByType<ScrollRect>().verticalNormalizedPosition = 0;
            yield return settle;
            yield return Capture("LeaderboardScrolledPhone",1067,480);
            Press("Back");
            Assert.False(hud.LeaderboardShowing);

            hud.ShowWin(true);
            yield return Capture("WinLeaderboardPhone",1067,480);
            Press("Win leaderboard");
            Press("Leave");
            Assert.True(game.Leaderboard.Joined, "asks first");
            Press("Leave");
            Assert.False(hud.LeaderboardShowing || game.Leaderboard.Joined);
            Assert.AreEqual("Player", boards.name, "the name is gone");
            int before = boards.sent;
            game.Points.Finished(GameMode.Adventure, 4);
            game.Leaderboard.ScoreMayHaveGrown();
            yield return settle;
            Assert.AreEqual(before, boards.sent, "nothing is sent after leaving");
        }

        static void Press(string button) => GameObject.Find(button).GetComponent<Button>().onClick.Invoke();

        // #216: asked once before the first tank, off until a yes, and changed from Settings, where turning it on asks again.
        [UnityTest] public IEnumerator PlayDataIsAskedOnceAndChangedInSettings()
        {
            var telemetry = new FakeTelemetry();
            yield return LoadStart(telemetry);
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                Assert.True(hud.AgeShowing, "the age question comes first");
                Assert.False(hud.ShareShowing);
                var under = (RectTransform)GameObject.Find("Under 16").transform;
                var over = (RectTransform)GameObject.Find("16 or over").transform;
                Assert.AreEqual(under.sizeDelta, over.sizeDelta, "neither age is favoured");
                Assert.AreEqual(under.position.y, over.position.y, .01f);
                var words = GameObject.Find("Explanation").GetComponent<Text>();
                Assert.LessOrEqual(words.preferredHeight, words.rectTransform.rect.height, "the age text fits");
                yield return Capture("AgeQuestionPhone", 1200, 540);
                yield return Click(mouse, ScreenPoint("16 or over"));
                Assert.False(hud.AgeShowing);
                Assert.AreEqual(ShareChoice.Unasked, telemetry.Choice, "an age is not a yes");
                Assert.True(hud.ShareShowing, "the question waits on the start screen");
                var no = (RectTransform)GameObject.Find("No thanks").transform;
                var yes = (RectTransform)GameObject.Find("Share play data").transform;
                Assert.AreEqual(no.sizeDelta, yes.sizeDelta, "neither answer is favoured");
                Assert.AreEqual(no.position.y, yes.position.y, .01f);
                var body = GameObject.Find("Explanation").GetComponent<Text>();
                Assert.LessOrEqual(body.preferredHeight, body.rectTransform.rect.height, "the explanation fits");
                yield return Capture("ShareQuestionPhone", 1200, 540);
                yield return Click(mouse, ScreenPoint("No thanks"));
                Assert.False(hud.ShareShowing);
                Assert.AreEqual(ShareChoice.No, telemetry.Choice);

                yield return LoadStart(telemetry);
                hud = Object.FindFirstObjectByType<CoveHud>();
                Assert.False(hud.ShareShowing || hud.AgeShowing, "asked only once");
                game.Choose(GameMode.Cove);
                yield return null;
                yield return null;
                Assert.IsEmpty(telemetry.names, "nothing is recorded after a no");

                yield return Click(mouse, ScreenPoint("Pause"));
                yield return Click(mouse, ScreenPoint("Settings"));
                var row = GameObject.Find("Share play data").GetComponentInChildren<Text>();
                Assert.AreEqual("Share play data: Off", row.text);
                yield return Capture("ShareSettingsPhone", 1200, 540);
                yield return Click(mouse, ScreenPoint("Share play data"));
                Assert.True(hud.ShareShowing, "turning it on shows what is sent first");
                Assert.AreEqual(ShareChoice.No, telemetry.Choice);
                var panel = GameObject.Find("Share question").transform;
                yield return Click(mouse, RectTransformUtility.WorldToScreenPoint(Camera.main,
                    panel.Find("Plate/Share play data").position));
                Assert.AreEqual(ShareChoice.Yes, telemetry.Choice);
                Assert.AreEqual("Share play data: On", row.text);
                yield return Click(mouse, ScreenPoint("Back"));
                yield return Click(mouse, ScreenPoint("Resume"));
                yield return null;
                CollectionAssert.AreEqual(new[] { "tankStarted" }, telemetry.names);

                yield return Click(mouse, ScreenPoint("Pause"));
                yield return Click(mouse, ScreenPoint("Settings"));
                yield return Click(mouse, ScreenPoint("Share play data"));
                Assert.False(hud.ShareShowing, "stopping takes one tap");
                Assert.AreEqual(ShareChoice.No, telemetry.Choice);
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // #216: under 16 the play data question never appears, at the start or in Settings, and nothing is recorded.
        [UnityTest] public IEnumerator PlayDataIsNotOfferedUnder16()
        {
            var telemetry = new FakeTelemetry();
            yield return LoadStart(telemetry);
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Click(mouse, ScreenPoint("Under 16"));
                Assert.False(hud.AgeShowing || hud.ShareShowing);
                Assert.AreEqual(ShareChoice.No, telemetry.Choice);

                yield return LoadStart(telemetry);
                hud = Object.FindFirstObjectByType<CoveHud>();
                Assert.False(hud.AgeShowing || hud.ShareShowing, "asked only once");
                game.Choose(GameMode.Cove);
                yield return null;
                yield return null;
                yield return Click(mouse, ScreenPoint("Pause"));
                yield return Click(mouse, ScreenPoint("Settings"));
                Assert.IsNull(GameObject.Find("Share play data"), "Settings has no such row");
                yield return Capture("Under16SettingsPhone", 1200, 540);
                game.ToggleShareData();
                Assert.False(hud.AgeShowing || hud.ShareShowing);
                Assert.IsEmpty(telemetry.names);
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // #216: someone who answered no before the age question existed gives an age before sharing from Settings.
        [UnityTest] public IEnumerator SharingFromSettingsAsksTheAgeFirst()
        {
            var telemetry = new FakeTelemetry { Choice = ShareChoice.No };
            yield return LoadStart(telemetry);
            var hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.False(hud.AgeShowing || hud.ShareShowing);
            game.ToggleShareData();
            Assert.True(hud.AgeShowing);
            Assert.False(hud.ShareShowing);
            hud.ShowPause(false);
            Assert.False(hud.AgeShowing, "resuming with Back closes the question");
            game.ToggleShareData();
            game.AnswerAge(true);
            Assert.True(hud.ShareShowing);
            Assert.AreEqual(ShareChoice.No, telemetry.Choice);
        }

        // #7, after Codex's mockups: the countdown pill and hint over a fish in danger, a rescue, then an empty tank
        // that cannot buy a Goldie stops on No fish left, and Retry Adventure starts a fresh Adventure tank.
        [UnityTest] public IEnumerator AdventureStarvationWarnsRescuesAndRetries()
        {
            CoveGame.Mode = GameMode.Adventure;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var sim = game.Simulation;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.AreEqual(GameMode.Adventure, sim.Mode);
            State.balance = 1000;
            Assert.True(sim.Buy());
            State.fish[0].pos = State.fish[0].goal = new Vector2(-3.4f, .2f);
            var risk = State.fish[1];
            risk.pos = risk.goal = new Vector2(2.6f, .4f);
            risk.fullness = 0;
            // Eight seconds left, as in the warning mockup, frozen for the capture.
            risk.empty = 15;
            risk.empty += sim.TimeLeft(risk) - 8;
            State.balance = 70;
            yield return null;
            yield return null;
            sim.Paused = true;
            yield return null;
            Assert.True(risk.warned);
            Assert.AreEqual(1, hud.WarningsShown);
            Assert.AreEqual("2", hud.FishCounterText, "the counter shows both Goldies (#92)");
            var pill = GameObject.Find("Starve warning");
            Assert.AreEqual("8 s left", pill.transform.Find("Time").GetComponent<Text>().text);
            var hint = GameObject.Find("Hint").GetComponentInChildren<Text>();
            Assert.AreEqual("Tap water above Goldie to feed", hint.text);
            Vector2 above = view.AboveFish(risk), at = RectTransformUtility.WorldToScreenPoint(
                Object.FindFirstObjectByType<Canvas>().worldCamera, pill.transform.position);
            Assert.Less((above - at).magnitude, 4, "the pill sits on the fish's bubble point");
            yield return Capture("StarveWarning",1600,900);
            yield return Capture("StarveWarningPhone",848,477);

            float remaining = sim.TimeLeft(risk);
            game.Pause(true);
            Assert.AreEqual(0, hud.WarningsShown, "pause must hide the warning immediately");
            yield return null;
            hud.Refresh();
            Assert.AreEqual(0, hud.WarningsShown, "refresh must not cover the pause menu");
            Assert.AreEqual(remaining, sim.TimeLeft(risk));
            yield return Capture("StarvePausePhone",848,477);
            game.Pause(false);
            sim.Paused = true;
            hud.PressUpgrades();
            hud.Refresh();
            Assert.AreEqual(0, hud.WarningsShown, "nor the upgrade shop");
            yield return Capture("StarveShopPhone",848,477);
            hud.PressUpgradeClose();
            hud.ShowMissionList(true);
            hud.Refresh();
            Assert.AreEqual(0, hud.WarningsShown, "nor the goals");
            yield return Capture("StarveGoalsPhone",848,477);
            hud.ShowMissionList(false);
            sim.Paused = false;
            hud.Refresh();
            Assert.AreEqual(1, hud.WarningsShown);
            Assert.AreSame(pill, GameObject.Find("Starve warning"));
            Assert.AreEqual("8 s left", pill.transform.Find("Time").GetComponent<Text>().text);
            game.Drop(view.ToScreen(risk.pos + Vector2.up * .6f));
            for (int i = 0; i < 240 && risk.warned; i++) yield return null;
            Assert.False(risk.warned, "fed in time");
            Assert.AreEqual(2, State.fish.Count);
            yield return null;
            Assert.AreEqual("Goldie ate and is safe", hint.text);
            Assert.Zero(hud.WarningsShown);
            Assert.Zero(view.Dying, "a rescue never plays a death");
            sim.Paused = true;
            yield return Capture("StarveRescuePhone",848,477);

            sim.Paused = false;
            State.balance = 0;
            for (int i = 0; i < State.coins.Length; i++) State.coins[i].active = false;
            foreach (var f in State.fish)
            {
                f.fullness = 0;
                f.empty = 1000;
            }
            for (int i = 0; i < 30 && State.fish.Count > 0; i++) yield return null;
            Assert.Zero(State.fish.Count);
            // #93: both losses play out on their last pose before the panel covers them.
            yield return null;
            Assert.AreEqual(2, view.Dying, "each lost Goldie plays its death");
            Assert.False(hud.StrandedShowing, "the panel waits for the deaths");
            Assert.AreEqual("0", hud.FishCounterText, "the counter drops at once (#92)");
            Assert.True(hud.FishLossShowing, "and signals the loss");
            Assert.AreEqual("-2", hud.FishLossText, "losses close together add up");
            var ghost = view.FirstDying;
            float startY = ghost.transform.position.y;
            Assert.Greater(ghost.Alpha, .9f, "fully visible at first");
            for (int i = 0; i < 200 && ghost.DeathProgress < .52f; i++) yield return null;
            Assert.True(ghost.BellyUp, "belly-up");
            Assert.Greater(ghost.transform.position.y, startY, "drifting up");
            yield return Capture("StarveDeathPhone",848,477);
            Assert.True(hud.FishLossShowing, "still signalling mid-death");
            for (int i = 0; i < 200 && ghost.DeathProgress < .85f && ghost.Dying; i++) yield return null;
            Assert.Less(ghost.Alpha, .6f, "fading out");
            for (int i = 0; i < 300 && !hud.StrandedShowing; i++) yield return null;
            Assert.Zero(view.Dying);
            Assert.True(hud.StrandedShowing, "no fish and no coins: No fish left");
            Assert.True(sim.Paused);
            var lost = GameObject.Find("Adventure lost");
            var texts = string.Join("|", System.Array.ConvertAll(lost.GetComponentsInChildren<Text>(), t => t.text));
            StringAssert.Contains("No fish left", texts);
            StringAssert.Contains("Retry Adventure", texts);
            yield return Capture("StarveStranded",1600,900);
            yield return Capture("StarveStrandedPhone",848,477);
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Click(mouse,ScreenPoint("Retry Adventure"));
                for (int i = 0; i < 10; i++) yield return null;
                game = Object.FindFirstObjectByType<CoveGame>();
                Assert.AreEqual(GameMode.Adventure, game.Simulation.Mode);
                Assert.AreEqual(1, State.fish.Count, "a fresh Adventure tank");
                Assert.False(game.Simulation.Paused);
                Assert.IsNull(GameObject.Find("Adventure lost"));
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // #80: a full tank of grown Goldies opens the win screen with both graphs; Keep playing resumes for good.
        // #84, #109: in Adventure the goal pill replaces the goal chip. A coin goal celebrates on the pill while play
        // carries on; a goal that brings a creature pauses behind its introduction until Continue; the pill opens the
        // board with every goal.
        [UnityTest] public IEnumerator AdventureMissionsCompleteAndList()
        {
            CoveGame.Mode = GameMode.Adventure;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var sim = game.Simulation;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.NotNull(sim.Missions, "Adventure has goals");
            yield return null;
            Assert.True(hud.MissionPillShowing);
            Assert.AreEqual("Own 3 Goldies | 1/3", hud.MissionPillText);
            yield return Capture("GoalPillPhone",848,477);
            Assert.IsNull(GameObject.Find("Goal"), "the pill replaces the goal chip");
            State.balance = 1000;
            Assert.True(sim.Buy());
            Assert.True(sim.Buy());
            foreach (var f in State.fish) f.fullness = 1;
            // #282: play pauses, and the coins come with the tap.
            for (int i = 0; i < 30 && !hud.MissionShowing; i++) yield return null;
            Assert.True(hud.MissionShowing);
            Assert.True(sim.Paused, "play waits behind it");
            Assert.AreEqual("Goal done! | Own 3 Goldies | +25 | Collect 25 coins", hud.MissionDoneText);
            yield return new WaitForSecondsRealtime(.3f);
            Assert.AreEqual("Goal done! | +25", hud.MissionPillText);
            yield return Capture("GoalCelebratePhone",848,477);
            int before = State.balance;
            game.ContinueMission();
            Assert.AreEqual(before + 25, State.balance);
            Assert.False(sim.Paused);
            // With an enemy about, the reward waits on the gold pill, which opens it.
            State.chomper.phase = (int)ChomperPhase.Active;
            State.chomper.health = 8;
            State.chomper.pos = new Vector2(7, 2.5f);
            var first = State.fish[0];
            first.meals = 99;
            first.age = 999;
            for (int i = 0; i < 30 && !sim.Owed(1); i++) yield return null;
            Assert.True(sim.Owed(1));
            Assert.False(sim.LumiUnlocked, "she waits for the tap");
            Assert.False(hud.MissionShowing);
            State.chomper.phase = (int)ChomperPhase.Idle;
            Assert.True(game.OpenReward());
            Assert.True(hud.MissionShowing, "a new creature gets its introduction");
            Assert.True(sim.Paused, "play waits behind it");
            Assert.AreEqual("Goal done! | Grow a Goldie up | Lumi: Now in the shop | Goldies in her glow make coins faster | Unlock Lumi",
                hud.MissionDoneText);
            yield return Capture("MissionComplete",1600,900);
            yield return Capture("MissionCompletePhone",848,477);
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Click(mouse,ScreenPoint("Continue"));
                Assert.False(hud.MissionShowing);
                Assert.False(sim.Paused);
                Assert.True(sim.LumiUnlocked);
                yield return new WaitForSecondsRealtime(3);
                StringAssert.StartsWith("Grow up 5 | ", hud.MissionPillText, "the closest goal that can progress");
                yield return Click(mouse,ScreenPoint("Mission"));
                Assert.True(hud.MissionListShowing);
                Assert.True(sim.Paused, "the board pauses too");
                Assert.AreEqual(7, hud.GoalCards.Count, "every goal has a card");
                Assert.AreEqual("GOALS  2/7", hud.GoalHeading);
                Assert.True(hud.GoalCards[0].Ticked && hud.GoalCards[1].Ticked);
                Assert.AreEqual("First", hud.GoalCards[2].Needs, "a goal shows the helper it needs");
                Assert.AreEqual("1/5", hud.GoalCards[4].Meter.Summary);
                Assert.True(hud.GoalCards[6].Meter.Showing, "the last goal counts up too");
                yield return Capture("MissionListPhone",848,477);
                yield return Capture("MissionListWide",1600,900);
                yield return Click(mouse,ScreenPoint("Goal 3"));
                Assert.AreEqual("Feed a grown Goldie inside Lumi's glow  ·  Needs Lumi", hud.GoalHeading, "a tap spells it out");
                yield return Capture("MissionExplainPhone",848,477);
                hud.ShowMissionList(false);
                // Two arrivals and coins share the window.
                hud.ShowMission(2);
                Assert.AreEqual("Goal done! | Feed a grown Goldie inside Lumi's glow | +40 | Bloo: Now in the shop | Chomper: Watch out! | Tap Chomper to drive him off | Continue",
                    hud.MissionDoneText);
                yield return new WaitForSecondsRealtime(.7f);
                yield return Capture("MissionArrivalsPhone",848,477);
                hud.ShowMission(-1);
                hud.ShowMissionList(true);
                yield return null;
                yield return Click(mouse,ScreenPoint("Close"));
                Assert.False(hud.MissionListShowing);
                Assert.False(sim.Paused);
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // #27: a pearl reads apart from a coin at gameplay scale, in the water and on the sand, and a tap pays its worth.
        [UnityTest] public IEnumerator PearlsReadApartFromCoins()
        {
            var sim = game.Simulation;
            var spots = new[] { new Vector2(-2.2f, .8f), new Vector2(-1.2f, .8f), new Vector2(1.4f, -3), new Vector2(2.4f, -3) };
            for (int i = 0; i < spots.Length; i++)
                State.coins[i] = new Drop { active = true, pos = spots[i], age = 1, floor = spots[i].y <= -3 ? .5f : 0,
                    pickupId = ++State.lastPickup, tier = i % 2 == 0 ? Drop.Pearl : 0 };
            yield return null;
            sim.Paused = true;
            yield return null;
            var pearl = GameObject.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            Assert.True(System.Array.Exists(pearl, r => r.enabled && r.sprite && r.sprite.name == "Pearl"), "a pearl is drawn");
            yield return Capture("Pearls",1600,900);
            yield return Capture("PearlsPhone",848,477);
            sim.Paused = false;
            int balance = State.balance;
            Assert.True(sim.TryCollect(0, State.coins[0].pickupId));
            Assert.AreEqual(balance + 4 * 15, State.balance, "a pearl is worth four coins");
        }

        // #28: the treasure shell reads at gameplay scale beside coins, and a tap near it pays its coins.
        [UnityTest] public IEnumerator TreasureReadsAndPaysOnTap()
        {
            var sim = game.Simulation;
            State.fish[0].stage = 1;
            State.coins[0] = new Drop { active = true, pos = new Vector2(1.2f, -3), age = 1, floor = .5f, pickupId = ++State.lastPickup };
            State.treasure = new Drop { active = true, pos = new Vector2(-.6f, -3), age = 2, floor = 1, pickupId = ++State.lastPickup };
            yield return null;
            sim.Paused = true;
            yield return null;
            var views = GameObject.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            Assert.True(System.Array.Exists(views, r => r.enabled && r.sprite && r.sprite.name == "Treasure"), "the shell is drawn");
            yield return Capture("Treasure",1600,900);
            yield return Capture("TreasurePhone",848,477);
            sim.Paused = false;
            int balance = State.balance;
            Assert.True(sim.Sweep(new Vector2(-.6f, -2.5f), new Vector2(-.6f, -2.5f), .54f));
            Assert.AreEqual(balance + 120, State.balance);
            Assert.False(State.treasure.active);
        }

        // #114: food starts at one pellet and the Feed pips show it. A second Goldie opens the Upgrades button, whose
        // shop freezes the tank and raises the limit one level per purchase.
        [UnityTest] public IEnumerator UpgradeShopRaisesTheFoodLimit()
        {
            var sim = game.Simulation;
            var hud = Object.FindAnyObjectByType<CoveHud>();
            yield return null;
            Assert.AreEqual(1, hud.FoodPipsShown);
            Assert.AreEqual(1, hud.FoodPipsReady);
            Assert.False(hud.UpgradesButtonShowing, "nothing on sale with one baby Goldie");
            game.Drop(view.ToScreen(new Vector2(3, 2)));
            yield return null;
            Assert.AreEqual(0, hud.FoodPipsReady, "the one pellet is in the water");
            game.Drop(view.ToScreen(new Vector2(-3, 2)));
            Assert.AreEqual(1, sim.FoodInWater, "a second drop waits for a free spot");
            Assert.AreEqual(95, State.balance);
            game.Buy();
            yield return null;
            Assert.True(hud.UpgradesButtonShowing, "two Goldies need more than one pellet");
            Assert.False(hud.UpgradeBadgeShowing, "20 coins don't buy the 25-coin upgrade");
            State.balance = 300;
            yield return null;
            Assert.True(hud.UpgradeBadgeShowing);
            sim.Paused = true;
            yield return Capture("UpgradesButtonPhone",848,477);
            sim.Paused = false;

            hud.PressUpgrades();
            yield return null;
            Assert.True(game.Shopping);
            Assert.True(hud.UpgradesShowing);
            Assert.True(hud.UpgradeTabShowing(0));
            Assert.False(hud.UpgradeTabLocked(0));
            Assert.False(hud.UpgradeTabShowing(4), "the Cove has no reef to restore");
            for (int tab = 1; tab < 6; tab++) if (tab != 4) Assert.True(hud.UpgradeTabLocked(tab), "still to come (#333)");
            hud.PressUpgradeTab(1);
            Assert.AreEqual(3, hud.UpgradeRowsShown);
            for (int row = 0; row < 3; row++) Assert.False(hud.UpgradeRowAffordable(row));
            hud.PressUpgradeTab(0);
            Assert.AreEqual(2, hud.UpgradeRowsShown);
            Assert.AreEqual("Richer food | Unlocks with Food limit, level 1 | 100", hud.UpgradeRowText(1));
            Assert.AreEqual("Food limit | 1 → 2 pellets in the water at once | 25", hud.UpgradeRowText(0));
            Assert.True(hud.UpgradeRowAffordable(0));
            float age = State.fish[0].age;
            yield return null;
            yield return null;
            Assert.AreEqual(age, State.fish[0].age, "the tank holds still while shopping");
            yield return Capture("UpgradeShopFood",1600,900);
            yield return Capture("UpgradeShopFoodPhone",848,477);

            hud.PressUpgradeBuy(0);
            yield return null;
            Assert.AreEqual(2, sim.FoodLimit);
            Assert.AreEqual(275, State.balance);
            Assert.AreEqual("Food limit | 2 → 3 pellets in the water at once | 50", hud.UpgradeRowText(0));
            hud.PressUpgradeClose();
            yield return null;
            Assert.False(game.Shopping);
            Assert.False(hud.UpgradesShowing);
            Assert.AreEqual(2, hud.FoodPipsShown);
        }

        // #13: an Adventure tank starts bare; after the first link the Reef tab sells three stages, and each one grows
        // back from its root once the shop closes, with the coach pointing at the first stage.
        [UnityTest] public IEnumerator AdventureRestoresTheReef()
        {
            CoveGame.Mode = GameMode.Adventure;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var sim = game.Simulation;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            yield return null;
            Assert.AreEqual(0, view.PlantsShown, "a new Adventure tank starts bare");
            yield return Capture("ReefBare",848,477);
            State.balance = 3000;
            State.koro = true;
            yield return null;
            hud.PressUpgrades();
            yield return null;
            Assert.True(hud.UpgradeTabLocked(4));
            hud.PressUpgradeTab(4);
            Assert.AreEqual("Restore the reef | First: Feed a grown Goldie inside Lumi's glow | 120", hud.UpgradeRowText(0));
            Assert.False(hud.UpgradeRowAffordable(0));
            yield return Capture("UpgradeShopAheadPhone",848,477);
            hud.PressUpgradeClose();
            State.koro = false;
            State.goals |= 1 << 2;
            yield return null;
            hud.PressUpgrades();
            yield return null;
            Assert.False(hud.UpgradeTabLocked(4));
            Assert.True(hud.UpgradeTabShowing(4), "the Reef tab opens after the first link");
            hud.PressUpgradeTab(4);
            yield return null;
            Assert.AreEqual(1, hud.UpgradeRowsShown);
            Assert.AreEqual("Restore the reef | 1/3 Sea grass: fish stay full 25% longer | 120", hud.UpgradeRowText(0));
            yield return new WaitForSecondsRealtime(1);
            yield return Capture("UpgradeShopReefPhone",848,477);
            hud.PressUpgradeBuy(0);
            yield return null;
            Assert.AreEqual(2880, State.balance);
            Assert.AreEqual(2, view.PlantsShown, "the sand tuft and the ribbon grass (#163)");
            Assert.AreEqual(0, view.PlantGrowth(1), "it waits for the shop to close");
            hud.PressUpgradeClose();
            yield return null;
            yield return null;
            Assert.True(view.ReefGrowing);
            Assert.That(view.PlantGrowth(1), Is.InRange(.001f, .5f));
            for (float t = 0; t < 2 && view.ReefGrowing; t += Time.unscaledDeltaTime) yield return null;
            Assert.False(view.ReefGrowing);
            Assert.AreEqual(1, view.PlantGrowth(1));
            Assert.Greater(view.PlantHalo(1), .1f, "the restored tuft glows for a while (#152)");
            Assert.AreEqual(0, view.PlantHalo(2), "plants not yet restored have no halo");
            yield return Capture("ReefStage1",848,477);
            hud.PressUpgrades();
            yield return null;
            hud.PressUpgradeTab(4);
            hud.PressUpgradeBuy(0);
            hud.PressUpgradeBuy(0);
            yield return null;
            Assert.AreEqual("Restore the reef | Fullness +25%, coins +20%, Chomper -25% | Done", hud.UpgradeRowText(0));
            Assert.AreEqual(280, State.balance);
            yield return Capture("UpgradeShopReefDone",848,477);
            hud.PressUpgradeClose();
            for (float t = 0; t < 2.5f && (view.ReefGrowing || t < .1f); t += Time.unscaledDeltaTime) yield return null;
            Assert.AreEqual(6, view.PlantsShown, "the full reef: the three original plants and three painted pieces (#163)");
            Assert.Greater(view.PlantHalo(2), 0, "the kelp bed glows too");
            yield return Capture("ReefRestored",848,477);
        }
        // #25, #114: owned helpers add their tabs; each row names the change and its price, and "Max" ends a track.
        [UnityTest] public IEnumerator UpgradeShopSellsHelperUpgrades()
        {
            var hud = Object.FindAnyObjectByType<CoveHud>();
            State.fish[0].stage = 1;
            State.koro = State.lumi = State.bloo = State.linkSeen = true;
            State.balance = 2400;
            yield return null;
            hud.PressUpgrades();
            yield return null;
            Assert.True(hud.UpgradeTabShowing(0) && hud.UpgradeTabShowing(1) && hud.UpgradeTabShowing(2));
            for (int i = 0; i < 4; i++) Assert.True(hud.UpgradeTabDot(i), "a dot where something can be bought (#320)");
            hud.PressUpgradeTab(3);
            yield return null;
            Assert.AreEqual("Guard range | Guard radius 1.8 → 2.2 | 150", hud.UpgradeRowText(0));
            Assert.AreEqual("Recharge | Unlocks with Guard range, level 1 | 150", hud.UpgradeRowText(1));
            Assert.AreEqual("Shove power | Unlocks with Recharge, level 2 | 3000", hud.UpgradeRowText(2));
            yield return Capture("UpgradeShopBlooPhone",848,477);
            hud.PressUpgradeTab(1);
            yield return null;
            Assert.AreEqual(1, hud.UpgradeTab);
            Assert.AreEqual(3, hud.UpgradeRowsShown);
            Assert.AreEqual("Swim speed | 4 → 5 units/s | 150", hud.UpgradeRowText(0));
            Assert.AreEqual("Pickup time | Unlocks with Swim speed, level 1 | 150", hud.UpgradeRowText(1));
            Assert.AreEqual("Landing sense | Unlocks with Pickup time, level 2 | 2000", hud.UpgradeRowText(2));
            yield return Capture("UpgradeShopKoro",1600,900);
            yield return Capture("UpgradeShopKoroPhone",848,477);
            Assert.False(hud.UpgradeRowAffordable(2), "locked, however many coins there are (#322)");
            State.koroPickupLevel = 2;
            hud.PressUpgradeTab(1);
            Assert.AreEqual("Landing sense | Moves before the coin lands | 2000", hud.UpgradeRowText(2));
            hud.PressUpgradeBuy(2);
            yield return null;
            Assert.AreEqual(400, State.balance);
            Assert.AreEqual("Landing sense | Waits where each coin will land | Max", hud.UpgradeRowText(2));
            Assert.False(hud.UpgradeRowAffordable(2));

            hud.PressUpgradeTab(2);
            yield return null;
            Assert.AreEqual(2, hud.UpgradeRowsShown);
            Assert.AreEqual("Glow size | Ring radius 2.5 → 3.4 | 120", hud.UpgradeRowText(0));
            Assert.AreEqual("Coin boost | Unlocks with Glow size, level 1 | 120", hud.UpgradeRowText(1));
            State.balance = 100;
            hud.PressUpgradeTab(2);
            yield return null;
            Assert.False(hud.UpgradeRowAffordable(0), "a dim pill until the coins are there");
            Assert.True(hud.UpgradeTabDot(0), "food is still within reach");
            Assert.False(hud.UpgradeTabDot(1) || hud.UpgradeTabDot(2) || hud.UpgradeTabDot(3), "no dot without the coins");
            yield return Capture("UpgradeShopLumiPhone",848,477);
            hud.PressUpgradeClose();
            hud.PressUpgrades();
            yield return null;
            Assert.AreEqual(2, hud.UpgradeTab, "it reopens on the last tab");
        }

        [UnityTest] public IEnumerator FullGrownTankWinsWithStatsAndKeepsPlaying()
        {
            var sim = game.Simulation;
            // Forty minutes of a plausible game: coins speed up as the tank fills, Goldies grow behind the count.
            State.coinHistory.Clear();
            State.fishHistory.Clear();
            State.grownHistory.Clear();
            State.statEvery = 60;
            for (int k = 0; k <= 40; k++)
            {
                float t = k / 40f;
                State.coinHistory.Add(Mathf.RoundToInt(2600 * t * t + 300 * t));
                State.fishHistory.Add(Mathf.Min(12, 1 + Mathf.FloorToInt(13 * t)));
                State.grownHistory.Add(Mathf.Min(12, Mathf.FloorToInt(12 * Mathf.Max(0, t - .2f) / .8f)));
            }
            State.statStart = 0;
            State.statClock = 0;
            State.playTime = 40 * 60;
            State.earned = 2900;
            State.balance = 100000;
            while (State.fish.Count < 12) Assert.True(sim.Buy());
            foreach (var f in State.fish) f.stage = 2;
            State.balance = 640;
            for (int i = 0; i < 30 && !GameObject.Find("You win"); i++) yield return null;
            var win = GameObject.Find("You win");
            Assert.NotNull(win, "the win screen opens");
            Assert.True(sim.Paused, "the tank waits behind it");
            var texts = System.Array.ConvertAll(win.GetComponentsInChildren<Text>(), t => t.text);
            CollectionAssert.Contains(texts, "You win!");
            StringAssert.Contains("40m", string.Join("|", texts), "time played");
            StringAssert.Contains("2,900 coins earned", string.Join("|", texts));
            StringAssert.Contains("New best time!", string.Join("|", texts), "the first victory (#300)");
            Assert.AreEqual(40 * 60, game.Best.Of(GameMode.Cove), 5);
            var graphs = win.GetComponentsInChildren<LineGraph>();
            Assert.AreEqual(2, graphs.Length);
            foreach (var g in graphs) Assert.Greater(g.Points, 40, "every sample plus the present");
            yield return Capture("Win",1600,900);
            yield return Capture("WinPhone",848,477);
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Click(mouse,ScreenPoint("Keep playing"));
                Assert.IsNull(GameObject.Find("You win"));
                Assert.False(sim.Paused);
                Assert.True(State.won);
                for (int i = 0; i < 30; i++) yield return null;
                Assert.IsNull(GameObject.Find("You win"), "it does not come back");
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // #78: the installed version shows, small, inside the start screen and the pause menu plate.
        static void AssertVersion(Transform parent)
        {
            var label = parent.Find("Version").GetComponent<Text>();
            Assert.True(label.isActiveAndEnabled);
            StringAssert.StartsWith("v" + Application.version, label.text);
            Assert.Less(label.fontSize, 24, "small text");
            var inner = new Vector3[4];
            var outer = new Vector3[4];
            label.rectTransform.GetWorldCorners(inner);
            ((RectTransform)parent).GetWorldCorners(outer);
            Assert.True(inner[0].x >= outer[0].x - 1e-3f && inner[0].y >= outer[0].y - 1e-3f &&
                inner[2].x <= outer[2].x + 1e-3f && inner[2].y <= outer[2].y + 1e-3f, $"version label inside {parent.name}");
        }

        [UnityTest] public IEnumerator StartScreenChoosesModeAndReturns()
        {
            CoveGame.Launched = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var start = GameObject.Find("Start screen");
            Assert.NotNull(start, "the start screen shows on launch");
            Assert.True(game.Simulation.Paused);
            var coveCard = GameObject.Find("Cove mode");
            CollectionAssert.Contains(System.Array.ConvertAll(coveCard.GetComponentsInChildren<Text>(), t => t.text), "New tank");
            var adventureCard = GameObject.Find("Adventure mode");
            Assert.True(adventureCard.GetComponent<Button>().interactable, "Adventure is playable (#90)");
            CollectionAssert.Contains(System.Array.ConvertAll(adventureCard.GetComponentsInChildren<Text>(), t => t.text), "New adventure");
            Assert.Zero(Object.FindFirstObjectByType<CoveHud>().GetComponent<CanvasGroup>().alpha, "game controls hide behind the start screen");
            AssertVersion(start.transform);
            // #166: Emerald Forest is on show but closed until the Sunlit Cove is restored.
            var forestCard = GameObject.Find("Forest mode");
            Assert.False(forestCard.GetComponent<Button>().interactable);
            CollectionAssert.Contains(System.Array.ConvertAll(forestCard.GetComponentsInChildren<Text>(), t => t.text), "Complete Sunlit Cove to unlock");
            Assert.True(forestCard.transform.Find("Face/Lock").gameObject.activeSelf, "a padlock (#217)");
            Assert.False(adventureCard.transform.Find("Face/Lock").gameObject.activeSelf);
            // #347: six cards at most, and everything else behind one button.
            var hudNow = Object.FindFirstObjectByType<CoveHud>();
            Assert.Null(GameObject.Find("Exit"));
            Press("Start menu");
            Assert.True(hudNow.StartMenuShowing);
            Assert.False(hudNow.StartIsQuiet);
            Assert.NotNull(GameObject.Find("How to play"));
            Assert.NotNull(GameObject.Find("Language"));
            yield return Capture("StartMenuPhone",848,477);
            // #164: leaving the game from here; pressing it would end the test run.
            var exit = GameObject.Find("Exit");
            Assert.NotNull(exit, "the start screen has an exit button");
            Assert.AreEqual("Exit game", exit.GetComponentInChildren<Text>().text);
            Assert.True(exit.GetComponent<Button>().IsInteractable());
            Press("Close");
            Assert.False(hudNow.StartMenuShowing);
            yield return Capture("Start",1600,900);
            yield return Capture("StartPhone",848,477);
            // #217: a test build can open every tank, and lock them again.
            game.ToggleAllTanks();
            Assert.True(forestCard.GetComponent<Button>().interactable && CoveGame.KingdomOpen);
            Assert.False(forestCard.transform.Find("Face/Lock").gameObject.activeSelf);
            yield return Capture("StartOpenPhone",1040,480);
            game.ToggleAllTanks();
            Assert.False(forestCard.GetComponent<Button>().interactable || CoveGame.KingdomOpen);
            Assert.True(hudNow.AtStart);
            // The cards fit themselves to the restored screen size first (#214).
            yield return null;
            yield return null;
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Click(mouse,ScreenPoint("Cove mode"));
                Assert.False(start.activeSelf);
                Assert.AreEqual(1, Object.FindFirstObjectByType<CoveHud>().GetComponent<CanvasGroup>().alpha, "controls return");
                Assert.False(game.Simulation.Paused);
                yield return Click(mouse,ScreenPoint("Pause"));
                yield return Capture("PauseMenu",1600,900);
                AssertVersion(GameObject.Find("Menu").transform);
                yield return Click(mouse,ScreenPoint("Main menu"));
                Assert.True(start.activeSelf);
                Assert.True(game.Simulation.Paused);
                Assert.IsNull(GameObject.Find("Pause menu"));
                yield return Click(mouse,ScreenPoint("Cove mode"));
                Assert.False(game.Simulation.Paused);
                // Another mode reloads the scene with that mode's own tank and skips the start screen.
                yield return Click(mouse,ScreenPoint("Pause"));
                yield return Click(mouse,ScreenPoint("Main menu"));
                yield return Click(mouse,ScreenPoint("Adventure mode"));
                yield return null;
                yield return null;
            }
            finally { InputSystem.RemoveDevice(mouse); }
            Assert.AreEqual(GameMode.Adventure, CoveGame.Mode);
            Assert.False(game, "the Cove scene was replaced");
            Assert.NotNull(Object.FindFirstObjectByType<CoveGame>());
            Assert.IsNull(GameObject.Find("Start screen"));
        }

        static System.Collections.Generic.IEnumerable<Language> Translations()
        {
            for (int i = 1; i < Words.Count; i++) yield return (Language)i;
        }

        // #244, #249: the start screen's list changes the language, every screen is in it, and every text fits.
        [UnityTest] public IEnumerator TheGameCanBePlayedInEveryLanguage([ValueSource(nameof(Translations))] Language language)
        {
            var boards = new FakeBoards();
            CoveGame.Boards = boards;
            CoveGame.Telemetry = new FakeTelemetry { Age = AgeAnswer.SixteenOrOver, Choice = ShareChoice.No };
            CoveGame.Mode = GameMode.Adventure;
            CoveGame.Launched = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            Object.FindFirstObjectByType<CoveHud>().ShowStartMenu(true);
            var button = GameObject.Find("Language").GetComponent<Button>();
            Assert.AreEqual("English", button.GetComponentInChildren<Text>().text, "the language in use");
            button.onClick.Invoke();
            Assert.True(Object.FindFirstObjectByType<CoveHud>().LanguagesShowing);
            GameObject.Find(Words.Name(language)).GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual(language, Words.Language);
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.True(hud.AtStart, "back on the start screen");
            hud.ShowStartMenu(true);
            Assert.AreEqual(Words.Name(language), GameObject.Find("Language").GetComponentInChildren<Text>().text);
            hud.ShowStartMenu(false);
            var english = new System.Collections.Generic.List<string>();
            var cut = new System.Collections.Generic.List<string>();

            IEnumerator Look(string screen)
            {
                yield return Capture(language + screen, 1040, 480, () =>
                {
                    foreach (var text in Object.FindFirstObjectByType<Canvas>().GetComponentsInChildren<Text>())
                    {
                        if (Words.Has(language, text.text) && Words.Say(text.text) != text.text) english.Add(screen + ": " + text.text);
                        if (!text.enabled || text.text == "" || text.canvasRenderer.GetInheritedAlpha() <= 0 || text.canvasRenderer.cull) continue;
                        // Text that does not fit is cut off at the bottom, or runs past the button it is on.
                        string plain = System.Text.RegularExpressions.Regex.Replace(text.text, "<[^>]*>", "");
                        if (text.verticalOverflow == VerticalWrapMode.Truncate && plain == text.text &&
                            text.cachedTextGenerator.characterCountVisible < plain.TrimEnd().Length) cut.Add(screen + ": " + plain);
                        else if (text.verticalOverflow == VerticalWrapMode.Truncate && plain == text.text && !text.resizeTextForBestFit)
                        {
                            // Phones draw letters a little wider than the editor.
                            var size = text.rectTransform.rect.size;
                            var wider = new TextGenerator();
                            wider.Populate(plain, text.GetGenerationSettings(new Vector2(size.x * .93f, size.y)));
                            if (wider.characterCountVisible < plain.TrimEnd().Length) cut.Add(screen + ": on a phone " + plain);
                        }
                        var button = text.GetComponentInParent<Button>();
                        if (button && text.horizontalOverflow == HorizontalWrapMode.Overflow &&
                            text.preferredWidth > ((RectTransform)button.transform).rect.width) cut.Add(screen + ": wide " + plain);
                    }
                });
            }

            Words.Untranslated.Clear();
            yield return Look("Start");
            hud.ShowStartMenu(true);
            yield return Look("StartMenu");
            hud.ShowStartMenu(false);
            hud.ShowLanguages(true);
            yield return Look("Languages");
            hud.ShowLanguages(false);
            hud.ShowHelp(true);
            yield return Look("Help");
            hud.ShowHelp(false);
            hud.ShowPractised(true);
            yield return Look("Practised");
            hud.ShowPractised(false);
            hud.ShowStory(true);
            yield return Look("Story");
            hud.ShowStory(false);
            hud.ShowStart(true, new[] { true, true, false, false }, false, false);
            yield return Look("StartShell");
            hud.ShowResearch(true);
            yield return Look("Research");
            hud.PressResearch();
            yield return Look("ResearchDear");
            hud.ShowResearch(false);
            hud.ShowShell(true);
            yield return Look("ShellReady");
            GameObject.Find("Open it!").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Look("ShellOpen");
            hud.ShowShell(false);
            hud.ShowAge(true);
            yield return Look("Age");
            hud.ShowAge(false);
            hud.ShowShare(true);
            yield return Look("Share");
            hud.ShowShare(false);
            hud.ShowUpdate(true);
            yield return Look("Update");
            hud.ShowUpdate(false);
            hud.ShowLeaderboard(true);
            yield return Look("JoinLeaderboard");
            boards.online = false;
            GameObject.Find("Join").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(.7f);
            yield return Look("LeaderboardProblem");
            boards.online = true;
            game.Best.Record(GameMode.Adventure, 600);
            GameObject.Find("Join").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(.7f);
            yield return Look("Leaderboard");
            hud.PressReport(0);
            yield return Look("LeaderboardReport");
            GameObject.Find("Hide").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Username").GetComponent<Button>().onClick.Invoke();
            yield return Look("LeaderboardName");
            hud.ShowLeaderboard(false);
            game.Choose(GameMode.Adventure);
            yield return null;
            yield return null;
            yield return Look("Tank");
            game.Pause(true);
            yield return Look("Pause");
            GameObject.Find("Settings").GetComponent<Button>().onClick.Invoke();
            yield return Look("Settings");
            GameObject.Find("Sound").GetComponent<Button>().onClick.Invoke();
            yield return Look("Sound");
            game.Pause(false);
            hud.ShowMissionList(true);
            yield return Look("Goals");
            hud.ExplainGoal(6);
            yield return Look("Goal");
            hud.ShowMissionList(false);
            hud.ShowMission(2);
            yield return Look("Arrival");
            hud.ShowMission(-1);
            game.Simulation.Paused = false;
            State.balance = 9000;
            State.lumi = State.koro = State.bloo = true;
            State.reefLevel = 1;
            while (State.fish.Count < 3) Assert.True(game.Simulation.Buy());
            foreach (var f in State.fish) f.stage = 1;
            hud.PressUpgrades();
            for (int tab = 0; tab < 6; tab++)
            {
                hud.PressUpgradeTab(tab);
                yield return Look("Shop" + tab);
            }
            hud.PressUpgradeClose();
            game.Best.Record(game.Simulation.Mode, 3600 + 25 * 60);
            hud.ShowMomoIntro(true);
            yield return Look("MomoIntro");
            hud.ShowMomoIntro(false);
            hud.ShowRound(true);
            yield return Look("Round");
            hud.ShowRound(false);
            hud.ShowWin(true);
            yield return Look("Win");
            hud.ShowOnward(true);
            yield return Look("Onward");
            hud.ShowOnward(false);
            hud.ShowWin(false);
            hud.ShowStranded(true);
            yield return Look("Stranded");
            Assert.IsEmpty(english);
            Assert.IsEmpty(string.Join("\n", cut));
        }

        // #245: a new player sees the story, then plays the first steps by touching what the hand taps (#287).
        [UnityTest] public IEnumerator ANewPlayerIsTaughtStepByStep([ValueSource(nameof(Translations))] Language language)
        {
            CoveGame.Mode = GameMode.Adventure;
            CoveGame.Guided = false;
            Words.Language = language;
            Words.Untranslated.Clear();
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var sim = game.Simulation;
            Assert.True(hud.StoryShowing);
            Assert.True(sim.Paused, "nothing happens behind the story");
            GameObject.Find("Show me how").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.AreEqual(GuideStep.Feed, sim.Guide);
            Assert.True(hud.LessonShowing && hud.HandShowing && !hud.ArrowShowing);
            Assert.Less(Vector2.Distance(view.ToTank(hud.HandTarget), State.fish[0].pos), 2, "the water beside Goldie");
            Assert.IsNull(GameObject.Find("Buy"), "nothing to buy yet");
            yield return Capture(language + "GuideFeed", 1040, 480);
            int coins = State.balance;
            game.QuickFeed();
            Assert.AreEqual(coins, State.balance, "food is free");
            var seen = GuideStep.Feed;
            for (int i = 0; i < 20000 && sim.Guide != GuideStep.Goals; i++)
            {
                if (sim.Guide != seen)
                {
                    seen = sim.Guide;
                    // Long enough for a coin to come out, so the picture shows the hand on it.
                    for (int t = 0; t < 30 && sim.Guide != GuideStep.Buy; t++) sim.Tick();
                    yield return null;
                    Assert.True(hud.LessonShowing, seen.ToString());
                    if (seen == GuideStep.Collect)
                    {
                        var coin = System.Array.Find(State.coins, d => d.active);
                        Assert.Less(Vector2.Distance(hud.HandTarget, view.ToScreen(coin.pos)), 12, "the finger is on the coin");
                    }
                    yield return Capture(language + "Guide" + seen, 1040, 480);
                }
                if (sim.Guide == GuideStep.Buy && sim.CanBuy) game.Buy();
                else if (sim.Guide == GuideStep.Grow && sim.FoodInWater == 0) game.QuickFeed();
                else sim.Sweep(new Vector2(-8, -3), new Vector2(8, 3), 9);
                sim.Tick();
            }
            Assert.AreEqual(GuideStep.Goals, sim.Guide);
            Assert.AreEqual(2, State.fish.Count);
            yield return null;
            yield return Capture(language + "GuideGoals", 1040, 480);
            coins = State.balance;
            hud.ShowMissionList(true);
            hud.ShowMissionList(false);
            Assert.False(sim.Guiding);
            Assert.AreEqual(coins + AquariumSimulation.GuideReward, State.balance);
            for (int i = 0; i < 300 && !hud.MissionShowing; i++) yield return null;
            Assert.True(hud.MissionShowing, "growing up brings Lumi's introduction once the first steps are over");
            game.ContinueMission();
            State.lumi = true;
            State.fish[0].stage = 1;
            yield return null;
            yield return new WaitForSecondsRealtime(3.2f);
            yield return Capture(language + "GuideLumi", 1040, 480);
            Assert.True(hud.LessonShowing, "Lumi is taught the first time");
            Assert.True(hud.ArrowShowing && !hud.HandShowing, "waiting for a fish needs no touch");
            State.fish[0].fullness = 1;
            for (int i = 0; i < 5; i++)
            {
                State.fish[0].pos = State.lumiPos + new Vector2(1, -1);
                sim.Tick();
            }
            yield return null;
            Assert.Greater(State.fish[0].boost, 0);
            yield return Capture(language + "GuideGlow", 1040, 480);
            Assert.AreEqual(Words.Say("Now! Drop food for the Goldie inside Lumi's light"), hud.LessonText);
            Assert.True(hud.HandShowing && !hud.ArrowShowing);
            State.linkSeen = true;
            yield return null;
            Assert.False(hud.LessonShowing, "and only until her light has been used");
            // Whole sentences only: numbers, names and the prefab's samples are said too.
            var english = new System.Collections.Generic.List<string>();
            foreach (string said in Words.Untranslated)
                if (System.Text.RegularExpressions.Regex.IsMatch(said, "[a-z]{2,} [a-z]{2,}") && !Words.ListOf(language).ContainsValue(said) && !said.StartsWith("Choose how") &&
                    !said.StartsWith("Cozy and endless. Raise") && !said.StartsWith("The Sunlit Cove story") && !said.Contains("pellets in the water") &&
                    !System.Linq.Enumerable.Any(Words.ListOf(language).Values, form => form.Contains("{0}") && System.Text.RegularExpressions.Regex.IsMatch(said,
                        "^" + System.Text.RegularExpressions.Regex.Replace(System.Text.RegularExpressions.Regex.Escape(form), @"\\\{\d}", ".+") + "$")))
                    english.Add(said);
            Assert.IsEmpty(english);
        }

        // #277: a language chosen in the settings of a running game brings the player back to them.
        [UnityTest] public IEnumerator TheLanguageChangesInTheSettings([ValueSource(nameof(Translations))] Language language)
        {
            CoveGame.Mode = GameMode.Forest;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            game.Pause(true);
            hud.ShowSettings(true);
            GameObject.Find("Change language").GetComponent<Button>().onClick.Invoke();
            Assert.True(hud.LanguagesShowing);
            GameObject.Find(Words.Name(language)).GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.AreEqual(language, Words.Language);
            Assert.False(hud.AtStart);
            Assert.True(hud.SettingsShowing && game.Simulation.Paused);
            Assert.AreEqual(GameMode.Forest, game.Simulation.Mode);
            Assert.AreEqual(Words.Name(language), GameObject.Find("Change language").GetComponentInChildren<Text>().text);
            yield return Capture(language + "SettingsPhone",1067,480);
            hud.ShowSettings(false);
            yield return Capture(language + "MenuPhone",1067,480);
        }

        // #276: the last goal counts fish and reef apart, on its card and in the corner.
        [UnityTest] public IEnumerator TheLastGoalCountsFishAndReefApart()
        {
            CoveGame.Mode = GameMode.Forest;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            State.fish[0].stage = 2;
            State.reefLevel = 2;
            int last = game.Simulation.Missions.Count - 1;
            State.goals = (1 << last) - 1;
            for (int i = 0; i < 3; i++) yield return null;
            yield return new WaitForSecondsRealtime(.6f);
            hud.ShowMission(-1);
            yield return Capture("LastGoalPill",1067,480);
            hud.ShowMissionList(true);
            Assert.AreEqual("1/12 · 2/3", hud.GoalCards[last].Meter.Summary);
            yield return Capture("LastGoalCard",1067,480);
        }

        // #245: whoever has played before goes straight to the tank, and a player can say no.
        [UnityTest] public IEnumerator TheFirstStepsCanBeSkipped()
        {
            CoveGame.Guided = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.True(hud.StoryShowing);
            GameObject.Find("I know how to play").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.False(hud.StoryShowing || game.Simulation.Guiding || game.Simulation.Paused);
            Assert.True(CoveGame.Guided, "not asked again");
            CoveGame.Guided = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            game.BeginGuide(true);
            yield return null;
            GameObject.Find("Skip").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.False(game.Simulation.Guiding);
            int coins = State.balance;
            Assert.True(game.Simulation.Buy());
            yield return null;
            Assert.AreEqual("-" + (coins - State.balance), Object.FindFirstObjectByType<CoveHud>().SpentText);
        }

        // #166: Emerald Forest shows its own painting, goals and restoration, and Lumi's ring grows with the kelp.
        [UnityTest] public IEnumerator EmeraldForestIsATankOfItsOwn()
        {
            CoveGame.Mode = GameMode.Forest;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            yield return null;
            Assert.AreEqual("EmeraldForest", view.transform.Find("SunlitCove").GetComponent<SpriteRenderer>().sprite.name);
            Assert.AreEqual(0, view.PlantsShown, "it starts bare");
            StringAssert.StartsWith("Own 3 Goldies | ", hud.MissionPillText);
            hud.ShowMissionList(true);
            yield return null;
            yield return Capture("MissionListForestPhone",848,477);
            hud.ShowMissionList(false);
            yield return Capture("ForestBare",848,477);
            State.goals |= 1 << 1;
            State.lumi = true;
            State.balance = 3000;
            yield return null;
            var ring = view.transform.Find("Radius");
            float before = ring.localScale.x;
            hud.PressUpgrades();
            yield return null;
            hud.PressUpgradeTab(4);
            Assert.AreEqual("Regrow the forest | 1/3 Jade fronds: Lumi's glow +0.4 | 120", hud.UpgradeRowText(0));
            for (int i = 0; i < 3; i++) hud.PressUpgradeBuy(0);
            Assert.AreEqual("Regrow the forest | Fully regrown: Lumi's glow +1.2 | Done", hud.UpgradeRowText(0));
            hud.PressUpgradeClose();
            for (float t = 0; t < 2.5f && (view.ReefGrowing || t < .1f); t += Time.unscaledDeltaTime) yield return null;
            Assert.AreEqual(3, view.PlantsShown, "the fronds, the rosette and the kelp (#168)");
            Assert.NotNull(view.transform.Find("SunlitCove/Plant SunKelp"));
            Assert.Greater(ring.localScale.x, before * 1.3f, "the kelp carries Lumi's glow");
            yield return Capture("ForestRestored",848,477);
        }

        // #179, #200: Eelshade coils around Lumi and her glow goes dim. Taps count only while the marker crosses the arc.
        [UnityTest] public IEnumerator EelshadeCoilsAroundLumiUntilTapped()
        {
            CoveGame.Mode = GameMode.Forest;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var sim = game.Simulation;
            // The first goals are done, and Chomper is a long way off.
            State.goals |= 3;
            State.chomper.count = 1;
            State.chomper.nextIn = 1e6f;
            State.lumi = State.linkSeen = true;
            yield return null;
            var ring = view.transform.Find("Radius").GetComponent<SpriteRenderer>();
            float bright = ring.color.a;
            Assert.IsNull(view.EelPose);
            var tuning = ScriptableObject.CreateInstance<CoveBalance>();
            float approach = tuning.EelApproach, windup = tuning.EelWindup;
            int needed = tuning.EelHits;
            Object.DestroyImmediate(tuning);
            var e = sim.Eel;
            e.phase = (int)EelPhase.Approaching;
            e.health = needed;
            e.side = -1;
            e.timer = 2;
            e.pos = new Vector2(-4, 1);
            yield return null;
            Assert.AreEqual("EelshadeSwim", view.EelPose);
            Assert.False(view.EelRingShown || view.TimingShown);
            // The wind-up (#183): beside Lumi with a ring closing on her, before anything is lost.
            e.timer = approach - windup * .5f;
            yield return null;
            Assert.AreEqual(EelPhase.Approaching, e.Phase);
            Assert.True(view.EelRingShown, "a ring closes on Lumi");
            Assert.Greater(ring.color.a, bright * .5f, "her own ring still works");
            yield return Capture("EelWindupPhone",848,477);
            for (float t = 0; t < 4 && e.Phase != EelPhase.Coiled; t += Time.unscaledDeltaTime) yield return null;
            yield return null;
            Assert.AreEqual("EelshadeCoil", view.EelPose);
            Assert.False(view.EelRingShown);
            Assert.True(view.TimingShown, "the timing ring takes over");
            int cues = game.Sound.EelCues;
            Assert.Greater(cues, 0, "the coil has a cue");
            Assert.Less(ring.color.a, bright * .5f, "the ring goes dim");
            for (float t = 0; t < .8f; t += Time.unscaledDeltaTime) yield return null;
            // The whole ring clears the shop row at the top.
            yield return Capture("EelRing1Phone",848,477);
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                int balance = State.balance;
                // Puts the marker in the arc, or at the far end of the half ring, and taps the eel.
                IEnumerator Tap(bool inside)
                {
                    e.cooldown = 0;
                    e.angle = inside ? e.arcAt : e.arcAt > 90 ? 0 : 180;
                    yield return Click(mouse,view.ToScreen(e.pos));
                }
                yield return Tap(true);
                Assert.AreEqual(needed - 1, e.health);
                // #217: a hit shakes the camera, which is home again before the tank is drawn.
                Assert.True(view.Shaking, "the camera shakes");
                e.angle = e.arcAt > 90 ? 20 : 160;
                yield return Capture("EelRing2Phone",848,477);
                yield return Tap(false);
                Assert.AreEqual(needed, e.health, "a mistimed tap starts over");
                yield return Capture("EelMissPhone",848,477);
                for (int i = 0; i < needed - 1; i++) yield return Tap(true);
                Assert.AreEqual(EelPhase.Coiled, e.Phase);
                e.angle = e.arcAt > 90 ? 20 : 160;
                yield return Capture("EelRing3Phone",848,477);
                yield return Tap(true);
                Assert.AreEqual(EelPhase.Leaving, e.Phase);
                yield return null;
                Assert.AreEqual("EelshadeStartled", view.EelPose);
                Assert.False(view.TimingShown);
                Assert.AreEqual(cues + 1, game.Sound.EelCues, "and so does the release");
                Assert.Greater(ring.color.a, bright * .5f, "the ring is back");
                foreach (var pellet in State.food) Assert.False(pellet.active, "a tap on the eel never drops food");
                Assert.AreEqual(balance, State.balance);
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
            }
        }

        // #217: the shake moves only the picture, dies out by itself, and Reduced motion turns it off.
        [UnityTest] public IEnumerator AHitShakesTheCameraBriefly()
        {
            var lens = Camera.main;
            var home = lens.transform.localPosition;
            float size = lens.orthographicSize, far = 0;
            Vector2 at = view.ToScreen(new Vector2(3, 1));
            view.Shake(TankView.BigShake, true);
            Assert.False(view.Shaking, "reduced motion");
            view.Shake(TankView.BigShake, false);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime)
            {
                yield return null;
                far = Mathf.Max(far, view.ShakeOffset);
                Assert.AreEqual(0, (view.ToScreen(new Vector2(3, 1)) - at).magnitude, .01f, "taps stay put");
            }
            Assert.False(view.Shaking);
            Assert.Greater(far + view.LargestShake, .02f, "it moved");
            Assert.Less(view.LargestShake, .25f);
            Assert.AreEqual(home, lens.transform.localPosition);
            Assert.AreEqual(size, lens.orthographicSize);
        }

        // #214: with a camera hole on either side, everything to tap or read stays clear of it, on every screen.
        [UnityTest] public IEnumerator EverythingStaysInTheSafeArea()
        {
            CoveGame.Mode = GameMode.Adventure;
            CoveGame.Launched = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            CoveGame.Launched = true;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var problems = new System.Collections.Generic.List<string>();
            const int w = 1040, h = 480;
            // A 2340 x 1080 phone with a 136 pixel cut-out, turned either way.
            var areas = new[] { new Rect(.058f, 0, .942f, 1), new Rect(0, 0, .942f, 1) };
            var corners = new Vector3[4];

            IEnumerator Look(string screen)
            {
                foreach (var area in areas)
                {
                    string side = area.x > 0 ? "left" : "right";
                    view.SafeAreaOverride = area;
                    yield return Capture($"Safe{screen}{side}", w, h, () =>
                    {
                        var canvas = Object.FindFirstObjectByType<Canvas>();
                        // The cards take their size when the screen opens: open it again at this one.
                        if (hud.AtStart) hud.ShowStart(true, new bool[GameModes.Count], true, true);
                        Canvas.ForceUpdateCanvases();
                        int seen = 0;
                        foreach (var part in canvas.GetComponentsInChildren<Component>())
                        {
                            if (part is not Selectable && part is not Text || part.name == "Water") continue;
                            if (part is Text text && (!text.enabled || string.IsNullOrEmpty(text.text))) continue;
                            bool hidden = false;
                            foreach (var group in part.GetComponentsInParent<CanvasGroup>())
                            {
                                hidden |= group.alpha == 0;
                                if (group.ignoreParentGroups) break;
                            }
                            if (hidden) continue;
                            seen++;
                            ((RectTransform)part.transform).GetWorldCorners(corners);
                            float left = canvas.worldCamera.WorldToViewportPoint(corners[0]).x, right = canvas.worldCamera.WorldToViewportPoint(corners[2]).x;
                            if (left < area.xMin - .001f || right > area.xMax + .001f)
                                problems.Add($"{screen}, hole {side}: {part.transform.parent.name}/{part.name} spans {left:0.000} to {right:0.000}");
                        }
                        Assert.Greater(seen, 2, screen);
                    });
                }
                view.SafeAreaOverride = null;
            }

            Assert.True(hud.AtStart);
            yield return Look("Start");
            game.Choose(GameMode.Adventure);
            yield return null;
            State.goals |= 7;
            State.balance = 5000;
            yield return null;
            yield return Look("Tank");
            game.ShowUpgrades(true);
            yield return null;
            yield return Look("Shop");
            game.ShowUpgrades(false);
            hud.ShowMissionList(true);
            yield return null;
            yield return Look("Goals");
            hud.ShowMissionList(false);
            game.Pause(true);
            yield return null;
            yield return Look("Pause");
            GameObject.Find("Settings").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return Look("Settings");
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        // #85: Koro waddles to a coin, stretches for it, breathes and ducks while idle, and keeps still in Reduced motion.
        [UnityTest] public IEnumerator KoroWalksGrabsAndRests()
        {
            var sim = game.Simulation;
            if (!sim.Ecosystem) Assert.Ignore("Ecosystem experiment only");
            sim.EncountersEnabled = false;
            State.koro = true;
            State.koroX = -5;
            yield return null;
            var koro = view.transform.Find("Koro");
            void Coin(float x) => State.coins[0] = new Drop
                { active = true, pickupId = ++State.lastPickup, pos = new Vector2(x, -3), floor = .1f, age = 5 };
            // Coins of the starting Goldie would call Koro away.
            void Calm() { foreach (var f in State.fish) { f.production = 0; f.fullness = 1; } }

            foreach (bool still in new[] { false, true })
            {
                State.reducedMotion = still;
                for (int i = 0; i < State.coins.Length; i++) State.coins[i].active = false;
                int picked = State.koroPickups;
                Coin(State.koroX < 0 ? 3 : -5);
                float low = 0, high = 0, tallest = 1, flattest = 1;
                var poses = new System.Collections.Generic.HashSet<string>();
                bool shot = false, grabbed = false;
                for (float t = 0; t < 9 && State.koroPickups == picked; t += Time.unscaledDeltaTime)
                {
                    Calm();
                    yield return null;
                    float z = Mathf.DeltaAngle(0, koro.localEulerAngles.z);
                    low = Mathf.Min(low, z);
                    high = Mathf.Max(high, z);
                    Assert.AreEqual(view.ToScreen(new Vector2(State.koroX, -3)).x,
                        Object.FindFirstObjectByType<Canvas>().worldCamera.WorldToScreenPoint(koro.position).x, 1, "drawn where the rules say");
                    poses.Add(view.KoroPose);
                    if (still || shot || t < 1) continue;
                    shot = true;
                    // A frame between two steps of the rules lowers it a little.
                    Assert.Greater(view.KoroWalking, .7f);
                    yield return Capture("KoroWalkPhone",848,477);
                }
                Assert.AreEqual(picked + 1, State.koroPickups);
                for (float t = 0; t < .5f; t += Time.unscaledDeltaTime)
                {
                    Calm();
                    yield return null;
                    tallest = Mathf.Max(tallest, koro.localScale.y);
                    flattest = Mathf.Min(flattest, koro.localScale.y);
                    poses.Add(view.KoroPose);
                    if (!still && !grabbed && t > .15f)
                    {
                        grabbed = true;
                        yield return Capture("KoroGrabPhone",848,477);
                    }
                }
                if (still)
                {
                    CollectionAssert.AreEquivalent(new[] { "Koro" }, poses, "the plain picture");
                    Assert.AreEqual(0, high - low, 1e-3f);
                    Assert.AreEqual(1, tallest, 1e-3f);
                    Assert.AreEqual(1, flattest, 1e-3f);
                    continue;
                }
                Assert.Greater(high - low, 6, "a visible waddle");
                CollectionAssert.IsSubsetOf(new[] { "KoroStepA", "KoroStepB", "KoroGrab" }, poses);
                CollectionAssert.DoesNotContain(poses, "KoroTuck");
                Assert.Greater(tallest, 1.1f);
                Assert.Less(flattest, .9f);
                bool tucked = false;
                var glances = new System.Collections.Generic.List<string>();
                for (float t = 0; t < 7.5f; t += Time.unscaledDeltaTime)
                {
                    Calm();
                    yield return null;
                    string idlePose = view.KoroPose;
                    if (idlePose != "KoroTuck" && (glances.Count == 0 || glances[glances.Count - 1] != idlePose))
                        glances.Add(idlePose);
                    if (tucked || view.KoroPose != "KoroTuck") continue;
                    tucked = true;
                    yield return Capture("KoroDuckPhone",848,477);
                }
                Assert.True(tucked, "now and then a tuck into the shell");
                CollectionAssert.AreEqual(new[] { "Koro", "KoroLeftUp", "KoroBoth", "KoroRightOut", "Koro" }, glances);
                Assert.Less(view.KoroWalking, .01f);
            }
        }

        // #85: Lumi's tentacles and Bloo's tail move on their own, and hold still under Reduced motion.
        [UnityTest] public IEnumerator LumiAndBlooMoveTheirLooseParts()
        {
            var sim = game.Simulation;
            if (!sim.Ecosystem) Assert.Ignore("Ecosystem experiment only");
            sim.EncountersEnabled = false;
            State.lumi = State.bloo = true;
            State.lumiPos = new Vector2(-1, 0);
            State.blooPos = new Vector2(2, 0);
            var lumi = view.transform.Find("Lumi").GetComponent<SpriteRenderer>();
            for (int shot = 0; shot < 3; shot++)
            {
                // The Goldie, and Bloo who guards it, stay well below Lumi.
                for (float t = 0; t < .5f; t += Time.unscaledDeltaTime)
                {
                    State.fish[0].pos = State.fish[0].goal = new Vector2(-5 + shot, -2);
                    yield return null;
                }
                Assert.Greater(view.LumiSwing, .02f);
                Assert.Greater(view.BlooSwing, .02f);
                yield return Capture("Sway" + shot,1600,900);
            }
            Assert.AreEqual("AquaHaven/Creature sway", lumi.sharedMaterial.shader.name);
            Assert.True(lumi.sharedMaterial.shader.isSupported);
            State.reducedMotion = true;
            yield return null;
            yield return null;
            Assert.AreEqual(0, view.LumiSwing);
            Assert.AreEqual(0, view.BlooSwing);
        }

        // #194: the Forgotten Kingdom shows its own painting, goals and pieces, and its shop row names what Koro gains.
        [UnityTest] public IEnumerator ForgottenKingdomIsATankOfItsOwn()
        {
            CoveGame.Mode = GameMode.Kingdom;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            yield return null;
            Assert.AreEqual("ForgottenKingdomPlate", view.transform.Find("SunlitCove").GetComponent<SpriteRenderer>().sprite.name);
            Assert.AreEqual(0, view.PlantsShown, "it starts in ruins");
            StringAssert.StartsWith("Own 3 Goldies | ", hud.MissionPillText);
            yield return Capture("KingdomBare",848,477);
            State.goals |= 1 << 1;
            State.lumi = State.koro = true;
            State.chomper.count = 1;
            State.chomper.nextIn = 1e6f;
            State.balance = 3000;
            yield return null;
            hud.PressUpgrades();
            yield return null;
            hud.PressUpgradeTab(4);
            Assert.AreEqual("Restore the palace | 1/3 Shell gate: Koro +20% speed | 120", hud.UpgradeRowText(0));
            for (int i = 0; i < 3; i++) hud.PressUpgradeBuy(0);
            Assert.AreEqual("Restore the palace | Fully restored: Koro +60% speed | Done", hud.UpgradeRowText(0));
            hud.PressUpgradeClose();
            for (float t = 0; t < 2.5f && (view.ReefGrowing || t < .1f); t += Time.unscaledDeltaTime) yield return null;
            Assert.AreEqual(3, view.PlantsShown);
            yield return Capture("KingdomRestored",848,477);
            game.Home();
            yield return null;
            yield return Capture("StartFourPhone",848,477);
        }

        // #196: Reefcrab shuts Koro's shortcut. His claws come loose one by one and grab again; breaking his grip drives him off.
        // #209: he grabs a passing Goldie. A ring and hit marks show it, three taps free it, and too slow loses it.
        [UnityTest] public IEnumerator ReefcrabGrabsAPassingGoldie()
        {
            CoveGame.Mode = GameMode.Kingdom;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var sim = game.Simulation;
            State.goals |= 3;
            State.chomper.count = 1;
            State.chomper.nextIn = 1e6f;
            State.koro = true;
            State.reefLevel = 3;
            State.koroPassages = 1;
            State.balance = 1000;
            while (State.fish.Count < 3) Assert.True(sim.Buy());
            var c = sim.Crab;
            c.phase = (int)CrabPhase.Gripping;
            c.count = 1; // the first visit has a lesson of its own
            c.grabIn = 100;
            yield return null;
            var fish = State.fish[1];
            foreach (var f in State.fish) { f.fullness = 1; f.stage = 1; f.pos = f.goal = new Vector2(-5 + f.id, 1); }
            fish.pos = sim.GateAt + Vector2.left * 1.5f;
            c.grabIn = 0;
            for (int i = 0; i < 60 && c.held == 0; i++) yield return null;
            Assert.AreEqual(2, c.held);
            yield return new WaitForSecondsRealtime(.4f);
            Assert.True(view.CatchShown);
            Assert.AreEqual("He's got a Goldie! Hit that claw 3 times", GameObject.Find("Hint").GetComponentInChildren<Text>().text);
            yield return Capture("CrabGrabPhone",848,477);
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return null;
                yield return null;
                c.crushIn = 3;
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(c.heldBy)));
                Assert.AreEqual(1, c.pried);
                c.crushIn = 1.5f;
                yield return Capture("CrabGrabHitPhone",848,477);
                yield return null;
                yield return null;
                c.crushIn = 3;
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(c.heldBy)));
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(c.heldBy)));
                Assert.AreEqual(0, c.held);
                Assert.AreEqual(3, State.fish.Count, "rescued");
                yield return null;
                Assert.False(view.CatchShown);
                foreach (var pellet in State.food) Assert.False(pellet.active, "a tap on him never drops food");

                fish.scared = 0;
                fish.pos = sim.GateAt + Vector2.left * 1.5f;
                c.left = c.grabIn = 0;
                for (int i = 0; i < 60 && c.held == 0; i++) yield return null;
                Assert.AreEqual(2, c.held);
                c.crushIn = .05f;
                for (int i = 0; i < 60 && State.fish.Count == 3; i++) yield return null;
                Assert.AreEqual(2, State.fish.Count);
                yield return null;
                Assert.AreEqual(1, view.Dying);
                // #98: knocked back and gone in bubbles, with a cue of its own, once.
                Assert.True(view.FirstDying.Crushed);
                Assert.AreEqual(1, game.Sound.EnemyLossCues);
                Assert.True(Object.FindFirstObjectByType<CoveHud>().FishLossShowing);
                Assert.AreEqual("Reefcrab got a Goldie", GameObject.Find("Hint").GetComponentInChildren<Text>().text);
                Assert.AreEqual(CrabPhase.Gripping, c.Phase, "and he stays");
                for (int i = 0; i < 200 && view.LossBubblesShown < 6; i++) yield return null;
                Assert.GreaterOrEqual(view.LossBubblesShown, 6);
                Assert.False(view.FirstDying && view.FirstDying.BellyUp, "not the starvation death");
                yield return Capture("CrabLossPhone",848,477);
                yield return new WaitForSecondsRealtime(1.1f);
                yield return null;
                Assert.Zero(view.Dying + view.LossBubblesShown, "all gone");
                Assert.AreEqual(1, game.Sound.EnemyLossCues);

                // Reduced motion: only the short fade, with the same cue.
                State.reducedMotion = true;
                State.fish[0].scared = 0;
                State.fish[0].pos = sim.GateAt + Vector2.left * 1.5f;
                c.left = c.right = c.grabIn = 0;
                for (int i = 0; i < 60 && c.held == 0; i++) yield return null;
                c.crushIn = .05f;
                for (int i = 0; i < 60 && State.fish.Count == 2; i++) yield return null;
                yield return null;
                Assert.AreEqual(1, State.fish.Count);
                Assert.AreEqual(2, game.Sound.EnemyLossCues);
                Assert.Zero(view.LossBubblesShown);
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        [UnityTest] public IEnumerator ReefcrabGripsTheGateUntilBothClawsLetGo()
        {
            CoveGame.Mode = GameMode.Kingdom;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var sim = game.Simulation;
            State.goals |= 7; // the restored palace too, so no goal window pauses the visit
            State.chomper.count = 1;
            State.chomper.nextIn = 1e6f;
            State.koro = true;
            State.reefLevel = 3;
            State.koroPassages = 1;
            yield return null;
            Assert.IsNull(view.CrabPose);
            Assert.True(sim.ShortcutOpen);
            var tuning = ScriptableObject.CreateInstance<CoveBalance>();
            var c = sim.Crab;
            c.phase = (int)CrabPhase.Approaching;
            c.timer = 1.8f;
            yield return null;
            Assert.AreEqual("ReefcrabWalk", view.CrabPose);
            Assert.False(view.CrabRingShown);
            yield return Capture("CrabWalkPhone",848,477);
            c.timer = tuning.CrabApproach - tuning.CrabWindup * .5f;
            yield return null;
            Assert.True(view.CrabRingShown, "a ring closes on the gate");
            Assert.True(sim.ShortcutOpen, "nothing is shut yet");
            yield return Capture("CrabWindupPhone",848,477);
            for (float t = 0; t < 4 && c.Phase != CrabPhase.Gripping; t += Time.unscaledDeltaTime) yield return null;
            yield return null;
            Assert.AreEqual("ReefcrabBoth", view.CrabPose);
            c.grabIn = 100; // his grab has its own test
            Assert.False(sim.ShortcutOpen);
            int cues = game.Sound.CrabCues;
            Assert.Greater(cues, 0, "the grip has a cue");
            // #349: dots over each claw say how many hits it still takes, and a ring says which one to hit.
            Assert.AreEqual(sim.CrabGrips, view.ClawPips(-1));
            Assert.AreEqual(sim.CrabGrips, view.ClawPips(1));
            Assert.Zero(view.ClawPipsLit(-1) + view.ClawPipsLit(1));
            Assert.True(view.ClawRingShown(-1) && view.ClawRingShown(1));
            yield return Capture("CrabGripPhone",848,477);
            yield return Capture("CrabGripWide",1060,477);
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                int balance = State.balance;
                yield return null;
                Assert.Less(view.ToScreen(sim.CrabClaw(1)).x, Screen.safeArea.xMax - 10, "his right claw is in reach");
                c.timer = 0;
                yield return Click(mouse,view.ToScreen(sim.CrabPos));
                Assert.True(c.LeftHolds && c.RightHolds, "his body is not the target");
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(1)));
                Assert.Greater(c.right, 0);
                c.right = 1;
                yield return null;
                Assert.AreEqual("ReefcrabLeft", view.CrabPose);
                Assert.AreEqual(1, view.ClawPipsLit(1), "the hit counts on that claw");
                Assert.Zero(view.ClawPipsLit(-1));
                c.right = .5f;
                yield return null;
                yield return Capture("CrabOneClawPhone",848,477);
                c.right = .001f;
                for (float t = 0; t < 1 && !c.RightHolds; t += Time.unscaledDeltaTime) yield return null;
                yield return null;
                Assert.AreEqual("ReefcrabBoth", view.CrabPose, "too slow: it grabs again");
                Assert.Zero(view.ClawPipsLit(1), "and its dot goes out");
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(1)));
                c.right = 5;
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(-1)));
                yield return null;
                Assert.AreEqual(1, c.broken);
                Assert.True(view.ClawPipsLit(-1) == 1 && view.ClawPipsLit(1) == 1, "both dots stay");
                c.stagger = .4f;
                yield return Capture("CrabPairPhone",848,477);
                c.stagger = .001f;
                for (float t = 0; t < 1 && !c.RightHolds; t += Time.unscaledDeltaTime) yield return null;
                yield return null;
                Assert.AreEqual(1, view.ClawPipsLit(1), "still there when he holds on again");
                cues = game.Sound.CrabCues;
                c.broken = tuning.CrabGrips - 1;
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(1)));
                c.right = 5;
                yield return Click(mouse,view.ToScreen(sim.CrabClaw(-1)));
                Assert.AreEqual(CrabPhase.Leaving, c.Phase);
                yield return null;
                Assert.AreEqual("ReefcrabStartled", view.CrabPose);
                Assert.AreEqual(sim.CrabGrips, view.ClawPipsLit(-1), "all of them");
                Assert.AreEqual(cues + 1, game.Sound.CrabCues, "and so does the release");
                Assert.True(sim.ShortcutOpen);
                foreach (var pellet in State.food) Assert.False(pellet.active, "a tap on him never drops food");
                Assert.AreEqual(balance, State.balance);
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
                Object.DestroyImmediate(tuning);
            }
        }

        // #321: his first visit is taught claw by claw, and "How to play" has him too.
        [UnityTest] public IEnumerator ReefcrabsFirstVisitIsTaught()
        {
            CoveGame.Mode = GameMode.Kingdom;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var sim = game.Simulation;
            State.goals |= 7;
            State.chomper.count = State.drivenOff = 1;
            State.chomper.nextIn = 1e6f;
            State.koro = true;
            State.reefLevel = 1;
            State.fish[0].fullness = 1;
            var c = sim.Crab;
            c.phase = (int)CrabPhase.Approaching;
            yield return null;
            yield return null;
            StringAssert.StartsWith("Reefcrab wants the shell gate!", hud.LessonText);
            c.phase = (int)CrabPhase.Gripping;
            c.grabIn = 100;
            yield return null;
            yield return null;
            Assert.AreEqual("Hit one claw, then the other right away. 3 more times and he flees", hud.LessonText);
            yield return Capture("CrabLessonPhone",848,477);
            c.left = 5;
            yield return null;
            yield return null;
            StringAssert.StartsWith("Quick, the other claw", hud.LessonText);
            c.count = 1;
            yield return null;
            yield return null;
            Assert.False(hud.LessonShowing, "once is enough");
            hud.ShowHelp(true);
            yield return null;
            yield return Capture("HelpReefcrabPhone",848,477);
        }

        // #194: restoring Emerald Forest opens the way to the Forgotten Kingdom.
        [UnityTest] public IEnumerator RestoringTheForestOpensTheKingdom()
        {
            CoveGame.KingdomOpen = false;
            CoveGame.Mode = GameMode.Forest;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            State.balance = 1000000;
            while (game.Simulation.Buy()) { }
            foreach (var f in State.fish) f.stage = 2;
            State.reefLevel = 3;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            for (float t = 0; t < 2 && !hud.WinShowing; t += Time.unscaledDeltaTime) yield return null;
            Assert.True(hud.WinShowing);
            Assert.True(CoveGame.KingdomOpen);
            var next = GameObject.Find("Next tank").GetComponent<Button>();
            yield return Capture("WinOpensKingdomPhone",848,477);
            next.onClick.Invoke();
            Assert.True(hud.OnwardShowing);
            Assert.NotNull(GameObject.Find("Onward"));
            yield return Capture("OnwardKingdomPhone",848,477);
            GameObject.Find("Dive in!").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual(GameMode.Kingdom, CoveGame.Mode);
            CoveGame.KingdomOpen = false;
        }

        // #255: from the visit on which a visitor is fierce, it wears its stronger look.
        [UnityTest] public IEnumerator FierceVisitorsLookStronger()
        {
            CoveGame.Mode = GameMode.Kingdom;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var sim = game.Simulation;
            sim.Paused = true;
            State.lumi = true;
            State.lumiPos = new Vector2(-3.5f, .8f);
            State.fish[0].pos = new Vector2(1, 2);
            foreach (int visits in new[] { 0, 5 })
            {
                State.chomper.count = State.eel.count = State.crab.count = visits;
                State.chomper.phase = (int)ChomperPhase.Active;
                State.chomper.health = sim.ChomperHealth;
                State.chomper.pos = new Vector2(1.5f, -.4f);
                State.eel.phase = (int)EelPhase.Coiled;
                State.eel.pos = State.lumiPos;
                State.crab.phase = (int)CrabPhase.Gripping;
                yield return null;
                yield return null;
                yield return Capture(visits == 0 ? "VisitorsPhone" : "VisitorsFiercePhone",1067,480);
                // The Kingdom starts Chomper at the power of a third visit, so he is fierce there from the first.
                Assert.AreEqual("StrongChomper", view.ChomperLook);
                Assert.AreEqual(visits == 0 ? "EelshadeCoil" : "StrongEelshadeCoil", view.EelPose);
                StringAssert.StartsWith(visits == 0 ? "Reefcrab" : "StrongReefcrab", view.CrabPose);
            }
        }

        // #279: two Chompers, each with his own body, pips and loot badge; when one flees the other hunts on.
        [UnityTest] public IEnumerator APairOfChompersIsDrawnApart()
        {
            CoveGame.Mode = GameMode.Forest;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var sim = game.Simulation;
            sim.Paused = true;
            State.fish[0].pos = new Vector2(0, 1);
            State.chomper.count = 4;
            var places = new[] { new Vector2(-3.5f, 0), new Vector2(3.5f, -.6f) };
            var both = new[] { State.chomper, State.mate };
            for (int i = 0; i < 2; i++)
            {
                both[i].phase = (int)ChomperPhase.Active;
                both[i].full = both[i].health = 10 - i;
                both[i].pos = places[i];
                both[i].loot = 30 + 15 * i;
            }
            yield return null;
            yield return null;
            Assert.AreEqual(2, view.ChompersShown);
            Assert.AreEqual(10, view.ChomperPipsFilled);
            yield return Capture("ChomperPairPhone",1067,480);
            sim.Paused = false;
            both[0].health = 1;
            Assert.True(sim.HitChomper(both[0].pos));
            sim.Paused = true;
            yield return null;
            Assert.AreSame(both[1], sim.Chomper);
            Assert.AreEqual(9, view.ChomperPipsFilled, "the pips of the one still here");
            Assert.AreEqual("3", hud.LootBadgeText);
            Assert.AreEqual("One down, one to go!", hud.Notice);
            yield return Capture("ChomperOneLeftPhone",1067,480);
        }

        // #272: coins taken together each show what they paid, also from the same spot.
        [UnityTest] public IEnumerator EveryCoinShowsItsOwnReward()
        {
            CoveGame.Mode = GameMode.Cove;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var places = new[] { new Vector2(-1, 0), new Vector2(-1, 0), new Vector2(-.6f, .1f), new Vector2(2, 0) };
            for (int i = 0; i < places.Length; i++)
                State.coins[i] = new Drop { active = true, pos = places[i], pickupId = ++State.lastPickup };
            Assert.True(game.Collect(view.ToScreen(new Vector2(-2, 0)), view.ToScreen(new Vector2(3, 0))));
            Assert.AreEqual(places.Length, hud.RewardsShowing);
            yield return Capture("RewardsPhone",1067,480);
            yield return new WaitForSecondsRealtime(1);
            Assert.AreEqual(0, hud.RewardsShowing);
        }

        // #274: every keepsake fits the light of the aquarium it stands in.
        [UnityTest] public IEnumerator KeepsakesBelongInEveryAquarium()
        {
            foreach (var mode in new[] { GameMode.Forest, GameMode.Kingdom, GameMode.Adventure })
            {
                CoveGame.Mode = mode;
                yield return SceneManager.LoadSceneAsync("SunlitCove");
                yield return null;
                game = Object.FindFirstObjectByType<CoveGame>();
                view = Object.FindFirstObjectByType<TankView>();
                game.Simulation.Paused = true;
                State.fish[0].stage = 1;
                foreach (int which in new[] { 0, 2, 5 })
                {
                    view.Keepsake = which;
                    State.keepsakeIn = which == 2 ? 20 : 0;
                    State.reefLevel = which == 5 ? AquariumSimulation.ReefStageCount : 0;
                    yield return null;
                    yield return null;
                    // The restored plants grow back only while the game runs.
                    game.Simulation.Paused = which != 5;
                    if (which == 5) yield return new WaitForSecondsRealtime(2);
                    Assert.AreEqual(which != 2, view.KeepsakeShines);
                    yield return Capture("Keepsake" + mode + which,1067,480);
                }
            }
        }

        // #254: the shell comes with the first aquarium, opens once a day, and its gift shows in the next aquarium entered.
        [UnityTest] public IEnumerator TheDailyShellGivesAKeepsakeAndCoins()
        {
            CoveGame.Mode = GameMode.Adventure;
            CoveGame.Launched = false;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.False(hud.ShellOffered, "not before the first aquarium");
            hud.ShowStart(true, new[] { true, true, false, false }, true, true);
            Assert.True(hud.ShellOffered);
            // #300: the time to beat stands on the cards of restored aquariums.
            game.Best.Record(GameMode.Adventure, 3600 + 25 * 60);
            game.Best.Record(GameMode.Forest, 48 * 60 + 12);
            hud.ShowStart(true, new[] { true, true, false, false }, true, true);
            StringAssert.Contains("Continue    ·    Best 1h 25m", string.Join("|", System.Array.ConvertAll(
                GameObject.Find("Adventure mode").GetComponentsInChildren<Text>(), t => t.text)));
            yield return Capture("StartBestPhone",1067,480);
            yield return Capture("StartBestNarrow",640,480);
            GameObject.Find("Daily shell").GetComponent<Button>().onClick.Invoke();
            Assert.True(hud.ShellShowing);
            int before = State.balance;
            GameObject.Find("Open it!").GetComponent<Button>().onClick.Invoke();
            yield return Capture("ShellOpeningPhone",1067,480);
            Assert.Null(GameObject.Find("Open it!"), "once a day");
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Capture("ShellOpenPhone",1067,480);
            Assert.AreEqual(1, game.Shell.Found);
            GameObject.Find("Got it").GetComponent<Button>().onClick.Invoke();
            Assert.False(hud.ShellShowing);
            yield return Capture("ShellTomorrowPhone",1067,480);
            yield return Capture("ShellTomorrowNarrow",640,480);
            game.Choose(GameMode.Adventure);
            yield return null;
            Assert.AreEqual(before + DailyShell.Gift, State.balance);
            Assert.True(GameObject.Find("Keepsake").GetComponent<SpriteRenderer>().enabled);
            // #271: it glows, a tap uses it, and it rests before the next one.
            State.fish[0].stage = 1;
            yield return null;
            if (hud.MissionShowing) game.ContinueMission();
            yield return null;
            Assert.True(view.KeepsakeShines);
            yield return Capture("ShellTankPhone",1067,480);
            yield return null;
            Assert.False(game.TapKeepsake(view.ToScreen(new Vector2(-3, 0))), "a tap elsewhere is not for it");
            Assert.True(game.TapKeepsake(view.ToScreen(view.KeepsakeAt)));
            Assert.True(game.Simulation.LanternLit);
            yield return null;
            yield return Capture("KeepsakeLitPhone",1067,480);
            yield return null;
            State.lantern = 0;
            yield return null;
            Assert.False(view.KeepsakeShines);
            Assert.True(game.TapKeepsake(view.ToScreen(view.KeepsakeAt)), "never food by accident");
            yield return Capture("KeepsakeRestPhone",1067,480);
            game.Home();
            yield return null;
            game.ShowKeepsake(0);
            yield return null;
            Assert.Null(System.Array.Find(Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None), r => r.name == "Keepsake" && r.enabled), "put away");
        }

        // #253: the last aquarium ends with all three together.
        [UnityTest] public IEnumerator RestoringTheKingdomEndsTheJourney()
        {
            CoveGame.Mode = GameMode.Kingdom;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            hud.ShowWin(true);
            GameObject.Find("Next tank").GetComponent<Button>().onClick.Invoke();
            Assert.True(hud.OnwardShowing);
            yield return Capture("OnwardEndPhone",848,477);
            yield return Capture("OnwardEndLong",1067,480);
            yield return Capture("OnwardEndNarrow",640,480);
            GameObject.Find("Onward").GetComponentInChildren<Button>().onClick.Invoke();
            Assert.False(hud.OnwardShowing || hud.WinShowing, "back in the tank");
        }

        // #166: restoring the Sunlit Cove Adventure opens the way to the forest from the win screen.
        [UnityTest] public IEnumerator RestoringTheCoveOpensEmeraldForest()
        {
            CoveGame.ForestOpen = false;
            CoveGame.Mode = GameMode.Adventure;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            // #300: slower than the best time, so the win screen shows the time to beat instead.
            State.playTime = 50 * 60;
            game.Best.Record(GameMode.Adventure, 45 * 60);
            State.balance = 1000000;
            while (game.Simulation.Buy()) { }
            foreach (var f in State.fish) f.stage = 2;
            State.reefLevel = 3;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            for (float t = 0; t < 2 && !hud.WinShowing; t += Time.unscaledDeltaTime) yield return null;
            Assert.True(hud.WinShowing);
            Assert.True(CoveGame.ForestOpen);
            Assert.False(game.NewBest);
            StringAssert.Contains("Best 45m 00s", string.Join("|", System.Array.ConvertAll(
                GameObject.Find("You win").GetComponentsInChildren<Text>(), t => t.text)));
            yield return Capture("WinOpensForestPhone",848,477);
            GameObject.Find("Next tank").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Stay here").GetComponent<Button>().onClick.Invoke();
            Assert.False(hud.OnwardShowing);
            Assert.True(hud.WinShowing, "back to the win screen");
            GameObject.Find("Next tank").GetComponent<Button>().onClick.Invoke();
            yield return Capture("OnwardForestPhone",848,477);
            GameObject.Find("Dive in!").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual(GameMode.Forest, CoveGame.Mode);
            Assert.False(Object.FindFirstObjectByType<CoveHud>().AtStart, "straight into the new tank");
            CoveGame.ForestOpen = false;
        }

        // #326: research starts on the start screen, goes on by the clock, and what it finds joins the aquariums.
        sealed class FakeNotices : INotices
        {
            public int Asked;
            public string Planned;
            public long Seconds;
            public void Ask() => Asked++;
            public void Plan(string channel, string title, string text, long seconds)
            {
                Planned = title + " | " + text;
                Seconds = seconds;
            }
            public void Cancel() => Planned = null;
        }

        [UnityTest] public IEnumerator ResearchBringsTulaAfterAWait()
        {
            var phone = new FakeNotices();
            CoveGame.Notices = phone;
            CoveGame.ClockAhead = 0;
            CoveGame.Mode = GameMode.Adventure;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            hud.ShowStart(true, new bool[4], false, false);
            yield return null;
            Assert.False(hud.ResearchOffered, "a new player starts with the game itself");
            hud.ShowStart(true, new[] { false, true, false, false }, true, false);
            yield return null;
            yield return null;
            Assert.True(hud.ResearchOffered);
            State.balance = 149;
            yield return null;
            Assert.False(hud.ResearchDotShowing, "nothing it can pay for");
            hud.ShowResearch(true);
            hud.PressResearch();
            yield return null;
            Assert.False(game.Research.Running);
            Assert.Zero(phone.Asked, "nothing started, nothing to ask");
            Assert.Null(phone.Planned);
            Assert.AreEqual(149, State.balance);
            StringAssert.StartsWith("Not enough coins in Sunlit Cove", hud.ResearchWords);
            yield return Capture("ResearchDearPhone",848,477);
            hud.ShowResearch(false);
            // #353: another aquarium can pay, and the window says so.
            string folder = System.IO.Path.Combine(Application.temporaryCachePath, "payers");
            System.IO.Directory.CreateDirectory(folder);
            foreach (var (tank, coins) in new[] { (GameMode.Cove, 80), (GameMode.Forest, 1240), (GameMode.Kingdom, 12500) })
                Assert.True(new TankStore(folder, Experiment.Ecosystem, tank).Save(new TankState { balance = coins }));
            game.ReadPurses(folder);
            yield return null;
            Assert.True(hud.ResearchDotShowing, "some aquarium can pay");
            hud.ShowResearch(true);
            yield return null;
            Assert.AreEqual(4, hud.PayersShown);
            Assert.AreEqual(GameMode.Kingdom, game.Payer, "the richest, when the last one played cannot pay");
            StringAssert.StartsWith("Works in all your aquariums", hud.ResearchWords);
            yield return Capture("ResearchPayersPhone",848,477);
            hud.PressPayer(GameMode.Cove);
            hud.PressResearch();
            yield return null;
            Assert.False(game.Research.Running);
            StringAssert.StartsWith("Not enough coins in Relaxed Cove", hud.ResearchWords);
            hud.PressPayer(GameMode.Forest);
            Assert.AreEqual(GameMode.Forest, game.Payer);
            hud.ShowResearch(false);
            System.IO.Directory.Delete(folder, true);
            game.ReadPurses(null);
            State.balance = 9000;
            yield return null;
            Assert.True(hud.ResearchDotShowing, "something to start");
            Assert.AreEqual(GameObject.Find("Cove mode").transform.Find("Face").GetComponent<Image>().color,
                GameObject.Find("Research").transform.Find("Face").GetComponent<Image>().color, "like its neighbours");
            yield return Capture("StartResearchPhone",848,477);
            hud.ShowResearch(true);
            yield return null;
            Assert.AreEqual("Slow currents | Coins stay on the sand 50% longer | Start: 20 min", hud.StudyText(0));
            StringAssert.EndsWith("| 8 h", hud.StudyText(2));
            Assert.AreEqual("150", hud.StudyPrice(0));
            Assert.AreEqual("1,000", hud.StudyPrice(2));
            yield return Capture("ResearchPhone",848,477);
            hud.PressResearch();
            yield return null;
            Assert.False(hud.ResearchDotShowing);
            Assert.AreEqual(8850, State.balance, "paid by the aquarium played last, as it can");
            Assert.AreEqual(1, phone.Asked);
            Assert.AreEqual("Research ready! | Slow currents \u00b7 Tap to collect", phone.Planned);
            Assert.That(phone.Seconds, Is.InRange(1190, 1200));
            Assert.Null(hud.StudyPrice(0), "already paid");
            StringAssert.IsMatch("^Slow currents .* (20:00|19:5\\d)$", hud.ResearchLabel);
            CoveGame.ClockAhead += 5;
            yield return null;
            StringAssert.IsMatch("^Slow currents .* 19:5\\d$", hud.ResearchLabel);
            StringAssert.IsMatch("19:5\\d$", hud.StudyText(0));
            yield return Capture("ResearchRunningPhone",848,477);
            for (int i = 0; i < 3; i++)
            {
                if (!game.Research.Running) hud.PressResearch();
                CoveGame.ClockAhead += Research.Minutes[i] * 60 + 1;
                yield return null;
                Assert.True(hud.ResearchDotShowing);
                if (i == 1) yield return Capture("ResearchReadyPhone",848,477);
                Assert.NotNull(phone.Planned);
                hud.PressResearch();
                Assert.Null(phone.Planned, "collected");
            }
            Assert.AreEqual(3, game.Research.Done);
            Assert.AreEqual(3, game.Simulation.Studied);
            hud.PressResearch();
            CoveGame.ClockAhead += 3 * 3600 + 60 * 25;
            Words.Language = Language.Spanish;
            yield return null;
            yield return Capture("ResearchSpanishPhone",848,477);
            Words.Language = Language.English;
            hud.ShowResearch(false);
            hud.ShowStart(false, new bool[4], true, false);
            game.Simulation.Paused = false;
            view = Object.FindFirstObjectByType<TankView>();
            bool dug = false;
            game.Simulation.TulaFound += _ => dug = true;
            yield return new WaitForSecondsRealtime(4);
            Assert.True(view.TulaShowing);
            yield return Capture("TulaPhone",848,477);
            for (int i = 0; i < 60 * 90 && !game.Simulation.TulaDigging; i++)
            {
                State.fish[0].fullness = 1;
                game.Simulation.Tick();
            }
            yield return new WaitForSecondsRealtime(.7f);
            yield return Capture("TulaDigsPhone",848,477);
            yield return new WaitForSecondsRealtime(1.6f);
            Assert.True(dug);
            yield return Capture("TulaPearlPhone",848,477);
            CoveGame.ClockAhead = 0;
        }

        // #332: from the win screen, a restored aquarium begins again with a permanent upgrade the player chooses.
        [UnityTest] public IEnumerator ARestoredAquariumStartsTheNextRound()
        {
            CoveGame.Mode = GameMode.Adventure;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            State.balance = 1000000;
            while (game.Simulation.Buy()) { }
            foreach (var f in State.fish) f.stage = 2;
            State.reefLevel = 3;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            for (float t = 0; t < 2 && !hud.WinShowing; t += Time.unscaledDeltaTime) yield return null;
            Assert.True(hud.WinShowing);
            var again = System.Array.Find(GameObject.Find("You win").GetComponentsInChildren<Button>(),
                b => b.GetComponentInChildren<Text>().text == Words.Say("Start round {0}", 2));
            Assert.NotNull(again);
            yield return Capture("WinRoundPhone",848,477);
            again.onClick.Invoke();
            Assert.True(hud.RoundShowing);
            Assert.AreEqual("Koro | With you from the start", hud.BoonText(0));
            Assert.AreEqual("Savings 1 | Start with 250 more coins", hud.BoonText(1));
            Assert.AreEqual("Golden scales 1 | Coins are worth 20% more", hud.BoonText(2));
            yield return Capture("RoundPhone",848,477);
            GameObject.Find("Not now").GetComponent<Button>().onClick.Invoke();
            Assert.False(hud.RoundShowing);
            Assert.True(hud.WinShowing, "nothing happened yet");
            Assert.AreEqual(12, State.fish.Count);
            again.onClick.Invoke();
            hud.PressBoon(0);
            yield return null;
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.AreEqual(1, State.round);
            Assert.True(State.koro);
            Assert.AreEqual(1, State.fish.Count);
            Assert.Zero(State.reefLevel);
            yield return Capture("RoundStartPhone",848,477);
            State.won = true;
            State.boons[(int)Boon.Shoal] = 2;
            hud.ShowRound(true);
            StringAssert.Contains("First shoal 2, Koro", hud.KeptText);
            Words.Language = Language.Spanish;
            hud.ShowRound(true);
            yield return Capture("RoundKeptPhone",848,477);
            Words.Language = Language.English;
            // Restoring the Cove opened it.
            CoveGame.ForestOpen = false;
        }

        // #306: with only the last goal left, the locked card says what it still needs, in every language.
        [UnityTest] public IEnumerator ALockedCardSaysWhatIsMissing([ValueSource(nameof(Translations))] Language language)
        {
            CoveGame.ForestOpen = false;
            CoveGame.Mode = GameMode.Adventure;
            Words.Language = language;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            State.balance = 1000000;
            while (game.Simulation.Buy()) { }
            for (int i = 0; i < State.fish.Count; i++) State.fish[i].stage = i < 9 ? 2 : 1;
            State.reefLevel = 2;
            // Everything but the bonus and the last goal.
            State.goals = 0b0110111;
            game.Home();
            yield return null;
            var card = GameObject.Find("Forest mode");
            CollectionAssert.Contains(System.Array.ConvertAll(card.GetComponentsInChildren<Text>(), t => t.text),
                Words.Say("{0}/{1} fully grown · reef {2}/{3}", 9, 12, 2, 3));
            Assert.False(card.GetComponent<Button>().interactable);
            yield return Capture(language + "LockedCard", 1067, 480);
        }

        // #164: the developer speeds cycle 1x, 2.5x, 5x, and 2.5x runs the tank that much faster.
        [UnityTest] public IEnumerator DeveloperSpeedCyclesThroughThreeSteps()
        {
            var hud = Object.FindFirstObjectByType<CoveHud>();
            Assert.AreEqual(1, game.Speed);
            Assert.False(State.hurried);
            game.ToggleSpeed();
            Assert.AreEqual(2.5f, game.Speed);
            yield return null;
            Assert.True(State.hurried, "sets no best time (#300)");
            game.Pause(true);
            yield return null;
            StringAssert.Contains("Speed  2.5x", string.Join("|", System.Array.ConvertAll(hud.GetComponentInParent<Canvas>().GetComponentsInChildren<Text>(true), t => t.text)));
            game.ToggleSpeed();
            Assert.AreEqual(5, game.Speed);
            game.ToggleSpeed();
            Assert.AreEqual(1, game.Speed);
            game.Pause(false);
        }

        static Vector2 ScreenPoint(string name) =>
            RectTransformUtility.WorldToScreenPoint(Camera.main,GameObject.Find(name).transform.position);

        static IEnumerator Click(Mouse mouse,Vector2 p)
        {
            InputSystem.QueueStateEvent(mouse,new MouseState { position=p, buttons=1 });
            InputSystem.Update();
            Assert.True(mouse.leftButton.isPressed);
            var events = EventSystem.current;
            var input = (InputSystemUIInputModule)events.currentInputModule;
            var hits = new System.Collections.Generic.List<RaycastResult>();
            events.RaycastAll(new PointerEventData(events) { position=p },hits);
            Assert.IsNotEmpty(hits, $"No hit at {p} on {Screen.width} x {Screen.height}");
            Assert.IsTrue(input.leftClick.action.IsPressed());
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState { position=p });
            InputSystem.Update();
            yield return null;
            yield return null;
        }

        [UnityTest] public IEnumerator TouchFeedAndSwipe()
        {
            var touch = InputSystem.AddDevice<Touchscreen>();
            try
            {
                var p = view.ToScreen(State.fish[0].pos);
                yield return Finger(touch,p,UnityEngine.InputSystem.TouchPhase.Began);
                yield return Finger(touch,p,UnityEngine.InputSystem.TouchPhase.Ended);
                yield return new WaitForSeconds(.2f);
                Assert.AreEqual(95,State.balance);
                p = view.ToScreen(State.coins[0].pos);
                yield return Finger(touch,p - Vector2.right * Screen.width * .15f,UnityEngine.InputSystem.TouchPhase.Began);
                yield return Finger(touch,p + Vector2.right * Screen.width * .15f,UnityEngine.InputSystem.TouchPhase.Moved);
                yield return Finger(touch,p + Vector2.right * Screen.width * .15f,UnityEngine.InputSystem.TouchPhase.Ended);
                Assert.AreEqual(110,State.balance);
            }
            finally { InputSystem.RemoveDevice(touch); }
        }

        // #45: the first synergy brings the warning, then Chomper hunts; captures for the art review.
        [UnityTest] public IEnumerator ChomperTelegraphsHuntsAndFlashes()
        {
            var sim = game.Simulation;
            if (!sim.Ecosystem) Assert.Ignore("Ecosystem experiment only");
            Assert.True(sim.EncountersEnabled,"encounters are on in play");
            var body = GameObject.Find("Chomper").GetComponent<SpriteRenderer>();
            var ripple = GameObject.Find("Ripple").GetComponent<SpriteRenderer>();
            Assert.False(body.enabled);
            State.fish[0].stage = 1;
            State.fish[0].fullness = .3f;
            State.linkSeen = State.koro = true;
            for (int i = 0; i < 120; i++) sim.Tick();
            Assert.AreEqual(ChomperPhase.Warning,sim.Chomper.Phase);
            sim.Paused = true;
            view.DrawChomper(sim,.016f);
            Assert.True(ripple.enabled,"the ripple marks his entry edge");
            Assert.True(body.enabled);
            Assert.Less(body.color.a,1,"a dark shape, not yet the real Chomper");
            Assert.AreEqual(sim.Chomper.side,Mathf.Sign(body.transform.position.x),"he waits on his entry side");
            bool capture = Application.isBatchMode && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
            if (capture) yield return Capture("ChomperWarning",1600,900);
            sim.Paused = false;
            for (int i = 0; i < 600 && sim.Chomper.Phase == ChomperPhase.Warning; i++) sim.Tick();
            // Bring him on screen beside his prey for the capture.
            sim.Chomper.pos = State.fish[0].pos + new Vector2(2.4f * -sim.Chomper.side, 0);
            sim.Chomper.lungeCooldown = 100;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Active,sim.Chomper.Phase);
            sim.Paused = true;
            view.DrawChomper(sim,.016f);
            Assert.False(ripple.enabled);
            Assert.AreEqual(1,body.color.a,1e-4f);
            float width = body.bounds.size.x / (view.ToWorldUnit() * 2 * sim.ChomperHitRadius);
            Assert.That(width,Is.InRange(.6f,1f),"his body stays inside the hitbox");
            if (capture) yield return Capture("Chomper",1600,900);
            Assert.AreEqual("AquaHaven/Chomper wave",body.sharedMaterial.shader.name);
            Assert.Zero(view.ChomperWave,"no wave before a hit");
            sim.Paused = false;
            int pulses = Haptics.Sent;
            // Tap his upper back, so the wave starts off centre.
            Assert.True(sim.HitChomper(sim.Chomper.pos + new Vector2(-.4f, .4f)));
            Assert.AreEqual(pulses + 1,Haptics.Sent,"each hit asks for a short vibration");
            sim.Paused = true;
            view.DrawChomper(sim,.15f);
            Assert.That(view.ChomperWave,Is.InRange(.5f,.95f),"the wave is running");
            Assert.True(ripple.enabled,"a ring spreads on the water where he was hit");
            Assert.Less(body.color.g,1,"dimmed while the tap cooldown runs");
            if (capture) yield return Capture("ChomperHit",1600,900);
            // Reduced motion: no wave and no ring, but the vibration and the cooldown dim remain.
            bool motion = State.reducedMotion;
            State.reducedMotion = true;
            sim.Paused = false;
            sim.Chomper.hitCooldown = 0;
            pulses = Haptics.Sent;
            Assert.True(sim.HitChomper(sim.Chomper.pos));
            Assert.AreEqual(pulses + 1,Haptics.Sent);
            sim.Paused = true;
            view.DrawChomper(sim,.15f);
            Assert.Zero(view.ChomperWave);
            Assert.False(ripple.enabled);
            State.reducedMotion = motion;
            sim.Paused = false;
        }

        // #44: a tap on Chomper hits him and costs nothing; a drag past him collects but never hits.
        // #23: plankton motes and sand light move behind the fish, and Reduced motion stills them by hiding them.
        [UnityTest] public IEnumerator BackgroundDriftsUnlessMotionIsReduced()
        {
            State.reducedMotion = false;
            yield return null;
            yield return null;
            Assert.AreEqual(29, view.AmbienceShown, "26 motes and 3 sand lights");
            var mote = view.transform.Find("Plankton mote 0");
            Assert.NotNull(mote);
            var renderer = mote.GetComponent<SpriteRenderer>();
            Assert.Less(renderer.sortingOrder, -4, "behind every creature");
            Assert.LessOrEqual(renderer.color.a, .3f, "faint, never brighter than gameplay objects");
            var from = mote.position;
            for (int i = 0; i < 30; i++) yield return null;
            Assert.AreNotEqual(from, mote.position, "the motes drift");
            State.reducedMotion = true;
            yield return null;
            yield return null;
            Assert.AreEqual(0, view.AmbienceShown);
            Assert.False(renderer.enabled);
        }
        // #160: a few bubbles rise from the scenery in each tank, behind the fish, and stop when paused or under Reduced motion.
        [UnityTest] public IEnumerator BubblesSlipOutOfTheScenery([Values(GameMode.Cove, GameMode.Forest, GameMode.Kingdom)] GameMode mode)
        {
            CoveGame.Mode = mode;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            State.reducedMotion = false;
            yield return null;
            Assert.AreEqual(0, view.BubblesShown);
            for (float t = 0; t < TankView.FirstBubbles + 6 && view.BubblesShown < 2; t += Time.unscaledDeltaTime) yield return null;
            Assert.That(view.BubblesShown, Is.InRange(2, 4));
            for (float t = 0; t < .7f; t += Time.unscaledDeltaTime) yield return null;
            var bubble = view.transform.Find("Bubble 0");
            Assert.Less(bubble.GetComponent<SpriteRenderer>().sortingOrder, -4, "behind every creature");
            yield return Capture("Bubbles" + mode,848,477);
            game.Pause(true);
            yield return null;
            var held = bubble.position;
            for (int i = 0; i < 5; i++) yield return null;
            Assert.AreEqual(held, bubble.position, "they wait while paused");
            game.Pause(false);
            for (int i = 0; i < 10; i++) yield return null;
            Assert.Greater(bubble.position.y, held.y);
            State.reducedMotion = true;
            yield return null;
            yield return null;
            Assert.AreEqual(0, view.BubblesShown);
            Assert.False(bubble.GetComponent<SpriteRenderer>().enabled);
        }
        // #134: the tank draws the plants-removed plate with three plants swaying from their roots; Reduced motion
        // holds them straight.
        [UnityTest] public IEnumerator PlantsSwayFromTheirRoots()
        {
            State.reducedMotion = false;
            for (int i = 0; i < 40; i++) yield return null;
            Assert.AreEqual(6, view.PlantsShown, "the full reef: the three original plants and three painted pieces (#163)");
            var renderers = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
            int plants = 0;
            foreach (var r in renderers)
                if (r.name.StartsWith("Plant "))
                {
                    plants++;
                    Assert.Less(r.sortingOrder, -50, "behind the plankton and every creature");
                }
            Assert.AreEqual(6, plants);
            Assert.Greater(view.PlantSway, 0, "the fronds bend");
            Assert.LessOrEqual(view.PlantSway, 12.01f, "no more than the art allows");
            State.reducedMotion = true;
            yield return null;
            yield return null;
            Assert.AreEqual(0, view.PlantSway, "held straight under Reduced motion");
        }
        // #85: a bitten Goldie panics while it is scared and makes no coins, then calms down.
        [UnityTest] public IEnumerator BittenGoldiePanicsUntilItCalms()
        {
            var sim = game.Simulation;
            var fish = State.fish[0];
            fish.pos = fish.goal = new Vector2(-1, 0);
            sim.Paused = true;
            yield return null;
            Assert.AreEqual(0, view.Fright(1), "calm before the bite");
            yield return Capture("FrightCalm",848,477);
            fish.scared = 3;
            yield return null;
            Assert.AreEqual(1, view.Fright(1), "full fright while scared");
            yield return Capture("FrightScared",848,477);
            fish.scared = .4f;
            yield return null;
            Assert.AreEqual(.5f, view.Fright(1), .01f, "easing off as it calms");
            fish.scared = 0;
            yield return null;
            Assert.AreEqual(0, view.Fright(1));
            sim.Paused = false;
        }
        // #85: Chomper winds up as he closes on his target with the lunge ready, and not while it recharges.
        [UnityTest] public IEnumerator ChomperWindsUpBeforeALunge()
        {
            var sim = game.Simulation;
            var c = sim.Chomper;
            c.phase = (int)ChomperPhase.Active;
            c.health = 8;
            c.pos = Vector2.zero;
            c.target = 1;
            c.retarget = 1000;
            c.lungeCooldown = 0;
            sim.Paused = true;
            var prey = State.fish[0];
            prey.pos = prey.goal = new Vector2(4, 0);
            yield return null;
            Assert.AreEqual(0, view.ChomperWindup, "calm while the fish is far away");
            prey.pos = prey.goal = new Vector2(1.45f, 0);
            yield return null;
            Assert.That(view.ChomperWindup, Is.InRange(.3f, .7f), "drawing back as he closes in");
            prey.pos = prey.goal = new Vector2(.5f, 0);
            yield return null;
            Assert.AreEqual(1, view.ChomperWindup, "fully coiled within reach");
            c.lungeCooldown = 1;
            yield return null;
            Assert.AreEqual(0, view.ChomperWindup, "no wind-up while the lunge recharges");
            sim.Paused = false;
        }
        // #343: he draws back, darts at the fish with his mouth open, snaps it shut and is back in place.
        [UnityTest] public IEnumerator ChomperDartsAndSnaps()
        {
            var sim = game.Simulation;
            var c = sim.Chomper;
            c.phase = (int)ChomperPhase.Active;
            c.health = 8;
            c.pos = Vector2.zero;
            c.target = 1;
            c.retarget = 1000;
            c.lungeCooldown = 0;
            var prey = State.fish[0];
            // Both held in place, a little further apart than he bites from.
            void Hold()
            {
                c.pos = Vector2.zero;
                prey.pos = prey.goal = new Vector2(.95f, .3f);
            }
            for (float t = 0; t < .5f; t += Time.unscaledDeltaTime)
            {
                Hold();
                yield return null;
            }
            Assert.AreEqual("ChomperWide", view.ChomperLook, "ready to bite");
            Assert.Less(view.ChomperOffset.x, -.2f, "drawn back");
            yield return Capture("ChomperDrawsBack",1067,480);
            Hold();
            c.lungeCooldown = 1000;
            view.ChomperLunge(c, prey.pos);
            Assert.True(view.ChomperStriking);
            float furthest = 0;
            bool snapped = false;
            for (float t = 0; t < 1.5f && view.ChomperStriking; t += Time.unscaledDeltaTime)
            {
                Hold();
                yield return null;
                furthest = Mathf.Max(furthest, view.ChomperOffset.x);
                snapped |= view.ChomperStriking && view.ChomperLook == "Chomper";
            }
            Assert.Greater(furthest, .25f, "darts at the fish");
            Assert.True(snapped, "his jaws close");
            yield return new WaitForSecondsRealtime(.3f);
            Assert.Less(view.ChomperOffset.magnitude, .05f, "back in place");
            Assert.AreEqual("Chomper", view.ChomperLook);
            // The same again, for the captures.
            Hold();
            view.ChomperLunge(c, prey.pos);
            for (int shot = 0; shot < 5; shot++)
            {
                Hold();
                yield return Capture("ChomperStrike" + shot,1067,480);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(.6f);
            State.reducedMotion = true;
            view.ChomperLunge(c, prey.pos);
            yield return null;
            Assert.AreEqual(Vector2.zero, view.ChomperOffset, "calm: only his mouth");
            State.reducedMotion = false;
        }

        // #342: a locked upgrade looks locked, says why when tapped, and opens with a moment of its own.
        [UnityTest] public IEnumerator LockedUpgradesOpenOneAfterAnother()
        {
            var sim = game.Simulation;
            if (!sim.Ecosystem) Assert.Ignore("Ecosystem experiment only");
            sim.EncountersEnabled = false;
            var hud = Object.FindAnyObjectByType<CoveHud>();
            State.lumi = State.koro = State.momo = State.linkSeen = State.firstMeal = true;
            State.momoLesson = AquariumSimulation.MomoKnown;
            State.balance = 645;
            yield return null;
            hud.PressUpgrades();
            hud.PressUpgradeTab(5);
            yield return null;
            Assert.False(hud.UpgradeRowLocked(0));
            Assert.True(hud.UpgradeRowAffordable(0));
            Assert.True(hud.UpgradeRowLocked(1), "the coins are there, the padlock says why not");
            Assert.True(hud.UpgradeRowLocked(2));
            yield return Capture("LocksPhone",1067,480);
            hud.PressUpgradeBuy(1);
            yield return null;
            Assert.AreEqual(645, State.balance);
            Assert.True(hud.UpgradeRowPointedAt(0), "lights up the one to buy first");
            yield return Capture("LocksPointPhone",1067,480);
            hud.PressUpgradeBuy(0);
            yield return null;
            Assert.True(hud.UpgradeRowOpening(1));
            Assert.False(hud.UpgradeRowOpening(2));
            for (int i = 0; i < 6; i++)
            {
                yield return Capture("LocksOpen" + i,1067,480);
                yield return new WaitForSecondsRealtime(.12f);
            }
            yield return new WaitForSecondsRealtime(1);
            Assert.False(hud.UpgradeRowLocked(1));
            Assert.True(hud.UpgradeRowAffordable(1));
            hud.PressUpgradeBuy(1);
            yield return null;
            Assert.False(hud.UpgradeRowLocked(1), "open for good");
            hud.PressUpgradeClose();
        }

        [UnityTest] public IEnumerator TapsDriveChomperOff()
        {
            var sim = game.Simulation;
            var c = sim.Chomper;
            // Hunting with no target, he holds still at the centre, so the test can aim.
            c.phase = (int)ChomperPhase.Active;
            c.health = 8;
            c.pos = Vector2.zero;
            c.target = 0;
            c.retarget = 1000;
            c.timer = 0;
            foreach (var f in State.fish) f.pos = f.goal = new Vector2(-6, 2);
            int balance = State.balance, hits = 0;
            sim.ChomperHit += () => hits++;
            var mouse = InputSystem.AddDevice<Mouse>();
            var touch = InputSystem.AddDevice<Touchscreen>();
            try
            {
                var at = view.ToScreen(c.pos);
                yield return Click(mouse,at);
                Assert.AreEqual(7,c.health,"a mouse click hits");
                yield return null;
                Assert.AreEqual(8,view.ChomperPipsShown,"one pip per hit he can take (#46)");
                Assert.AreEqual(7,view.ChomperPipsFilled,"the hit emptied a pip");
                Assert.False(view.PipsBelow,"above him mid-water");
                c.pos = new Vector2(0, 2.8f);
                yield return null;
                Assert.True(view.PipsBelow,"under him near the surface, clear of the shop row");
                c.pos = Vector2.zero;
                c.hitCooldown = 10;
                yield return Click(mouse,at);
                Assert.AreEqual(7,c.health,"no damage while the tap cooldown runs");
                c.hitCooldown = 0;
                // Off centre but inside the hitbox, which is larger than his body.
                var edge = view.ToScreen(c.pos + Vector2.up * (sim.ChomperHitRadius * .8f));
                yield return Finger(touch,edge,UnityEngine.InputSystem.TouchPhase.Began);
                yield return Finger(touch,edge,UnityEngine.InputSystem.TouchPhase.Ended);
                Assert.AreEqual(6,c.health,"a touch tap hits");
                Assert.AreEqual(2,hits);
                foreach (var pellet in State.food) Assert.False(pellet.active,"a tap on Chomper never drops food");
                Assert.AreEqual(balance,State.balance,"hitting Chomper costs nothing");

                // A coin inside the hitbox but outside his reach: a drag through both collects it and does no damage.
                State.coins[0] = new Drop { active = true, pos = new Vector2(1, 0), pickupId = ++State.lastPickup };
                c.hitCooldown = 0;
                yield return Finger(touch,view.ToScreen(new Vector2(-4, 0)),UnityEngine.InputSystem.TouchPhase.Began);
                yield return Finger(touch,view.ToScreen(new Vector2(4, 0)),UnityEngine.InputSystem.TouchPhase.Moved);
                yield return Finger(touch,view.ToScreen(new Vector2(4, 0)),UnityEngine.InputSystem.TouchPhase.Ended);
                Assert.False(State.coins[0].active);
                Assert.Greater(State.balance,balance,"the drag collected the coin");
                Assert.AreEqual(6,c.health,"a drag never damages Chomper");

                // Taps until he leaves.
                for (int i = 5; i >= 0; i--)
                {
                    c.hitCooldown = 0;
                    var p = view.ToScreen(c.pos);
                    yield return Finger(touch,p,UnityEngine.InputSystem.TouchPhase.Began);
                    yield return Finger(touch,p,UnityEngine.InputSystem.TouchPhase.Ended);
                    Assert.AreEqual(i,c.health,$"tap {6 - i} of the last 6");
                }
                Assert.AreEqual(ChomperPhase.Retreating,c.Phase);
                yield return null;
                Assert.AreEqual(0,view.ChomperPipsShown,"pips go once he flees");
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
                InputSystem.RemoveDevice(touch);
            }
        }

        static IEnumerator Finger(Touchscreen touch,Vector2 p,UnityEngine.InputSystem.TouchPhase phase)
        {
            InputSystem.QueueStateEvent(touch,new TouchState { touchId=1, phase=phase, position=p });
            InputSystem.Update();
            yield return null;
            yield return null;
        }

        // #49: Bloo's shop slot, swim and inflate poses, danger-only ring, shove crescent and cue priority.
        // #87: in a crowded tank the special creatures draw above every Goldie, under the Goldies' cues, food and coins.
        // #95: a theft flies into Chomper's mouth, a badge counts his loot, and driving him off spills it in a fan.
        [UnityTest] public IEnumerator ChomperLootIsReadable()
        {
            var sim = game.Simulation;
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var c = sim.Chomper;
            c.phase = (int)ChomperPhase.Active;
            c.health = 8;
            c.pos = new Vector2(2, 0);
            c.target = 0;
            c.retarget = 1000;
            c.lungeCooldown = 999;
            c.timer = 0;
            c.loot = 0;
            foreach (var f in State.fish) f.pos = f.goal = new Vector2(-6, 2);
            for (int i = 0; i < State.coins.Length; i++) State.coins[i].active = false;
            yield return null;
            Assert.False(hud.LootBadgeShowing, "no badge while he carries nothing");

            // Three coins old enough to steal, right at his mouth.
            for (int i = 0; i < 3; i++)
                State.coins[i] = new Drop { active = true, pos = c.pos + new Vector2(.5f - i * .3f, .3f), pickupId = ++State.lastPickup,
                    age = 2 };
            int stolen = 0;
            sim.CoinStolen += _ => stolen++;
            for (int i = 0; i < 30 && stolen < 3; i++) yield return null;
            Assert.AreEqual(3, stolen);
            Assert.Greater(view.CoinsInFlight, 0, "the stolen coins fly into his mouth");
            yield return null;
            Assert.True(hud.LootBadgeShowing, "a badge shows what he carries");
            Assert.AreEqual("3", hud.LootBadgeText);
            yield return Capture("ChomperTheft",1600,900);
            yield return Capture("ChomperTheftPhone",848,477);
            yield return new WaitForSecondsRealtime(.5f);
            Assert.Zero(view.CoinsInFlight, "swallowed");

            // Driven off with five coins: they burst out in a fan, and the notice says how many.
            int value = c.loot / 3;
            Assert.Greater(value, 0);
            c.loot = 5 * value;
            c.health = 1;
            c.hitCooldown = 0;
            Assert.True(sim.HitChomper(c.pos));
            Assert.AreEqual(ChomperPhase.Retreating, c.Phase);
            Assert.AreEqual("Chomper dropped 5 coins!", hud.Notice);
            yield return null;
            Assert.False(hud.LootBadgeShowing, "the badge goes with the loot");
            yield return new WaitForSecondsRealtime(.35f);
            float min = 99, max = -99;
            foreach (var d in State.coins)
                if (d.active)
                {
                    min = Mathf.Min(min, d.pos.x);
                    max = Mathf.Max(max, d.pos.x);
                }
            Assert.Greater(max - min, 1, "scattered, not a tidy row");
            yield return Capture("ChomperSpill",1600,900);
            yield return Capture("ChomperSpillPhone",848,477);
        }

        [UnityTest] public IEnumerator SpecialCreaturesDrawAboveGoldies()
        {
            var sim = game.Simulation;
            State.balance = 100000;
            for (int i = 0; i < 8; i++) Assert.True(sim.Buy());
            State.lumi = State.koro = State.bloo = true;
            yield return null;
            yield return null;
            sim.Paused = true;
            // Pile Goldies onto Lumi, Koro and Bloo.
            Vector2 koro = new Vector2(State.koroX, -2.55f);
            Vector2[] spots = { State.lumiPos, State.lumiPos + new Vector2(.4f, -.2f), koro, koro + new Vector2(-.4f, .25f),
                State.blooPos, State.blooPos + new Vector2(.35f, .2f), new Vector2(-4, 1), new Vector2(4, -1), new Vector2(0, 0) };
            for (int i = 0; i < State.fish.Count; i++)
            {
                State.fish[i].pos = State.fish[i].goal = spots[i % spots.Length];
                State.fish[i].stage = 2;
                State.fish[i].fullness = 1;
            }
            yield return null;
            yield return null;
            int goldieTop = int.MinValue, cueBottom = int.MaxValue;
            foreach (var fish in Object.FindObjectsByType<GoldieView>(FindObjectsSortMode.None))
                foreach (var part in fish.GetComponentsInChildren<SpriteRenderer>(true))
                    if (part.name == "Heart" || part.name == "Boost") cueBottom = Mathf.Min(cueBottom, part.sortingOrder);
                    else goldieTop = Mathf.Max(goldieTop, part.sortingOrder);
            foreach (string name in new[] { "Lumi", "Koro", "Bloo", "Chomper" })
            {
                int order = view.transform.Find(name).GetComponent<SpriteRenderer>().sortingOrder;
                Assert.Greater(order, goldieTop, $"{name} draws above the Goldies");
                Assert.Less(order, 20, $"{name} stays under food and coins");
            }
            foreach (string name in new[] { "Lumi", "Koro", "Bloo" })
                Assert.Less(view.transform.Find(name).GetComponent<SpriteRenderer>().sortingOrder, cueBottom,
                    $"{name} keeps the Goldies' hunger and heart cues readable");
            yield return Capture("CrowdedTank",1600,900);
            yield return Capture("CrowdedTankPhone",848,477);
        }

        [UnityTest] public IEnumerator BlooGuardsWithPosesRingAndShove()
        {
            var sim = game.Simulation;
            if (!sim.Ecosystem) Assert.Ignore("Ecosystem experiment only");
            var c = sim.Chomper;
            var audio = game.Sound;
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                var fish = State.fish[0];
                fish.stage = 1;
                fish.fullness = 1;
                fish.pos = fish.goal = new Vector2(-6, 0);
                State.linkSeen = State.koro = true;
                State.balance = 1000;
                for (int i = 0; i < 120 && c.Phase == ChomperPhase.Idle; i++) yield return null;
                Assert.AreEqual(ChomperPhase.Warning, c.Phase);
                yield return null;
                Canvas.ForceUpdateCanvases();
                yield return null;
                var slot = GameObject.Find("Buy Bloo");
                Assert.True(slot, "the shop offers Bloo once Chomper appears");
                var corners = new Vector3[4];
                Assert.IsNull(GameObject.Find("Buy Koro"), "owned, so his slot is gone (#204)");
                ((RectTransform)GameObject.Find("Buy Lumi").transform).GetWorldCorners(corners);
                float lumiRight = corners[2].x;
                ((RectTransform)slot.transform).GetWorldCorners(corners);
                Assert.Greater(corners[0].x, lumiRight, "Bloo's slot sits clear of Lumi's");
                Assert.False(sim.BlooOwned);
                yield return Click(mouse, ScreenPoint("Buy Bloo"));
                Assert.True(State.bloo);
                Assert.Less(State.balance, 1000);
                yield return null;
                yield return null;
                Assert.True(view.BlooRingVisible, "the ring shows while Chomper threatens");
                Assert.False(view.BlooPuffed, "swim pose before the attack");

                // Chomper comes for the Goldie that Bloo guards: Bloo braces, then shoves.
                c.timer = 999;
                for (int i = 0; i < 30 && c.Phase != ChomperPhase.Active; i++) yield return null;
                Assert.AreEqual(ChomperPhase.Active, c.Phase);
                c.pos = new Vector2(-.5f, 0);
                c.target = fish.id;
                c.retarget = 1000;
                c.lungeCooldown = 999;
                for (int i = 0; i < 300 && !sim.BlooBraced; i++) yield return null;
                Assert.True(sim.BlooBraced);
                yield return null;
                Assert.True(view.BlooPuffed, "inflate pose as Chomper closes in");
                if (Application.isBatchMode && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                    yield return Capture("BlooBrace", 1600, 900);
                for (int i = 0; i < 300 && State.blooRepels == 0; i++) yield return null;
                Assert.AreEqual(1, State.blooRepels);
                yield return null;
                Assert.True(view.BlooShoveVisible, "a crescent of water leaves Bloo");
                Assert.True(view.BlooPuffed);
                // #88: Chomper slides back in a recoil instead of jumping to the knockback point.
                Assert.Greater(c.knockTime, 0, "still sliding back");
                Assert.Greater(view.ChomperRecoil, 0, "recoil pose during the slide");
                Assert.Less((c.pos - c.knockFrom).magnitude, (c.knockTo - c.knockFrom).magnitude - .01f, "no teleport");
                if (Application.isBatchMode && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                    yield return Capture("BlooShove", 1600, 900);

                // A tap and a shove in the same frame: only the shove sounds.
                yield return new WaitForSecondsRealtime(.3f);
                yield return null;
                Assert.Zero(c.knockTime, "the slide is over");
                Assert.Zero(view.ChomperRecoil, "back to his swim pose");
                int taps = audio.TapCues;
                c.hitCooldown = 0;
                Assert.True(sim.HitChomper(c.pos));
                State.blooCooldown = 0;
                c.pos = State.blooPos;
                sim.Tick();
                Assert.AreEqual(2, State.blooRepels);
                yield return null;
                yield return null;
                Assert.AreEqual(taps, audio.TapCues, "the shove takes the tap's place");
                yield return new WaitForSecondsRealtime(.3f);
                c.hitCooldown = 0;
                Assert.True(sim.HitChomper(c.pos));
                yield return null;
                yield return null;
                Assert.AreEqual(taps + 1, audio.TapCues, "a tap on its own still sounds");

                // Once Chomper leaves, the ring fades and Bloo swims again.
                c.timer = 999;
                yield return new WaitForSecondsRealtime(.8f);
                Assert.AreNotEqual(ChomperPhase.Active, c.Phase);
                Assert.False(view.BlooRingVisible, "no ring without danger");
                Assert.False(view.BlooPuffed);
                Assert.AreEqual(2, State.blooRepels);
                Assert.IsNull(GameObject.Find("Buy Bloo"), "nothing left to sell in his slot (#204)");
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // #204: left alone, the controls and then the hint fade so only the tank is left. The tap that brings them back
        // never feeds, and visitors are still announced.
        [UnityTest] public IEnumerator ControlsStepBackWhileWatching()
        {
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var sim = game.Simulation;
            sim.EncountersEnabled = false;
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                Assert.False(hud.Watching);
                yield return new WaitForSecondsRealtime(9.8f);
                Assert.False(hud.Watching, "the first meal still needs the player");
                State.firstMeal = true;
                State.lumi = State.koro = State.bloo = State.linkSeen = true;
                State.balance = 1000;
                while (State.fish.Count < 4) Assert.True(sim.Buy());
                foreach (var f in State.fish) { f.fullness = 1; f.stage = 1; }
                yield return null;
                Assert.IsNull(GameObject.Find("Buy Lumi"), "owned helpers leave the row");
                Assert.NotNull(GameObject.Find("Buy Goldie"));
                yield return Capture("QuietRowPhone",848,477);
                for (float t = 0; t < 14 && !hud.Watching; t += Time.unscaledDeltaTime) yield return null;
                Assert.True(hud.Watching);
                yield return new WaitForSecondsRealtime(1.5f);
                Assert.AreEqual(0, hud.HintAlpha, "routine tips fade too");
                yield return Capture("QuietWatchPhone",848,477);
                hud.Notify("Chomper is coming!", 1);
                yield return new WaitForSecondsRealtime(.5f);
                Assert.Greater(hud.HintAlpha, .9f, "a visitor is still announced");
                Assert.True(hud.Watching, "without bringing everything back");
                yield return Capture("QuietNoticePhone",848,477);
                Assert.True(hud.Watching);

                foreach (var f in State.fish) { f.fullness = .5f; f.production = 0; }
                for (int i = 0; i < State.coins.Length; i++) State.coins[i].active = false;
                int balance = State.balance;
                // The capture resized the screen; let the tank settle back first.
                yield return null;
                yield return null;
                var water = view.ToScreen(new Vector2(0,2.2f));
                yield return Click(mouse,water);
                Assert.AreEqual(0, sim.FoodInWater, "the waking tap never feeds");
                yield return new WaitForSecondsRealtime(.5f);
                Assert.False(hud.Watching);
                Assert.GreaterOrEqual(State.balance, balance);
                yield return Click(mouse,water);
                Assert.AreEqual(1, sim.FoodInWater, "the next one does");

                // The controls stay while every fish waits for food, and a tap where a hidden button was wakes the screen (#252).
                for (int i = 0; i < State.food.Length; i++) State.food[i].active = false;
                foreach (var f in State.fish) f.fullness = .1f;
                yield return new WaitForSecondsRealtime(10.5f);
                Assert.False(hud.Watching, "every fish is hungry");
                foreach (string name in new[] { "Feed cost", "Upgrades", "Buy Goldie" })
                {
                    var place = RectTransformUtility.WorldToScreenPoint(hud.GetComponentInParent<Canvas>().rootCanvas.worldCamera,
                        GameObject.Find(name).transform.position);
                    foreach (var f in State.fish) f.fullness = 1;
                    for (float t = 0; t < 14 && !hud.Watching; t += Time.unscaledDeltaTime) yield return null;
                    Assert.True(hud.Watching);
                    yield return new WaitForSecondsRealtime(1);
                    yield return Click(mouse, place);
                    yield return new WaitForSecondsRealtime(.5f);
                    Assert.False(hud.Watching, name);
                }
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        // Momo (#280): bought in the shop, she swims to a hungry fish, feeds it, hides from Chomper and has her upgrades.
        [UnityTest] public IEnumerator MomoFeedsTheHungryFish()
        {
            var sim = game.Simulation;
            if (!sim.Ecosystem) Assert.Ignore("Ecosystem experiment only");
            sim.EncountersEnabled = false;
            var hud = Object.FindAnyObjectByType<CoveHud>();
            var fish = State.fish[0];
            fish.stage = 1;
            fish.fullness = 1;
            State.lumi = State.koro = State.linkSeen = State.firstMeal = true;
            State.balance = 1000;
            yield return null;
            yield return null;
            Assert.True(GameObject.Find("Buy Momo"), "in the shop once Lumi and Koro are here");
            yield return Capture("MomoShopPhone",1067,480);
            Assert.IsNull(view.MomoLook);
            PlayerPrefs.DeleteKey("AquaHaven.MomoMet");
            game.BuyMomo();
            yield return null;
            // #344: the first time, a window shows what she does.
            Assert.True(hud.MomoIntroShowing);
            Assert.True(sim.Paused);
            for (int i = 0; i < 4; i++)
            {
                yield return Capture("MomoIntro" + i,1067,480);
                yield return new WaitForSecondsRealtime(.55f);
            }
            GameObject.Find("Show me").GetComponent<Button>().onClick.Invoke();
            Assert.False(hud.MomoIntroShowing);
            Assert.False(sim.Paused);
            yield return null;
            yield return null;
            Assert.IsNull(GameObject.Find("Buy Momo"), "one per tank");
            Assert.NotNull(view.MomoLook);
            fish.pos = fish.goal = new Vector2(-3, .5f);
            State.momoPos = new Vector2(3, -1);
            fish.fullness = .7f;
            yield return null;
            yield return null;
            yield return null;
            Assert.Less(fish.fullness, .25f, "her lesson needs a very hungry fish");
            StringAssert.StartsWith("MomoCarry", view.MomoLook);
            for (float t = 0; t < 2.7f; t += Time.unscaledDeltaTime)
            {
                fish.pos = fish.goal = new Vector2(-3, .5f);
                State.momoPos = new Vector2(3, -1);
                yield return null;
            }
            Assert.AreEqual(Words.Say("This fish is very hungry. Momo is bringing it food!"), hud.LessonText);
            Assert.True(view.MomoPathShowing, "dots lead to the fish");
            Assert.True(hud.ArrowShowing);
            fish.pos = fish.goal = new Vector2(-3, .5f);
            State.momoPos = new Vector2(.6f, .5f);
            yield return Capture("MomoCarryPhone",1067,480);
            bool flew = false;
            for (float t = 0; t < 8 && State.momoMeals == 0; t += Time.unscaledDeltaTime)
            {
                fish.pos = fish.goal = new Vector2(-3, .5f);
                yield return null;
                if (flew || !view.MomoPelletFlying) continue;
                flew = true;
                Assert.AreEqual("MomoThrow2", view.MomoLook, "the real pellet leaves her open paws");
                yield return Capture("MomoThrowPhone",1067,480);
            }
            Assert.True(flew, "the pellet is seen on its way");
            Assert.AreEqual(1, State.momoMeals);
            yield return null;
            Assert.AreEqual("MomoThrow3", view.MomoLook);
            Assert.True(view.MomoLooping);
            for (int i = 0; i < 6; i++)
            {
                yield return Capture("MomoLoop" + i,1067,480);
                yield return new WaitForSecondsRealtime(.06f);
            }
            yield return new WaitForSecondsRealtime(1);
            Assert.AreEqual(Words.Say("Each meal costs {0} coins, the same as when you feed them", 5), hud.LessonText);
            yield return Capture("MomoCostsPhone",1067,480);
            var seen = new System.Collections.Generic.HashSet<string>();
            for (float t = 0; t < 5; t += Time.unscaledDeltaTime)
            {
                fish.fullness = 1;
                seen.Add(view.MomoLook);
                yield return null;
            }
            for (int i = 1; i <= 6; i++) Assert.True(seen.Contains("MomoPaddle" + i), "stroke " + i);
            Assert.True(seen.Contains("MomoBlink"));
            State.reducedMotion = true;
            yield return null;
            yield return null;
            Assert.AreEqual("Momo", view.MomoLook, "one still picture");
            State.reducedMotion = false;
            State.momoLesson = AquariumSimulation.MomoGrows;
            yield return null;
            yield return null;
            Assert.True(hud.HandShowing, "points at the upgrades");
            yield return Capture("MomoGrowsPhone",1067,480);
            hud.PressUpgrades();
            yield return null;
            Assert.True(hud.UpgradeTabShowing(5));
            Assert.AreEqual(5, hud.UpgradeTab, "the lesson leads to her tab");
            Assert.AreEqual(AquariumSimulation.MomoKnown, State.momoLesson);
            Assert.AreEqual(3, hud.UpgradeRowsShown);
            StringAssert.StartsWith("Notices hunger | ", hud.UpgradeRowText(0));
            StringAssert.StartsWith("Swim speed | ", hud.UpgradeRowText(1));
            StringAssert.StartsWith("Rest between meals | ", hud.UpgradeRowText(2));
            State.bloo = true;
            yield return Capture("MomoUpgradesPhone",1067,480);
            hud.PressUpgradeClose();
            yield return null;
            State.chomper.phase = (int)ChomperPhase.Active;
            State.chomper.health = 8;
            State.chomper.pos = new Vector2(6, 1);
            yield return new WaitForSecondsRealtime(.6f);
            yield return Capture("MomoDashPhone",1067,480);
            for (float t = 0; t < 6 && view.MomoLook != "MomoTuck"; t += Time.unscaledDeltaTime) yield return null;
            Assert.AreEqual("MomoTuck", view.MomoLook);
            yield return Capture("MomoHidesPhone",1067,480);
        }

        // #292: a goal's coins lie in a heap, fly to the purse on the tap, and the purse counts up as they land.
        [UnityTest] public IEnumerator GoalCoinsFlyToThePurse([Values(false, true)] bool calm)
        {
            CoveGame.Mode = GameMode.Adventure;
            CoveGame.Guided = true;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            State.guide = 0;
            State.reducedMotion = calm;
            State.balance = 1000;
            State.chomper.nextIn = 1e6f;
            Assert.True(game.Simulation.Buy());
            Assert.True(game.Simulation.Buy());
            foreach (var f in State.fish) f.fullness = 1;
            for (int i = 0; i < 30 && !hud.MissionShowing; i++) yield return null;
            Assert.True(hud.MissionShowing);
            Assert.AreEqual(8, hud.HeapCoins, "25 coins");
            yield return new WaitForSecondsRealtime(.7f);
            if (!calm)
            {
                yield return Capture("GoalHeapPhone",1067,480);
                // The largest prize fits too.
                var goals = game.Simulation.Missions;
                int largest = 0;
                for (int i = 0; i < goals.Count; i++)
                    if (goals[i].grants == MissionUnlock.None && goals[i].reward > goals[largest].reward) largest = i;
                hud.ShowMission(largest);
                yield return new WaitForSecondsRealtime(1.1f);
                yield return Capture("GoalHeapFullPhone",1067,480);
                hud.ShowMission(0);
            }
            int before = State.balance;
            string shown = hud.WalletText;
            game.ContinueMission();
            Assert.AreEqual(before + 25, State.balance, "paid with the tap");
            yield return null;
            if (calm)
            {
                Assert.AreEqual(0, hud.CoinsFlying);
                Assert.AreNotEqual(shown, hud.WalletText);
                Assert.AreEqual("+25", hud.SpentText);
                yield break;
            }
            Assert.AreEqual(8, hud.CoinsFlying);
            Assert.AreEqual(shown, hud.WalletText, "none has landed yet");
            yield return new WaitForSecondsRealtime(.42f);
            yield return Capture("GoalCoinsFlyPhone",1067,480);
            for (int i = 0; i < 300 && hud.CoinsFlying > 0; i++) yield return null;
            Assert.AreEqual(0, hud.CoinsFlying);
            yield return null;
            Assert.AreEqual(State.balance.ToString("N0", System.Globalization.CultureInfo.InvariantCulture), hud.WalletText.Replace(".", ","));
            Assert.AreEqual("+25", hud.SpentText);
            yield return Capture("GoalCoinsLandPhone",1067,480);
        }

        // #280: in an Adventure a goal brings Momo to the shop, once its reward is taken.
        [UnityTest] public IEnumerator AGoalBringsMomo()
        {
            CoveGame.Mode = GameMode.Adventure;
            CoveGame.Guided = true;
            Words.Language = Language.Spanish;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            var hud = Object.FindFirstObjectByType<CoveHud>();
            var sim = game.Simulation;
            State.guide = 0;
            State.missionsStarted = true;
            State.lumi = State.koro = State.linkSeen = State.firstMeal = true;
            State.chomper.nextIn = 1e6f;
            State.goals |= 63;
            State.owed |= 1 << 5;
            yield return null;
            Assert.False(sim.MomoUnlocked, "not before the reward is taken");
            Assert.True(game.OpenReward());
            StringAssert.Contains("Momo: ", hud.MissionDoneText);
            StringAssert.Contains(Words.Say("Unlock {0}", "Momo"), hud.MissionDoneText);
            yield return new WaitForSecondsRealtime(.7f);
            yield return Capture("MomoGoalPhone",1067,480);
            game.ContinueMission();
            yield return null;
            yield return null;
            Assert.True(sim.MomoUnlocked);
            Assert.True(GameObject.Find("Buy Momo"));
            yield return Capture("MomoOfferPhone",1067,480);
        }

        [UnityTest] public IEnumerator HelperPurchasesAndMovement()
        {
            var sim = game.Simulation;
            if (!sim.Ecosystem) Assert.Ignore("Ecosystem experiment only");
            sim.EncountersEnabled = false; // this test is about helpers; Chomper has his own (#45)
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                var adult = State.fish[0];
                State.balance = 300;
                adult.stage = 1;
                adult.fullness = 1;
                // Close to Lumi's home, inside even the smaller starting glow (#152).
                adult.pos = new Vector2(-1,1);
                adult.goal = new Vector2(1,1);
                // The shop is activated during Update and registered by the next canvas pass.
                yield return null;
                Canvas.ForceUpdateCanvases();
                yield return null;
                yield return Click(mouse,ScreenPoint("Buy Lumi"));
                yield return Click(mouse,ScreenPoint("Buy Koro"));
                Assert.True(State.lumi && State.koro);
                Assert.False(State.linkSeen, "buying Lumi alone is not the first link (#149)");
                Assert.AreEqual(75,State.balance);
                Assert.AreEqual(.2f,adult.boost,1e-6f,"Lumi's starting boost (#114)");
                adult.production = 8;
                sim.Tick();
                for(int i=0;i<500 && State.koroPickups==0;i++) sim.Tick();
                Assert.AreEqual(1,State.koroPickups);
                Assert.AreEqual(90,State.balance);
                adult.goal = new Vector2(-4,0);
                adult.production = 8;
                sim.Tick();
                for (int i=0;i<102;i++) sim.Tick();
                Assert.True(sim.Feed(new Vector2(-3,1)));
                sim.Paused = true;
                view.Draw(State,1);
                yield return null;
                if (Application.isBatchMode && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                    yield return Capture("Ecosystem",1600,900);
            }
            finally { InputSystem.RemoveDevice(mouse); }
        }

        [UnityTest] public IEnumerator GrowthPurchaseAndComparison()
        {
            var sim = game.Simulation;
            var fish = State.fish[0];
            float startAge = fish.age;
            yield return new WaitForSeconds(.1f);
            Assert.Greater(fish.age,startAge);
            // Growth gates, not appetite (#10): make the fish hungry enough before each pellet.
            for (int i=0; i<3; i++)
            {
                fish.fullness = .5f;
                Assert.True(sim.Feed(fish.pos));
                for (int j=0; j<60; j++) sim.Tick();
            }
            fish.fullness = 1;
            for (int i=0; i<3300 && fish.age < 55.1f; i++) sim.Tick();
            Assert.AreEqual(1,fish.stage);
            Assert.True(State.coins[0].active);
            Assert.True(sim.Buy());
            Assert.True(sim.Feed(new Vector2(4,2)));
            sim.Paused = true;
            yield return null;
            // Allow the presentation's growth easing to finish without disturbing the test fixture.
            view.Draw(State,1);
            yield return null;
            if (Application.isBatchMode && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                yield return Capture("SunlitCove",1600,900);
                view.MeshMode = true;
                yield return Capture("GoldieMesh",1600,900);
                view.MeshMode = false;
                yield return Capture("Wide",2200,900);
                yield return Capture("Phone",848,477);
                sim.Paused = false;
                Assert.True(sim.Sweep(State.coins[0].pos,State.coins[0].pos,.54f));
                sim.Paused = true;
                yield return Capture("Pickup",1600,900);
                game.Pause(true);
                yield return Capture("Paused",1600,900);
                game.Pause(false);
                sim.Paused = true;
                // Hunger cue at gameplay scale: the adult starving, the new Goldie hungry.
                State.fish[0].fullness = 0;
                State.fish[0].empty = 99;
                State.fish[1].fullness = .08f;
                view.Draw(State,1);
                yield return Capture("Hunger",1600,900);
            }
        }

        internal static IEnumerator Capture(string name,int w,int h,System.Action check = null)
        {
            var cam = Camera.main;
            var target = RenderTexture.GetTemporary(w,h,24);
            var scaler = Object.FindFirstObjectByType<CanvasScaler>();
            scaler.enabled = false;
            var canvas = scaler.GetComponent<Canvas>();
            cam.targetTexture = target;
            canvas.scaleFactor = h / 900f;
            foreach (var label in canvas.GetComponentsInChildren<Text>()) label.SetAllDirty();
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
            var tank = Object.FindFirstObjectByType<TankView>();
            if (!tank.SafeAreaOverride.HasValue)
            {
                Assert.AreEqual(w/2f, tank.ToScreen(Vector2.zero).x, 1);
                Assert.AreEqual(h*.517f, tank.ToScreen(Vector2.zero).y, 1);
            }
            cam.Render();
            var active = RenderTexture.active;
            RenderTexture.active = target;
            var frame = new Texture2D(w,h,TextureFormat.RGB24,false);
            frame.ReadPixels(new Rect(0,0,w,h),0,0);
            frame.Apply();
            var folder = Path.GetFullPath("../Local");
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder,name+".png"),frame.EncodeToPNG());
            RenderTexture.active = active;
            cam.targetTexture = null;
            // Checked while the capture's screen size still applies, reported after everything is put back.
            System.Exception failed = null;
            if (check != null)
            {
                cam.targetTexture = target;
                try { check(); } catch (System.Exception x) { failed = x; }
                cam.targetTexture = null;
            }
            RenderTexture.ReleaseTemporary(target);
            Object.Destroy(frame);
            scaler.enabled = true;
            if (failed != null) throw failed;
        }
    }
}
