using System;
using UnityEngine;

namespace AquaHaven
{
    // What a goal asks for (#84). The simulation measures each one; MissionList only holds the words and numbers.
    // Saved by number in the mission asset: add new kinds at the end.
    public enum MissionGoal
    {
        OwnGoldies,       // own at least `count` Goldies
        GrowGoldie,       // any Goldie past its first stage
        FirstLink,        // a grown Goldie fed inside Lumi's glow (#107, #149)
        DriveOffChomper,  // drive Chomper off `count` times, by taps or Bloo
        BlooShove,        // Bloo shoves Chomper
        Thriving,         // own `count` Goldies with `grown` of them fully grown
        FullTank,         // a full tank of fully grown Goldies: the Adventure is complete
        GrownUp,          // `count` Goldies past their first stage (#107)
        KoroCatch,        // Koro catches `count` coins (#107)
        Regrow,           // restore `count` stages of the habitat (#166)
    }

    // Helpers and events a goal can grant or need in Adventure (#107, #109).
    [Flags]
    public enum MissionUnlock { None = 0, Lumi = 1, Koro = 2, Bloo = 4, Chomper = 8 }

    [Serializable]
    public sealed class Mission
    {
        public string title;
        [Tooltip("The goal in a few words, shown on the board and as what was achieved")]
        public string goal;
        public MissionGoal kind;
        [Min(0)] public int count, grown;
        [Tooltip("Coins added to the balance on completion")]
        [Min(0)] public int reward;
        [Tooltip("What completing it opens up in Adventure: helpers in the shop, Chomper's visits")]
        public MissionUnlock grants;
        [Tooltip("What it needs before it can progress: a helper owned, or Chomper's visits begun")]
        public MissionUnlock requires;
        [Tooltip("What completing it opens up, shown in the window; empty for a coin reward only")]
        public string unlocks;
        [Tooltip("A hint shown in the window about how to use what was unlocked")]
        public string tip;
        [Tooltip("A bonus goal completes whenever its event happens; nothing depends on it")]
        public bool bonus;
    }

    // The Adventure's goals (#84), all open at once since #109; the approved Sunlit Cove board is the default.
    [CreateAssetMenu(menuName = "AquaHaven/Mission list")]
    public sealed class MissionList : ScriptableObject
    {
        [SerializeField] Mission[] missions = Default();

        public int Count => missions.Length;
        public Mission this[int index] => missions[index];

        // Replaces the list with the approved default, for the editor installer.
        public void UseDefaults() => missions = Default();

        // Emerald Forest's goals (#166): Lumi comes first, and regrowing the kelp is a goal of its own.
        public void UseForest() => missions = Forest();

        // Forgotten Kingdom's goals (#194): Koro comes first, and Lumi joins once the shoal has grown up.
        public void UseKingdom() => missions = Kingdom();

        public static Mission[] Kingdom() => new[]
        {
            new Mission { title = "New arrivals", goal = "Own 3 Goldies", kind = MissionGoal.OwnGoldies, count = 3, reward = 25,
                grants = MissionUnlock.Koro, unlocks = "Koro found the old palace floor and joins the shop",
                tip = "Koro sweeps the floor, so no coin fades away" },
            new Mission { title = "First sweep", goal = "Koro catches 10 coins", kind = MissionGoal.KoroCatch, count = 10,
                requires = MissionUnlock.Koro, reward = 40, grants = MissionUnlock.Chomper | MissionUnlock.Bloo,
                unlocks = "Chomper found the palace too. Bloo joins the shop",
                tip = "Restore the palace in Upgrades: each piece speeds Koro up" },
            new Mission { title = "Royal mosaic", goal = "Restore the first piece of the palace", kind = MissionGoal.Regrow,
                count = 1, reward = 60, requires = MissionUnlock.Chomper },
            new Mission { title = "Palace guard", goal = "Bonus: chase Chomper away 3 times", kind = MissionGoal.DriveOffChomper,
                count = 3, reward = 100, requires = MissionUnlock.Chomper, bonus = true },
            new Mission { title = "Royal court", goal = "Grow up 6 Goldies", kind = MissionGoal.GrownUp, count = 6,
                grants = MissionUnlock.Lumi, unlocks = "Lumi joins the shop",
                tip = "Goldies in Lumi's glow make coins 25% faster" },
            new Mission { title = "Light for the queen", goal = "Feed a grown Goldie inside Lumi's glow", kind = MissionGoal.FirstLink,
                requires = MissionUnlock.Lumi, reward = 125 },
            new Mission { title = "Crown of the deep", goal = "Restore the palace and fill the tank with grown Goldies",
                kind = MissionGoal.FullTank, unlocks = "Forgotten Kingdom complete" },
        };

        public static Mission[] Forest() => new[]
        {
            new Mission { title = "New shoal", goal = "Own 3 Goldies", kind = MissionGoal.OwnGoldies, count = 3, reward = 25,
                grants = MissionUnlock.Lumi, unlocks = "Lumi followed you here and joins the shop",
                tip = "Grow a Goldie up, then feed it inside Lumi's glow" },
            new Mission { title = "Light in the kelp", goal = "Feed a grown Goldie inside Lumi's glow", kind = MissionGoal.FirstLink,
                requires = MissionUnlock.Lumi, reward = 40, grants = MissionUnlock.Chomper | MissionUnlock.Bloo,
                unlocks = "Chomper found the forest too. Bloo joins the shop",
                tip = "Regrow the forest in Upgrades: each stage carries Lumi's glow further" },
            new Mission { title = "Green shoots", goal = "Regrow the first stage of the forest", kind = MissionGoal.Regrow,
                count = 1, reward = 60, requires = MissionUnlock.Chomper },
            new Mission { title = "Forest guard", goal = "Bonus: chase Chomper away 3 times", kind = MissionGoal.DriveOffChomper,
                count = 3, reward = 100, requires = MissionUnlock.Chomper, bonus = true },
            new Mission { title = "Busy forest", goal = "Grow up 6 Goldies", kind = MissionGoal.GrownUp, count = 6,
                grants = MissionUnlock.Koro, unlocks = "Koro joins the shop",
                tip = "Koro sweeps the sand, so no coin fades away" },
            new Mission { title = "Forest floor", goal = "Koro catches 25 coins", kind = MissionGoal.KoroCatch,
                count = 25, reward = 125, requires = MissionUnlock.Koro },
            new Mission { title = "Emerald heart", goal = "Regrow the forest and fill the tank with grown Goldies",
                kind = MissionGoal.FullTank, unlocks = "Emerald Forest complete" },
        };

        public static Mission[] Default() => new[]
        {
            new Mission { title = "Raise 3 Goldies", goal = "Own 3 Goldies", kind = MissionGoal.OwnGoldies, count = 3, reward = 25 },
            new Mission { title = "Grow up", goal = "Grow a Goldie up", kind = MissionGoal.GrowGoldie,
                grants = MissionUnlock.Lumi, unlocks = "Lumi joins the shop",
                tip = "Goldies in Lumi's glow make coins 25% faster" },
            new Mission { title = "First link", goal = "Feed a grown Goldie inside Lumi's glow", kind = MissionGoal.FirstLink,
                requires = MissionUnlock.Lumi, reward = 40, grants = MissionUnlock.Chomper | MissionUnlock.Bloo,
                unlocks = "Your glowing cove draws Chomper in. Bloo joins the shop",
                tip = "Tap Chomper to drive him off, or let Bloo guard your Goldies" },
            new Mission { title = "Drive Chomper off", goal = "Bonus: chase Chomper away", kind = MissionGoal.DriveOffChomper,
                count = 1, reward = 50, requires = MissionUnlock.Chomper, bonus = true },
            new Mission { title = "Busy cove", goal = "Grow up 5 Goldies", kind = MissionGoal.GrownUp, count = 5,
                grants = MissionUnlock.Koro, unlocks = "Coins are piling up. Koro joins the shop",
                tip = "Koro sweeps the sand, so no coin fades away" },
            new Mission { title = "Helping claw", goal = "Koro catches 10 coins", kind = MissionGoal.KoroCatch,
                count = 10, reward = 75, requires = MissionUnlock.Koro },
            new Mission { title = "Sanctuary", goal = "Restore the reef and fill the tank with grown Goldies", kind = MissionGoal.FullTank,
                unlocks = "Adventure complete" },
        };
    }
}
