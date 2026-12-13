using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AquaHaven
{
    public sealed class CoveGame : MonoBehaviour
    {
        [SerializeField] CoveBalance rules;
        [SerializeField] CoveAudio sound;
        [SerializeField] TankView view;
        [SerializeField] CoveHud hud;
        [SerializeField] WaterInput water;
        [SerializeField, Range(1, 10)] int debugSpeed = 1;
        public AquariumSimulation Simulation { get; private set; }
        TankStore store;
        float remainder, saveIn;
        bool dirty;
        public static bool IsolateSaves { get; set; }
        public int Speed => Debug.isDebugBuild ? debugSpeed : 1;

        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            if (!Application.isBatchMode && !IsolateSaves) store = new TankStore(Application.persistentDataPath, rules.Variant);
            var saved = store?.Load();
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            // Windows derives the save path from both company and product names.
            if (store != null && saved == null)
            {
                var legacy = System.IO.Path.Combine(Application.persistentDataPath, "..", "..", "Aqua Haven", "Aqua Haven");
                saved = new TankStore(legacy, rules.Variant).Load();
            }
#endif
            Simulation = new AquariumSimulation(rules, saved);
            Debug.Log($"Cove experiment {rules.Variant}");
            view.Configure(Simulation.Ecosystem, rules);
            Simulation.AuraChanged += OnAura;
            Simulation.KoroCollected += view.Snap;
            Simulation.Ate += view.Eat;
            Simulation.Produced += view.Produce;
            Simulation.Grew += OnGrowth;
            Simulation.Collected += OnCollection;
            sound.Bind(Simulation);
            hud.Bind(this, rules, view);
            view.Layout();
            view.Draw(Simulation.State, 0);
            hud.Refresh();
        }

        void Update()
        {
            view.Layout();
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) Pause(!Simulation.Paused);
            float dt = Simulation.Paused ? 0 : Mathf.Min(.1f, Time.unscaledDeltaTime);
            remainder += dt * Speed;
            while (remainder >= AquariumSimulation.Step)
            {
                Simulation.Tick();
                remainder -= AquariumSimulation.Step;
            }
            view.Draw(Simulation.State, dt);
            hud.Refresh();
            saveIn += dt;
            if ((dirty && saveIn > 1) || saveIn > 20) Save();
        }

        public void Pause(bool pause)
        {
            water.Cancel();
            Simulation.Paused = pause;
            sound.Pause(pause);
            sound.Click();
            hud.ShowPause(pause);
            if (pause) Save();
        }

        public void Buy()
        {
            bool bought = Simulation.Buy();
            sound.Purchase(bought);
            if (bought)
            {
                hud.Notify("Welcome, Goldie!");
                dirty = true;
            }
            else hud.Notify(Simulation.State.fish.Count >= rules.Capacity
                ? $"Tank full ({rules.Capacity} Goldies). Evolve them for bigger coins" : "Collect more coins", 2.5f);
        }

        void OnAura(Goldie f)
        {
            view.Mark(f);
            if (f.boost <= 0 || Simulation.State.linkSeen) return;
            hud.Notify($"Coins +{f.boost:0%} in the ring", 2.5f);
            dirty = true;
        }

        public void BuyHelper(bool lumi)
        {
            var state = Simulation.State;
            if (lumi ? state.lumi : state.koro)
            {
                // One of each helper per tank (GAME_DESIGN: one strongest modifier of each type).
                if (lumi) view.LumiArrived();
                hud.Notify(lumi ? "One Lumi per tank" : "One Koro per tank");
                return;
            }
            bool bought = lumi ? Simulation.BuyLumi() : Simulation.BuyKoro();
            sound.Purchase(bought);
            if (bought)
            {
                dirty = true;
                if (lumi) view.LumiArrived();
                hud.Notify(lumi ? "Lumi joined!" : "Koro joined!");
            }
            else hud.Notify("Collect more coins");
        }

        public void QuickFeed()
        {
            var fish = Simulation.State.fish;
            var target = fish[0];
            foreach (var f in fish) if (f.fullness < target.fullness) target = f;
            Drop(view.ToScreen(new Vector2(target.pos.x, Mathf.Min(3, target.pos.y + 1.65f))));
        }

        public void Drop(Vector2 screen)
        {
            if (Simulation.Feed(view.ToTank(screen)))
            {
                sound.Feed();
                dirty = true;
            }
            else hud.Notify(Simulation.State.balance < rules.Food ? "Wait for a meal or collect a coin" : "Wait for a free spot");
        }

        public bool Collect(Vector2 from, Vector2 to) => Simulation.Sweep(view.ToTank(from), view.ToTank(to), .54f);

        void OnGrowth(Goldie f)
        {
            view.Grow(f);
            hud.Notify(f.stage == 1 ? "Goldie grew up!" : "Goldie evolved!");
            dirty = true;
        }

        void OnCollection(Vector2 point)
        {
            hud.Reward(point, rules.Value);
            dirty = true;
        }

        public void Quit()
        {
            Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void ToggleSpeed()
        {
            if (Debug.isDebugBuild) debugSpeed = debugSpeed == 1 ? 5 : 1;
        }

        public void Restart()
        {
            var fresh = new AquariumSimulation(rules);
            fresh.State.reducedMotion = Simulation.State.reducedMotion;
            if (store != null && !store.Save(fresh.State))
            {
                hud.Notify("Could not reset save");
                return;
            }
            store = null;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void Save()
        {
            saveIn = 0;
            dirty = false;
            if (store != null && !store.Save(Simulation.State)) hud.Notify("Could not save");
        }

        void OnApplicationPause(bool suspended)
        {
            if (suspended && Simulation != null) Pause(true);
        }

        void OnApplicationQuit() => Save();
    }
}
