using System;

namespace AquaHaven
{
    // Adventure missions (#84): one at a time, in order. A mission completes on the tick its goal is met, pays its
    // reward and raises MissionCompleted; at most one completes per tick, so each gets its own window. The unlocks
    // they announce are the game's existing rules (helpers after a grown Goldie, Chomper after the first link,
    // Bloo after his first visit), so missions name progress rather than gate it. Cove tanks have no missions.
    public sealed partial class AquariumSimulation
    {
        MissionList missions;
        public event Action<int> MissionCompleted;

        public MissionList Missions
        {
            get => missions;
            set
            {
                missions = Mode == GameMode.Adventure ? value : null;
                if (missions == null || State.missionsStarted) return;
                // A tank saved before #84 skips, without rewards or windows, the missions it already met.
                State.missionsStarted = true;
                while (CurrentMission != null && MissionMet(CurrentMission)) State.mission++;
            }
        }

        public Mission CurrentMission => missions != null && State.mission < missions.Count ? missions[State.mission] : null;
        public bool MissionsComplete => missions != null && State.mission >= missions.Count;
        public bool IsFinalMission(int index) => missions != null && index == missions.Count - 1;

        void UpdateMissions()
        {
            var m = CurrentMission;
            if (m == null || !MissionMet(m)) return;
            State.mission++;
            State.balance = (int)Math.Min(int.MaxValue, (long)State.balance + m.reward);
            MissionCompleted?.Invoke(State.mission - 1);
        }

        public bool MissionMet(Mission m)
        {
            var (have, need) = MissionProgress(m);
            return have >= need;
        }

        // Progress toward a mission as steps done out of steps needed.
        public (int have, int need) MissionProgress(Mission m)
        {
            switch (m.kind)
            {
                case MissionGoal.OwnGoldies: return (Math.Min(State.fish.Count, m.count), m.count);
                case MissionGoal.GrowGoldie:
                    foreach (var f in State.fish) if (f.stage > 0) return (1, 1);
                    return (0, 1);
                case MissionGoal.FirstLink:
                    return ((State.lumi ? 1 : 0) + (State.koro ? 1 : 0) + (State.linkSeen && State.lumi && State.koro ? 1 : 0), 3);
                case MissionGoal.DriveOffChomper: return (Math.Min(State.drivenOff, m.count), m.count);
                case MissionGoal.BlooShove: return ((State.bloo ? 1 : 0) + (State.bloo && State.blooRepels > 0 ? 1 : 0), 2);
                case MissionGoal.Thriving:
                    return (Math.Min(State.fish.Count, m.count) + Math.Min(GrownCount, m.grown), m.count + m.grown);
                case MissionGoal.FullTank:
                    return (TankComplete ? 1 : 0, 1);
                default: return (0, 1);
            }
        }

        // Short progress for the HUD pill, e.g. "2 / 3" or "5/8 · 1/3 grown".
        public string MissionProgressText(Mission m)
        {
            switch (m.kind)
            {
                case MissionGoal.OwnGoldies: return $"{Math.Min(State.fish.Count, m.count)} / {m.count}";
                case MissionGoal.Thriving:
                    return $"{Math.Min(State.fish.Count, m.count)}/{m.count} · {Math.Min(GrownCount, m.grown)}/{m.grown} grown";
                case MissionGoal.FullTank: return $"{GrownCount} / {rules.Capacity} grown";
                default:
                    var (have, need) = MissionProgress(m);
                    return $"{have} / {need}";
            }
        }
    }
}
