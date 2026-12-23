using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Adventure starvation (#7), after Codex's phone mockups: a "! N s left" pill pinned above each fish in danger,
    // in place of its hunger bubble, and a "No fish left" panel with Retry Adventure when the tank is stranded.
    public sealed partial class CoveHud
    {
        [Header("Adventure starvation (#7)")]
        [SerializeField] RectTransform warningTemplate;
        [SerializeField] GameObject stranded;
        [SerializeField] Button retry;
        readonly List<RectTransform> warnings = new List<RectTransform>();
        readonly List<Text> warningTexts = new List<Text>();
        readonly List<int> warningSeconds = new List<int>();
        Camera canvasCamera;

        public bool StrandedShowing => stranded && stranded.activeSelf;
        public int WarningsShown
        {
            get
            {
                int shown = 0;
                foreach (var w in warnings) if (w.gameObject.activeSelf) shown++;
                return shown;
            }
        }

        void BindStarvation()
        {
            if (!stranded) return;
            retry.onClick.AddListener(game.RetryAdventure);
            stranded.SetActive(false);
            warningTemplate.gameObject.SetActive(false);
            canvasCamera = GetComponentInParent<Canvas>().worldCamera;
        }

        public void ShowStranded(bool active)
        {
            if (!stranded) return;
            stranded.SetActive(active);
            if (active) menu.SetActive(false);
        }

        // A menu or window is over the tank, and time stands still behind it (#241). Sound replaces the pause menu.
        bool TankCovered => AtStart || menu.activeSelf || soundPanel.activeSelf || game.Shopping || MissionListShowing ||
            MissionShowing || WinShowing || StrandedShowing;

        void DrawWarnings()
        {
            if (!warningTemplate) return;
            if (TankCovered)
            {
                HideWarningsFrom(0);
                return;
            }
            var sim = game.Simulation;
            var area = (RectTransform)warningTemplate.parent;
            int shown = 0;
            foreach (var f in state.fish)
            {
                float left = sim.TimeLeft(f);
                if (left < 0) continue;
                if (shown == warnings.Count)
                {
                    var made = Instantiate(warningTemplate, area);
                    made.name = "Starve warning";
                    warnings.Add(made);
                    warningTexts.Add(made.Find("Time").GetComponent<Text>());
                    warningSeconds.Add(-1);
                }
                var pill = warnings[shown];
                if (!pill.gameObject.activeSelf) pill.gameObject.SetActive(true);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(area, view.AboveFish(f), canvasCamera, out var at))
                    pill.localPosition = at;
                int seconds = Mathf.CeilToInt(left);
                if (warningSeconds[shown] != seconds)
                {
                    warningSeconds[shown] = seconds;
                    warningTexts[shown].text = Say("{0} s left", seconds);
                }
                shown++;
            }
            HideWarningsFrom(shown);
        }

        void HideWarningsFrom(int first)
        {
            for (int i = first; i < warnings.Count; i++)
                if (warnings[i].gameObject.activeSelf) warnings[i].gameObject.SetActive(false);
        }

        // The hint while a fish is in danger points at the fix, as in the warning mockup.
        bool StarveHint(out string text)
        {
            text = null;
            foreach (var f in state.fish)
                if (game.Simulation.TimeLeft(f) >= 0)
                {
                    text = Say("Tap water above Goldie to feed");
                    return true;
                }
            return false;
        }

        // An Adventure tank with no fish left but enough coins (or coins still in the water) keeps playing.
        string EmptyTankHint() => game.Simulation.CanBuy ? Say("Buy a Goldie to keep going") : Say("Collect coins to buy a Goldie");
    }
}
