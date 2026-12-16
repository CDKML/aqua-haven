using System;
using UnityEngine;

namespace AquaHaven
{
    // What a mission asks for (#84). The simulation measures each one; MissionList only holds the words and numbers.
    public enum MissionGoal
    {
        OwnGoldies,       // own at least `count` Goldies
        GrowGoldie,       // any Goldie past its first stage
        FirstLink,        // Lumi and Koro owned and a Goldie fed in Lumi's ring: Chomper's first visit follows
        DriveOffChomper,  // drive Chomper off `count` times, by taps or Bloo
        BlooShove,        // own Bloo and let it shove Chomper
        Thriving,         // own `count` Goldies with `grown` of them fully grown
        FullTank,         // a full tank of fully grown Goldies: the Adventure is complete
    }

    [Serializable]
    public sealed class Mission
    {
        public string title;
        [Tooltip("The goal in a few words, shown in the list and as what was achieved")]
        public string goal;
        public MissionGoal kind;
        [Min(0)] public int count, grown;
        [Tooltip("Coins added to the balance on completion")]
        [Min(0)] public int reward;
        [Tooltip("What completing it opens up, shown in the Mission complete window; empty for a coin reward only")]
        public string unlocks;
    }

    // The Adventure's ordered missions (#84); the approved Sunlit Cove list is the default.
    [CreateAssetMenu(menuName = "AquaHaven/Mission list")]
    public sealed class MissionList : ScriptableObject
    {
        [SerializeField] Mission[] missions = Default();

        public int Count => missions.Length;
        public Mission this[int index] => missions[index];

        public static Mission[] Default() => new[]
        {
            new Mission { title = "Raise 3 Goldies", goal = "Own 3 Goldies", kind = MissionGoal.OwnGoldies, count = 3, reward = 25 },
            new Mission { title = "Grow up", goal = "Grow a Goldie up", kind = MissionGoal.GrowGoldie,
                unlocks = "Lumi and Koro in the shop" },
            new Mission { title = "First link", goal = "Own Lumi and Koro, and feed a Goldie in Lumi's ring",
                kind = MissionGoal.FirstLink, unlocks = "Something is circling the cove…" },
            new Mission { title = "Hold the line", goal = "Drive Chomper off", kind = MissionGoal.DriveOffChomper, count = 1,
                unlocks = "Bloo in the shop" },
            new Mission { title = "Guardian", goal = "Buy Bloo and let it shove Chomper", kind = MissionGoal.BlooShove, reward = 50 },
            new Mission { title = "Thriving cove", goal = "Own 8 Goldies, 3 of them fully grown", kind = MissionGoal.Thriving,
                count = 8, grown = 3, reward = 75 },
            new Mission { title = "Sanctuary", goal = "Fill the tank with fully grown Goldies", kind = MissionGoal.FullTank,
                unlocks = "Adventure complete" },
        };
    }
}
