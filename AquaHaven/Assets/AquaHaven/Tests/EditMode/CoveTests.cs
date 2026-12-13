using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    public sealed class CoveTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        Goldie First => State.fish[0];
        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules);
        }
        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);
        void Seconds(int count)
        {
            for (int i = 0; i < count * 60; i++) sim.Tick();
        }
        [Test] public void OneCoinOneCreditAndNoOverdraft()
        {
            Assert.True(sim.Feed(First.pos));
            sim.Tick();
            var point = State.coins[0].pos;
            Assert.True(sim.Sweep(point - Vector2.right, point + Vector2.right, .1f));
            Assert.False(sim.Sweep(point, point, 1));
            Assert.AreEqual(110, State.balance);
            Assert.True(sim.Buy());
            Assert.False(sim.Buy());
            Assert.AreEqual(35, State.balance);
        }
        [Test] public void MealsAndTimeGateBothTransitions()
        {
            // Growth gates, not appetite (#10): make the fish hungry enough before each pellet.
            for (int i = 0; i < 6; i++)
            {
                First.fullness = .5f;
                sim.Feed(First.pos);
                Seconds(1);
            }
            Assert.AreEqual(6, First.meals);
            First.fullness = 1;
            Assert.Zero(First.stage);
            Seconds(40);
            Assert.AreEqual(1, First.stage);
            Seconds(9);
            Assert.True(State.coins[0].active);
            Seconds(36);
            Assert.AreEqual(2, First.stage);
            Assert.True(First.Hungry);
        }
        [Test] public void OnlyOneFishEats()
        {
            sim.Buy();
            State.fish[1].pos = First.pos;
            sim.Feed(First.pos);
            Seconds(1);
            Assert.AreEqual(1, First.meals);
            Assert.Zero(State.fish[1].meals);
        }
        [Test] public void FreeRecoveryAfterExpiry()
        {
            State.balance = 0;
            First.chew = 30;
            Assert.True(sim.Feed(Vector2.zero));
            Assert.False(sim.Feed(Vector2.zero));
            Seconds(13);
            Assert.True(sim.Recovery);
            Assert.Zero(State.balance);
        }
        [Test] public void FloorCoinsDespawnAndPoolResets()
        {
            sim.Feed(First.pos);
            Seconds(18);
            Assert.False(State.coins[0].active);
            First.stage = 1;
            First.production = rules.Period;
            sim.Tick();
            Assert.True(State.coins[0].active);
            Assert.Zero(State.coins[0].floor);
        }
        [Test] public void ReplayAndBounds()
        {
            var other = new AquariumSimulation(rules);
            for (int i = 0; i < 6000; i++)
            {
                sim.Tick();
                other.Tick();
                Assert.AreEqual(other.State.fish[0].pos, First.pos);
                Assert.True(State.Valid());
            }
        }
        [Test] public void PausedStateIsFrozen()
        {
            sim.Paused = true;
            Assert.False(sim.Buy());
            Assert.False(sim.Feed(Vector2.zero));
            Seconds(1);
            Assert.Zero(First.age);
        }
        [Test] public void RoundTripAndCorruptionRecovery()
        {
            string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), System.Guid.NewGuid().ToString())).FullName;
            try
            {
                var store = new TankStore(dir);
                sim.Feed(new Vector2(6, 2));
                sim.Tick();
                Assert.True(store.Save(State));
                Assert.AreEqual(JsonUtility.ToJson(State), JsonUtility.ToJson(store.Load()));
                sim.Buy();
                Assert.True(store.Save(State));
                string path = Path.Combine(dir, "sunlit-cove.json");
                File.WriteAllText(path, "{broken");
                Assert.AreEqual(95, store.Load().balance);
                File.WriteAllText(path + ".bak", "{\"version\":99}");
                Assert.IsNull(store.Load());
                First.fullness = float.NaN;
                Assert.False(store.Save(State));
            }
            finally { Directory.Delete(dir, true); }
        }

        [Test] public void EachModeKeepsItsOwnSave()
        {
            // The Cove keeps the pre-mode file names, so existing tanks load as the Cove (#29).
            Assert.AreEqual("sunlit-cove.json", TankStore.FileName(Experiment.Ecosystem, GameMode.Cove));
            Assert.AreEqual("sunlit-cove-adventure.json", TankStore.FileName(Experiment.Ecosystem, GameMode.Adventure));
            Assert.AreEqual("classic.json", TankStore.FileName(Experiment.Classic, GameMode.Cove));
            string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), System.Guid.NewGuid().ToString())).FullName;
            try
            {
                var cove = new TankStore(dir);
                var adventure = new TankStore(dir, Experiment.Ecosystem, GameMode.Adventure);
                Assert.False(cove.Exists);
                sim.Buy();
                Assert.True(cove.Save(State));
                Assert.True(cove.Exists);
                Assert.False(adventure.Exists);
                Assert.IsNull(adventure.Load());
                Assert.True(adventure.Save(new AquariumSimulation(rules).State));
                Assert.AreEqual(2, cove.Load().fish.Count);
                Assert.AreEqual(1, adventure.Load().fish.Count);
            }
            finally { Directory.Delete(dir, true); }
        }
    }
}
