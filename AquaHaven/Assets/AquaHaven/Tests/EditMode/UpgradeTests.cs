using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Helper upgrades in the shop (#25, #114): Koro's speed, pickup time and landing sense, Lumi's ring and boost.
    public sealed class UpgradeTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            // Lumi holds still at the centre of its drift, so ring distances are exact.
            var config = new SerializedObject(rules);
            config.FindProperty("lumiRoam").vector2Value = Vector2.zero;
            config.ApplyModifiedPropertiesWithoutUndo();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            State.balance = 10000;
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        float[] Values(Upgrade upgrade)
        {
            var values = new float[rules.UpgradeLevels(upgrade)];
            for (int i = 0; i < values.Length; i++) values[i] = rules.UpgradeValue(upgrade, i);
            return values;
        }

        int[] Prices(Upgrade upgrade)
        {
            var prices = new int[rules.UpgradeLevels(upgrade)];
            for (int i = 0; i < prices.Length; i++) prices[i] = rules.UpgradePrice(upgrade, i);
            return prices;
        }

        [Test] public void TracksFollowTheProgressionTable()
        {
            Assert.AreEqual(new[] { 4, 5, 6.25f, 7.5f }, Values(Upgrade.KoroSpeed));
            Assert.AreEqual(new[] { 150, 300, 600, 0 }, Prices(Upgrade.KoroSpeed));
            Assert.AreEqual(new[] { 1, .75f, .5f, .3f }, Values(Upgrade.KoroPickup));
            Assert.AreEqual(new[] { 150, 300, 600, 0 }, Prices(Upgrade.KoroPickup));
            Assert.AreEqual(new[] { 0f, 1 }, Values(Upgrade.KoroSense));
            Assert.AreEqual(new[] { 400, 0 }, Prices(Upgrade.KoroSense));
            Assert.AreEqual(new[] { 2.5f, 3.4f, 4.3f, 5.2f }, Values(Upgrade.LumiRadius));
            Assert.AreEqual(new[] { 120, 240, 480, 0 }, Prices(Upgrade.LumiRadius));
            Assert.AreEqual(new[] { .2f, .25f, .3f, .35f }, Values(Upgrade.LumiBoost));
            Assert.AreEqual(new[] { 120, 240, 480, 0 }, Prices(Upgrade.LumiBoost));
        }

        [Test] public void HelperUpgradesOpenOnlyOnceTheHelperIsOwned()
        {
            State.fish[0].stage = 1;
            foreach (var upgrade in new[] { Upgrade.KoroSpeed, Upgrade.KoroPickup, Upgrade.KoroSense, Upgrade.LumiRadius, Upgrade.LumiBoost })
            {
                Assert.False(sim.UpgradeOpen(upgrade), upgrade.ToString());
                Assert.False(sim.BuyUpgrade(upgrade), upgrade.ToString());
            }
            Assert.True(sim.BuyKoro());
            Assert.True(sim.UpgradeOpen(Upgrade.KoroSpeed));
            Assert.False(sim.UpgradeOpen(Upgrade.LumiRadius));
            Assert.True(sim.BuyLumi());
            Assert.True(sim.UpgradeOpen(Upgrade.LumiBoost));
        }

        [Test] public void ClassicTanksSellNoHelperUpgrades()
        {
            var classic = new AquariumSimulation(rules, null, Experiment.Classic);
            classic.State.koro = classic.State.lumi = true;
            classic.State.balance = 10000;
            Assert.False(classic.UpgradeOpen(Upgrade.KoroSpeed));
            Assert.False(classic.BuyUpgrade(Upgrade.LumiBoost));
        }

        [Test] public void LevelsAreBoughtOneAtATimeUpToTheTop()
        {
            State.koro = true;
            Assert.True(sim.BuyUpgrade(Upgrade.KoroSpeed));
            Assert.AreEqual(10000 - 150, State.balance);
            Assert.AreEqual(1, sim.Level(Upgrade.KoroSpeed));
            Assert.True(sim.BuyUpgrade(Upgrade.KoroSpeed));
            Assert.True(sim.BuyUpgrade(Upgrade.KoroSpeed));
            Assert.False(sim.BuyUpgrade(Upgrade.KoroSpeed), "no level past the top");
            Assert.AreEqual(3, State.koroSpeedLevel);
            Assert.AreEqual(10000 - 1050, State.balance);
            Assert.AreEqual(0, State.koroPickupLevel, "each upgrade keeps its own level");
        }

        // Koro's distance covered in half a second toward a coin on the far sand.
        float KoroRun()
        {
            State.koroX = 0;
            State.coins[0] = new Drop { active = true, pos = new Vector2(7, -3), floor = .1f, pickupId = ++State.lastPickup };
            for (int i = 0; i < 30; i++) sim.Tick();
            return State.koroX;
        }

        [Test] public void SwimSpeedMakesKoroFaster()
        {
            State.koro = true;
            Assert.AreEqual(2, KoroRun(), .05f);
            sim.BuyUpgrade(Upgrade.KoroSpeed);
            Assert.AreEqual(2.5f, KoroRun(), .05f);
        }

        [Test] public void PickupTimeShortensTheWaitBetweenCoins()
        {
            State.koro = true;
            State.koroX = 2;
            State.coins[0] = new Drop { active = true, pos = new Vector2(2, -3), floor = .1f, pickupId = ++State.lastPickup };
            sim.Tick();
            Assert.AreEqual(1, State.koroPickups);
            Assert.AreEqual(60, State.cooldownTicks);
            sim.BuyUpgrade(Upgrade.KoroPickup);
            State.cooldownTicks = 0;
            State.coins[1] = new Drop { active = true, pos = new Vector2(2, -3), floor = .1f, pickupId = ++State.lastPickup };
            sim.Tick();
            Assert.AreEqual(2, State.koroPickups);
            Assert.AreEqual(45, State.cooldownTicks);
        }

        [Test] public void LandingSenseWaitsUnderAFallingCoin()
        {
            State.koro = true;
            var falling = new Drop { active = true, pos = new Vector2(3, 2.5f), pickupId = ++State.lastPickup };
            State.coins[0] = falling;
            for (int i = 0; i < 60; i++) sim.Tick();
            Assert.AreEqual(0, State.koroX, "without the sense Koro waits for the coin to land");

            sim.BuyUpgrade(Upgrade.KoroSense);
            for (int i = 0; i < 60; i++) sim.Tick();
            Assert.AreEqual(3, State.koroX, .01f, "it is already under the coin");
            Assert.True(State.coins[0].active, "and doesn't take it in the air");
            int ticks = 0;
            while (State.coins[0].active && ticks++ < 600) sim.Tick();
            Assert.AreEqual(1, State.koroPickups);
            Assert.Less(ticks, 600);
        }

        [Test] public void LandingSenseTakesCoinsOnTheSandFirst()
        {
            State.koro = true;
            sim.BuyUpgrade(Upgrade.KoroSense);
            State.coins[0] = new Drop { active = true, pos = new Vector2(1, 2.5f), pickupId = ++State.lastPickup };
            State.coins[1] = new Drop { active = true, pos = new Vector2(-4, -3), floor = .1f, pickupId = ++State.lastPickup };
            sim.Tick();
            Assert.Less(State.koroX, 0, "a coin waiting on the sand beats a closer falling one");
            int ticks = 0;
            while (State.coins[1].active && ticks++ < 120) sim.Tick();
            Assert.AreEqual(1, State.koroPickups, "it collects the landed coin");
            Assert.True(State.coins[0].active, "before the falling one");
        }

        // A grown Goldie this far to the right of Lumi, after one tick.
        float BoostAt(float distance)
        {
            var f = State.fish[0];
            f.stage = 1;
            f.pos = f.goal = TankState.LumiPosition + new Vector2(distance, 0);
            sim.Tick();
            return f.boost;
        }

        [Test] public void GlowSizeWidensLumisRing()
        {
            State.lumi = true;
            Assert.AreEqual(2.5f, sim.LumiRadius);
            Assert.AreEqual(0, BoostAt(3), "just outside the starting ring (#152)");
            Assert.True(sim.BuyUpgrade(Upgrade.LumiRadius));
            Assert.AreEqual(.2f, BoostAt(3), .001f);
        }

        [Test] public void CoinBoostRaisesTheBonusInTheRing()
        {
            State.lumi = true;
            Assert.AreEqual(.2f, BoostAt(1), .001f);
            Assert.True(sim.BuyUpgrade(Upgrade.LumiBoost));
            Assert.AreEqual(.25f, BoostAt(1), .001f);
        }

        [Test] public void LevelsAreSavedAndChecked()
        {
            State.koro = State.lumi = true;
            foreach (var upgrade in new[] { Upgrade.KoroSpeed, Upgrade.KoroPickup, Upgrade.KoroSense, Upgrade.LumiRadius, Upgrade.LumiBoost })
                Assert.True(sim.BuyUpgrade(upgrade), upgrade.ToString());
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(new[] { 1, 1, 1, 1, 1 },
                new[] { copy.koroSpeedLevel, copy.koroPickupLevel, copy.koroSenseLevel, copy.lumiRadiusLevel, copy.lumiBoostLevel });
            copy.lumiBoostLevel = -1;
            Assert.False(copy.Valid());
            copy.lumiBoostLevel = 17;
            Assert.False(copy.Valid());
        }

        [Test] public void OlderSavesStartAtLevelZero()
        {
            var json = JsonUtility.ToJson(State).Replace("\"koroSpeedLevel\":0,", "");
            var copy = JsonUtility.FromJson<TankState>(json);
            Assert.True(copy.Valid());
            Assert.AreEqual(0, copy.koroSpeedLevel);
        }

        [Test] public void RowsSayWhatTheNextLevelChanges()
        {
            Assert.AreEqual("1 → 2 pellets in the water at once", CoveHud.UpgradeDetail(rules, Upgrade.Food, 0));
            Assert.AreEqual("8 pellets in the water at once", CoveHud.UpgradeDetail(rules, Upgrade.Food, 6));
            Assert.AreEqual("4 → 5 units/s", CoveHud.UpgradeDetail(rules, Upgrade.KoroSpeed, 0));
            Assert.AreEqual("0.5 → 0.3 s per coin", CoveHud.UpgradeDetail(rules, Upgrade.KoroPickup, 2));
            Assert.AreEqual("Moves before the coin lands", CoveHud.UpgradeDetail(rules, Upgrade.KoroSense, 0));
            Assert.AreEqual("Waits where each coin will land", CoveHud.UpgradeDetail(rules, Upgrade.KoroSense, 1));
            Assert.AreEqual("Ring radius 2.5 → 3.4", CoveHud.UpgradeDetail(rules, Upgrade.LumiRadius, 0));
            Assert.AreEqual("+35% coins in the ring", CoveHud.UpgradeDetail(rules, Upgrade.LumiBoost, 3));
        }
    }
}
