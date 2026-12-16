using System;

namespace AquaHaven
{
    // Adventure missions (#84): one at a time, in order. A mission completes on the tick its goal is met, pays its
    // reward and raises MissionCompleted; at most one completes per tick, so each gets its own window. A mission can
    // grant an unlock (#107): Lumi, Koro and Bloo join the shop, and Chomper starts visiting, only once the mission that
    // grants them is done. Cove tanks have no missions and keep the original unlock rules.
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

        // In Adventure the shop and Chomper follow the missions (#107): a helper is offered once the mission that grants
        // it is done, or if the tank already owns it. The Cove keeps the original rules.
        public bool LumiUnlocked => Ecosystem && (State.lumi || (missions != null ? Granted(MissionUnlock.Lumi) : HelpersUnlocked));
        public bool KoroUnlocked => Ecosystem && (State.koro || (missions != null ? Granted(MissionUnlock.Koro) : HelpersUnlocked));
        bool FirstVisitDue => missions != null ? Granted(MissionUnlock.Chomper) : State.linkSeen && State.koro;

        public bool Granted(MissionUnlock unlock)
        {
            if (missions == null) return false;
            for (int i = 0; i < State.mission && i < missions.Count; i++) if (missions[i].grants == unlock) return true;
            return false;
        }

        int GrownUpCount
        {
            get
            {
                int n = 0;
                foreach (var f in State.fish) if (f.stage > 0) n++;
                return n;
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
                case MissionGoal.FirstLink: return ((State.lumi ? 1 : 0) + (State.lumi && State.linkSeen ? 1 : 0), 2);
                case MissionGoal.GrownUp: return (Math.Min(GrownUpCount, m.count), m.count);
                case MissionGoal.KoroCatch:
                    return ((State.koro ? 1 : 0) + (State.koro ? Math.Min(State.koroPickups, m.count) : 0), 1 + m.count);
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
                case MissionGoal.GrownUp: return $"{Math.Min(GrownUpCount, m.count)} / {m.count} grown up";
                case MissionGoal.KoroCatch:
                    return State.koro ? $"{Math.Min(State.koroPickups, m.count)} / {m.count} caught" : "Buy Koro";
                case MissionGoal.FirstLink: return State.lumi ? "Lure a grown Goldie to Lumi" : "Buy Lumi";
                case MissionGoal.BlooShove: return State.bloo ? "Wait for Chomper" : "Buy Bloo";
                default:
                    var (have, need) = MissionProgress(m);
                    return $"{have} / {need}";
            }
        }
    }
}
