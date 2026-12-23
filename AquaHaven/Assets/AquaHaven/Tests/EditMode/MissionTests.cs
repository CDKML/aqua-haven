using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Adventure goals (#84, board since #109): every goal open at once, any order, one completion per tick, rewards,
    // unlocks that follow building, a bonus goal nothing waits on, catch-up for older saves, saves.
    public sealed class MissionTests
    {
        const int Raise = 0, GrowUp = 1, FirstLink = 2, DriveOff = 3, BusyCove = 4, HelpingClaw = 5, Sanctuary = 6;
        CoveBalance rules;
        MissionList list;
        AquariumSimulation sim;
        TankState State => sim.State;
        readonly List<int> done = new List<int>();

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            list = ScriptableObject.CreateInstance<MissionList>();
            sim = New(GameMode.Adventure);
        }

        [TearDown] public void Cleanup()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(list);
        }

        AquariumSimulation New(GameMode mode, TankState saved = null)
        {
            done.Clear();
            var s = new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode) { Missions = list };
            s.MissionCompleted += done.Add;
            return s;
        }

        void Own(int fish)
        {
            State.balance = 100000;
            while (State.fish.Count < fish) Assert.True(sim.Buy());
            foreach (var f in State.fish) f.fullness = 1;
        }

        void Tick(int ticks = 1)
        {
            for (int i = 0; i < ticks; i++) sim.Tick();
        }

        [Test] public void TheDefaultBoardIsTheApprovedSeven()
        {
            Assert.AreEqual(7, list.Count);
            Assert.AreEqual("Raise 3 Goldies", list[Raise].title, "the old goal chip is the first goal");
            Assert.AreEqual(MissionUnlock.Lumi, list[GrowUp].grants);
            Assert.AreEqual(MissionUnlock.Chomper | MissionUnlock.Bloo, list[FirstLink].grants);
            Assert.AreEqual(MissionUnlock.Koro, list[BusyCove].grants);
            Assert.True(list[DriveOff].bonus);
            Assert.AreEqual(MissionUnlock.None, list[DriveOff].grants, "nothing waits on the bonus");
            Assert.False(list[GrowUp].requires != MissionUnlock.None || list[BusyCove].requires != MissionUnlock.None,
                "unlocks come from building alone");
            Assert.True(sim.IsFinalMission(Sanctuary));
        }

        [Test] public void ANewAdventureHasEveryGoalOpen()
        {
            Assert.AreEqual(0, sim.DoneCount);
            Assert.AreEqual(Raise, sim.ClosestMission);
            Assert.AreEqual("1 / 3", sim.MissionProgressText(list[Raise]));
            Assert.AreEqual("0 / 5 grown up", sim.MissionProgressText(list[BusyCove]), "Busy cove is open from the start");
            Assert.AreEqual("Needs Lumi", sim.MissionProgressText(list[FirstLink]));
            Assert.AreEqual("Needs Koro", sim.MissionProgressText(list[HelpingClaw]));
            Assert.AreEqual("After the first link", sim.MissionProgressText(list[DriveOff]));
        }

        // #282: in the game a reward waits for a tap, also across a save, and what it unlocks waits with it.
        [Test] public void ARewardWaitsUntilItIsTaken()
        {
            sim.HoldRewards = true;
            Own(3);
            int before = State.balance;
            Tick();
            Assert.True(sim.IsDone(Raise) && sim.Owed(Raise));
            Assert.AreEqual(before, State.balance);
            State.fish[0].stage = 1;
            Tick();
            Assert.False(sim.LumiUnlocked);
            Assert.True(State.Valid());
            sim = New(GameMode.Adventure, JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State)));
            Assert.AreEqual(Raise, sim.FirstOwed, "still there after closing the game");
            Assert.True(sim.Claim(Raise));
            Assert.False(sim.Claim(Raise), "once only");
            Assert.AreEqual(before + list[Raise].reward, State.balance);
            Assert.True(sim.Claim(GrowUp));
            Assert.True(sim.LumiUnlocked);
            Assert.AreEqual(-1, sim.FirstOwed);
        }

        [Test] public void GoalsCompleteInAnyOrder()
        {
            Own(1);
            State.fish[0].stage = 1;
            Tick();
            Assert.AreEqual(new[] { GrowUp }, done.ToArray(), "Grow up before Raise 3 Goldies");
            Assert.True(sim.LumiUnlocked);
            Assert.False(sim.IsDone(Raise));
            Own(3);
            int balance = State.balance;
            Tick();
            Assert.AreEqual(new[] { GrowUp, Raise }, done.ToArray());
            Assert.AreEqual(balance + list[Raise].reward, State.balance);
            Tick();
            Assert.AreEqual(2, done.Count, "each completes once");
            Assert.AreEqual(2, sim.DoneCount);
        }

        [Test] public void OneGoalCompletesPerTick()
        {
            Own(3);
            State.fish[0].stage = 1;
            Tick();
            Assert.AreEqual(new[] { Raise }, done.ToArray(), "its own celebration first");
            Tick();
            Assert.AreEqual(new[] { Raise, GrowUp }, done.ToArray());
        }

        [Test] public void APausedTankCompletesNothing()
        {
            Own(3);
            sim.Paused = true;
            Tick();
            Assert.IsEmpty(done);
        }

        [Test] public void FirstLinkNeedsLumiThenBringsChomperAndBloo()
        {
            Own(2);
            State.fish[0].stage = 1;
            State.linkSeen = true;
            Tick(2);
            Assert.False(sim.IsDone(FirstLink), "Lumi not owned yet");
            Assert.True(sim.BuyLumi());
            Assert.False(sim.BlooUnlocked);
            int balance = State.balance;
            Tick();
            Assert.True(sim.IsDone(FirstLink));
            Assert.AreEqual(balance + list[FirstLink].reward, State.balance);
            Assert.True(sim.BlooUnlocked, "Bloo arrives with the threat");
        }

        // #149: a grown Goldie already in Lumi's glow when Lumi arrives is not the link; feeding it there is.
        [Test] public void FirstLinkNeedsAMealInsideTheGlow()
        {
            Own(1);
            var fish = State.fish[0];
            fish.stage = 1;
            Tick(2);
            Assert.True(sim.IsDone(GrowUp), "Grow up brings Lumi to the shop");
            Assert.True(sim.BuyLumi());
            for (int i = 0; i < 60; i++)
            {
                fish.pos = fish.goal = State.lumiPos;
                sim.Tick();
            }
            Assert.Greater(fish.boost, 0, "inside the glow");
            Assert.False(State.linkSeen);
            Assert.False(sim.IsDone(FirstLink), "swimming in the glow is not enough");
            Assert.AreEqual("Drop food in Lumi's glow", sim.MissionProgressText(list[FirstLink]));
            fish.fullness = .2f;
            Assert.True(sim.Feed(State.lumiPos));
            for (int i = 0; i < 600 && !sim.IsDone(FirstLink); i++) sim.Tick();
            Assert.True(State.linkSeen);
            Assert.True(sim.IsDone(FirstLink), "a meal inside the glow makes the link");
        }
        [Test] public void ChomperVisitsOnlyAfterTheFirstLink()
        {
            sim.EncountersEnabled = true;
            // The Cove's rule, a link seen with Koro owned, would start the visit.
            State.koro = State.linkSeen = true;
            Tick(600);
            Assert.AreEqual(ChomperPhase.Idle, sim.Chomper.Phase);
            State.lumi = true;
            Tick(2);
            Assert.True(sim.IsDone(FirstLink));
            Assert.AreNotEqual(ChomperPhase.Idle, sim.Chomper.Phase, "the first visit follows at once");
        }

        [Test] public void DrivingChomperOffIsABonus()
        {
            Own(2);
            State.fish[0].stage = 1;
            State.lumi = State.linkSeen = true;
            sim.EncountersEnabled = true;
            for (int i = 0; i < 1200 && sim.Chomper.Phase != ChomperPhase.Active; i++) sim.Tick();
            Assert.AreEqual(ChomperPhase.Active, sim.Chomper.Phase);
            sim.Chomper.health = 1;
            sim.Chomper.hitCooldown = 0;
            Assert.True(sim.HitChomper(sim.Chomper.pos));
            Tick(3);
            Assert.True(sim.IsDone(DriveOff));
        }

        [Test] public void BusyCoveBringsKoroAndHelpingClawFollows()
        {
            Own(6);
            for (int i = 0; i < 4; i++) State.fish[i].stage = 1;
            Tick(3);
            Assert.False(sim.KoroUnlocked);
            Assert.AreEqual("4 / 5 grown up", sim.MissionProgressText(list[BusyCove]));
            State.fish[4].stage = 2;
            Tick();
            Assert.True(sim.IsDone(BusyCove), "fully grown counts as grown up");
            Assert.True(sim.KoroUnlocked);
            Assert.AreEqual("Needs Koro", sim.MissionProgressText(list[HelpingClaw]));
            Assert.True(sim.BuyKoro());
            State.koroPickups = 9;
            Tick();
            Assert.AreEqual("9 / 10 caught", sim.MissionProgressText(list[HelpingClaw]));
            int balance = State.balance;
            State.koroPickups = 10;
            Tick();
            Assert.True(sim.IsDone(HelpingClaw));
            Assert.AreEqual(balance + list[HelpingClaw].reward, State.balance);
        }

        [Test] public void SanctuaryCompletesTheBoard()
        {
            Own(rules.Capacity);
            foreach (var f in State.fish) f.stage = 2;
            State.lumi = State.koro = true;
            State.linkSeen = true;
            State.drivenOff = 1;
            State.koroPickups = 10;
            State.reefLevel = AquariumSimulation.ReefStageCount;
            Tick(10);
            Assert.True(sim.MissionsComplete);
            Assert.AreEqual(-1, sim.ClosestMission);
        }

        [Test] public void ThePillPointsAtTheClosestOpenGoal()
        {
            Own(2);
            Assert.AreEqual(Raise, sim.ClosestMission, "2 of 3 Goldies beats every other share");
            Own(3);
            Tick();
            State.fish[0].stage = 1;
            State.fish[1].stage = 1;
            Tick();
            Assert.True(sim.IsDone(GrowUp));
            Assert.AreEqual(BusyCove, sim.ClosestMission, "goals that need Lumi wait behind ones that can progress");
        }

        [Test] public void OwnedHelpersStayInTheShop()
        {
            State.koro = State.bloo = true;
            Assert.True(sim.KoroUnlocked);
            Assert.True(sim.BlooUnlocked);
            Assert.False(sim.LumiUnlocked);
        }

        [Test] public void TheCoveHasNoGoalsAndKeepsItsUnlocks()
        {
            sim = New(GameMode.Cove);
            Assert.IsNull(sim.Missions);
            Own(3);
            State.fish[0].stage = 1;
            Tick();
            Assert.IsEmpty(done);
            Assert.True(sim.LumiUnlocked);
            Assert.True(sim.KoroUnlocked);
            Assert.False(sim.BlooUnlocked);
            State.chomper.count = 1;
            Assert.True(sim.BlooUnlocked);
        }

        // A v0.1.39 tank three goals into the chain, having since lost its third Goldie.
        [Test] public void AChainSaveCatchesUpQuietly()
        {
            var old = sim.State;
            old.goalVersion = 0;
            old.goals = 0;
            old.mission = 3;
            old.balance = 100000;
            var plain = new AquariumSimulation(rules, old, Experiment.Ecosystem, GameMode.Adventure);
            Assert.True(plain.Buy());
            old.fish[0].stage = 1;
            old.lumi = old.linkSeen = true;
            int balance = old.balance;
            sim = New(GameMode.Adventure, old);
            Assert.True(sim.IsDone(Raise), "passed in the chain, even with 2 Goldies now");
            Assert.True(sim.IsDone(GrowUp));
            Assert.True(sim.IsDone(FirstLink));
            Assert.False(sim.IsDone(BusyCove));
            Assert.AreEqual(balance, State.balance, "no rewards for catching up");
            Tick();
            Assert.IsEmpty(done, "and no celebrations");
            Assert.True(sim.BlooUnlocked);
        }

        [Test] public void ProgressIsSavedAndChecked()
        {
            Own(3);
            Tick();
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(State.goals, copy.goals);
            Assert.AreEqual(AquariumSimulation.GoalBoardVersion, copy.goalVersion);
            var reloaded = New(GameMode.Adventure, copy);
            Assert.True(reloaded.IsDone(Raise));
            copy.goals = -1;
            Assert.False(copy.Valid());
            copy.goals = 0;
            copy.drivenOff = -1;
            Assert.False(copy.Valid());
        }
    }
}
