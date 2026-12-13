using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    public sealed class CoveHud : MonoBehaviour
    {
        [SerializeField] Text wallet, goal, hint, foodCost, price, reward, speedLabel, motionLabel, modelLabel;
        [SerializeField] Button feed, buy, pause, resume, speed, motion, model, restart;
        [SerializeField] GameObject menu;
        [SerializeField] Button lumi, koro;
        [SerializeField] Text lumiLabel, koroLabel;
        [Tooltip("Optional; created next to Restart when the scene predates it")]
        [SerializeField] Button quit;
        [SerializeField] Text motionNote;
        int previousPickups = -1, previousBonus = -1;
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
        bool confirmRestart;

        public void Bind(CoveGame owner, CoveBalance balance, TankView tank)
        {
            safe = (RectTransform)transform;
            uiCamera = GetComponentInParent<Canvas>().worldCamera;
            game = owner;
            view = tank;
            rules = balance;
            state = game.Simulation.State;
            price.text = rules.Price.ToString();
            lumiLabel.text = $"Lumi   {rules.LumiPrice}";
            koroLabel.text = $"Koro   {rules.KoroPrice}";
            MenuExtras();
            lumi.onClick.AddListener(() => game.BuyHelper(true));
            koro.onClick.AddListener(() => game.BuyHelper(false));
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
            ShowPause(false);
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
                ((RectTransform)quit.transform).anchoredPosition = new Vector2(181, -214);
                ((RectTransform)model.transform).anchoredPosition = new Vector2(-181, -214);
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

        void MenuLabels()
        {
            speedLabel.text = "Speed  " + game.Speed + "x";
            modelLabel.text = view.MeshMode ? "Goldie  3D" : "Goldie  2D";
            motionLabel.text = state.reducedMotion ? "Motion: Reduced" : "Motion: Full";
            motionNote.text = state.reducedMotion
                ? "Reduced motion: no wobble, spins or pulses. Tap Motion to restore."
                : "Full motion: fish wobble, coins spin. Tap Motion to calm animations.";
        }

        public void ShowPause(bool active)
        {
            menu.SetActive(active);
            if (!active) return;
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
            bool shop = game.Simulation.HelpersUnlocked;
            if (lumi.gameObject.activeSelf != shop)
            {
                lumi.gameObject.SetActive(shop);
                koro.gameObject.SetActive(shop);
            }
            if (goal.transform.parent.gameObject.activeSelf == shop) goal.transform.parent.gameObject.SetActive(!shop);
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
                price.text = full ? "Full" : rules.Price.ToString();
            }
            var first = state.fish[0];
            int age = Mathf.CeilToInt(rules.Age(1) - first.age);
            if (previousMeals != first.meals || previousAge != age)
            {
                previousMeals = first.meals;
                previousAge = age;
                if (first.stage == 0) growth = first.meals >= rules.Meals(1)
                    ? $"Growing up in {Mathf.Max(0,age)}s" : $"Feed Goldie    {first.meals} / {rules.Meals(1)}";
            }
            bool free = game.Simulation.Recovery;
            if (free) foodCost.text = "Free";
            else if (foodCost.text == "Free" || foodCost.text == "") foodCost.text = rules.Food.ToString();
            hint.text = Time.unscaledTime < noticeUntil ? notice : Instruction(first);
            float t = (Time.unscaledTime - rewardAt) * 1.25f;
            reward.enabled = t < 1;
            if (!state.reducedMotion && t < 1)
                reward.rectTransform.anchoredPosition += Vector2.up * (Time.unscaledDeltaTime * 80);
            coin.localScale = Vector3.one * (state.reducedMotion || t > .4f ? 1 : 1 + .26f*Mathf.Sin(t*7.85f));
        }

        // Fit the hint between the Feed and + Goldie buttons; on narrow views lift it above them.
        // Runs only when the safe-area width changes.
        void LayoutHint()
        {
            float available = safe.rect.width;
            if (Mathf.Approximately(available, laidOutWidth)) return;
            var bar = (RectTransform)hint.transform.parent;
            if (laidOutWidth < 0) hintBaseY = bar.anchoredPosition.y;
            laidOutWidth = available;
            var left = (RectTransform)feed.transform;
            var right = (RectTransform)buy.transform;
            float scale = HudLayout.HintScale(available, HudLayout.Span(left, available).y,
                HudLayout.Span(right, available).x, bar.sizeDelta.x, .55f, out bool raise);
            bar.localScale = new Vector3(scale, scale, 1);
            float lifted = Mathf.Max(HudLayout.Top(left), HudLayout.Top(right)) + HudLayout.Gap +
                bar.sizeDelta.y * scale * bar.pivot.y;
            bar.anchoredPosition = new Vector2(bar.anchoredPosition.x, raise ? lifted : hintBaseY);
        }

        string Instruction(Goldie first)
        {
            if (state.balance < rules.Food && !game.Simulation.Recovery)
                foreach (var drop in state.coins) if (drop.active) return "Collect a coin to buy food";
            if (!state.firstMeal) return "Tap the water to feed Goldie";
            if (state.collected == 0)
                foreach (var c in state.coins) if (c.active) return "Tap or swipe the coin";
            foreach (var f in state.fish) if (game.Simulation.Starving(f)) return "Starving! Feed now";
            foreach (var f in state.fish) if (f.Hungry) return "Hungry! Tap to feed";
            if (game.Simulation.HelpersUnlocked)
            {
                if (!state.lumi) return "Lumi: faster coins in its ring";
                if (!state.linkSeen) return "Feed Goldie inside Lumi's ring";
                if (!state.koro) return "Koro picks up fallen coins for you";
            }
            if (first.stage == 0) return growth;
            if (state.fish.Count < 3 && game.Simulation.CanBuy) return "Buy another Goldie";
            if (full) return "Tank full: evolve your Goldies";
            return first.stage == 2 ? "Tap or swipe to gather coins" : "Keep feeding to evolve";
        }
    }
}
