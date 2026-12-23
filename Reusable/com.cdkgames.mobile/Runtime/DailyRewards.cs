using System;
using UnityEngine;

namespace CDKGames.Mobile
{
    // Completed days unlock items in order. The caller owns the item catalogue and wallet.
    public sealed class DailyRewards
    {
        readonly string key;
        readonly int count, regular, repeat;

        public DailyRewards(string track, int itemCount, int regularGift, int repeatGift)
        {
            if (string.IsNullOrWhiteSpace(track)) throw new ArgumentException(nameof(track));
            if (itemCount < 0) throw new ArgumentOutOfRangeException(nameof(itemCount));
            if (regularGift <= 0) throw new ArgumentOutOfRangeException(nameof(regularGift));
            if (repeatGift <= 0) throw new ArgumentOutOfRangeException(nameof(repeatGift));
            key = "CDK.Daily." + track;
            count = itemCount;
            regular = regularGift;
            repeat = repeatGift;
        }

        public int Unlocked => Mathf.Clamp(PlayerPrefs.GetInt(key + ".Count"), 0, count);

        static int Day(DateTime local) => (int)(local.Date.Ticks / TimeSpan.TicksPerDay);

        public bool Ready(DateTime local) => Day(local) != PlayerPrefs.GetInt(key + ".Day", -1);

        // A changed local date qualifies, including after clock correction.
        public int Claim(DateTime local, out int item)
        {
            item = -1;
            if (!Ready(local)) return 0;
            int found = Unlocked;
            if (found < count)
            {
                item = found;
                PlayerPrefs.SetInt(key + ".Count", found + 1);
            }
            PlayerPrefs.SetInt(key + ".Day", Day(local));
            PlayerPrefs.Save();
            return item < 0 ? repeat : regular;
        }
    }
}
