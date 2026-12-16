using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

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

        public bool WinShowing => win && win.activeSelf;

        void BindWin()
        {
            if (!win) return;
            keepPlaying.onClick.AddListener(game.KeepPlaying);
            restartTank.onClick.AddListener(() =>
            {
                if (confirmRestartTank) game.Restart();
                confirmRestartTank = true;
                restartTank.GetComponentInChildren<Text>().text = "Tap to confirm";
            });
            win.SetActive(false);
        }

        public void ShowWin(bool active)
        {
            if (!win) return;
            win.SetActive(active);
            if (!active) return;
            menu.SetActive(false);
            confirmRestartTank = false;
            restartTank.GetComponentInChildren<Text>().text = "Restart tank";
            var sim = game.Simulation;
            float end = WinStats.Series(state, sim.GrownCount, coinSeries, fishSeries, grownSeries);
            string played = WinStats.Duration(state.playTime);
            winSummary.text = $"A full tank of {state.fish.Count} grown Goldies\n" +
                              $"Played {played}    ·    {state.earned.ToString("N0", CultureInfo.InvariantCulture)} coins earned";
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
