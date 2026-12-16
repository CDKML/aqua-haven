using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Adventure missions (#84): order, progress, one completion per tick, rewards, catch-up for old saves, saves.
    public sealed class MissionTests
    {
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

        [Test] public void TheDefaultListIsTheApprovedEight()
        {
            Assert.AreEqual(8, list.Count);
            Assert.AreEqual("Raise 3 Goldies", list[0].title, "the old goal chip is the first mission");
            var grants = new MissionUnlock[list.Count];
            for (int i = 0; i < list.Count; i++) grants[i] = list[i].grants;
            CollectionAssert.AreEqual(new[] { MissionUnlock.None, MissionUnlock.Lumi, MissionUnlock.Chomper, MissionUnlock.Bloo,
                MissionUnlock.None, MissionUnlock.Koro, MissionUnlock.None, MissionUnlock.None }, grants);
            Assert.AreEqual(MissionGoal.FullTank, list[7].kind);
            Assert.True(sim.IsFinalMission(7));
        }

        [Test] public void ANewAdventureStartsOnTheFirstMission()
        {
            Assert.AreEqual(0, State.mission);
            Assert.AreSame(list[0], sim.CurrentMission);
            Assert.AreEqual("1 / 3", sim.MissionProgressText(sim.CurrentMission));
        }

        [Test] public void RaisingThreeGoldiesCompletesItWithItsReward()
        {
            Own(3);
            int balance = State.balance;
            sim.Tick();
            Assert.AreEqual(new[] { 0 }, done.ToArray());
            Assert.AreEqual(1, State.mission);
            Assert.AreEqual(balance + list[0].reward, State.balance);
            sim.Tick();
            Assert.AreEqual(1, done.Count, "completes once");
        }

        [Test] public void OneMissionCompletesPerTick()
        {
            Own(3);
            State.fish[0].stage = 1;
            sim.Tick();
            Assert.AreEqual(new[] { 0 }, done.ToArray(), "its own window first");
            sim.Tick();
            Assert.AreEqual(new[] { 0, 1 }, done.ToArray());
        }

        [Test] public void APausedTankCompletesNothing()
        {
            Own(3);
            sim.Paused = true;
            sim.Tick();
            Assert.IsEmpty(done);
        }

        [Test] public void FirstLinkNeedsLumiAndAGlowingGoldie()
        {
            State.mission = 2;
            State.lumi = true;
            Assert.AreEqual((1, 2), sim.MissionProgress(sim.CurrentMission));
            sim.Tick();
            Assert.IsEmpty(done, "Lumi owned but no Goldie in the glow yet");
            State.linkSeen = true;
            sim.Tick();
            Assert.AreEqual(new[] { 2 }, done.ToArray(), "Koro is not needed (#107)");
        }

        [Test] public void DrivingChomperOffCounts()
        {
            State.mission = 3;
            sim.EncountersEnabled = true;
            State.linkSeen = State.lumi = State.koro = true;
            for (int i = 0; i < 1200 && sim.Chomper.Phase != ChomperPhase.Active; i++) sim.Tick();
            Assert.AreEqual(ChomperPhase.Active, sim.Chomper.Phase);
            sim.Chomper.health = 1;
            sim.Chomper.hitCooldown = 0;
            Assert.True(sim.HitChomper(sim.Chomper.pos));
            Assert.AreEqual(1, State.drivenOff);
            sim.Tick();
            Assert.Contains(3, done);
        }

        [Test] public void GuardianNeedsBlooToShove()
        {
            State.mission = 4;
            State.bloo = true;
            sim.Tick();
            Assert.IsEmpty(done);
            State.blooRepels = 1;
            int balance = State.balance;
            sim.Tick();
            Assert.AreEqual(new[] { 4 }, done.ToArray());
            Assert.AreEqual(balance + list[4].reward, State.balance);
        }

        [Test] public void BusyCoveHelpingClawAndSanctuaryFollowTheTank()
        {
            State.mission = 5;
            Own(6);
            for (int i = 0; i < 4; i++) State.fish[i].stage = 1;
            sim.Tick();
            Assert.IsEmpty(done);
            Assert.AreEqual("4 / 5 grown up", sim.MissionProgressText(sim.CurrentMission));
            State.fish[4].stage = 2;
            sim.Tick();
            Assert.AreEqual(new[] { 5 }, done.ToArray(), "fully grown counts as grown up");
            Assert.AreEqual("Buy Koro", sim.MissionProgressText(sim.CurrentMission));
            Assert.True(sim.BuyKoro());
            State.koroPickups = 9;
            sim.Tick();
            Assert.AreEqual("9 / 10 caught", sim.MissionProgressText(sim.CurrentMission));
            State.koroPickups = 10;
            int balance = State.balance;
            sim.Tick();
            Assert.AreEqual(new[] { 5, 6 }, done.ToArray());
            Assert.AreEqual(balance + list[6].reward, State.balance);
            Own(rules.Capacity);
            foreach (var f in State.fish) f.stage = 2;
            sim.Tick();
            Assert.AreEqual(new[] { 5, 6, 7 }, done.ToArray());
            Assert.True(sim.MissionsComplete);
            Assert.IsNull(sim.CurrentMission);
        }

        // #107: in Adventure each helper joins the shop with the mission that grants it.
        [Test] public void LumiJoinsTheShopWithGrowUpOnly()
        {
            Own(2);
            State.fish[0].stage = 1;
            Assert.True(sim.HelpersUnlocked, "the old rule would open the shop now");
            Assert.False(sim.LumiUnlocked);
            Assert.False(sim.KoroUnlocked);
            Assert.False(sim.BuyLumi());
            State.mission = 2;
            Assert.True(sim.LumiUnlocked);
            Assert.False(sim.KoroUnlocked, "Koro waits for Busy cove");
            Assert.True(sim.BuyLumi());
            Assert.False(sim.BuyKoro());
        }

        [Test] public void ChomperFirstVisitsAfterFirstLinkWithoutKoro()
        {
            sim.EncountersEnabled = true;
            // The old rule, a link seen with Koro owned, would start the visit; without Lumi First link stays open.
            State.koro = State.linkSeen = true;
            State.mission = 2;
            for (int i = 0; i < 600; i++) sim.Tick();
            Assert.AreEqual(2, State.mission);
            Assert.AreEqual(ChomperPhase.Idle, sim.Chomper.Phase, "First link not done yet");
            State.koro = false;
            State.mission = 3;
            sim.Tick();
            Assert.AreNotEqual(ChomperPhase.Idle, sim.Chomper.Phase, "the first visit starts without Koro");
        }

        [Test] public void BlooJoinsTheShopAfterHoldTheLine()
        {
            State.mission = 3;
            State.chomper.count = 1;
            Assert.False(sim.BlooUnlocked, "Chomper's visit alone no longer offers Bloo");
            State.mission = 4;
            Assert.True(sim.BlooUnlocked);
        }

        [Test] public void KoroJoinsTheShopAfterBusyCove()
        {
            State.mission = 5;
            Assert.False(sim.KoroUnlocked);
            State.mission = 6;
            Assert.True(sim.KoroUnlocked);
        }

        [Test] public void OwnedHelpersStayInTheShop()
        {
            State.koro = State.bloo = true;
            Assert.True(sim.KoroUnlocked);
            Assert.True(sim.BlooUnlocked);
            Assert.False(sim.LumiUnlocked);
        }

        [Test] public void TheCoveKeepsTheOriginalUnlocks()
        {
            sim = New(GameMode.Cove);
            Own(2);
            State.fish[0].stage = 1;
            Assert.True(sim.LumiUnlocked);
            Assert.True(sim.KoroUnlocked);
            Assert.False(sim.BlooUnlocked);
            State.chomper.count = 1;
            Assert.True(sim.BlooUnlocked);
        }

        [Test] public void TheCoveHasNoMissions()
        {
            sim = New(GameMode.Cove);
            Assert.IsNull(sim.Missions);
            Own(3);
            sim.Tick();
            Assert.IsEmpty(done);
            Assert.Zero(State.mission);
        }

        [Test] public void AnOlderSaveCatchesUpQuietly()
        {
            var old = sim.State;
            sim.Missions = null;
            old.missionsStarted = false;
            old.balance = 100000;
            var plain = new AquariumSimulation(rules, old, Experiment.Ecosystem, GameMode.Adventure);
            while (old.fish.Count < 4) Assert.True(plain.Buy());
            old.fish[0].stage = 2;
            int balance = old.balance;
            sim = New(GameMode.Adventure, old);
            Assert.AreEqual(2, State.mission, "Raise 3 and Grow up were already met");
            Assert.AreEqual(balance, State.balance, "no rewards for catching up");
            Assert.IsEmpty(done, "and no windows");
        }

        [Test] public void ProgressIsSavedAndChecked()
        {
            Own(3);
            sim.Tick();
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(1, copy.mission);
            Assert.True(copy.missionsStarted);
            var reloaded = New(GameMode.Adventure, copy);
            Assert.AreEqual(1, reloaded.State.mission, "a started tank never catches up again");
            copy.mission = -1;
            Assert.False(copy.Valid());
            copy.mission = 0;
            copy.drivenOff = -1;
            Assert.False(copy.Valid());
        }
    }
}
