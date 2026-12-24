using UnityEngine;

namespace AquaHaven
{
    // The score of the leaderboard (#324): one number for everything a player has achieved. Each finished round (#332) of an
    // Adventure aquarium gives the same points, and a fast first round adds up to as many again. It can only grow, so
    // there is always a next step and nothing is lost by playing calmly.
    public sealed class PlayerPoints
    {
        public const int PerRound = 1000;
        // A first round of ten minutes gives half of the speed points.
        const float HalfTime = 600;
        const string Key = "AquaHaven.RoundsDone.";
        readonly BestTimes best;
        readonly bool remember;
        readonly int[] rounds = new int[GameModes.Count];

        // Isolated runs (tests) keep them in memory only.
        public PlayerPoints(BestTimes best, bool remember)
        {
            this.best = best;
            this.remember = remember;
            for (int i = 0; i < rounds.Length && remember; i++) rounds[i] = Mathf.Clamp(PlayerPrefs.GetInt(Key + i), 0, 100);
        }

        // A best time from before rounds were counted is a finished round too.
        public int Rounds(GameMode mode) => !mode.IsAdventure() ? 0 : Mathf.Max(rounds[(int)mode], best.Of(mode) > 0 ? 1 : 0);

        public void Finished(GameMode mode, int round)
        {
            if (!mode.IsAdventure() || round <= Rounds(mode)) return;
            rounds[(int)mode] = round;
            if (!remember) return;
            PlayerPrefs.SetInt(Key + (int)mode, round);
            PlayerPrefs.Save();
        }

        public int Of(GameMode mode)
        {
            float time = best.Of(mode);
            return Rounds(mode) * PerRound + (mode.IsAdventure() && time > 0 ? Mathf.RoundToInt(PerRound * HalfTime / (HalfTime + time)) : 0);
        }

        public int Total
        {
            get
            {
                int total = 0;
                for (int i = 0; i < GameModes.Count; i++) total += Of((GameMode)i);
                return total;
            }
        }
    }
}
