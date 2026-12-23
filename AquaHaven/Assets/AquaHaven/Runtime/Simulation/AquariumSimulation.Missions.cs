using System;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Adventure goals (#84, board since #109): every goal is open at once and completes, in any order, on the tick its
    // condition is met. It pays its reward and raises MissionCompleted; at most one completes per tick, so each gets
    // its own banner or window. Unlocks come from building the cove, never from waiting: a goal can grant Lumi, Koro
    // or Bloo in the shop, or Chomper's visits, and the shop follows those grants. Event goals such as driving Chomper
    // off are bonuses that nothing depends on. Cove tanks have no goals and keep the original unlock rules.
    public sealed partial class AquariumSimulation
    {
        // Saves from before the board (#84 and #107 kept a position in a chain) catch up once, quietly.
        public const int GoalBoardVersion = 2;
        // The goals every version of the chain shared at its start: Raise 3 Goldies, Grow up, First link.
        const int SharedChainStart = 3;
        MissionList missions;
        public event Action<int> MissionCompleted;
        // The game holds each reward, coins and unlocks alike, until the player takes it (#282). Off, goals pay at once.
        public bool HoldRewards { get; set; }
        public bool Owed(int index) => index < 31 && (State.owed & (1 << index)) != 0;
        // The first reward waiting to be taken, or -1.
        public int FirstOwed
        {
            get
            {
                for (int i = 0; missions != null && i < missions.Count; i++) if (Owed(i)) return i;
                return -1;
            }
        }

        public bool Claim(int index)
        {
            if (missions == null || index < 0 || index >= missions.Count || !Owed(index)) return false;
            State.owed &= ~(1 << index);
            Pay(index);
            return true;
        }

        void Pay(int index) => State.balance = (int)Math.Min(int.MaxValue, (long)State.balance + missions[index].reward);

        public MissionList Missions
        {
            get => missions;
            set
            {
                missions = Mode.IsAdventure() ? value : null;
                if (missions == null || State.goalVersion >= GoalBoardVersion) return;
                // An older tank marks done, without rewards or windows, the goals it already met or passed in the chain.
                for (int i = 0; i < missions.Count && i < 31; i++)
                    if ((i < State.mission && i < SharedChainStart) || MissionMet(i)) State.goals |= 1 << i;
                State.goalVersion = GoalBoardVersion;
                State.missionsStarted = true;
            }
        }

        // In Adventure the shop and Chomper follow the goals (#107, #109): a helper is offered once a goal that grants
        // it is done, or if the tank already owns it. The Cove keeps the original rules.
        public bool LumiUnlocked => Ecosystem && (State.lumi || (missions != null ? Granted(MissionUnlock.Lumi) : HelpersUnlocked));
        public bool KoroUnlocked => Ecosystem && (State.koro || (missions != null ? Granted(MissionUnlock.Koro) : HelpersUnlocked));
        bool FirstVisitDue => missions != null ? Granted(MissionUnlock.Chomper) : State.linkSeen && State.koro;

        public bool Granted(MissionUnlock unlock)
        {
            if (missions == null) return false;
            for (int i = 0; i < missions.Count; i++) if (IsDone(i) && !Owed(i) && (missions[i].grants & unlock) != 0) return true;
            return false;
        }

        // What a goal still needs before it can progress: a helper owned, or Chomper's visits begun.
        public MissionUnlock Missing(Mission m)
        {
            var missing = MissionUnlock.None;
            if ((m.requires & MissionUnlock.Lumi) != 0 && !State.lumi) missing |= MissionUnlock.Lumi;
            if ((m.requires & MissionUnlock.Koro) != 0 && !State.koro) missing |= MissionUnlock.Koro;
            if ((m.requires & MissionUnlock.Bloo) != 0 && !State.bloo) missing |= MissionUnlock.Bloo;
            if ((m.requires & MissionUnlock.Chomper) != 0 && !Granted(MissionUnlock.Chomper)) missing |= MissionUnlock.Chomper;
            return missing;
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

        public bool IsDone(int index) => index < 31 && (State.goals & (1 << index)) != 0;
        public bool IsFinalMission(int index) => missions != null && missions[index].kind == MissionGoal.FullTank;

        public int DoneCount
        {
            get
            {
                if (missions == null) return 0;
                int n = 0;
                for (int i = 0; i < missions.Count; i++) if (IsDone(i)) n++;
                return n;
            }
        }

        public bool MissionsComplete => missions != null && DoneCount == missions.Count;

        // The open goal nearest completion, for the HUD pill: goals that can progress come first, then the largest
        // share done, then list order. -1 once every goal is done.
        public int ClosestMission
        {
            get
            {
                if (missions == null) return -1;
                int best = -1;
                float bestShare = -1;
                bool bestReady = false;
                for (int i = 0; i < missions.Count; i++)
                {
                    if (IsDone(i)) continue;
                    var m = missions[i];
                    bool ready = Missing(m) == MissionUnlock.None;
                    var (have, need) = MissionProgress(m);
                    float share = need > 0 ? (float)have / need : 0;
                    if (best < 0 || (ready && !bestReady) || (ready == bestReady && share > bestShare))
                    {
                        best = i;
                        bestShare = share;
                        bestReady = ready;
                    }
                }
                return best;
            }
        }

        void UpdateMissions()
        {
            if (missions == null) return;
            for (int i = 0; i < missions.Count && i < 31; i++)
            {
                if (IsDone(i) || !MissionMet(i)) continue;
                State.goals |= 1 << i;
                // The first steps count on their coins and on Lumi, and the last goal has the win screen.
                if (HoldRewards && !Guiding && !IsFinalMission(i)) State.owed |= 1 << i;
                else Pay(i);
                MissionCompleted?.Invoke(i);
                return;
            }
        }

        bool MissionMet(int index) => MissionMet(missions[index]);

        public bool MissionMet(Mission m)
        {
            if (Missing(m) != MissionUnlock.None) return false;
            var (have, need) = MissionProgress(m);
            return have >= need;
        }

        // Progress toward a goal as steps done out of steps needed.
        public (int have, int need) MissionProgress(Mission m)
        {
            switch (m.kind)
            {
                case MissionGoal.OwnGoldies: return (Math.Min(State.fish.Count, m.count), m.count);
                case MissionGoal.GrowGoldie: return (GrownUpCount > 0 ? 1 : 0, 1);
                case MissionGoal.FirstLink: return (State.lumi && State.linkSeen ? 1 : 0, 1);
                case MissionGoal.GrownUp: return (Math.Min(GrownUpCount, m.count), m.count);
                case MissionGoal.KoroCatch: return (State.koro ? Math.Min(State.koroPickups, m.count) : 0, m.count);
                case MissionGoal.DriveOffChomper: return (Math.Min(State.drivenOff, m.count), m.count);
                case MissionGoal.BlooShove: return (State.bloo && State.blooRepels > 0 ? 1 : 0, 1);
                case MissionGoal.Thriving:
                    return (Math.Min(State.fish.Count, m.count) + Math.Min(GrownCount, m.grown), m.count + m.grown);
                case MissionGoal.Regrow: return (Math.Min(ReefStages, m.count), m.count);
                case MissionGoal.FullTank: return (SanctuaryReached ? 1 : 0, 1);
                default: return (0, 1);
            }
        }

        // The same, for drawing: the last goal counts every grown Goldie and restored stage instead of one big step.
        public (int have, int need) MissionSteps(Mission m) => m.kind == MissionGoal.FullTank
            ? (Math.Min(GrownCount, rules.Capacity) + ReefStages, rules.Capacity + ReefStageCount) : MissionProgress(m);

        // Short status for the board, e.g. "2 / 3", "4 / 5 grown up" or "Needs Lumi".
        public string MissionProgressText(Mission m)
        {
            var missing = Missing(m);
            if ((missing & MissionUnlock.Lumi) != 0) return Say("Needs Lumi");
            if ((missing & MissionUnlock.Koro) != 0) return Say("Needs Koro");
            if ((missing & MissionUnlock.Bloo) != 0) return Say("Needs Bloo");
            if ((missing & MissionUnlock.Chomper) != 0) return Mode == GameMode.Kingdom ? Say("After Koro's first sweep") : Say("After the first link");
            switch (m.kind)
            {
                case MissionGoal.OwnGoldies: return $"{Math.Min(State.fish.Count, m.count)} / {m.count}";
                case MissionGoal.Thriving:
                    return Say("{0}/{1} · {2}/{3} grown", Math.Min(State.fish.Count, m.count), m.count,
                        Math.Min(GrownCount, m.grown), m.grown);
                case MissionGoal.FullTank:
                    return !TankComplete ? Say("{0} / {1} fully grown", GrownCount, rules.Capacity)
                        : Mode == GameMode.Forest ? Say("Forest {0} / {1} restored", ReefStages, ReefStageCount)
                        : Mode == GameMode.Kingdom ? Say("Palace {0} / {1} restored", ReefStages, ReefStageCount)
                        : Say("Reef {0} / {1} restored", ReefStages, ReefStageCount);
                case MissionGoal.GrownUp: return Say("{0} / {1} grown up", Math.Min(GrownUpCount, m.count), m.count);
                case MissionGoal.KoroCatch: return Say("{0} / {1} caught", Math.Min(State.koroPickups, m.count), m.count);
                case MissionGoal.FirstLink: return Say("Drop food in Lumi's glow");
                case MissionGoal.DriveOffChomper:
                    return m.count > 1 ? Say("{0} / {1} chased off", Math.Min(State.drivenOff, m.count), m.count) : Say("When he visits");
                default:
                    var (have, need) = MissionProgress(m);
                    return $"{have} / {need}";
            }
        }
    }
}
