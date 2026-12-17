using System;
using UnityEngine;

namespace AquaHaven
{
    // One upgrade's levels (#114): the value at each level, level 0 first, and the coins to reach each next level.
    [Serializable]
    public struct UpgradeTrack
    {
        [Tooltip("Value at each level; the first is what the player starts with")]
        [SerializeField] float[] values;
        [Tooltip("Coins for each upgrade, from level 0 to 1, 1 to 2 and so on")]
        [SerializeField] int[] prices;

        public UpgradeTrack(float[] values, int[] prices)
        {
            this.values = values;
            this.prices = prices;
        }

        public int Levels => Mathf.Max(1, Mathf.Min(values?.Length ?? 0, (prices?.Length ?? 0) + 1));

        // Levels past the table keep its last value; an empty table gives the fallback.
        public float Value(int level, float fallback) => values == null || values.Length == 0 ? fallback
            : values[Mathf.Clamp(level, 0, Mathf.Min(values.Length, Levels) - 1)];

        // Coins for the next level, or 0 at the top.
        public int Price(int level) => level < 0 || level + 1 >= Levels ? 0 : Mathf.Max(1, prices[level]);
    }
}
