using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // The powers of the keepsakes (#271).
    public sealed class KeepsakeTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;

        [SetUp] public void SetUp()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            State.fish[0].fullness = 1;
        }

        [TearDown] public void TearDown() => Object.DestroyImmediate(rules);

        void Coin(int slot, Vector2 at) => State.coins[slot] = new Drop { active = true, pos = at, pickupId = ++State.lastPickup };

        KeepsakeUse Use(Keepsake keepsake)
        {
            sim.Keepsake = keepsake;
            var use = sim.UseKeepsake();
            Assert.True(State.Valid());
            return use;
        }

        [Test] public void TheyFollowTheOrderOfTheShell() =>
            Assert.AreEqual(DailyShell.Names.Length, (int)Keepsake.Crown + 1);

        [Test] public void ThereIsNoneAtFirst()
        {
            Assert.False(sim.KeepsakeReady);
            Assert.AreEqual(KeepsakeUse.Nothing, sim.UseKeepsake());
        }

        [Test] public void OneRestsAfterUseAndSwappingGainsNothing()
        {
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Bottle));
            Assert.AreEqual(KeepsakeUse.Resting, Use(Keepsake.Bottle));
            Assert.AreEqual(KeepsakeUse.Resting, Use(Keepsake.Chest));
            sim.Keepsake = Keepsake.Bottle;
            int ticks = Mathf.CeilToInt(AquariumSimulation.Recharge(Keepsake.Bottle) * 60);
            sim.Paused = true;
            for (int i = 0; i < ticks; i++) sim.Tick();
            Assert.False(sim.KeepsakeReady, "only while playing");
            sim.Paused = false;
            for (int i = 0; i < ticks + 5; i++) sim.Tick();
            Assert.True(sim.KeepsakeReady);
        }

        [Test] public void WithNothingToDoItKeepsItsCharge()
        {
            foreach (var keepsake in new[] { Keepsake.Lantern, Keepsake.Float, Keepsake.Starfish, Keepsake.Wheel, Keepsake.Crown })
            {
                Assert.AreEqual(KeepsakeUse.Nothing, Use(keepsake), keepsake.ToString());
                Assert.True(sim.KeepsakeReady);
            }
        }

        [Test] public void TheLanternDoublesTheCoins()
        {
            State.fish[0].stage = 1;
            sim.Tick();
            float plain = State.fish[0].production;
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Lantern));
            sim.Tick();
            Assert.AreEqual(2 * plain, State.fish[0].production - plain, .0001f);
            State.lantern = 0;
            float before = State.fish[0].production;
            sim.Tick();
            Assert.AreEqual(plain, State.fish[0].production - before, .0001f);
        }

        [Test] public void TheFloatCollectsEveryCoin()
        {
            Coin(0, new Vector2(-7, 2));
            Coin(5, new Vector2(7, -3));
            int before = State.balance;
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Float));
            Assert.AreEqual(before + 2 * rules.Value, State.balance);
            Assert.AreEqual(2, State.collected);
        }

        [Test] public void TheStarfishFeedsTheHungriestAndTheCrownAll()
        {
            State.balance = 10000;
            Assert.True(sim.Buy() && sim.Buy());
            State.fish[1].fullness = .2f;
            State.fish[2].fullness = .1f;
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Starfish));
            Assert.AreEqual(0, State.fish[1].meals);
            Assert.AreEqual(1, State.fish[2].meals);
            State.fish[2].fullness = .1f;
            State.keepsakeIn = 0;
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Crown));
            Assert.AreEqual(1, State.fish[1].meals);
            Assert.AreEqual(2, State.fish[2].meals);
            Assert.AreEqual(0, State.fish[0].meals, "full");
        }

        [Test] public void TheBottleAndTheChestPay()
        {
            int before = State.balance;
            Use(Keepsake.Bottle);
            Assert.AreEqual(before + AquariumSimulation.BottleCoins, State.balance);
            State.keepsakeIn = 0;
            Use(Keepsake.Chest);
            Assert.True(sim.TreasureShowing);
            State.keepsakeIn = 0;
            Assert.AreEqual(KeepsakeUse.Nothing, Use(Keepsake.Chest), "one at a time");
        }

        [Test] public void TheWheelHurtsAndThrowsChomperBack()
        {
            var c = State.chomper;
            c.phase = (int)ChomperPhase.Active;
            c.health = sim.ChomperHealth;
            c.pos = new Vector2(2, 0);
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Wheel));
            Assert.Less(c.health, sim.ChomperHealth);
            Assert.AreEqual(ChomperPhase.Active, c.Phase);
            Assert.Greater(c.knockTo.x, 5);
            State.keepsakeIn = 0;
            c.health = 1;
            Use(Keepsake.Wheel);
            Assert.AreEqual(ChomperPhase.Retreating, c.Phase);
            Assert.AreEqual(1, State.drivenOff);
        }

        [Test] public void TheWheelFreesLumiAndACaughtGoldie()
        {
            State.eel.phase = (int)EelPhase.Coiled;
            State.eel.side = 1;
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Wheel));
            Assert.AreEqual(EelPhase.Leaving, State.eel.Phase);
            State.keepsakeIn = 0;
            State.crab.phase = (int)CrabPhase.Gripping;
            State.crab.held = State.crab.heldBy = 1;
            Goldie freed = null;
            sim.CrabFreed += f => freed = f;
            Assert.AreEqual(KeepsakeUse.Used, Use(Keepsake.Wheel));
            Assert.AreEqual(CrabPhase.Leaving, State.crab.Phase);
            Assert.AreEqual(State.fish[0], freed);
        }
    }
}
