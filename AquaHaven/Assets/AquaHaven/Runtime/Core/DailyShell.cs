using System;
using UnityEngine;

namespace AquaHaven
{
    // The daily shell (#254): the first visit of each day opens it for a gift of coins and, seven times, a new keepsake.
    // Keepsakes come in a fixed order, so nothing is left to chance and the player can see what tomorrow brings.
    // Days without a visit cost nothing. A day counts as new when it differs from the last one, so a clock set wrong
    // once can never lock the shell.
    public sealed class DailyShell
    {
        public static readonly string[] Names =
            { "Pearl lantern", "Glass float", "Starfish", "Ship's wheel", "Message in a bottle", "Treasure chest", "Coral crown" };
        public const int Gift = 75, FullGift = 150, Never = -1, None = -1;
        const int MostCoins = FullGift * 7;
        const string DayKey = "AquaHaven.Shell.Day", FoundKey = "AquaHaven.Shell.Found", ShownKey = "AquaHaven.Shell.Shown",
            CoinsKey = "AquaHaven.Shell.Coins";
        readonly bool remember;

        public int LastDay { get; private set; } = Never;
        // Keepsakes found so far; the next one is the one with this index.
        public int Found { get; private set; }
        // The keepsake that stands in the aquariums, or None.
        public int Shown { get; private set; } = None;
        // Coins from the shell that wait for the next aquarium the player enters.
        public int Coins { get; private set; }
        public bool Complete => Found >= Names.Length;

        // Isolated runs (tests) keep it in memory only.
        public DailyShell(bool remember)
        {
            this.remember = remember;
            if (!remember) return;
            LastDay = PlayerPrefs.GetInt(DayKey, Never);
            Found = Mathf.Clamp(PlayerPrefs.GetInt(FoundKey), 0, Names.Length);
            Shown = Mathf.Clamp(PlayerPrefs.GetInt(ShownKey, None), None, Found - 1);
            Coins = Mathf.Clamp(PlayerPrefs.GetInt(CoinsKey), 0, MostCoins);
        }

        // Days by the player's own calendar, so a new shell comes at their midnight.
        public static int DayOf(DateTime local) => (int)(local.Date - new DateTime(2020, 1, 1)).TotalDays;

        public bool Ready(int today) => today != LastDay;

        // Opens today's shell. Returns the coins in it, or 0 when it was opened already.
        public int Open(int today)
        {
            if (!Ready(today)) return 0;
            int gift = Complete ? FullGift : Gift;
            if (!Complete) Shown = Found++;
            LastDay = today;
            Coins = Mathf.Min(Coins + gift, MostCoins);
            Save();
            return gift;
        }

        // Puts a found keepsake in the aquariums, or away again if it is there.
        public void Show(int keepsake)
        {
            if (keepsake < 0 || keepsake >= Found) return;
            Shown = Shown == keepsake ? None : keepsake;
            Save();
        }

        public int TakeCoins()
        {
            int coins = Coins;
            Coins = 0;
            if (coins > 0) Save();
            return coins;
        }

        void Save()
        {
            if (!remember) return;
            PlayerPrefs.SetInt(DayKey, LastDay);
            PlayerPrefs.SetInt(FoundKey, Found);
            PlayerPrefs.SetInt(ShownKey, Shown);
            PlayerPrefs.SetInt(CoinsKey, Coins);
            PlayerPrefs.Save();
        }
    }
}
