using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Food limit (#54, #114): one pellet in the water at first, raised slowly by upgrades that open once the tank has
    // more than one mouth to feed.
    public sealed class FoodLimitTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            State.balance = 10000;
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        int Drop(int tries)
        {
            int fed = 0;
            for (int i = 0; i < tries; i++) if (sim.Feed(new Vector2(-4 + i * .5f, 2))) fed++;
            return fed;
        }

        [Test] public void TheLimitStartsAtOnePelletAndRisesSlowly()
        {
            var limits = new int[8];
            var prices = new int[8];
            for (int level = 0; level < 8; level++)
            {
                limits[level] = rules.FoodLimit(level);
                prices[level] = rules.FoodUpgradePrice(level);
            }
            Assert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 8, 8 }, limits);
            Assert.AreEqual(new[] { 25, 50, 200, 600, 1500, 3500, 0, 0 }, prices);
            Assert.AreEqual(7, rules.UpgradeLevels(Upgrade.Food));
        }

        [Test] public void DropsOverTheLimitAreRefusedWithoutCharge()
        {
            Assert.AreEqual(1, Drop(6));
            Assert.True(sim.FoodFull);
            int balance = State.balance;
            Assert.False(sim.Feed(new Vector2(3, 2)));
            Assert.AreEqual(balance, State.balance, "no charge on refusal");
        }

        [Test] public void EatingAPelletFreesASpot()
        {
            Drop(1);
            for (int i = 0; i < State.food.Length; i++)
                if (State.food[i].active) { State.food[i].active = false; break; }
            Assert.False(sim.FoodFull);
            Assert.True(sim.Feed(new Vector2(3, 2)));
        }

        [Test] public void APelletOnTheSandFreesItsSpotAfterTheGracePeriod()
        {
            Assert.True(sim.Feed(new Vector2(6, -2.9f)));
            Assert.True(sim.FoodFull);
            int ticks = 0;
            while (sim.FoodFull && ticks++ < 600) sim.Tick();
            Assert.Less(ticks, 600, "an uneaten pellet doesn't block feeding for long");
        }

        [Test] public void FreeFoodStillWorksAtTheLimit()
        {
            for (int level = 0; level < rules.FoodLevels; level++)
            {
                State.foodLevel = level;
                State.balance = 0;
                for (int i = 0; i < State.food.Length; i++) State.food[i].active = false;
                Assert.True(sim.Recovery, "no coins and no way to earn: food is free");
                Assert.True(sim.Feed(new Vector2(0, 2)), $"level {level}");
                Assert.AreEqual(0, State.balance);
            }
        }

        [Test] public void TheUpgradeOpensWithASecondGoldie()
        {
            Assert.False(sim.FoodUpgradeOpen, "one baby Goldie needs one pellet");
            Assert.False(sim.BuyFoodUpgrade());
            Assert.True(sim.Buy());
            Assert.True(sim.FoodUpgradeOpen);
        }

        [Test] public void TheUpgradeOpensOnceAGoldieGrows()
        {
            State.fish[0].stage = 1;
            Assert.True(sim.FoodUpgradeOpen);
        }

        [Test] public void EachUpgradeChargesItsPriceAndRaisesTheLimit()
        {
            State.fish[0].stage = 1;
            int balance = State.balance;
            Assert.True(sim.BuyFoodUpgrade());
            Assert.AreEqual(balance - 25, State.balance);
            Assert.AreEqual(2, sim.FoodLimit);
            while (sim.BuyFoodUpgrade()) { }
            Assert.AreEqual(8, sim.FoodLimit);
            Assert.AreEqual(6, State.foodLevel);
            Assert.AreEqual(balance - 5875, State.balance);
            Assert.AreEqual(0, sim.FoodUpgradePrice);
            Assert.False(sim.UpgradeOnSale(Upgrade.Food), "no level past the top");
            Assert.AreEqual(8, Drop(12));
        }

        [Test] public void TooFewCoinsBuyNothing()
        {
            State.fish[0].stage = 1;
            State.balance = 24;
            Assert.False(sim.CanAffordUpgrade(Upgrade.Food));
            Assert.False(sim.BuyFoodUpgrade());
            Assert.AreEqual(0, State.foodLevel);
            Assert.AreEqual(24, State.balance);
        }

        [Test] public void NothingIsBoughtWhilePaused()
        {
            State.fish[0].stage = 1;
            sim.Paused = true;
            Assert.False(sim.BuyFoodUpgrade());
            Assert.AreEqual(0, State.foodLevel);
        }

        [Test] public void TheMessageNamesTheLimitAndTheWayOut()
        {
            Assert.AreEqual("One pellet at a time. Get more in Upgrades", CoveGame.FoodFullMessage(1, true));
            Assert.AreEqual("3 pellets at a time. Wait for it to be eaten", CoveGame.FoodFullMessage(3, false));
        }

        [Test] public void TheLevelIsSavedAndChecked()
        {
            State.fish[0].stage = 1;
            sim.BuyFoodUpgrade();
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(1, copy.foodLevel);
            copy.foodLevel = -1;
            Assert.False(copy.Valid());
        }
    }
}
