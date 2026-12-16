using System;
using UnityEngine;

namespace AquaHaven
{
    // What a mission asks for (#84). The simulation measures each one; MissionList only holds the words and numbers.
    // Saved by number in the mission asset: add new kinds at the end.
    public enum MissionGoal
    {
        OwnGoldies,       // own at least `count` Goldies
        GrowGoldie,       // any Goldie past its first stage
        FirstLink,        // Lumi owned and a grown Goldie in Lumi's glow (#107)
        DriveOffChomper,  // drive Chomper off `count` times, by taps or Bloo
        BlooShove,        // own Bloo and let it shove Chomper
        Thriving,         // own `count` Goldies with `grown` of them fully grown
        FullTank,         // a full tank of fully grown Goldies: the Adventure is complete
        GrownUp,          // `count` Goldies past their first stage (#107)
        KoroCatch,        // own Koro and let him catch `count` coins (#107)
    }

    // What completing a mission opens up in Adventure (#107). Saved by number: add new kinds at the end.
    public enum MissionUnlock { None, Lumi, Koro, Bloo, Chomper }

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
        [Tooltip("What completing it opens up in Adventure: a helper in the shop, or Chomper's visits")]
        public MissionUnlock grants;
        [Tooltip("What completing it opens up, shown in the Mission complete window; empty for a coin reward only")]
        public string unlocks;
    }

    // The Adventure's ordered missions (#84); the approved Sunlit Cove list (#107) is the default.
    [CreateAssetMenu(menuName = "AquaHaven/Mission list")]
    public sealed class MissionList : ScriptableObject
    {
        [SerializeField] Mission[] missions = Default();

        public int Count => missions.Length;
        public Mission this[int index] => missions[index];

        // Replaces the list with the approved default, for the editor installer.
        public void UseDefaults() => missions = Default();

        public static Mission[] Default() => new[]
        {
            new Mission { title = "Raise 3 Goldies", goal = "Own 3 Goldies", kind = MissionGoal.OwnGoldies, count = 3, reward = 25 },
            new Mission { title = "Grow up", goal = "Grow a Goldie up", kind = MissionGoal.GrowGoldie,
                grants = MissionUnlock.Lumi, unlocks = "Lumi in the shop" },
            new Mission { title = "First link", goal = "Lead a grown Goldie into Lumi's glow", kind = MissionGoal.FirstLink,
                grants = MissionUnlock.Chomper, unlocks = "Goldies in the glow make coins 25% faster. Something is circling…" },
            new Mission { title = "Hold the line", goal = "Drive Chomper off", kind = MissionGoal.DriveOffChomper, count = 1,
                grants = MissionUnlock.Bloo, unlocks = "Bloo in the shop" },
            new Mission { title = "Guardian", goal = "Buy Bloo and let it shove Chomper", kind = MissionGoal.BlooShove, reward = 50 },
            new Mission { title = "Busy cove", goal = "Grow up 5 Goldies", kind = MissionGoal.GrownUp, count = 5,
                grants = MissionUnlock.Koro, unlocks = "Koro in the shop: coins are piling up" },
            new Mission { title = "Helping claw", goal = "Buy Koro and let him catch 10 coins", kind = MissionGoal.KoroCatch,
                count = 10, reward = 75 },
            new Mission { title = "Sanctuary", goal = "Fill the tank with fully grown Goldies", kind = MissionGoal.FullTank,
                unlocks = "Adventure complete" },
        };
    }
}
