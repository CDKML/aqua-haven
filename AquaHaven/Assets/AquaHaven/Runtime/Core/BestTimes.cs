using UnityEngine;

namespace AquaHaven
{
    // The fastest victory in each aquarium (#300), kept on this device only and apart from the tank saves, so a restarted
    // aquarium keeps its best time.
    public sealed class BestTimes
    {
        const string Key = "AquaHaven.Best.";
        readonly bool remember;
        // Seconds of play; 0 while there is none.
        readonly float[] best = new float[GameModes.Count];

        // Isolated runs (tests) keep them in memory only.
        public BestTimes(bool remember)
        {
            this.remember = remember;
            for (int i = 0; i < best.Length && remember; i++)
            {
                float saved = PlayerPrefs.GetFloat(Key + i);
                if (Valid(saved)) best[i] = saved;
            }
        }

        public float Of(GameMode mode) => best[(int)mode];

        // True when this is the first time or beats the old one.
        public bool Record(GameMode mode, float seconds)
        {
            float old = Of(mode);
            if (!Valid(seconds) || (old > 0 && seconds >= old)) return false;
            best[(int)mode] = seconds;
            if (!remember) return true;
            PlayerPrefs.SetFloat(Key + (int)mode, seconds);
            PlayerPrefs.Save();
            return true;
        }

        static bool Valid(float seconds) => seconds > 0 && seconds < 1e8f;
    }
}
