using System;
using UnityEngine;

namespace CDKGames.Mobile
{
    // One instance per profile. Stable string IDs survive level reordering.
    public sealed class BestTimes
    {
        readonly string prefix;

        public BestTimes(string profile)
        {
            if (string.IsNullOrWhiteSpace(profile)) throw new ArgumentException(nameof(profile));
            prefix = "CDK.Time." + profile.Length + "." + profile + ".";
        }

        string Key(string level)
        {
            if (string.IsNullOrWhiteSpace(level)) throw new ArgumentException(nameof(level));
            return prefix + level;
        }

        static bool Valid(float seconds) => seconds > 0 && seconds < 1e8f;

        public float Read(string level)
        {
            float value = PlayerPrefs.GetFloat(Key(level));
            return Valid(value) ? value : 0;
        }

        public bool Record(string level, float seconds)
        {
            float old = Read(level);
            if (!Valid(seconds) || (old > 0 && seconds >= old)) return false;
            PlayerPrefs.SetFloat(Key(level), seconds);
            PlayerPrefs.Save();
            return true;
        }
    }
}
