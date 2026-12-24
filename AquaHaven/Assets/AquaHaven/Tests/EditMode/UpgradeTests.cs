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
            Assert.AreEqual(new[] { 4, 5, 6.25f, 7.5f, 8.75f, 10 }, Values(Upgrade.KoroSpeed));
            Assert.AreEqual(new[] { 150, 500, 1500, 4000, 9000, 0 }, Prices(Upgrade.KoroSpeed));
            Assert.AreEqual(new[] { 1, .75f, .5f, .3f, .2f, .1f }, Values(Upgrade.KoroPickup));
            Assert.AreEqual(new[] { 150, 500, 1500, 4000, 9000, 0 }, Prices(Upgrade.KoroPickup));
            Assert.AreEqual(new[] { 0f, 1 }, Values(Upgrade.KoroSense));
            Assert.AreEqual(new[] { 2000, 0 }, Prices(Upgrade.KoroSense));
            Assert.AreEqual(new[] { 2.5f, 3.4f, 4.3f, 5.2f }, Values(Upgrade.LumiRadius));
            Assert.AreEqual(new[] { 120, 800, 3500, 0 }, Prices(Upgrade.LumiRadius));
            Assert.AreEqual(new[] { .2f, .25f, .3f, .35f, .4f, .45f }, Values(Upgrade.LumiBoost));
            Assert.AreEqual(new[] { 120, 500, 1500, 4000, 9000, 0 }, Prices(Upgrade.LumiBoost));
            Assert.AreEqual(new[] { 1.8f, 2.2f, 2.6f, 3 }, Values(Upgrade.BlooRange));
            Assert.AreEqual(new[] { 150, 1000, 4000, 0 }, Prices(Upgrade.BlooRange));
            Assert.AreEqual(new[] { 4, 3.4f, 2.8f, 2.2f }, Values(Upgrade.BlooRecharge));
            Assert.AreEqual(new[] { 150, 1000, 4000, 0 }, Prices(Upgrade.BlooRecharge));
            Assert.AreEqual(new[] { 2f, 3 }, Values(Upgrade.BlooPower));
            Assert.AreEqual(new[] { 3000, 0 }, Prices(Upgrade.BlooPower));
            int most = Mathf.RoundToInt(rules.UpgradeValue(Upgrade.BlooPower, 1));
            Assert.Greater(rules.ChomperHealth, 2 * most, "a full Bloo still needs three shoves, so taps matter");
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
            State.balance = 20000 - 150;
            Assert.AreEqual(1, sim.Level(Upgrade.KoroSpeed));
            for (int i = 0; i < 4; i++) Assert.True(sim.BuyUpgrade(Upgrade.KoroSpeed));
            Assert.False(sim.BuyUpgrade(Upgrade.KoroSpeed), "no level past the top");
            Assert.AreEqual(5, State.koroSpeedLevel);
            Assert.AreEqual(20000 - 15150, State.balance);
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
            State.koroSpeedLevel = 1;
            State.koroX = 2;
            State.coins[0] = new Drop { active = true, pos = new Vector2(2, -3), floor = .1f, pickupId = ++State.lastPickup };
            sim.Tick();
            Assert.AreEqual(1, State.koroPickups);
            Assert.AreEqual(60, State.cooldownTicks);
            sim.BuyUpgrade(Upgrade.KoroPickup);
            Assert.AreEqual(1, sim.Level(Upgrade.KoroPickup));
            State.cooldownTicks = 0;
            State.coins[1] = new Drop { active = true, pos = new Vector2(2, -3), floor = .1f, pickupId = ++State.lastPickup };
            sim.Tick();
            Assert.AreEqual(2, State.koroPickups);
            Assert.AreEqual(45, State.cooldownTicks);
        }

        [Test] public void LandingSenseWaitsUnderAFallingCoin()
        {
            State.koro = true;
            State.koroPickupLevel = 2;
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
            State.koroPickupLevel = 2;
            Assert.True(sim.BuyUpgrade(Upgrade.KoroSense));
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
            State.lumiRadiusLevel = 1;
            Assert.AreEqual(.2f, BoostAt(1), .001f);
            Assert.True(sim.BuyUpgrade(Upgrade.LumiBoost));
            Assert.AreEqual(.25f, BoostAt(1), .001f);
        }

        // Chomper hunting this far from Bloo, who holds still over its lone fish; true if Bloo shoved him this tick.
        bool Shoved(float distance)
        {
            State.fish[0].pos = State.fish[0].goal = new Vector2(-6, 0);
            State.blooPos = Vector2.zero;
            State.chomper.phase = (int)ChomperPhase.Active;
            State.chomper.health = rules.ChomperHealth;
            State.chomper.knockTime = 0;
            State.chomper.pos = new Vector2(distance, 0);
            int before = State.blooRepels;
            sim.Tick();
            return State.blooRepels > before;
        }

        [Test] public void BlooUpgradesOpenWithBloo()
        {
            foreach (var upgrade in new[] { Upgrade.BlooRange, Upgrade.BlooRecharge, Upgrade.BlooPower })
                Assert.False(sim.BuyUpgrade(upgrade), upgrade.ToString());
            State.bloo = true;
            Assert.True(sim.BuyUpgrade(Upgrade.BlooRange));
            Assert.True(sim.BuyUpgrade(Upgrade.BlooRecharge));
            Assert.AreEqual((Upgrade.BlooRecharge, 2), sim.UpgradeLock(Upgrade.BlooPower));
        }

        [Test] public void GuardRangeLetsBlooShoveFromFartherAway()
        {
            State.bloo = true;
            sim.EncountersEnabled = true;
            Assert.False(Shoved(2.1f), "outside the starting range");
            Assert.True(sim.BuyUpgrade(Upgrade.BlooRange));
            Assert.True(Shoved(2.1f));
        }

        [Test] public void RechargeAndPowerChangeTheShove()
        {
            State.bloo = true;
            State.blooRangeLevel = 1;
            sim.EncountersEnabled = true;
            Assert.True(Shoved(1));
            Assert.AreEqual(4, State.blooCooldown, .001f);
            Assert.AreEqual(rules.ChomperHealth - 2, State.chomper.health);
            Assert.True(sim.BuyUpgrade(Upgrade.BlooRecharge));
            Assert.LessOrEqual(sim.BlooRecharge, 1, "bought mid-recharge, the cue stays in range");
            State.blooPowerLevel = 1;
            State.blooCooldown = 0;
            Assert.True(Shoved(1));
            Assert.AreEqual(3.4f, State.blooCooldown, .001f);
            Assert.AreEqual(rules.ChomperHealth - 3, State.chomper.health);
        }

        void BuyWithNeeds(Upgrade upgrade)
        {
            for (int tries = 0; tries < 20 && sim.UpgradeLock(upgrade) is { } need; tries++) BuyWithNeeds(need.upgrade);
            Assert.True(sim.BuyUpgrade(upgrade), upgrade.ToString());
        }

        [Test] public void LevelsAreSavedAndChecked()
        {
            State.koro = State.lumi = State.bloo = true;
            foreach (var upgrade in new[] { Upgrade.KoroSpeed, Upgrade.KoroPickup, Upgrade.KoroSense, Upgrade.LumiRadius, Upgrade.LumiBoost,
                Upgrade.BlooRange, Upgrade.BlooRecharge, Upgrade.BlooPower })
            {
                // Each unlocks the next, so the one before it may need more levels.
                BuyWithNeeds(upgrade);
            }
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(new[] { 1, 2, 1, 1, 1, 1, 2, 1 },
                new[] { copy.koroSpeedLevel, copy.koroPickupLevel, copy.koroSenseLevel, copy.lumiRadiusLevel, copy.lumiBoostLevel,
                    copy.blooRangeLevel, copy.blooRechargeLevel, copy.blooPowerLevel });
            copy.lumiBoostLevel = -1;
            Assert.False(copy.Valid());
            copy.lumiBoostLevel = 17;
            Assert.False(copy.Valid());
        }

        // #322, #342: each upgrade opens the next one, which then stays open.
        [Test] public void EachUpgradeUnlocksTheNext()
        {
            State.koro = true;
            Assert.IsNull(sim.UpgradeLock(Upgrade.KoroSpeed), "the first one is free to buy");
            Assert.AreEqual((Upgrade.KoroSpeed, 1), sim.UpgradeLock(Upgrade.KoroPickup));
            Assert.True(sim.UpgradeOpen(Upgrade.KoroPickup), "it shows what comes next");
            Assert.False(sim.CanAffordUpgrade(Upgrade.KoroPickup), "so no dot for it");
            Assert.False(sim.BuyUpgrade(Upgrade.KoroPickup));
            Assert.True(sim.BuyUpgrade(Upgrade.KoroSpeed));
            Assert.True(sim.BuyUpgrade(Upgrade.KoroPickup));
            Assert.IsNull(sim.UpgradeLock(Upgrade.KoroPickup), "open for good");
            // An older save that went another way keeps its levels and catches up.
            State.koroSpeedLevel = 0;
            State.koroPickupLevel = 3;
            Assert.AreEqual(.3f, sim.UpgradeValue(Upgrade.KoroPickup));
            Assert.False(sim.BuyUpgrade(Upgrade.KoroPickup));
        }

        // Nothing is ever out of reach: buying whatever is free to buy ends with every upgrade at its top.
        [Test] public void EveryUpgradeCanReachItsTop()
        {
            State.fish[0].stage = 1;
            State.koro = State.lumi = State.bloo = State.momo = true;
            for (bool more = true; more;)
            {
                more = false;
                for (int i = 0; i < AquariumSimulation.UpgradeCount; i++)
                {
                    State.balance = 10000;
                    more |= sim.BuyUpgrade((Upgrade)i);
                }
            }
            for (int i = 0; i < AquariumSimulation.UpgradeCount; i++)
                if ((Upgrade)i != Upgrade.Reef) Assert.AreEqual(rules.UpgradeLevels((Upgrade)i) - 1, sim.Level((Upgrade)i), ((Upgrade)i).ToString());
        }

        // #322: hungry less often, and growing up takes about as long as before.
        [Test] public void RicherFoodKeepsFishFullLonger()
        {
            float Empties(int level)
            {
                var tank = new AquariumSimulation(rules, null, Experiment.Ecosystem);
                tank.State.mealsLevel = level;
                tank.State.fish[0].fullness = 1;
                int ticks = 0;
                while (tank.State.fish[0].fullness > 0 && ticks < 60 * 600) { tank.Tick(); ticks++; }
                return ticks / 60f;
            }
            Assert.AreEqual(rules.DrainTime, Empties(0), .5f);
            Assert.AreEqual(rules.DrainTime * 2.1f, Empties(4), .5f);
            for (int level = 0; level < rules.UpgradeLevels(Upgrade.Meals); level++)
            {
                Assert.Greater(rules.Meals(2, level), rules.Meals(1, level));
                float before = rules.Meals(2) * rules.UpgradeValue(Upgrade.Meals, 0), now = rules.Meals(2, level) * rules.UpgradeValue(Upgrade.Meals, level);
                Assert.That(now / before, Is.InRange(.8f, 1.1f), "level " + level);
            }
            Assert.AreEqual("Full for 75 → 90 s, fewer meals to grow", CoveHud.UpgradeDetail(rules, Upgrade.Meals, 0));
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
            Assert.AreEqual("Guard radius 1.8 → 2.2", CoveHud.UpgradeDetail(rules, Upgrade.BlooRange, 0));
            Assert.AreEqual("2.2 s between shoves", CoveHud.UpgradeDetail(rules, Upgrade.BlooRecharge, 3));
            Assert.AreEqual("Each shove counts as 2 → 3 taps", CoveHud.UpgradeDetail(rules, Upgrade.BlooPower, 0));
            Assert.AreEqual("+45% coins in the ring", CoveHud.UpgradeDetail(rules, Upgrade.LumiBoost, 5));
        }
    }
}
