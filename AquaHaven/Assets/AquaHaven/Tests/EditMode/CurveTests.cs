using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // How long the upgrade shop lasts (#200). A steady player acts twice a second: feeds the hungriest fish, otherwise
    // picks up a coin, and always saves for the cheapest thing on sale. Real players are slower, so this is a floor.
    public sealed class CurveTests
    {
        // The prices up to 0.1.72, for comparison.
        const string Before = "{\"foodUpgradePrices\":[25,50,90,150,240,380]," +
            "\"koroSpeed\":{\"values\":[4,5,6.25,7.5],\"prices\":[150,300,600]}," +
            "\"koroPickup\":{\"values\":[1,0.75,0.5,0.3],\"prices\":[150,300,600]}," +
            "\"koroSense\":{\"values\":[0,1],\"prices\":[400]}," +
            "\"lumiRadius\":{\"values\":[2.5,3.4,4.3,5.2],\"prices\":[120,240,480]}," +
            "\"lumiBoost\":{\"values\":[0.2,0.25,0.3,0.35],\"prices\":[120,240,480]}," +
            "\"blooRange\":{\"values\":[1.8,2.2,2.6,3],\"prices\":[150,300,600]}," +
            "\"blooRecharge\":{\"values\":[4,3.4,2.8,2.2],\"prices\":[150,300,600]}," +
            "\"blooPower\":{\"values\":[2,3],\"prices\":[400]}}";

        static readonly Upgrade[] All =
        {
            Upgrade.Food, Upgrade.KoroSpeed, Upgrade.KoroPickup, Upgrade.KoroSense, Upgrade.LumiRadius, Upgrade.LumiBoost,
            Upgrade.BlooRange, Upgrade.BlooRecharge, Upgrade.BlooPower, Upgrade.Meals,
        };

        // Minutes until the first upgrade, half of them, and all of them.
        static (float first, float half, float all) Play(CoveBalance rules)
        {
            var sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            var state = sim.State;
            // No visitors here, but Chomper has been seen once, so Bloo is for sale.
            state.chomper.count = 1;
            int total = 0, bought = 0;
            foreach (var u in All) total += rules.UpgradeLevels(u) - 1;
            float first = 0, half = 0;
            for (int tick = 0; tick < 60 * 60 * 180; tick++)
            {
                sim.Tick();
                if (tick % 30 != 0) continue;
                Goldie hungry = null;
                foreach (var f in state.fish) if (f.fullness < .4f && (hungry == null || f.fullness < hungry.fullness)) hungry = f;
                if (hungry == null || !sim.Feed(hungry.pos))
                    foreach (var coin in state.coins)
                        if (coin.active && sim.Sweep(coin.pos, coin.pos, .3f)) break;
                if (sim.BuyKoro() || sim.BuyLumi() || sim.BuyBloo()) continue;
                bool helpers = state.koro && state.lumi && state.bloo;
                if (state.fish.Count < rules.Capacity && (state.fish.Count < 4 || helpers))
                {
                    if (state.balance >= rules.Price + 20) sim.Buy();
                    continue;
                }
                var next = Upgrade.Food;
                int price = int.MaxValue;
                foreach (var u in All)
                    if (sim.UpgradeOpen(u) && sim.UpgradeLock(u) == null && sim.UpgradePrice(u) > 0 && sim.UpgradePrice(u) < price) price = sim.UpgradePrice(next = u);
                if (price == int.MaxValue || state.balance < price + 20 || !sim.BuyUpgrade(next)) continue;
                bought++;
                if (bought == 1) first = tick / 3600f;
                if (bought == total / 2) half = tick / 3600f;
                if (bought == total) return (first, half, tick / 3600f);
            }
            return (first, half, 180);
        }

        [Test] public void TheShopLastsWellBeyondTheFirstSitting()
        {
            var now = ScriptableObject.CreateInstance<CoveBalance>();
            var before = ScriptableObject.CreateInstance<CoveBalance>();
            JsonUtility.FromJsonOverwrite(Before, before);
            var old = Play(before);
            var curve = Play(now);
            TestContext.WriteLine($"minutes to first / half / all upgrades: was {old.first:0.0} / {old.half:0.0} / {old.all:0.0}, " +
                $"now {curve.first:0.0} / {curve.half:0.0} / {curve.all:0.0}");
            Debug.Log($"CURVE was {old.first:0.0} / {old.half:0.0} / {old.all:0.0}, now {curve.first:0.0} / {curve.half:0.0} / {curve.all:0.0}");
            Object.DestroyImmediate(now);
            Object.DestroyImmediate(before);
            Assert.Less(curve.first, old.first + 1, "the first upgrade still comes quickly");
            Assert.Greater(curve.all, old.all * 2.5f, "but the whole shop takes much longer");
            Assert.Less(curve.all, 120, "and stays within reach");
        }
    }
}
