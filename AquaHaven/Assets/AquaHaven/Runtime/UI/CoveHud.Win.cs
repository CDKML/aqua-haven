using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The "You win" screen (#80): shown once a tank (Cove or, for now, Adventure #101) is full of fully grown Goldies, with the time played,
    // coins earned over time and the tank's growth, and a choice to keep playing or restart the aquarium.
    public sealed partial class CoveHud
    {
        [Header("You win (#80)")]
        [SerializeField] GameObject win;
        [SerializeField] Button keepPlaying, restartTank;
        [SerializeField] Text winSummary, coinsTop, coinsFrom, coinsTo, tankTop, tankFrom, tankTo;
        [SerializeField] LineGraph coinsGraph, tankGraph;
        readonly List<float> coinSeries = new List<float>(), fishSeries = new List<float>(), grownSeries = new List<float>();
        bool confirmRestartTank;
        Button enterNext;

        public bool WinShowing => win && win.activeSelf;

        void BindWin()
        {
            if (!win) return;
            keepPlaying.onClick.AddListener(game.KeepPlaying);
            restartTank.onClick.AddListener(() =>
            {
                if (confirmRestartTank) game.Restart();
                confirmRestartTank = true;
                restartTank.GetComponentInChildren<Text>().text = Say("Tap to confirm");
            });
            // Restoring the Sunlit Cove opens the way to the next tank (#166), between the two older choices.
            enterNext = Instantiate(restartTank, restartTank.transform.parent);
            enterNext.name = "Next tank";
            enterNext.onClick = new Button.ButtonClickedEvent();
            enterNext.onClick.AddListener(game.EnterNext);
            win.SetActive(false);
        }

        public void ShowWin(bool active)
        {
            if (!win) return;
            win.SetActive(active);
            if (!active) return;
            menu.SetActive(false);
            confirmRestartTank = false;
            restartTank.GetComponentInChildren<Text>().text = Say("Restart tank");
            var sim = game.Simulation;
            var next = CoveGame.NextTank(sim.Mode);
            bool onward = next != null;
            enterNext.gameObject.SetActive(onward);
            enterNext.GetComponentInChildren<Text>().text = next == GameMode.Kingdom ? Say("Forgotten Kingdom") : Say("Emerald Forest");
            float side = onward ? 370 : 190;
            var keep = (RectTransform)keepPlaying.transform;
            keep.anchoredPosition = new Vector2(-side, keep.anchoredPosition.y);
            ((RectTransform)restartTank.transform).anchoredPosition = new Vector2(side, keep.anchoredPosition.y);
            ((RectTransform)enterNext.transform).anchoredPosition = new Vector2(0, keep.anchoredPosition.y);
            float end = WinStats.Series(state, sim.GrownCount, coinSeries, fishSeries, grownSeries);
            string played = WinStats.Duration(state.playTime);
            winSummary.text = Say("A full tank of {0} grown Goldies\nPlayed {1}    ·    {2} coins earned", state.fish.Count, played,
                state.earned.ToString("N0", CultureInfo.InvariantCulture));
            string from = state.statStart > 1 ? WinStats.Duration(state.statStart) : "0";
            float coinMax = WinStats.NiceTop(state.earned);
            coinsGraph.Plot(coinSeries, null, coinMax);
            coinsTop.text = coinMax.ToString("N0", CultureInfo.InvariantCulture);
            coinsFrom.text = tankFrom.text = from;
            coinsTo.text = tankTo.text = WinStats.Duration(end);
            float fishMax = Mathf.Max(1, rules.Capacity);
            tankGraph.Plot(fishSeries, grownSeries, fishMax);
            tankTop.text = fishMax.ToString("0");
        }
    }
}
