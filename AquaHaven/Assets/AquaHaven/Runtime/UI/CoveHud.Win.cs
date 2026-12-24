using System.Collections.Generic;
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
                if (OfferRound()) return;
                if (confirmRestartTank) game.Restart();
                confirmRestartTank = true;
                restartTank.GetComponentInChildren<Text>().text = Say("Tap to confirm");
            });
            // Restoring an adventure opens the way to the next tank (#166), shown in a window of its own (#253).
            enterNext = Instantiate(restartTank, restartTank.transform.parent);
            enterNext.name = "Next tank";
            enterNext.onClick = new Button.ButtonClickedEvent();
            enterNext.onClick.AddListener(() => { game.Sound.Click(); ShowOnward(true); });
            enterNext.transform.Find("Face").GetComponent<Image>().color = resume.transform.Find("Face").GetComponent<Image>().color;
            win.SetActive(false);
        }

        public void ShowWin(bool active)
        {
            if (!win) return;
            win.SetActive(active);
            if (!active) return;
            menu.SetActive(false);
            confirmRestartTank = false;
            restartTank.GetComponentInChildren<Text>().text = RestartWords("Restart tank");
            var sim = game.Simulation;
            var next = CoveGame.NextTank(sim.Mode);
            bool onward = sim.Mode.IsAdventure();
            enterNext.gameObject.SetActive(onward);
            winLeaderboard.gameObject.SetActive(onward && game.OffersLeaderboard);
            // Only the way onward is gold.
            if (onward) keepPlaying.transform.Find("Face").GetComponent<Image>().color = restartTank.transform.Find("Face").GetComponent<Image>().color;
            enterNext.GetComponentInChildren<Text>().text = next != null ? Say("See what's next") : Say("See what you did");
            float side = onward ? 370 : 190;
            var keep = (RectTransform)keepPlaying.transform;
            keep.anchoredPosition = new Vector2(-side, keep.anchoredPosition.y);
            ((RectTransform)restartTank.transform).anchoredPosition = new Vector2(side, keep.anchoredPosition.y);
            ((RectTransform)enterNext.transform).anchoredPosition = new Vector2(0, keep.anchoredPosition.y);
            float end = WinStats.Series(state, sim.GrownCount, coinSeries, fishSeries, grownSeries);
            string played = WinStats.Duration(state.playTime);
            winSummary.text = Say("A full tank of {0} grown Goldies\nPlayed {1}    ·    {2} coins earned", state.fish.Count, played,
                state.earned.ToString("N0", Numbers));
            float best = game.Best.Of(sim.Mode);
            if (game.NewBest) winSummary.text += "    ·    <color=#F5C84C>" + Say("New best time!") + "</color>";
            else if (best > 0) winSummary.text += "    ·    " + Say("Best {0}", WinStats.Duration(best));
            string from = state.statStart > 1 ? WinStats.Duration(state.statStart) : "0";
            float coinMax = WinStats.NiceTop(state.earned);
            coinsGraph.Plot(coinSeries, null, coinMax);
            coinsTop.text = coinMax.ToString("N0", Numbers);
            coinsFrom.text = tankFrom.text = from;
            coinsTo.text = tankTo.text = WinStats.Duration(end);
            float fishMax = Mathf.Max(1, rules.Capacity);
            tankGraph.Plot(fishSeries, grownSeries, fishMax);
            tankTop.text = fishMax.ToString("0");
        }
    }
}
