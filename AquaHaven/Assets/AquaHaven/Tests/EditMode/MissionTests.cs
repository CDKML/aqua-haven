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

        [Test] public void TheDefaultListIsTheApprovedSeven()
        {
            Assert.AreEqual(7, list.Count);
            Assert.AreEqual("Raise 3 Goldies", list[0].title, "the old goal chip is the first mission");
            Assert.AreEqual(MissionGoal.FullTank, list[6].kind);
            Assert.True(sim.IsFinalMission(6));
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

        [Test] public void FirstLinkNeedsLumiKoroAndASynergy()
        {
            State.mission = 2;
            State.lumi = true;
            Assert.AreEqual((1, 3), sim.MissionProgress(sim.CurrentMission));
            State.koro = true;
            sim.Tick();
            Assert.IsEmpty(done, "both owned but no synergy yet");
            State.linkSeen = true;
            sim.Tick();
            Assert.AreEqual(new[] { 2 }, done.ToArray());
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

        [Test] public void ThrivingAndSanctuaryFollowTheTank()
        {
            State.mission = 5;
            Own(8);
            for (int i = 0; i < 2; i++) State.fish[i].stage = 2;
            sim.Tick();
            Assert.IsEmpty(done);
            Assert.AreEqual("8/8 · 2/3 grown", sim.MissionProgressText(sim.CurrentMission));
            State.fish[2].stage = 2;
            sim.Tick();
            Assert.AreEqual(new[] { 5 }, done.ToArray());
            Own(rules.Capacity);
            foreach (var f in State.fish) f.stage = 2;
            sim.Tick();
            Assert.AreEqual(new[] { 5, 6 }, done.ToArray());
            Assert.True(sim.MissionsComplete);
            Assert.IsNull(sim.CurrentMission);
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
