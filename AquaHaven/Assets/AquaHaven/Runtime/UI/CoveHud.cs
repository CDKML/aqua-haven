using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    public sealed partial class CoveHud : MonoBehaviour
    {
        [SerializeField] Text wallet, goal, hint, foodCost, price, reward, speedLabel, motionLabel, modelLabel;
        [SerializeField] Button feed, buy, pause, resume, speed, motion, model, restart;
        [SerializeField] GameObject menu;
        [SerializeField] Button lumi, koro;
        [SerializeField] Text lumiLabel, koroLabel;
        [Tooltip("Bloo's shop slot (#49); shown once Chomper has appeared")]
        [SerializeField] Button bloo;
        [SerializeField] Text blooLabel;
        [SerializeField] RectTransform balance;
        [Tooltip("Optional; created next to Restart when the scene predates it")]
        [SerializeField] Button quit;
        [SerializeField] Text motionNote;
        [Header("Start screen (#29)")]
        [SerializeField] GameObject start;
        [SerializeField] Button cove, adventure, home;
        [SerializeField] Text coveAction;
        [Header("Sound settings (#9)")]
        [SerializeField] Button sound, soundDone;
        [SerializeField] GameObject soundPanel;
        [Tooltip("Music, Effects and Ambience, in SoundChannel order")]
        [SerializeField] Slider[] volumes;
        int shopSlots = -1;
        float shopWidth = -1;
        const float ShopStep = 296, SlotWidth = 283;
        readonly Button[] shopOrder = new Button[5];
        bool full;
        [SerializeField] Transform coin;
        RectTransform safe;
        Camera uiCamera;
        CoveBalance rules;
        CoveGame game;
        TankView view;
        TankState state;
        float noticeUntil, laidOutWidth = -1, hintBaseY;
        int previousBalance = -1, walletShown = -1, previousCount, previousMeals = -1, previousAge = -1;
        string notice, growth;
        Image coachFrame;
        CanvasGroup controls;
        CoachTarget coached;
        bool confirmRestart;
        public bool AtStart => start.activeSelf;

        public void Bind(CoveGame owner, CoveBalance balance, TankView tank)
        {
            safe = (RectTransform)transform;
            uiCamera = GetComponentInParent<Canvas>().worldCamera;
            game = owner;
            view = tank;
            rules = balance;
            state = game.Simulation.State;
            price.text = $"Goldie   {rules.Price}";
            lumiLabel.text = $"Lumi   {rules.LumiPrice}";
            koroLabel.text = $"Koro   {rules.KoroPrice}";
            blooLabel.text = $"Bloo   {rules.BlooPrice}";
            BuildMomo();
            MenuExtras();
            CoachFrame();
            lumi.onClick.AddListener(() => game.BuyHelper(true));
            koro.onClick.AddListener(() => game.BuyHelper(false));
            bloo.onClick.AddListener(game.BuyBloo);
            feed.onClick.AddListener(game.QuickFeed);
            buy.onClick.AddListener(game.Buy);
            pause.onClick.AddListener(() => game.Pause(true));
            resume.onClick.AddListener(() => game.Pause(false));
            restart.onClick.AddListener(() =>
            {
                if (OfferRound()) return;
                if (confirmRestart) game.Restart();
                confirmRestart = true;
                restart.GetComponentInChildren<Text>().text = Say("Erase it? Tap again");
            });
            motion.onClick.AddListener(() => { state.reducedMotion = !state.reducedMotion; MenuLabels(); });
            quit.onClick.AddListener(game.Quit);
            speed.gameObject.SetActive(Debug.isDebugBuild);
            model.gameObject.SetActive(Debug.isDebugBuild);
            speed.onClick.AddListener(() => { game.ToggleSpeed(); MenuLabels(); });
            model.onClick.AddListener(() => { view.MeshMode = !view.MeshMode; MenuLabels(); });
            home.onClick.AddListener(game.Home);
            SoundPanel();
            BindWin();
            BindStarvation();
            BindLoot();
            BindFish();
            BindFood();
            BindUpgrades();
            BindMissions();
            BindQuiet();
            cove.onClick.AddListener(() => game.Choose(GameMode.Cove));
            // Adventure is playable (#90): the Chomper encounter and starvation are in (#42, #7).
            adventure.interactable = true;
            adventure.onClick.AddListener(() => game.Choose(GameMode.Adventure));
            adventureAction = adventure.GetComponentsInChildren<Text>(true)[2];
            BuildStart();
            ArrangeMenu();
            BuildGuide();
            BuildSpent();
            VersionLabels();
            ShowPause(false);
            start.SetActive(false);
            Translate();
        }

        // Texts that come with the prefab, in the player's language (#244). The rest are written through Say.
        void Translate()
        {
            foreach (var text in GetComponentInParent<Canvas>().GetComponentsInChildren<Text>(true)) text.text = Say(text.text);
        }

        Text adventureAction;
        bool InForest => game.Simulation.Mode == GameMode.Forest;
        bool InKingdom => game.Simulation.Mode == GameMode.Kingdom;

        bool[] tanksSaved = new bool[0];

        // saved: which tanks have a save, by GameMode.
        public void ShowStart(bool active, bool[] saved, bool forestOpen, bool kingdomOpen)
        {
            start.SetActive(active);
            // The game controls hide behind the start screen, so nothing there looks tappable; DrawQuiet keeps it so.
            controls.alpha = active ? 0 : 1;
            controls.blocksRaycasts = !active;
            if (!active) return;
            menu.SetActive(false);
            coveAction.text = saved[(int)GameMode.Cove] ? Say("Continue") : Say("New tank");
            if (adventureAction) adventureAction.text = Enter(GameMode.Adventure, saved);
            forestAction.text = !forestOpen ? ToOpen(GameMode.Adventure, "Sunlit Cove: {0} of {1} goals", "{0}/{1} fully grown · reef {2}/{3}", "Complete Sunlit Cove to unlock")
                : Enter(GameMode.Forest, saved);
            kingdomAction.text = !kingdomOpen ? ToOpen(GameMode.Forest, "Emerald Forest: {0} of {1} goals", "{0}/{1} fully grown · forest {2}/{3}", "Complete Emerald Forest to unlock")
                : Enter(GameMode.Kingdom, saved);
            Lock(forest, !forestOpen);
            Lock(kingdom, !kingdomOpen);
            if (allTanks) allTanks.GetComponentInChildren<Text>().text = game.AllTanksOpen ? Say("Test: lock tanks") : Say("Test: open all");
            tanksSaved = saved;
            fittedTo = -1;
            FitCards();
        }

        // What a locked card asks for: the goals so far and, with only the last one left, exactly what it needs (#306).
        string ToOpen(GameMode before, string goals, string last, string none)
        {
            var left = game.LastGoal(before);
            if (left.HasValue) return Say(last, left.Value.grown, game.TankSize, left.Value.stages, AquariumSimulation.ReefStageCount);
            var (done, all) = game.GoalsDone(before);
            return done > 0 ? Say(goals, done, all) : Say(none);
        }

        // What an open Adventure card does, with the time to beat once there is one (#300).
        string Enter(GameMode mode, bool[] saved)
        {
            string action = saved[(int)mode] ? Say("Continue") : Say("New adventure");
            float best = game.Best.Of(mode);
            return best > 0 ? action + "    ·    " + Say("Best {0}", WinStats.Duration(best)) : action;
        }

        // The pause menu gains an exit button and a one-line motion explanation.
        // Built from existing menu pieces so scenes generated before this change need no rebuild.
        void MenuExtras()
        {
            var plate = (RectTransform)restart.transform.parent;
            if (!quit)
            {
                quit = Instantiate(restart, plate);
                quit.name = "Quit";
                quit.onClick = new Button.ButtonClickedEvent();
            }
            quit.GetComponentInChildren<Text>().text = Say("Save & exit");
#if UNITY_IOS
            quit.gameObject.SetActive(false); // iOS apps must not close themselves.
#endif
            if (!motionNote)
            {
                motionNote = Instantiate(motionLabel, plate);
                motionNote.name = "Motion note";
                var box = motionNote.rectTransform;
                box.anchorMin = box.anchorMax = box.pivot = new Vector2(.5f, .5f);
                box.sizeDelta = new Vector2(760, 34);
                box.anchoredPosition = new Vector2(0, -284);
                motionNote.color = new Color(1, .96f, .86f, .85f); // cream on the dark menu plate
                motionNote.fontStyle = FontStyle.Normal;
                motionNote.resizeTextMaxSize = 22;
                motionNote.resizeTextMinSize = 14;
            }
        }

        // The installed version, small and dim, on the start screen and the pause menu (#78), so testers can tell
        // which build they are running. Built after ArrangeMenu, which moves the menu's children when it grows.
        public static string VersionText => "v" + Application.version + (Debug.isDebugBuild ? " dev" : "");

        void VersionLabels()
        {
            Version(start.transform, new Vector2(.5f, 0), new Vector2(0, 26));
            Version(mainPlate, Vector2.one, new Vector2(-26, -18));
        }

        void Version(Transform parent, Vector2 corner, Vector2 offset)
        {
            var label = Instantiate(motionNote, parent);
            label.name = "Version";
            var box = label.rectTransform;
            box.anchorMin = box.anchorMax = box.pivot = corner;
            box.sizeDelta = new Vector2(220, 26);
            box.anchoredPosition = offset;
            label.alignment = corner.x > .5f ? TextAnchor.UpperRight : TextAnchor.LowerCenter;
            label.resizeTextForBestFit = false;
            label.fontSize = 18;
            label.color = new Color(1, .96f, .86f, .55f);
            label.raycastTarget = false;
            label.text = VersionText;
        }

        void MenuLabels()
        {
            speedLabel.text = Say("Speed  {0}x", game.Speed.ToString("0.#", Numbers));
            modelLabel.text = view.MeshMode ? "Goldie  3D" : "Goldie  2D";
            motionLabel.text = state.reducedMotion ? Say("Animations: Calm") : Say("Animations: Normal");
            motionNote.text = state.reducedMotion
                ? Say("Less movement on the screen. Tap for the normal animations.")
                : Say("If the movement bothers you, tap for calmer animations.");
            // Without the play data row, for players under 16, the rows around it close up.
            bool offered = game.OffersSharing;
            share.gameObject.SetActive(offered);
            Shape(motion, offered ? HalfRow : Wide, 92, offered ? -RowX : 0, 66);
            share.GetComponentInChildren<Text>(true).text = game.SharesData ? Say("Share play data: On") : Say("Share play data: Off");
        }

        // Sound opens a panel over the pause menu; Done returns to it (#9).
        void SoundPanel()
        {
            var audio = game.Sound;
            for (int i = 0; i < volumes.Length; i++)
            {
                var channel = (SoundChannel)i;
                volumes[i].SetValueWithoutNotify(audio.Volume(channel));
                volumes[i].onValueChanged.AddListener(level =>
                {
                    audio.SetVolume(channel, level);
                    audio.Preview(channel);
                });
                WidenTouch(volumes[i]);
                Explain(volumes[i], channel);
            }
            sound.onClick.AddListener(() => ShowSound(true));
            soundDone.onClick.AddListener(() => ShowSound(false));
        }

        // Raises the rows off the Done button, so a low touch on the last one cannot close the panel.
        const float SoundRowLift = 22;

        // The bar is thin, so an unseen area takes touches for the whole row and a little past both ends. The rows are 112
        // apart, so the areas never overlap.
        static void WidenTouch(Slider slider)
        {
            ((RectTransform)slider.transform).anchoredPosition += Vector2.up * SoundRowLift;
            var area = new GameObject("Touch area", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)area.transform;
            rect.SetParent(slider.transform, false);
            rect.SetAsFirstSibling();
            rect.anchorMin = new Vector2(0, .5f);
            rect.anchorMax = new Vector2(1, .5f);
            rect.sizeDelta = new Vector2(88, 104);
            area.GetComponent<Image>().color = Color.clear;
        }

        // A line under each slider's name says what it changes (#200).
        void Explain(Slider slider, SoundChannel channel)
        {
            foreach (Transform child in slider.transform.parent)
            {
                var name = child.GetComponent<Text>();
                if (!name || name.text != channel.ToString()) continue;
                name.rectTransform.anchoredPosition += Vector2.up * SoundRowLift;
                var hint = Instantiate(name, name.transform.parent);
                hint.name = channel + " hint";
                hint.text = channel switch
                {
                    SoundChannel.Music => Say("Tank and Chomper music"),
                    SoundChannel.Effects => Say("Coins, taps and creatures"),
                    _ => Say("Water in the background"),
                };
                hint.fontStyle = FontStyle.Normal;
                hint.resizeTextMaxSize = hint.fontSize = 18;
                hint.resizeTextMinSize = 12;
                hint.rectTransform.anchoredPosition += Vector2.down * 32;
                return;
            }
        }

        void ShowSound(bool active)
        {
            game.Sound.Click();
            game.Sound.EndPreview();
            if (!active) game.Sound.SaveVolumes();
            soundPanel.SetActive(active);
            menu.SetActive(!active);
            if (!active) MenuLabels();
        }

        public void ShowPause(bool active)
        {
            if (soundPanel.activeSelf)
            {
                soundPanel.SetActive(false);
                game.Sound.EndPreview();
                game.Sound.SaveVolumes();
            }
            menu.SetActive(active);
            if (active) HideWarningsFrom(0);
            sharePanel.SetActive(false);
            agePanel.SetActive(false);
            if (!active) return;
            // Every pause opens on the main panel (#89).
            if (mainPlate)
            {
                mainPlate.gameObject.SetActive(true);
                settingsPlate.gameObject.SetActive(false);
            }
            CalmRestart();
            MenuLabels();
        }

        public void Notify(string message, float seconds = 1.65f)
        {
            notice = message;
            noticeUntil = Time.unscaledTime + seconds;
        }

        public void Refresh()
        {
            if (AtStart) FitCards();
            // Each helper joins the shop when it unlocks; in Adventure that follows the missions (#107). The row holds
            // only what is still for sale, so it empties as the tank fills up (#204).
            var sim = game.Simulation;
            // One thing at a time for a new player (#245): helpers wait until the first steps are over.
            bool shop = !sim.Guiding && (sim.LumiUnlocked || sim.KoroUnlocked || sim.BlooUnlocked || sim.MomoUnlocked);
            bool lumiOpen = shop && sim.LumiUnlocked && !state.lumi, koroOpen = shop && sim.KoroUnlocked && !state.koro,
                defender = shop && sim.BlooUnlocked && !state.bloo, feeder = shop && sim.MomoUnlocked && !state.momo, room = state.fish.Count < rules.Capacity &&
                (!sim.Guiding || sim.Guide >= GuideStep.Buy);
            if (buy.gameObject.activeSelf != room) buy.gameObject.SetActive(room);
            if (lumi.gameObject.activeSelf != lumiOpen) lumi.gameObject.SetActive(lumiOpen);
            if (koro.gameObject.activeSelf != koroOpen) koro.gameObject.SetActive(koroOpen);
            if (bloo.gameObject.activeSelf != defender) bloo.gameObject.SetActive(defender);
            if (momo.gameObject.activeSelf != feeder) momo.gameObject.SetActive(feeder);
            if (shop) ArrangeShop((lumiOpen ? 1 : 0) | (koroOpen ? 2 : 0) | (defender ? 4 : 0) | (room ? 8 : 0) | (feeder ? 16 : 0));
            // In Adventure the mission pill takes over from the goal chip (#84).
            bool showGoal = !shop && !HasMissions;
            if (goal.transform.parent.gameObject.activeSelf != showGoal) goal.transform.parent.gameObject.SetActive(showGoal);
            LayoutHint();
            ShowCoach();
            if (previousBalance != state.balance)
            {
                if (previousBalance > state.balance) Spent(previousBalance - state.balance);
                previousBalance = state.balance;
            }
            if (walletShown != WalletShown)
            {
                walletShown = WalletShown;
                wallet.text = walletShown.ToString("N0", Numbers);
            }
            if (previousCount != state.fish.Count)
            {
                previousCount = state.fish.Count;
                full = previousCount >= rules.Capacity;
                goal.text = previousCount < 3 ? Say("Raise 3 Goldies    {0} / 3", previousCount)
                    : full ? Say("Tank full    {0} / {1}", previousCount, rules.Capacity) : Say("Cove thriving!    {0} / {1}", previousCount, rules.Capacity);
            }
            // An Adventure tank can lose every fish (#7).
            var first = state.fish.Count > 0 ? state.fish[0] : null;
            int age = first == null ? 0 : Mathf.CeilToInt(rules.Age(1) - first.age);
            if (first != null && (previousMeals != first.meals || previousAge != age))
            {
                previousMeals = first.meals;
                previousAge = age;
                if (first.stage == 0) growth = first.meals >= game.Simulation.MealsToGrow(1)
                    ? Say("Growing up in {0}s", Mathf.Max(0, age)) : Say("Feed Goldie    {0} / {1}", first.meals, game.Simulation.MealsToGrow(1));
            }
            bool free = game.Simulation.Recovery || game.Simulation.Guiding;
            if (free) foodCost.text = Say("Free");
            else if (foodCost.text == Say("Free") || foodCost.text == "") foodCost.text = rules.Food.ToString();
            DrawGuide();
            DrawOnward();
            DrawShell();
            DrawResearch();
            DrawLocks();
            DrawMomoIntro();
            DrawSpent();
            DrawQuiet(first == null ? EmptyTankHint() : Instruction(first));
            DrawWarnings();
            DrawLoot();
            DrawFish();
            DrawFood();
            DrawMissionPill();
            DrawRewards();
            DrawHeap();
            DrawFlyingCoins();
        }

        // The shop row (Goldie, Lumi, Koro, Bloo, then Momo) stays centred between the balance and the pause button,
        // shrinking only when the slots would touch them (#49). Runs when the slot count or safe width changes.
        // Lays out the slots whose bits are set in `open` (1 Lumi, 2 Koro, 4 Bloo, 8 Goldie, 16 Momo).
        void ArrangeShop(int open)
        {
            float available = safe.rect.width;
            if (open == shopSlots && Mathf.Approximately(available, shopWidth)) return;
            shopSlots = open;
            int count = 0;
            if ((open & 8) != 0) shopOrder[count++] = buy;
            if ((open & 1) != 0) shopOrder[count++] = lumi;
            if ((open & 2) != 0) shopOrder[count++] = koro;
            if ((open & 4) != 0) shopOrder[count++] = bloo;
            if ((open & 16) != 0) shopOrder[count++] = momo;
            shopWidth = available;
            if (count == 0) return;
            float leftEnd = HudLayout.Span(balance, available).y;
            float rightStart = HudLayout.Span((RectTransform)pause.transform, available).x;
            float scale = HudLayout.ShopScale(available, leftEnd, rightStart, SlotWidth, ShopStep, count);
            for (int i = 0; i < count; i++)
            {
                var rect = (RectTransform)shopOrder[i].transform;
                rect.anchoredPosition = new Vector2(HudLayout.ShopSlot(i, count, ShopStep, scale), rect.anchoredPosition.y);
                rect.localScale = new Vector3(scale, scale, 1);
            }
        }

        // Gold frame that points first-time players at the purchase to make next (#35).
        void CoachFrame()
        {
            var node = new GameObject("Coach frame", typeof(RectTransform));
            var rect = (RectTransform)node.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-10, -10);
            rect.offsetMax = new Vector2(10, 10);
            coachFrame = node.AddComponent<Image>();
            coachFrame.sprite = ((Image)feed.targetGraphic).sprite;
            coachFrame.type = Image.Type.Sliced;
            coachFrame.fillCenter = false;
            // A high multiplier keeps the rounded border thin: an outline, not a filled plate.
            coachFrame.pixelsPerUnitMultiplier = 4.5f;
            coachFrame.color = new Color(1, .86f, .36f);
            coachFrame.raycastTarget = false;
            node.SetActive(false);
        }

        int shownPrice;

        void ShowCoach()
        {
            // The price rises with every Goldie (#256).
            if (shownPrice != game.Simulation.GoldiePrice) price.text = $"Goldie   {shownPrice = game.Simulation.GoldiePrice}";
            // The very first thing to do is feed Goldie, so nothing else is pointed out before that (#245).
            var next = !state.firstMeal || (game.Simulation.Guiding && game.Simulation.Guide != GuideStep.Buy) ? CoachTarget.None : Coach.Next(state.fish.Count, rules.Capacity, state.balance, game.Simulation.GoldiePrice,
                game.Simulation.LumiUnlocked, state.lumi, rules.LumiPrice, state.koro, rules.KoroPrice, game.Simulation.KoroUnlocked,
                game.Simulation.BlooUnlocked, state.bloo, rules.BlooPrice,
                game.Simulation.MomoUnlocked, state.momo, rules.MomoPrice);
            if (next != coached)
            {
                coached = next;
                Button target = next == CoachTarget.Goldie ? buy : next == CoachTarget.Lumi ? lumi :
                    next == CoachTarget.Koro ? koro : next == CoachTarget.Bloo ? bloo : next == CoachTarget.Momo ? momo : null;
                coachFrame.gameObject.SetActive(target);
                if (target)
                {
                    coachFrame.transform.SetParent(target.transform, false);
                    coachFrame.transform.SetAsLastSibling();
                }
            }
            if (coached != CoachTarget.None)
                coachFrame.transform.localScale = Vector3.one * (1 + Coach.Pulse(Time.unscaledTime, .07f, state.reducedMotion));
        }

        // Fit the hint between the Feed button and its mirror on the right (the shop row is at the top);
        // on narrow views lift it above the button row. Runs only when the safe-area width changes.
        void LayoutHint()
        {
            float available = safe.rect.width;
            if (Mathf.Approximately(available, laidOutWidth)) return;
            var bar = (RectTransform)hint.transform.parent;
            if (laidOutWidth < 0) hintBaseY = bar.anchoredPosition.y;
            laidOutWidth = available;
            var left = (RectTransform)feed.transform;
            float leftEnd = HudLayout.Span(left, available).y;
            float scale = HudLayout.HintScale(available, leftEnd, available - leftEnd, bar.sizeDelta.x, .55f,
                out bool raise);
            bar.localScale = new Vector3(scale, scale, 1);
            float lifted = HudLayout.Top(left) + HudLayout.Gap + bar.sizeDelta.y * scale * bar.pivot.y;
            bar.anchoredPosition = new Vector2(bar.anchoredPosition.x, raise ? lifted : hintBaseY);
        }

        string Instruction(Goldie first)
        {
            if (StarveHint(out string danger)) return danger;
            if (state.balance < rules.Food && !game.Simulation.Recovery)
                foreach (var drop in state.coins) if (drop.active) return Say("Collect a coin to buy food");
            if (!state.firstMeal) return Say("Tap the water to feed Goldie");
            if (state.collected == 0)
                foreach (var c in state.coins) if (c.active) return Say("Tap or swipe the coin");
            foreach (var f in state.fish) if (game.Simulation.Starving(f)) return Say("Starving! Feed now");
            foreach (var f in state.fish) if (f.Hungry) return Say("Hungry! Tap to feed");
            string tip = Coach.Hint(coached);
            if (tip != null) return tip;
            var sim = game.Simulation;
            if (sim.LumiUnlocked && !state.lumi) return Say("Lumi: faster coins in its glow");
            if (state.lumi && !state.linkSeen) return Say("Feed a grown Goldie inside Lumi's glow");
            if (sim.KoroUnlocked && !state.koro) return Say("Koro picks up fallen coins for you");
            if (sim.BlooUnlocked && !state.bloo) return Say("Bloo guards your fish from Chomper");
            if (sim.MomoUnlocked && !state.momo) return Say("Momo feeds very hungry fish for you");
            // The first food upgrade, once the player can afford it (#114).
            if (state.foodLevel == 0 && sim.CanAffordUpgrade(Upgrade.Food)) return Say("Upgrades: drop more food at once");
            // The reef (#13): its first stage once affordable, and the last step to Sanctuary on a complete tank.
            if (state.reefLevel == 0 && sim.CanAffordUpgrade(Upgrade.Reef)) return InForest ? Say("Upgrades: regrow the forest")
                : InKingdom ? Say("Upgrades: restore the palace") : Say("Upgrades: regrow the reef");
            if (sim.TankComplete && !sim.ReefRestored) return InForest ? Say("Regrow the forest in Upgrades")
                : InKingdom ? Say("Restore the palace in Upgrades") : Say("Restore the reef in Upgrades");
            if (first.stage == 0) return growth;
            if (state.fish.Count < 3 && game.Simulation.CanBuy) return Say("Buy another Goldie");
            if (full) return Say("Tank full: evolve your Goldies");
            return first.stage == 2 ? Say("Tap or swipe to gather coins") : Say("Keep feeding to evolve");
        }
    }
}
