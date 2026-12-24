using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static AquaHaven.Words;

namespace AquaHaven
{
    public sealed partial class CoveGame : MonoBehaviour
    {
        [SerializeField] CoveBalance rules;
        // The Adventure missions (#84); Cove tanks ignore them.
        [SerializeField] MissionList missions;
        [Tooltip("Emerald Forest's goals (#166)")]
        [SerializeField] MissionList forestMissions;
        [Tooltip("Forgotten Kingdom's goals (#194)")]
        [SerializeField] MissionList kingdomMissions;
        [SerializeField] CoveAudio sound;
        [SerializeField] TankView view;
        [SerializeField] CoveHud hud;
        [SerializeField] WaterInput water;
        [SerializeField, Range(1, 10)] float debugSpeed = 1;
        public AquariumSimulation Simulation { get; private set; }
        TankStore store;
        float remainder, saveIn;
        bool dirty;
        // Which tanks have a save, by GameMode, for the start screen.
        readonly bool[] tankSaved = new bool[GameModes.Count];
        const string LastMode = "AquaHaven.Mode", ForestKey = "AquaHaven.Forest", KingdomKey = "AquaHaven.Kingdom",
            TestKey = "AquaHaven.TestAllTanks", LanguageKey = "AquaHaven.Language",
            GuidedKey = "AquaHaven.Guided", MomoMetKey = "AquaHaven.MomoMet";
        // Emerald Forest opens once the Sunlit Cove Adventure is restored (#166), and stays open. Test builds keep the
        // locks too, and have a switch on the start screen that opens every tank (#217).
        public static bool ForestOpen { get; set; }
        // The Forgotten Kingdom opens in the same way once Emerald Forest is restored (#194).
        public static bool KingdomOpen { get; set; }
        // The player has been offered the first steps (#245). True in tests, unless one of them wants the lessons.
        public static bool Guided { get; set; } = true;
        public static bool IsolateSaves { get; set; }
        // The mode being played; each mode loads its own save.
        public static GameMode Mode { get; set; }
        // True once the start screen has been answered in this run, so reloads skip it. Tests set it to skip the screen.
        public static bool Launched { get; set; }
        // Play data (#216). Kept across tank reloads because Unity's services start once per run. Null in tests and
        // batch runs unless a test sets its own.
        public static ITelemetry Telemetry { get; set; }
        PlayMetrics metrics;
        public float Speed => Debug.isDebugBuild ? debugSpeed : 1;
        public CoveAudio Sound => sound;
        // The daily shell (#254), shared by every aquarium.
        public DailyShell Shell { get; private set; }
        // The fastest victory in each aquarium (#300).
        public BestTimes Best { get; private set; }
        // The win on show has just set the best time.
        public bool NewBest { get; private set; }

        public int OpenShell()
        {
            int gift = Shell.Open(DailyShell.DayOf(System.DateTime.Now));
            if (gift > 0) sound.ShellOpens();
            view.Keepsake = Shell.Shown;
            return gift;
        }

        public void ShowKeepsake(int keepsake)
        {
            sound.Click();
            Shell.Show(keepsake);
            view.Keepsake = Shell.Shown;
        }

        // Coins from the shell reach the aquarium the player enters.
        void PayShell()
        {
            int coins = Shell.TakeCoins();
            if (coins == 0) return;
            Simulation.State.balance += coins;
            hud.Notify(Say("A gift from the daily shell: {0} coins", coins), 4);
            Save();
        }

        // Back on Android, Escape on a keyboard. An action hears every press, even the first one from a keyboard that
        // only just appeared and one released within the same frame; reading the key directly missed those (#173).
        readonly InputAction back = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape");

        void OnEnable() => back.Enable();
        void OnDisable() => back.Disable();
        void OnDestroy() => back.Dispose();

        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            if (!Application.isBatchMode && !IsolateSaves)
            {
                // The player's choice, or the phone's language until they make one (#244).
                Words.Language = PlayerPrefs.HasKey(LanguageKey)
                    ? (Language)Mathf.Clamp(PlayerPrefs.GetInt(LanguageKey), 0, Words.Count - 1)
                    : FromSystem(Application.systemLanguage);
                Guided = PlayerPrefs.GetInt(GuidedKey) == 1;
                if (!Launched) Mode = (GameMode)Mathf.Clamp(PlayerPrefs.GetInt(LastMode), 0, GameModes.Count - 1);
                store = new TankStore(Application.persistentDataPath, rules.Variant, Mode);
            }
            var saved = Practicing ? null : store == null ? handedOver : store.Load();
            handedOver = null;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            // Windows derives the save path from both company and product names.
            if (store != null && saved == null && Mode == GameMode.Cove)
            {
                var legacy = System.IO.Path.Combine(Application.persistentDataPath, "..", "..", "Aqua Haven", "Aqua Haven");
                saved = new TankStore(legacy, rules.Variant).Load();
            }
#endif
            Simulation = new AquariumSimulation(rules, saved, null, Mode);
            // A gift on the first arrival in each later aquarium (#253). A restarted tank has a save, so it comes once.
            bool arrived = store != null && saved == null && (Mode == GameMode.Forest || Mode == GameMode.Kingdom);
            if (arrived) Simulation.State.balance += rules.ArrivalGift;
            Simulation.Missions = MissionsOf(Mode);
            Simulation.MissionCompleted += OnMissionCompleted;
            Simulation.HoldRewards = true;
            // Rewards still waiting when the game was closed.
            for (int i = 0; Simulation.Missions != null && i < Simulation.Missions.Count; i++) if (Simulation.Owed(i)) introductions.Add(i);
            Simulation.GuideFinished += OnGuideFinished;
            if (store != null && Telemetry == null) Telemetry = new UnityTelemetry();
            if (Telemetry != null && !Practicing) metrics = new PlayMetrics(Telemetry, Simulation);
            Debug.Log($"Cove experiment {rules.Variant}, mode {Mode}");
            view.Configure(Simulation.Ecosystem, rules);
            view.Forest = Mode == GameMode.Forest;
            view.Kingdom = Mode == GameMode.Kingdom;
            Simulation.AuraChanged += OnAura;
            Simulation.KoroCollected += view.Snap;
            Simulation.Ate += view.Eat;
            Simulation.Produced += view.Produce;
            Simulation.Grew += OnGrowth;
            Simulation.Collected += OnCollection;
            // Chomper visits once his art and input exist (#43, #44, #45).
            Simulation.EncountersEnabled = true;
            Simulation.ChomperHit += OnChomperHit;
            Simulation.Scared += fish => view.ChomperLunge(Simulation.Acting, fish.pos);
            Simulation.PairBroken += () => hud.Notify(Say("One down, one to go!"), 2.5f);
            Simulation.ChomperChanged += OnChomper;
            Simulation.EelHit += OnEelHit;
            Simulation.EelGlanced += OnEelGlanced;
            Simulation.EelMissed += OnEelMissed;
            Simulation.EelChanged += OnEel;
            Simulation.CrabHit += OnCrabHit;
            Simulation.CrabGlanced += OnCrabGlanced;
            Simulation.CrabBroke += OnCrabBroke;
            Simulation.CrabChanged += OnCrab;
            Simulation.CrabGrabbed += OnCrabGrabbed;
            Simulation.CrabFreed += OnCrabFreed;
            Simulation.Crushed += OnCrushed;
            Simulation.BlooRepelled += OnBlooRepelled;
            Simulation.MomoThrew += _ => sound.MomoFeeds();
            Simulation.MomoFed += fish => { view.MomoServed(fish, Simulation.State.reducedMotion); dirty = true; };
            Simulation.CoinStolen += from => view.CoinStolen(from, Simulation.Acting);
            Simulation.LootSettled += OnLootSettled;
            Simulation.TreasureArrived += OnTreasureArrived;
            Simulation.TreasureCollected += OnTreasureCollected;
            Simulation.Won += OnWon;
            Simulation.StarveWarned += OnStarveWarned;
            Simulation.Rescued += OnRescued;
            Simulation.Starved += OnStarved;
            Simulation.Stranded += OnStranded;
            sound.Bind(Simulation, rules.ChomperWarning);
            sound.LoadVolumes(store != null);
            Shell = new DailyShell(store != null);
            Best = new BestTimes(store != null);
            OpenResearch();
            OpenLeaderboard();
            view.Keepsake = Shell.Shown;
            hud.Bind(this, rules, view);
            view.Layout();
            view.ReefStages = Simulation.ReefStages;
            Simulation.TankScale = view.TankScale;
            view.KelpReach = Simulation.KelpReach;
            view.Draw(Simulation.State, 0);
            view.DrawChomper(Simulation, 0);
            view.PlaceGate(Simulation);
            view.DrawEel(Simulation, 0);
            view.DrawCrab(Simulation, 0);
            view.DrawBloo(Simulation, 0);
            hud.Refresh();
            if (Launched)
            {
                if (Practicing)
                {
                    BeginPractice();
                    return;
                }
                WelcomeNewPlayer();
                PayShell();
                if (Simulation.State.round > 0 && Simulation.State.playTime <= 0)
                    hud.Notify(Say("Round {0}! Your permanent upgrades are with you", Simulation.Round), 5);
                if (arrived)
                {
                    sound.Arrive();
                    hud.Notify(Say("A gift for your new aquarium: {0} coins", rules.ArrivalGift), 5);
                    Save();
                }
                return;
            }
            // On launch the tank waits behind the start screen until a mode is chosen (#29).
            for (int i = 0; i < tankSaved.Length && store != null; i++)
                tankSaved[i] = i == (int)Mode ? saved != null
                    : new TankStore(Application.persistentDataPath, rules.Variant, (GameMode)i).Exists;
            CheckTanks();
            Simulation.Paused = true;
            hud.ShowStart(true, tankSaved, ForestOpen, KingdomOpen);
            // Asked once, before the first tank (#216).
            if (Telemetry != null && Telemetry.Choice == ShareChoice.Unasked) AskToShare();
            LookForUpdate();
        }

        // Only in a tank nobody has touched yet: whoever has played before is not sent back to school.
        void WelcomeNewPlayer()
        {
            var state = Simulation.State;
            if (Guided || Simulation.Guiding || state.firstMeal || state.fish.Count != 1 || state.playTime > 5) return;
            Simulation.Paused = true;
            hud.ShowStory(true);
        }

        // The answer to the welcome: play the first steps, or go straight in. It is asked once; the tank itself remembers
        // the step the player is on.
        public void BeginGuide(bool teach)
        {
            sound.Click();
            if (teach) Simulation.StartGuide();
            RememberGuided();
            hud.ShowStory(false);
            Simulation.Paused = false;
            Save();
        }

        public void SkipGuide()
        {
            if (Practicing)
            {
                EndPractice();
                return;
            }
            sound.Click();
            Simulation.SkipGuide();
            Save();
        }

        void OnGuideFinished()
        {
            sound.Purchase(true);
            hud.Notify(Say("Well done! Here are {0} coins", AquariumSimulation.GuideReward), 3);
            dirty = true;
        }

        void RememberGuided()
        {
            Guided = true;
            if (store == null) return;
            PlayerPrefs.SetInt(GuidedKey, 1);
            PlayerPrefs.Save();
        }

        public bool SharesData => Telemetry != null && Telemetry.Choice == ShareChoice.Yes;

        // Play data is offered only to players who say they are 16 or over, so the age question comes first.
        public bool OffersSharing => Telemetry == null || Telemetry.Age != AgeAnswer.Under16;

        void AskToShare()
        {
            if (Telemetry != null && Telemetry.Age == AgeAnswer.Unasked) hud.ShowAge(true);
            else hud.ShowShare(true);
        }

        public void AnswerAge(bool sixteenOrOver)
        {
            sound.Click();
            Telemetry?.AnswerAge(sixteenOrOver);
            hud.ShowAge(false);
            if (sixteenOrOver) hud.ShowShare(true);
        }

        // The player's answer to the play data question (#216).
        public void ShareData(bool share)
        {
            sound.Click();
            Telemetry?.Choose(share);
            hud.ShowShare(false);
        }

        // Settings: stopping takes one tap; starting shows the question first, with what is sent. Under 16 has no such row.
        public void ToggleShareData()
        {
            if (SharesData) ShareData(false);
            else if (OffersSharing)
            {
                sound.Click();
                AskToShare();
            }
        }

        void Start()
        {
            sound.ApplyVolumes();
            if (retried) sound.Retry();
            retried = false;
            if (!backToSettings) return;
            backToSettings = false;
            Pause(true);
            hud.ShowSettings(true);
        }

        void Update()
        {
            view.Layout();
            bool closed = false;
            if (hud.HelpShowing || hud.StoryShowing || hud.MomoIntroShowing || hud.LanguagesShowing || hud.ShellShowing || hud.UpdateShowing || hud.RoundShowing || hud.ResearchShowing || hud.StartMenuShowing ||
                hud.LeaderboardShowing)
            {
                bool closes = closed = back.WasPressedThisFrame();
                // It stays open under what was opened from it.
                if (closes && hud.StartMenuShowing && !hud.HelpShowing && !hud.LanguagesShowing) hud.ShowStartMenu(false);
                if (closes && hud.HelpShowing) hud.ShowHelp(false);
                if (closes && hud.MomoIntroShowing) MetMomo();
                if (closes && hud.LanguagesShowing) hud.ShowLanguages(false);
                if (closes && hud.ShellShowing) hud.ShowShell(false);
                if (closes && hud.RoundShowing) hud.ShowRound(false);
                if (closes && hud.ResearchShowing) hud.ShowResearch(false);
                if (closes && hud.LeaderboardShowing) hud.BackFromLeaderboard();
                if (closes && hud.UpdateShowing) AnswerUpdate(false);
            }
            // Back on the start screen leaves the game, as its Exit button does (#164).
            else if (hud.AtStart && hud.CanExit && back.WasPressedThisFrame()) Quit();
            if (!closed && !hud.AtStart && !hud.PractisedShowing && !hud.WinShowing && !hud.StrandedShowing && !hud.MissionShowing && back.WasPressedThisFrame())
            {
                // Back closes the upgrade shop before it pauses.
                if (Shopping) ShowUpgrades(false);
                else if (hud.SettingsShowing) hud.ShowSettings(false);
                else Pause(!Simulation.Paused);
            }
            float dt = Simulation.Paused || Shopping ? 0 : Mathf.Min(.1f, Time.unscaledDeltaTime);
            if (!Simulation.Paused) metrics?.Playing();
            remainder += dt * Speed;
            Simulation.State.hurried |= dt > 0 && Speed > 1;
            while (remainder >= AquariumSimulation.Step)
            {
                Simulation.Tick();
                remainder -= AquariumSimulation.Step;
            }
            view.ReefStages = Simulation.ReefStages;
            Simulation.TankScale = view.TankScale;
            view.KelpReach = Simulation.KelpReach;
            view.Draw(Simulation.State, dt);
            DrawKeepsake(dt);
            view.DrawChomper(Simulation, dt);
            view.PlaceGate(Simulation);
            view.DrawEel(Simulation, dt);
            view.DrawCrab(Simulation, dt);
            view.DrawBloo(Simulation, dt);
            view.DrawMomo(Simulation, dt);
            view.DrawTula(Simulation, dt);
            WatchResearch(dt);
            view.DrawDying(Mathf.Min(.1f, Time.unscaledDeltaTime));
            if (strandedPending && view.Dying == 0)
            {
                strandedPending = false;
                hud.ShowStranded(true);
            }
            if (introductions.Count > 0 && CanIntroduce)
            {
                Introduce(introductions[0]);
                introductions.RemoveAt(0);
            }
            LookAtPractice();
            hud.Refresh();
            OfferUpdate();
            LookAtLeaderboard();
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

        public void Choose(GameMode mode)
        {
            Launched = true;
            sound.Click();
            if (store != null)
            {
                PlayerPrefs.SetInt(LastMode, (int)mode);
                PlayerPrefs.Save();
            }
            if (mode == Mode)
            {
                hud.ShowStart(false, tankSaved, ForestOpen, KingdomOpen);
                Simulation.Paused = false;
                PayShell();
                WelcomeNewPlayer();
                return;
            }
            // Another mode loads its own tank: save this one and reload the scene.
            metrics?.Leave("switched");
            Save();
            Mode = mode;
            store = null;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Set while the scene loads again for a language chosen in the settings of a running game (#277).
        static bool backToSettings;

        // A language from the list (#244, #249). The scene loads again, so every text is written afresh, and the player is
        // back where they chose it.
        public void ChooseLanguage(Language language)
        {
            sound.Click();
            if (language == Words.Language)
            {
                hud.ShowLanguages(false);
                return;
            }
            Save();
            Words.Language = language;
            if (store != null)
            {
                PlayerPrefs.SetInt(LanguageKey, (int)Words.Language);
                PlayerPrefs.Save();
            }
            store = null;
            Launched = backToSettings = !hud.AtStart;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Back to the start screen from the pause menu; the tank stays paused behind it.
        public void Home()
        {
            if (Practicing)
            {
                EndPractice();
                return;
            }
            metrics?.Leave("home");
            water.Cancel();
            Simulation.Paused = true;
            Save();
            if (store != null)
                for (int i = 0; i < tankSaved.Length; i++)
                    tankSaved[i] = i == (int)Mode || new TankStore(Application.persistentDataPath, rules.Variant, (GameMode)i).Exists;
            CheckTanks();
            sound.Click();
            sound.Pause(false);
            hud.ShowPause(false);
            hud.ShowStart(true, tankSaved, ForestOpen, KingdomOpen);
        }

        public void Buy()
        {
            bool bought = Simulation.Buy();
            sound.Purchase(bought);
            if (bought)
            {
                metrics?.BoughtGoldie();
                hud.Notify(Say("Welcome, Goldie!"));
                dirty = true;
            }
            else hud.Notify(Simulation.State.fish.Count >= rules.Capacity
                ? Say("Tank full ({0} Goldies). Evolve them for bigger coins", rules.Capacity) : Say("Collect more coins"), 2.5f);
        }

        bool ringNoticed;

        void OnAura(Goldie f)
        {
            view.Mark(f);
            // Once per session until the first link: entering the ring no longer makes the link by itself (#149).
            if (f.boost <= 0 || Simulation.State.linkSeen || ringNoticed) return;
            ringNoticed = true;
            hud.Notify(Say("Coins +{0} in the ring", f.boost.ToString("0%")), 2.5f);
            dirty = true;
        }

        public void BuyHelper(bool lumi)
        {
            var state = Simulation.State;
            if (lumi ? state.lumi : state.koro)
            {
                // One of each helper per tank (GAME_DESIGN: one strongest modifier of each type).
                if (lumi) view.LumiArrived();
                hud.Notify(lumi ? Say("One Lumi per tank") : Say("One Koro per tank"));
                return;
            }
            bool bought = lumi ? Simulation.BuyLumi() : Simulation.BuyKoro();
            sound.Purchase(bought);
            if (bought)
            {
                dirty = true;
                metrics?.Bought(lumi ? "Lumi" : "Koro", 1);
                if (lumi) view.LumiArrived();
                hud.Notify(lumi ? Say("Lumi joined!") : Say("Koro joined!"));
            }
            else hud.Notify(Say("Collect more coins"));
        }

        // Momo, who feeds the fish (#280), one per tank.
        public void BuyMomo()
        {
            if (Simulation.State.momo)
            {
                hud.Notify(Say("One Momo per tank"));
                return;
            }
            if (Simulation.BuyMomo())
            {
                sound.MomoJoins();
                view.MomoJoined();
                dirty = true;
                metrics?.Bought("Momo", 1);
                // The first time ever, a window shows what she does (#344).
                if (PlayerPrefs.GetInt(MomoMetKey) == 0 && Simulation.State.momoLesson == AquariumSimulation.MomoShows)
                {
                    water.Cancel();
                    Simulation.Paused = true;
                    hud.ShowMomoIntro(true);
                }
                else hud.Notify(Say("Momo joined! She feeds very hungry fish"), 2.5f);
                return;
            }
            sound.Purchase(false);
            hud.Notify(Say("Collect more coins"));
        }

        public void MetMomo()
        {
            sound.Click();
            PlayerPrefs.SetInt(MomoMetKey, 1);
            hud.ShowMomoIntro(false);
            Simulation.Paused = false;
            Save();
        }

        // Bloo, the defender (#48, #49): offered once Chomper has appeared, one per tank.
        public void BuyBloo()
        {
            if (Simulation.State.bloo)
            {
                hud.Notify(Say("One Bloo per tank"));
                return;
            }
            bool bought = Simulation.BuyBloo();
            sound.Purchase(bought);
            if (bought)
            {
                dirty = true;
                metrics?.Bought("Bloo", 1);
                hud.Notify(Say("Bloo joined! It guards your fish from Chomper"), 2.5f);
            }
            else hud.Notify(Say("Collect more coins"));
        }

        // A goal done (#84, #109, #282). Play pauses behind a window that says what was achieved, and a tap on it takes the
        // coins or unlocks the new creature. It is held back while an enemy is in the tank; the pill stays gold meanwhile
        // and opens it too. The final goal completes the Adventure, which the win screen shows instead.
        void OnMissionCompleted(int index)
        {
            dirty = true;
            if (Simulation.IsFinalMission(index)) return;
            // Paid already, during the first steps.
            if (!Simulation.Owed(index) && (Simulation.Missions[index].grants & Introduced) == 0)
            {
                sound.Purchase(true);
                hud.CelebrateMission(index);
                hud.FlyCoins(Simulation.Missions[index].reward, false);
                return;
            }
            if (CanIntroduce) Introduce(index);
            else
            {
                introductions.Add(index);
                if (Simulation.Owed(index)) sound.Purchase(true);
            }
        }

        // The gold pill: takes the player to the reward that waits.
        public bool OpenReward()
        {
            int index = Simulation.FirstOwed;
            if (index < 0) return false;
            introductions.Remove(index);
            Introduce(index);
            return true;
        }

        const MissionUnlock Introduced = MissionUnlock.Lumi | MissionUnlock.Koro | MissionUnlock.Bloo | MissionUnlock.Momo;
        readonly System.Collections.Generic.List<int> introductions = new System.Collections.Generic.List<int>(4);

        // Nothing else on screen and Chomper away, so the window interrupts nothing.
        bool CanIntroduce => !(Practicing && Simulation.State.linkSeen) && !Simulation.Paused && !Simulation.Guiding && !Shopping && !hud.AtStart && !hud.MissionShowing && !hud.WinShowing &&
            !hud.StrandedShowing && !strandedPending && Simulation.Chomper.Phase == ChomperPhase.Idle &&
            Simulation.Eel.Phase == EelPhase.Idle && Simulation.Crab.Phase == CrabPhase.Idle;

        void Introduce(int index)
        {
            water.Cancel();
            Simulation.Paused = true;
            sound.Win();
            hud.ShowMission(index);
            Save();
        }


        public void ContinueMission()
        {
            sound.Click();
            int index = hud.MissionShown;
            hud.ShowMission(-1);
            Simulation.Paused = false;
            if (Simulation.Claim(index))
            {
                var goal = Simulation.Missions[index];
                // Coins ring as they land (#292).
                if (goal.reward <= 0 || (goal.grants & Introduced) != 0) sound.Purchase(true);
                hud.FlyCoins(goal.reward, true);
            }
            Save();
        }

        MissionList MissionsOf(GameMode mode) => mode == GameMode.Forest ? forestMissions
            : mode == GameMode.Kingdom ? kingdomMissions : missions;

        // Opens a tank for good once the one before it is restored, also when that happened before this version.
        void CheckTanks()
        {
            if (store != null) allTanks = Debug.isDebugBuild && PlayerPrefs.GetInt(TestKey) == 1;
            if (allTanks)
            {
                // Only on show: nothing is recorded as earned.
                ForestOpen = KingdomOpen = true;
                return;
            }
            if (store == null)
            {
                Look(Mode, Simulation.State);
                return;
            }
            if (!ForestOpen && IsOpen(ForestKey, GameMode.Adventure)) OpenNext(GameMode.Adventure);
            if (!KingdomOpen && IsOpen(KingdomKey, GameMode.Forest)) OpenNext(GameMode.Forest);
        }

        static bool allTanks;
        public bool AllTanksOpen => allTanks;

        // Test builds only: opens every tank to try it out, and puts the locks back.
        public void ToggleAllTanks()
        {
            if (!Debug.isDebugBuild) return;
            sound.Click();
            allTanks = !allTanks;
            if (store != null)
            {
                PlayerPrefs.SetInt(TestKey, allTanks ? 1 : 0);
                PlayerPrefs.Save();
            }
            ForestOpen = KingdomOpen = false;
            CheckTanks();
            hud.ShowStart(true, tankSaved, ForestOpen, KingdomOpen);
        }

        // Goals done and in all, for the cards of aquariums still locked (#253).
        readonly int[] goalsDone = new int[GameModes.Count];
        public (int done, int all) GoalsDone(GameMode mode) => (goalsDone[(int)mode], MissionsOf(mode).Count);

        // With only the last goal left, what it has so far: fully grown Goldies and restored stages (#306).
        readonly (int grown, int stages)?[] lastGoal = new (int, int)?[GameModes.Count];
        public (int grown, int stages)? LastGoal(GameMode mode) => lastGoal[(int)mode];
        public int TankSize => rules.Capacity;

        void Look(GameMode mode, TankState state)
        {
            if (!mode.IsAdventure()) return;
            var goals = MissionsOf(mode);
            goalsDone[(int)mode] = TankProgress.Done(state, goals);
            lastGoal[(int)mode] = null;
            if (TankProgress.OnlyLastLeft(state, goals))
                lastGoal[(int)mode] = (TankProgress.FullyGrown(state), TankProgress.Regrown(state));
        }

        bool IsOpen(string key, GameMode before)
        {
            if (PlayerPrefs.GetInt(key) == 1) return true;
            var state = Mode == before ? Simulation.State
                : new TankStore(Application.persistentDataPath, rules.Variant, before).Load();
            if (state == null) return false;
            Look(before, state);
            return TankProgress.Restored(state, MissionsOf(before));
        }

        // The tank a restored one leads to, or null at the end of the line.
        public static GameMode? NextTank(GameMode restored) => restored switch
        {
            GameMode.Adventure => GameMode.Forest,
            GameMode.Forest => GameMode.Kingdom,
            _ => null,
        };

        void OpenNext(GameMode restored)
        {
            if (Practicing) return;
            var next = NextTank(restored);
            if (next == null) return;
            if (next == GameMode.Forest) ForestOpen = true;
            else KingdomOpen = true;
            if (store == null) return;
            PlayerPrefs.SetInt(next == GameMode.Forest ? ForestKey : KingdomKey, 1);
            PlayerPrefs.Save();
        }

        // From the win screen: the restored tank stays as it is, and the next one begins.
        public void EnterNext()
        {
            var next = NextTank(Mode);
            if (next == null) return;
            Simulation.KeepPlaying();
            Choose(next.Value);
        }

        // The Cove is complete (#80): the tank waits behind the win screen until the player chooses.
        void OnWon()
        {
            water.Cancel();
            Simulation.Paused = true;
            sound.Win();
            OpenNext(Mode);
            NewBest = !Practicing && !Simulation.State.hurried && Simulation.State.round == 0 && Best.Record(Simulation.Mode, Simulation.State.playTime);
            CountRound();
            hud.ShowWin(true);
            Save();
        }

        // Adventure starvation (#7): warn once per danger, confirm a rescue, mark a loss, and stop on an empty tank.
        void OnStarveWarned(Goldie f)
        {
            sound.StarveWarning();
            dirty = true;
        }

        void OnRescued(Goldie f)
        {
            hud.Notify(Say("Goldie ate and is safe"), 2);
            dirty = true;
        }

        void OnStarved(Goldie f)
        {
            // The death plays out on the lost fish (#93), starting on the same frame as its sound.
            view.Remove(f, Simulation.State.reducedMotion);
            sound.FishLost();
            Lost(Say("A Goldie starved"));
        }

        void OnCrushed(Goldie f)
        {
            Haptics.Pulse(90, 255);
            view.Crush(f, Simulation.CrabPos, Simulation.State.reducedMotion);
            sound.EnemyLoss();
            Lost(Say("Reefcrab got a Goldie"));
        }

        void Lost(string message)
        {
            hud.Notify(message, 2.5f);
            Save();
        }

        void OnStranded()
        {
            water.Cancel();
            Simulation.Paused = true;
            // The last loss stays readable: the panel waits for the death to finish (#93).
            strandedPending = true;
            Save();
        }

        public void KeepPlaying()
        {
            Simulation.KeepPlaying();
            sound.Click();
            hud.ShowOnward(false);
            hud.ShowWin(false);
            Simulation.Paused = false;
            Save();
        }

        // The attack ended with loot: say how many coins came back, or got away (#95).
        // Sunken treasure (#28): a hint as it arrives, the reward where it was taken.
        void OnTreasureArrived(Vector2 point)
        {
            hud.Notify(Say("Treasure! Tap it before it fades"), 3);
            dirty = true;
        }

        void OnTreasureCollected(Vector2 point)
        {
            hud.Reward(point, rules.TreasureCoins);
            dirty = true;
        }

        void OnLootSettled(int coins, bool dropped)
        {
            hud.Notify(dropped ? coins == 1 ? Say("Chomper dropped 1 coin!") : Say("Chomper dropped {0} coins!", coins)
                : coins == 1 ? Say("Chomper got away with 1 coin") : Say("Chomper got away with {0} coins", coins), 2.5f);
        }

        void OnBlooRepelled()
        {
            view.BlooRepel(Simulation);
            dirty = true;
            if (Simulation.State.blooRepels == 1) hud.Notify(Say("Bloo shoved Chomper away!"), 2);
        }

        public void QuickFeed()
        {
            var fish = Simulation.State.fish;
            if (fish.Count == 0) return;
            var target = fish[0];
            foreach (var f in fish) if (f.fullness < target.fullness) target = f;
            Drop(view.ToScreen(new Vector2(target.pos.x, Mathf.Min(3, target.pos.y + 1.65f))));
        }

        // A few times each run: food for fish that are full is wasted, and nothing else says why (#245).
        int fullNotices;

        // True when the touch only brought the hidden controls back (#204).
        public bool Touch() => hud.Touch();

        public void Drop(Vector2 screen)
        {
            bool eaten = Simulation.SomeoneEats;
            if (Simulation.Feed(view.ToTank(screen)))
            {
                if (!eaten && fullNotices++ < 4) hud.Notify(Say("They are full. Fish eat when they are hungry: look for the bubble"), 3);
                sound.Feed();
                dirty = true;
            }
            else if (Simulation.FoodFull) hud.Notify(FoodFullMessage(Simulation.FoodLimit, Simulation.UpgradeOnSale(Upgrade.Food)));
            else hud.Notify(Simulation.State.balance < rules.Food ? Say("Wait for a meal or collect a coin") : Say("Wait for a free spot"));
        }

        // Why a drop was refused at the food limit (#114): the limit, then the way out.
        public static string FoodFullMessage(int limit, bool upgradeOnSale) =>
            limit == 1 ? upgradeOnSale ? Say("One pellet at a time. Get more in Upgrades")
                : Say("One pellet at a time. Wait for it to be eaten")
            : upgradeOnSale ? Say("{0} pellets at a time. Get more in Upgrades", limit)
                : Say("{0} pellets at a time. Wait for it to be eaten", limit);

        // The upgrade shop (#114): the tank holds still while it is open, so shopping never costs a fish a meal.
        public bool Shopping { get; private set; }
        bool reefBought;

        public void ShowUpgrades(bool open)
        {
            if (open == Shopping) return;
            water.Cancel();
            Shopping = open;
            sound.Click();
            hud.ShowUpgrades(open);
            if (open) Simulation.UpgradesSeen();
            if (open) return;
            Save();
            // A reef stage bought in the shop grows back now, over the open water (#13).
            if (reefBought) sound.ReefGrows();
            reefBought = false;
        }

        public void BuyUpgrade(Upgrade upgrade)
        {
            bool bought = Simulation.BuyUpgrade(upgrade);
            sound.Purchase(bought);
            if (!bought)
            {
                hud.UpgradeRefused(upgrade);
                return;
            }
            dirty = true;
            metrics?.Bought(upgrade.ToString(), Simulation.Level(upgrade));
            // Lumi's ring flashes at its new size or strength once the shop closes.
            if (upgrade == Upgrade.LumiRadius || upgrade == Upgrade.LumiBoost) view.LumiArrived();
            reefBought |= upgrade == Upgrade.Reef;
            hud.UpgradeBought(upgrade);
        }

        public bool Collect(Vector2 from, Vector2 to) => Simulation.Sweep(view.ToTank(from), view.ToTank(to), .54f);

        // True when the press landed on Chomper, even while the tap cooldown runs, on Eelshade (#179)
        // or on Reefcrab (#196), so it never feeds or collects (#44).
        public bool Strike(Vector2 screen)
        {
            var at = view.ToTank(screen);
            return Simulation.HitChomper(at) || Simulation.HitEel(at) || Simulation.HitCrab(view.ToTankFree(screen));
        }

        void OnEelHit()
        {
            view.EelHit();
            int left = Simulation.Eel.health;
            bool last = left <= 0;
            if (!last) hud.Notify(Say("Got him! {0} more", left), 1.5f);
            Shake(last);
            Haptics.Pulse(last ? 50 : 28, last ? 220 : 140);
        }

        void OnEelGlanced() => hud.Notify(Say("Wait until he coils, then watch the ring"), 1.5f);

        void OnEelMissed()
        {
            view.EelMissed();
            Haptics.Pulse(60, 90);
            hud.Notify(Say("Missed! He tightens his grip. Start again"), 2);
        }

        // Words back up the poses: what stopped, what to do and when it is over (#179).
        void OnEel(EelPhase from, EelPhase to)
        {
            dirty = true;
            if (to == EelPhase.Approaching) hud.Notify(Simulation.Fierce(Simulation.EelPower) ? Say("Eelshade is back, and stronger!") : Say("Eelshade is after Lumi!"), 3);
            else if (to == EelPhase.Coiled) hud.Notify(Say("Tap when the dot is in the bright arc"), 5);
            else if (to == EelPhase.Leaving)
            {
                if (from == EelPhase.Coiled) view.LumiArrived();
                hud.Notify(Say("Lumi is free! Her bonus is back"), 2.5f);
            }
        }

        void OnCrabHit()
        {
            view.CrabHit();
            Shake(false);
            Haptics.Pulse(28, 140);
        }

        void OnCrabGlanced() => hud.Notify(Simulation.Crab.Phase == CrabPhase.Approaching
            ? Say("Wait until he grabs the gate, then hit his claws") : Say("Aim for Reefcrab's claws!"), 1.5f);

        void OnCrabBroke()
        {
            Shake(true);
            Haptics.Pulse(50, 220);
            if (!Simulation.Crab.beaten) hud.Notify(Say("He's slipping! Both claws again"), 1.5f);
        }

        // The catch (#209): the claw to hit, until it opens or the Goldie is lost.
        void OnCrabGrabbed(Goldie f)
        {
            dirty = true;
            sound.StarveWarning();
            Haptics.Pulse(60, 220);
            hud.Notify(Say("He's got a Goldie! Hit that claw {0} times", Simulation.PryHits), 4);
        }

        void OnCrabFreed(Goldie f)
        {
            dirty = true;
            hud.Notify(Say("Goldie is free!"), 1.5f);
        }

        // Words back up the poses: what is shut, what to do and when it is over (#196).
        void OnCrab(CrabPhase from, CrabPhase to)
        {
            dirty = true;
            if (to == CrabPhase.Approaching) hud.Notify(Simulation.Fierce(Simulation.CrabPower) ? Say("Reefcrab is back, and stronger!") : Say("Reefcrab is after the shell gate!"), 3);
            else if (to == CrabPhase.Gripping) hud.Notify(Say("He grabs fish! Knock both claws loose"), 4);
            else if (to == CrabPhase.Leaving) hud.Notify(Simulation.Crab.beaten
                ? Simulation.ShortcutOpen ? Say("The gate is free! Koro's shortcut is back") : Say("The gate is free!") : Say("Reefcrab let go. Koro's shortcut is back"), 2.5f);
        }

        // Every hit bends him from the tap point and buzzes the phone; the hit that drives him off buzzes harder.
        // A tap that lands on an enemy shakes the camera, harder when it beats him (#217).
        void Shake(bool hard) => view.Shake(hard ? TankView.BigShake : TankView.SmallShake, Simulation.State.reducedMotion);

        void OnChomperHit()
        {
            view.ChomperHit(Simulation.Acting, Simulation.ChomperHitAt, Simulation.State.reducedMotion);
            bool last = Simulation.Acting.health <= 0;
            Shake(last);
            Haptics.Pulse(last ? 70 : 28, last ? 255 : 140);
        }

        // Words back up the warning ripple, so the telegraph reads without sound.
        void OnChomper(ChomperPhase phase)
        {
            dirty = true;
            if (phase == ChomperPhase.Warning) hud.Notify(Simulation.Paired ? Say("Two Chompers are coming! Tap them both")
                : Simulation.Fierce(Simulation.ChomperPower) ? Say("A stronger Chomper is coming! Keep tapping him")
                : Say("Chomper is coming! Tap him to drive him off"), 3);
            else if (phase == ChomperPhase.Retreating)
                hud.Notify(Simulation.Chomper.health <= 0 ? Say("Chomper fled and dropped his loot!") : Say("Chomper swam off"));
        }

        void OnGrowth(Goldie f)
        {
            view.Grow(f);
            hud.Notify(f.stage == 1 ? Say("Goldie grew up!") : Say("Goldie evolved!"));
            dirty = true;
        }

        void OnCollection(Vector2 point)
        {
            hud.Reward(point, Simulation.LastPickupValue);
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

        // The developer speeds in order: 1x, 2.5x, 5x, then back (#164).
        public void ToggleSpeed()
        {
            if (Debug.isDebugBuild) debugSpeed = debugSpeed < 2 ? 2.5f : debugSpeed < 5 ? 5 : 1;
        }

        // Retry Adventure (#7): the mode's own restart, with the retry cue once the fresh tank loads.
        bool strandedPending;
        static bool retried;

        public void RetryAdventure()
        {
            retried = true;
            Restart();
        }

        // Test runs keep no files, so the next aquarium is handed over here.
        static TankState handedOver;

        // The next round (#332), with the permanent upgrade the player chose.
        public void StartRound(Boon chosen)
        {
            sound.Purchase(true);
            Restart(chosen);
        }

        public void Restart() => Restart(null);

        void Restart(Boon? chosen)
        {
            if (Practicing)
            {
                Practice();
                return;
            }
            var fresh = Simulation.Again(chosen);
            if (store == null) handedOver = fresh;
            else if (!store.Save(fresh))
            {
                hud.Notify(Say("Could not reset save"));
                return;
            }
            metrics?.Leave("restarted");
            store = null;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void Save()
        {
            saveIn = 0;
            dirty = false;
            if (Practicing) return;
            if (store != null && !store.Save(Simulation.State)) hud.Notify(Say("Could not save"));
        }

        void OnApplicationPause(bool suspended)
        {
            if (!suspended || Simulation == null) return;
            metrics?.Leave("hidden");
            if (hud.AtStart || hud.PractisedShowing || hud.StoryShowing || hud.MomoIntroShowing || hud.WinShowing || hud.StrandedShowing || hud.MissionShowing || Shopping) Save();
            else Pause(true);
        }

        void OnApplicationQuit()
        {
            metrics?.Leave("closed");
            Save();
        }
    }
}
