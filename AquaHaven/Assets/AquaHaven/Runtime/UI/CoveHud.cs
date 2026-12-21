using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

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
        int previousPickups = -1, previousBonus = -1, previousRepels = -1, shopSlots;
        float shopWidth = -1;
        const float ShopStep = 296, SlotWidth = 283;
        readonly Button[] shopOrder = new Button[4];
        bool full;
        [SerializeField] Transform coin;
        RectTransform safe;
        Camera uiCamera;
        CoveBalance rules;
        CoveGame game;
        TankView view;
        TankState state;
        float noticeUntil, rewardAt = -10, laidOutWidth = -1, hintBaseY;
        int previousBalance = -1, previousCount, previousMeals = -1, previousAge = -1;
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
                if (confirmRestart) game.Restart();
                confirmRestart = true;
                restart.GetComponentInChildren<Text>().text = "Confirm reset";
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
            cove.onClick.AddListener(() => game.Choose(GameMode.Cove));
            // Adventure is playable (#90): the Chomper encounter and starvation are in (#42, #7).
            adventure.interactable = true;
            adventure.onClick.AddListener(() => game.Choose(GameMode.Adventure));
            adventureAction = adventure.GetComponentsInChildren<Text>(true)[2];
            forest = TankCard("Forest mode", GameMode.Forest, "Emerald Forest",
                "A second Adventure tank. Regrow the kelp to carry Lumi's glow further.", out forestAction);
            kingdom = TankCard("Kingdom mode", GameMode.Kingdom, "Forgotten Kingdom",
                "A third Adventure tank. Restore the palace to speed Koro up.", out kingdomAction);
            NarrowCards();
            StartExit();
            ArrangeMenu();
            VersionLabels();
            ShowPause(false);
            start.SetActive(false);
        }

        Text adventureAction;
        bool InForest => game.Simulation.Mode == GameMode.Forest;
        bool InKingdom => game.Simulation.Mode == GameMode.Kingdom;

        // saved: which tanks have a save, by GameMode.
        public void ShowStart(bool active, bool[] saved, bool forestOpen, bool kingdomOpen)
        {
            start.SetActive(active);
            // The game controls hide behind the start screen, so nothing there looks tappable.
            if (!controls)
            {
                controls = GetComponent<CanvasGroup>();
                if (!controls) controls = gameObject.AddComponent<CanvasGroup>();
            }
            controls.alpha = active ? 0 : 1;
            controls.blocksRaycasts = !active;
            if (!active) return;
            menu.SetActive(false);
            coveAction.text = saved[(int)GameMode.Cove] ? "Continue" : "New tank";
            if (adventureAction) adventureAction.text = saved[(int)GameMode.Adventure] ? "Continue" : "New adventure";
            forest.interactable = forestOpen;
            forestAction.text = !forestOpen ? "Restore the Sunlit Cove first"
                : saved[(int)GameMode.Forest] ? "Continue" : "New adventure";
            kingdom.interactable = kingdomOpen;
            kingdomAction.text = !kingdomOpen ? "Restore Emerald Forest first"
                : saved[(int)GameMode.Kingdom] ? "Continue" : "New adventure";
            // Four cards fit a wide phone; narrower screens shrink them together.
            var cards = new[] { cove, adventure, forest, kingdom };
            float width = ((RectTransform)start.transform).rect.width - CardMargin;
            float fit = width > 0 ? Mathf.Min(1, width / (cards.Length * CardStep)) : 1;
            for (int i = 0; i < cards.Length; i++)
            {
                var box = (RectTransform)cards[i].transform;
                box.localScale = Vector3.one * fit;
                box.anchoredPosition = new Vector2((i - (cards.Length - 1) * .5f) * CardStep * fit, box.anchoredPosition.y);
            }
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
            quit.GetComponentInChildren<Text>().text = "Save & exit";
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

        // The later tanks' cards (#166, #194), beside the Cove and Adventure cards, which narrow to make room.
        const float CardStep = 490, CardWidth = 470;
        // Kept free beside the outer cards, for rounded corners and notches.
        const float CardMargin = 120;
        Button forest, kingdom;
        Text forestAction, kingdomAction;

        Button TankCard(string name, GameMode mode, string title, string about, out Text action)
        {
            var card = Instantiate(adventure, start.transform);
            card.name = name;
            card.onClick = new Button.ButtonClickedEvent();
            card.onClick.AddListener(() => game.Choose(mode));
            var texts = card.GetComponentsInChildren<Text>(true);
            texts[0].text = title;
            texts[1].text = about;
            action = texts[2];
            return card;
        }

        void NarrowCards()
        {
            foreach (var card in new[] { cove, adventure, forest, kingdom })
            {
                Shape(card, CardWidth, 340, 0, ((RectTransform)card.transform).anchoredPosition.y);
                foreach (var text in card.GetComponentsInChildren<Text>(true))
                    text.rectTransform.sizeDelta = new Vector2(CardWidth - 60, text.rectTransform.sizeDelta.y);
            }
        }

        // Leaves the game from the mode choice (#164), below the two mode cards. Absent on iOS, like Save & exit.
        public bool CanExit => quit.gameObject.activeSelf;

        void StartExit()
        {
            if (!CanExit) return;
            var exit = Instantiate(restart, start.transform);
            exit.name = "Exit";
            exit.onClick = new Button.ButtonClickedEvent();
            exit.onClick.AddListener(game.Quit);
            exit.GetComponentInChildren<Text>().text = "Exit game";
            Shape(exit, Small, 92, 0, -316);
        }

        // The installed version, small and dim, on the start screen and the pause menu (#78), so testers can tell
        // which build they are running. Built after ArrangeMenu, which moves the menu's children when it grows.
        public static string VersionText => "v" + Application.version + (Debug.isDebugBuild ? " dev" : "");

        void VersionLabels()
        {
            Version(start.transform, new Vector2(.5f, 0), new Vector2(0, 26));
            Version(restart.transform.parent, Vector2.one, new Vector2(-26, -18));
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
            speedLabel.text = "Speed  " + game.Speed.ToString("0.#", CultureInfo.InvariantCulture) + "x";
            modelLabel.text = view.MeshMode ? "Goldie  3D" : "Goldie  2D";
            motionLabel.text = state.reducedMotion ? "Motion: Reduced" : "Motion: Full";
            motionNote.text = state.reducedMotion
                ? "Reduced motion: no wobble, spins or pulses. Tap Motion to restore."
                : "Full motion: fish wobble, coins spin. Tap Motion to calm animations.";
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
                Explain(volumes[i], channel);
            }
            sound.onClick.AddListener(() => ShowSound(true));
            soundDone.onClick.AddListener(() => ShowSound(false));
        }

        // A line under each slider's name says what it changes (#200).
        void Explain(Slider slider, SoundChannel channel)
        {
            foreach (Transform child in slider.transform.parent)
            {
                var name = child.GetComponent<Text>();
                if (!name || name.text != channel.ToString()) continue;
                var hint = Instantiate(name, name.transform.parent);
                hint.name = channel + " hint";
                hint.text = channel switch
                {
                    SoundChannel.Music => "Tank and Chomper music",
                    SoundChannel.Effects => "Coins, taps and creatures",
                    _ => "Water in the background",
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
            if (!active) return;
            // Every pause opens on the main panel (#89).
            if (mainPlate)
            {
                mainPlate.gameObject.SetActive(true);
                settingsPlate.gameObject.SetActive(false);
            }
            confirmRestart = false;
            restart.GetComponentInChildren<Text>().text = "Restart";
            MenuLabels();
        }

        public void Notify(string message, float seconds = 1.65f)
        {
            notice = message;
            noticeUntil = Time.unscaledTime + seconds;
        }

        public void Reward(Vector2 p, int amount)
        {
            rewardAt = Time.unscaledTime;
            reward.text = "+" + amount;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, view.ToScreen(p), uiCamera, out Vector2 local);
            reward.rectTransform.anchoredPosition = local;
        }

        public void Refresh()
        {
            // Each helper joins the shop when it unlocks; in Adventure that follows the missions (#107).
            var sim = game.Simulation;
            bool lumiOpen = sim.LumiUnlocked, koroOpen = sim.KoroUnlocked, defender = sim.BlooUnlocked;
            if (lumi.gameObject.activeSelf != lumiOpen) lumi.gameObject.SetActive(lumiOpen);
            if (koro.gameObject.activeSelf != koroOpen) koro.gameObject.SetActive(koroOpen);
            if (bloo.gameObject.activeSelf != defender) bloo.gameObject.SetActive(defender);
            bool shop = lumiOpen || koroOpen || defender;
            if (shop) ArrangeShop((lumiOpen ? 1 : 0) | (koroOpen ? 2 : 0) | (defender ? 4 : 0));
            if (state.bloo && previousRepels != state.blooRepels)
            {
                previousRepels = state.blooRepels;
                blooLabel.text = previousRepels == 0 ? "Bloo  guarding" : $"Bloo  {previousRepels} shove{(previousRepels == 1 ? "" : "s")}";
            }
            // In Adventure the mission pill takes over from the goal chip (#84).
            bool showGoal = !shop && !HasMissions;
            if (goal.transform.parent.gameObject.activeSelf != showGoal) goal.transform.parent.gameObject.SetActive(showGoal);
            // Owned helpers show their live effect: Lumi's rate and the whole coins it has added so far.
            int bonus = Mathf.FloorToInt(state.lumiBonus);
            if (state.lumi && previousBonus != bonus)
            {
                previousBonus = bonus;
                lumiLabel.text = $"+{bonus} coins";
            }
            if (state.koro && previousPickups != state.koroPickups)
            {
                previousPickups = state.koroPickups;
                koroLabel.text = $"Koro  {previousPickups} caught";
            }
            LayoutHint();
            ShowCoach();
            if (previousBalance != state.balance)
            {
                wallet.text = state.balance.ToString("N0");
                previousBalance = state.balance;
            }
            if (previousCount != state.fish.Count)
            {
                previousCount = state.fish.Count;
                full = previousCount >= rules.Capacity;
                goal.text = previousCount < 3 ? $"Raise 3 Goldies    {previousCount} / 3"
                    : full ? $"Tank full    {previousCount} / {rules.Capacity}" : $"Cove thriving!    {previousCount} / {rules.Capacity}";
                price.text = full ? "Goldie   Full" : $"Goldie   {rules.Price}";
            }
            // An Adventure tank can lose every fish (#7).
            var first = state.fish.Count > 0 ? state.fish[0] : null;
            int age = first == null ? 0 : Mathf.CeilToInt(rules.Age(1) - first.age);
            if (first != null && (previousMeals != first.meals || previousAge != age))
            {
                previousMeals = first.meals;
                previousAge = age;
                if (first.stage == 0) growth = first.meals >= rules.Meals(1)
                    ? $"Growing up in {Mathf.Max(0,age)}s" : $"Feed Goldie    {first.meals} / {rules.Meals(1)}";
            }
            bool free = game.Simulation.Recovery;
            if (free) foodCost.text = "Free";
            else if (foodCost.text == "Free" || foodCost.text == "") foodCost.text = rules.Food.ToString();
            hint.text = Time.unscaledTime < noticeUntil ? notice : first == null ? EmptyTankHint() : Instruction(first);
            DrawWarnings();
            DrawLoot();
            DrawFish();
            DrawFood();
            DrawMissionPill();
            float t = (Time.unscaledTime - rewardAt) * 1.25f;
            reward.enabled = t < 1;
            if (!state.reducedMotion && t < 1)
                reward.rectTransform.anchoredPosition += Vector2.up * (Time.unscaledDeltaTime * 80);
            coin.localScale = Vector3.one * (state.reducedMotion || t > .4f ? 1 : 1 + .26f*Mathf.Sin(t*7.85f));
        }

        // The shop row (Goldie, Lumi, Koro, then Bloo) stays centred between the balance and the pause button,
        // shrinking only when the slots would touch them (#49). Runs when the slot count or safe width changes.
        // Lays out the Goldie slot and the helpers whose bits are set in `open` (1 Lumi, 2 Koro, 4 Bloo).
        void ArrangeShop(int open)
        {
            float available = safe.rect.width;
            if (open == shopSlots && Mathf.Approximately(available, shopWidth)) return;
            shopSlots = open;
            int count = 0;
            shopOrder[count++] = buy;
            if ((open & 1) != 0) shopOrder[count++] = lumi;
            if ((open & 2) != 0) shopOrder[count++] = koro;
            if ((open & 4) != 0) shopOrder[count++] = bloo;
            shopWidth = available;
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

        void ShowCoach()
        {
            var next = Coach.Next(state.fish.Count, rules.Capacity, state.balance, rules.Price,
                game.Simulation.LumiUnlocked, state.lumi, rules.LumiPrice, state.koro, rules.KoroPrice, game.Simulation.KoroUnlocked,
                game.Simulation.BlooUnlocked, state.bloo, rules.BlooPrice);
            if (next != coached)
            {
                coached = next;
                Button target = next == CoachTarget.Goldie ? buy : next == CoachTarget.Lumi ? lumi :
                    next == CoachTarget.Koro ? koro : next == CoachTarget.Bloo ? bloo : null;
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
                foreach (var drop in state.coins) if (drop.active) return "Collect a coin to buy food";
            if (!state.firstMeal) return "Tap the water to feed Goldie";
            if (state.collected == 0)
                foreach (var c in state.coins) if (c.active) return "Tap or swipe the coin";
            foreach (var f in state.fish) if (game.Simulation.Starving(f)) return "Starving! Feed now";
            foreach (var f in state.fish) if (f.Hungry) return "Hungry! Tap to feed";
            string tip = Coach.Hint(coached);
            if (tip != null) return tip;
            var sim = game.Simulation;
            if (sim.LumiUnlocked && !state.lumi) return "Lumi: faster coins in its glow";
            if (state.lumi && !state.linkSeen) return "Feed a grown Goldie inside Lumi's glow";
            if (sim.KoroUnlocked && !state.koro) return "Koro picks up fallen coins for you";
            if (sim.BlooUnlocked && !state.bloo) return "Bloo guards your fish from Chomper";
            // The first food upgrade, once the player can afford it (#114).
            if (state.foodLevel == 0 && sim.CanAffordUpgrade(Upgrade.Food)) return "Upgrades: drop more food at once";
            // The reef (#13): its first stage once affordable, and the last step to Sanctuary on a complete tank.
            if (state.reefLevel == 0 && sim.CanAffordUpgrade(Upgrade.Reef)) return InForest ? "Upgrades: regrow the forest"
                : InKingdom ? "Upgrades: restore the palace" : "Upgrades: regrow the reef";
            if (sim.TankComplete && !sim.ReefRestored) return InForest ? "Regrow the forest in Upgrades"
                : InKingdom ? "Restore the palace in Upgrades" : "Restore the reef in Upgrades";
            if (first.stage == 0) return growth;
            if (state.fish.Count < 3 && game.Simulation.CanBuy) return "Buy another Goldie";
            if (full) return "Tank full: evolve your Goldies";
            return first.stage == 2 ? "Tap or swipe to gather coins" : "Keep feeding to evolve";
        }
    }
}
