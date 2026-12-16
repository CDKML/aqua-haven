using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Food limit (#54): only so many pellets in the water at once, raised by upgrades that open once a Goldie grows.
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

        [Test] public void TheLimitStartsAtThreeAndRisesWithEachLevel()
        {
            Assert.AreEqual(new[] { 3, 4, 6, 8 }, new[] { rules.FoodLimit(0), rules.FoodLimit(1), rules.FoodLimit(2), rules.FoodLimit(3) });
            Assert.AreEqual(new[] { 50, 150, 400, 0 },
                new[] { rules.FoodUpgradePrice(0), rules.FoodUpgradePrice(1), rules.FoodUpgradePrice(2), rules.FoodUpgradePrice(3) });
        }

        [Test] public void DropsOverTheLimitAreRefusedWithoutCharge()
        {
            Assert.AreEqual(3, Drop(6));
            Assert.True(sim.FoodFull);
            int balance = State.balance;
            Assert.False(sim.Feed(new Vector2(3, 2)));
            Assert.AreEqual(balance, State.balance, "no charge on refusal");
        }

        [Test] public void EatingAPelletFreesASpot()
        {
            Drop(3);
            for (int i = 0; i < State.food.Length; i++)
                if (State.food[i].active) { State.food[i].active = false; break; }
            Assert.False(sim.FoodFull);
            Assert.True(sim.Feed(new Vector2(3, 2)));
        }

        [Test] public void FreeFoodStillWorksAtTheLimit()
        {
            for (int level = 0; level < 4; level++)
            {
                State.foodLevel = level;
                State.balance = 0;
                for (int i = 0; i < State.food.Length; i++) State.food[i].active = false;
                Assert.True(sim.Recovery, "no coins and no way to earn: food is free");
                Assert.True(sim.Feed(new Vector2(0, 2)), $"level {level}");
                Assert.AreEqual(0, State.balance);
            }
        }

        [Test] public void TheUpgradeOpensOnceAGoldieGrows()
        {
            Assert.False(sim.FoodUpgradeOpen);
            Assert.False(sim.BuyFoodUpgrade());
            State.fish[0].stage = 1;
            Assert.True(sim.FoodUpgradeOpen);
        }

        [Test] public void EachUpgradeChargesItsPriceAndRaisesTheLimit()
        {
            State.fish[0].stage = 1;
            int balance = State.balance;
            Assert.True(sim.BuyFoodUpgrade());
            Assert.AreEqual(balance - 50, State.balance);
            Assert.AreEqual(4, sim.FoodLimit);
            Assert.True(sim.BuyFoodUpgrade());
            Assert.True(sim.BuyFoodUpgrade());
            Assert.AreEqual(8, sim.FoodLimit);
            Assert.AreEqual(balance - 600, State.balance);
            Assert.False(sim.BuyFoodUpgrade(), "no level past the top");
            Assert.AreEqual(8, Drop(12));
        }

        [Test] public void TooFewCoinsBuyNothing()
        {
            State.fish[0].stage = 1;
            State.balance = 49;
            Assert.False(sim.BuyFoodUpgrade());
            Assert.AreEqual(0, State.foodLevel);
            Assert.AreEqual(49, State.balance);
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
