using System.Collections.Generic;
using UnityEngine;

namespace AquaHaven
{
    // Pure helpers for the win screen (#80): readable durations and the graph series, with the present
    // appended as the last point so a graph always ends at the moment the tank was completed.
    public static class WinStats
    {
        public static string Duration(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int h = total / 3600, m = total / 60 % 60, s = total % 60;
            if (h > 0) return $"{h}h {m:00}m";
            return m > 0 ? $"{m}m {s:00}s" : $"{s}s";
        }

        // Fills the three series from the saved samples plus the current values; returns the time of the last point.
        public static float Series(TankState state, int grownNow, List<float> coins, List<float> fish, List<float> grown)
        {
            coins.Clear();
            fish.Clear();
            grown.Clear();
            for (int i = 0; i < state.coinHistory.Count; i++)
            {
                coins.Add(state.coinHistory[i]);
                fish.Add(state.fishHistory[i]);
                grown.Add(state.grownHistory[i]);
            }
            coins.Add(state.earned);
            fish.Add(state.fish.Count);
            grown.Add(grownNow);
            return state.playTime;
        }

        // A round number at or just above max, so the top gridline reads cleanly (10, 20, 50, 100, 200…).
        public static float NiceTop(float max)
        {
            if (max <= 0) return 1;
            float step = Mathf.Pow(10, Mathf.Floor(Mathf.Log10(max)));
            foreach (float f in new[] { 1f, 2f, 5f, 10f })
                if (f * step >= max) return f * step;
            return 10 * step;
        }
    }
}
