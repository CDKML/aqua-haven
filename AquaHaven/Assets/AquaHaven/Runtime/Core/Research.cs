using System;
using UnityEngine;

namespace AquaHaven
{
    // Research (#326): the player starts an investigation, it goes on by the real clock, also while the game is closed, and
    // the player comes back to collect what it found, for every aquarium at once. One at a time, in a fixed order, so
    // there is no chance in it and what lies ahead is on show. Coming back late costs nothing, no goal asks for it, and a
    // clock set wrong can end one early but never make it take longer than it says.
    public sealed class Research
    {
        // In the order of Study.
        public static readonly int[] Minutes = { 20, 3 * 60, 8 * 60, 16 * 60, 24 * 60 };
        // What starting each one costs (#347).
        public static readonly int[] Prices = { 150, 400, 1000, 2000, 4000 };
        const string DoneKey = "AquaHaven.Research.Done", EndKey = "AquaHaven.Research.End";
        const long Idle = 0;
        readonly bool remember;
        // When the running one ends, in seconds since 2020 (UTC); 0 while none runs.
        long end;

        // Investigations collected; the next one is the one with this index.
        public int Done { get; private set; }
        public bool Complete => Done >= Minutes.Length;
        public bool Running => end != Idle;
        // Of the next one; the game takes the coins.
        public int Price => Complete ? 0 : Prices[Done];

        // Isolated runs (tests) keep it in memory only.
        public Research(bool remember)
        {
            this.remember = remember;
            if (!remember) return;
            Done = Mathf.Clamp(PlayerPrefs.GetInt(DoneKey), 0, Minutes.Length);
            if (!Complete && long.TryParse(PlayerPrefs.GetString(EndKey), out long saved) && saved > 0) end = saved;
        }

        public static long SecondsOf(DateTime utc) => (long)(utc - new DateTime(2020, 1, 1)).TotalSeconds;

        public bool Start(long now)
        {
            if (Complete || Running) return false;
            end = Math.Max(1, now + Minutes[Done] * 60L);
            Save();
            return true;
        }

        // Seconds until it can be collected.
        public long Left(long now)
        {
            if (!Running || Complete) return 0;
            long whole = Minutes[Done] * 60L;
            // The clock went back: it starts over from here, and no later.
            if (end - now > whole)
            {
                end = Math.Max(1, now + whole);
                Save();
            }
            return Math.Max(0, end - now);
        }

        public bool Ready(long now) => Running && Left(now) == 0;

        public bool Collect(long now)
        {
            if (!Ready(now)) return false;
            Done++;
            end = Idle;
            Save();
            return true;
        }

        // Short, and the same in every language: "7 h", "12 min".
        public static string Duration(long seconds)
        {
            long minutes = Math.Max(1, (seconds + 59) / 60);
            return minutes < 60 ? minutes + " min" : minutes % 60 == 0 ? minutes / 60 + " h" : minutes / 60 + " h " + minutes % 60 + " min";
        }

        // A countdown, the same in every language: "7:59:59", "19:59".
        public static string Clock(long seconds)
        {
            seconds = Math.Max(0, seconds);
            string rest = $"{seconds / 60 % 60:00}:{seconds % 60:00}";
            return seconds < 3600 ? rest : seconds / 3600 + ":" + rest;
        }

        void Save()
        {
            if (!remember) return;
            PlayerPrefs.SetInt(DoneKey, Done);
            PlayerPrefs.SetString(EndKey, end.ToString(System.Globalization.CultureInfo.InvariantCulture));
            PlayerPrefs.Save();
        }
    }
}
