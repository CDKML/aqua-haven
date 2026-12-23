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
        void Ticks(int count)
        {
            for (int i = 0; i < count; i++) sim.Tick();
        }

        // #52: an uneaten pellet vanishes after a short grace on the sand, not at the end of its lifetime.
        [Test] public void UneatenFoodVanishesOnTheSand()
        {
            First.fullness = 1; // full fish ignore food, so nobody eats this pellet
            Assert.True(sim.Feed(new Vector2(6, -2.5f)));
            Ticks(52); // 0.5 units at 0.58 per second: on the sand after about 52 ticks
            Assert.AreEqual(-3, State.food[0].pos.y, .001f);
            Assert.True(State.food[0].active);
            Ticks(Mathf.FloorToInt(rules.FoodOnSand * 60) - 2);
            Assert.True(State.food[0].active, "still there during the grace");
            Ticks(4);
            Assert.False(State.food[0].active, "gone after the grace");
            Assert.Less(State.food[0].age, rules.FoodLife);
        }

        [Test] public void HungryFishCanStillEatDuringTheGrace()
        {
            First.fullness = .2f;
            First.pos = new Vector2(4.6f, -3);
            Assert.True(sim.Feed(new Vector2(6, -2.99f)));
            Ticks(Mathf.CeilToInt(rules.FoodOnSand * 60));
            Assert.False(State.food[0].active);
            Assert.AreEqual(1, First.meals, "eaten, not vanished");
        }

        [Test] public void FreeFoodReturnsAfterAPelletVanishes()
        {
            First.fullness = 1;
            State.balance = 0;
            Assert.True(sim.Recovery);
            Assert.True(sim.Feed(new Vector2(6, -2.9f)), "free food when broke");
            Assert.False(sim.Recovery);
            Seconds(1);
            Assert.False(State.food[0].active);
            Assert.True(sim.Recovery, "the player is never stuck without food");
            Assert.Zero(State.balance);
        }

        [Test] public void PelletsFadeOnTheSandUnlessMotionIsReduced()
        {
            Assert.AreEqual(1, PelletFade.Alpha(0, .5f, false));
            Assert.AreEqual(.5f, PelletFade.Alpha(.25f, .5f, false), .001f);
            Assert.AreEqual(0, PelletFade.Alpha(.6f, .5f, false));
            Assert.AreEqual(1, PelletFade.Alpha(.25f, .5f, true));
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
        // #273: it grows at the meal that earns it, and never by itself.
        [Test] public void GrowthComesWithTheMeal()
        {
            int grew = 0, mealsThen = 0;
            sim.Grew += f => { grew++; mealsThen = f.meals; };
            for (int i = 1; i <= 6; i++)
            {
                // Growth, not appetite (#10): make the fish hungry enough before each pellet.
                First.fullness = .5f;
                sim.Feed(First.pos);
                Seconds(1);
                Assert.AreEqual(i, First.meals);
                Assert.AreEqual(i / 3, First.stage);
                Assert.AreEqual(i / 3, grew);
                if (i % 3 == 0) Assert.AreEqual(i, mealsThen);
                int before = First.stage;
                Seconds(20);
                Assert.AreEqual(before, First.stage, "waiting changes nothing");
            }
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
            Assert.AreEqual("sunlit-cove-forest.json", TankStore.FileName(Experiment.Ecosystem, GameMode.Forest));
            Assert.AreEqual("sunlit-cove-kingdom.json", TankStore.FileName(Experiment.Ecosystem, GameMode.Kingdom));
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
