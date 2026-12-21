using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Playtest feedback: Lumi drift, hunger cue and food seeking, coin expiry warning.
    public sealed class FeedbackTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState Tank => sim.State;
        Goldie First => Tank.fish[0];

        [SetUp] public void Setup()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules);
        }
        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        void Set(string field, bool value)
        {
            var data = new SerializedObject(rules);
            data.FindProperty(field).boolValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        void Seconds(float count)
        {
            for (int i = 0; i < Mathf.RoundToInt(count * 60); i++) sim.Tick();
        }

        [TestCase(0f, 0f, Appetite.Hungry)]
        [TestCase(0f, 9.9f, Appetite.Hungry)]
        [TestCase(0f, 10f, Appetite.Starving)]
        [TestCase(.1f, 50f, Appetite.Hungry)]
        [TestCase(.22f, 0f, Appetite.Hungry)]
        [TestCase(.3f, 0f, Appetite.Peckish)]
        [TestCase(.5f, 0f, Appetite.Content)]
        [TestCase(.89f, 0f, Appetite.Content)]
        [TestCase(.9f, 0f, Appetite.Sated)]
        [TestCase(1f, 0f, Appetite.Sated)]
        public void AppetiteBands(float fullness, float emptyFor, Appetite expected) =>
            Assert.AreEqual(expected, Hunger.Of(fullness, emptyFor, rules.StarveAfter, rules.PeckishBelow, rules.SatedAt));

        Appetite Now(Goldie f) => Hunger.Of(f.fullness, f.empty, rules.StarveAfter, rules.PeckishBelow, rules.SatedAt);

        // Peckish -> Hungry (warning) -> Starving after the configured grace, and one meal recovers.
        [Test] public void HungerStagesProgressAndAMealRecovers()
        {
            First.fullness = .3f;
            First.chew = 1000;
            Seconds(5);
            Assert.AreEqual(Appetite.Peckish, Now(First));
            Seconds(2);
            Assert.AreEqual(Appetite.Hungry, Now(First));
            Seconds(25);   // 32 s: empty for about 9.5 s, still the warning stage
            Assert.AreEqual(Appetite.Hungry, Now(First));
            Assert.False(sim.Starving(First));
            Seconds(1);
            Assert.AreEqual(Appetite.Starving, Now(First));
            Assert.True(sim.Starving(First));
            Assert.AreEqual(1, Tank.fish.Count, "no death in the Cove sandbox");

            First.chew = 0;
            Assert.True(sim.Feed(First.pos));
            Seconds(1);
            Assert.AreEqual(1, First.meals);
            Assert.Zero(First.empty);
            Assert.AreEqual(Appetite.Peckish, Now(First));
        }

        [Test] public void StarvingFishWanderListlessly()
        {
            Tank.balance = 500;
            Assert.True(sim.Buy());
            var fed = Tank.fish[1];
            foreach (var f in Tank.fish) f.goal = new Vector2(7, f == fed ? 1 : -1);
            First.pos = new Vector2(-6, -1);
            fed.pos = new Vector2(-6, 1);
            fed.fullness = 1;
            First.fullness = 0;
            First.empty = rules.StarveAfter;
            Seconds(1);
            Assert.AreEqual(rules.Speed, fed.pos.x + 6, .02f);
            Assert.AreEqual(rules.Speed * rules.StarvingSwim, First.pos.x + 6, .02f);
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(Tank));
            Assert.AreEqual(First.empty, copy.fish[0].empty);
            Assert.True(copy.Valid());
        }

        [Test] public void WarningRisesThroughHungryAndTheGracePeriod()
        {
            Assert.Zero(Hunger.Warning(.5f, 0, 10));
            Assert.Zero(Hunger.Warning(Hunger.HungryAt, 0, 10));
            Assert.AreEqual(.15f, Hunger.Warning(Hunger.HungryAt / 2, 0, 10), 1e-5f);
            Assert.AreEqual(.3f, Hunger.Warning(0, 0, 10), 1e-5f);
            Assert.AreEqual(.65f, Hunger.Warning(0, 5, 10), 1e-5f);
            Assert.AreEqual(1, Hunger.Warning(0, 10, 10), 1e-5f);
            Assert.AreEqual(1, Hunger.Warning(0, 99, 10), 1e-5f);
            Assert.AreEqual(1, Hunger.Warning(0, 0, 0), 1e-5f);
        }

        Color Tint(float need, float warning, bool starving, float time, bool reduced) =>
            FishTint.Of(need, warning, starving, time, reduced, rules.PeckishTint, rules.HungryTint, rules.StarvingTint, 1);

        [Test] public void FedFishKeepTheirOwnColours() => Assert.AreEqual(Color.white, Tint(0, 0, false, 3, false));

        [Test] public void HungryFishTurnWarmNotGrey()
        {
            var peckish = Tint(1, 0, false, 0, false);
            var hungry = Tint(1, 1, false, 0, false);
            Assert.AreEqual(rules.PeckishTint, peckish);
            Assert.AreEqual(rules.HungryTint, hungry);
            // Warm against the blue water: red clearly above blue, unlike the old grey-blue tint.
            Assert.Greater(hungry.r - hungry.b, .3f);
            Assert.Greater(rules.StarvingTint.r - rules.StarvingTint.b, .3f);
        }

        [Test] public void StarvingPulsesBetweenHungryAndStarvingTints()
        {
            float minG = 1, maxG = 0;
            for (float t = 0; t < 1; t += .05f)
            {
                var c = Tint(1, 1, true, t, false);
                minG = Mathf.Min(minG, c.g);
                maxG = Mathf.Max(maxG, c.g);
                Assert.GreaterOrEqual(c.g, rules.StarvingTint.g - 1e-4f);
                Assert.LessOrEqual(c.g, rules.HungryTint.g + 1e-4f);
            }
            Assert.Greater(maxG - minG, .2f);
        }

        [Test] public void StarvingHoldsSteadyUnderReducedMotion()
        {
            for (float t = 0; t < 1; t += .1f)
                Assert.AreEqual(rules.StarvingTint, Tint(1, 1, true, t, true));
        }

        // #69: the red starving tint blended with orange tankmates, so starving must read darker, not just redder.
        [Test] public void StarvingFishReadDarkerThanHungryOnes()
        {
            float Light(Color c) => .299f * c.r + .587f * c.g + .114f * c.b;
            Assert.Less(Light(rules.StarvingTint), Light(rules.HungryTint) - .2f);
            Assert.Less(Light(rules.StarvingTint), .5f);
        }

        [Test] public void StarvingPoseAndBubbleAreDistinct()
        {
            Assert.GreaterOrEqual(rules.StarvingDroop, 25);
            Assert.Greater(rules.StarvingSag, .14f);
            Assert.AreNotEqual(Color.white, rules.StarvingBubble);
            Assert.Greater(rules.StarvingBubble.r - rules.StarvingBubble.b, .4f);
        }

        [Test] public void NeedTintRisesOnlyBelowPeckish()
        {
            Assert.Zero(Hunger.Need(.5f, .5f));
            Assert.Zero(Hunger.Need(.8f, .5f));
            Assert.AreEqual(.5f, Hunger.Need(.25f, .5f), 1e-5f);
            Assert.AreEqual(1, Hunger.Need(0, .5f));
            Assert.True(new Goldie { fullness = Hunger.HungryAt }.Hungry);
        }

        float Threshold(Goldie f) => Hunger.EatsBelow(f.id, rules.EatsBelow, rules.AppetiteSpread);

        // #10: the hidden appetite is on by default. A just-fed fish lets the pellet sink past it.
        [Test] public void JustFedFishIgnoresFoodByDefault()
        {
            Assert.True(rules.FullFishIgnoreFood);
            Assert.True(sim.Feed(First.pos));
            Seconds(1);
            Assert.AreEqual(1, First.meals);
            Assert.GreaterOrEqual(First.fullness, Threshold(First));
            Assert.True(sim.Feed(First.pos + Vector2.up));
            Seconds(2);
            Assert.AreEqual(1, First.meals, "a second pellet straight away is wasted");
        }

        // The pellet still sinking is taken as soon as the fish drops below its threshold.
        [Test] public void FishEatsAgainOnceBelowItsThreshold()
        {
            First.fullness = Threshold(First) + .01f;
            Assert.True(sim.Feed(new Vector2(First.pos.x, Mathf.Min(First.pos.y + 1.5f, 2.9f))));
            Seconds(.2f);
            Assert.Zero(First.meals);
            First.fullness = Threshold(First) - .01f;
            Seconds(3);
            Assert.AreEqual(1, First.meals);
        }

        // Hidden, but always above the Peckish cue: a fish eats before its hunger bubble shows.
        [Test] public void ThresholdStaysAbovePeckishAndVariesPerFish()
        {
            float min = 1, max = 0;
            for (int id = 1; id <= 40; id++)
            {
                float t = Hunger.EatsBelow(id, rules.EatsBelow, rules.AppetiteSpread);
                Assert.Greater(t, rules.PeckishBelow);
                Assert.LessOrEqual(Mathf.Abs(t - rules.EatsBelow), rules.AppetiteSpread + 1e-5f);
                Assert.AreEqual(t, Hunger.EatsBelow(id, rules.EatsBelow, rules.AppetiteSpread), "deterministic");
                min = Mathf.Min(min, t);
                max = Mathf.Max(max, t);
            }
            Assert.Greater(max - min, rules.AppetiteSpread);
            Assert.AreEqual(rules.EatsBelow, Hunger.EatsBelow(7, rules.EatsBelow, 0));
        }

        // The rule can be switched off: then a full fish eats again (the old behaviour).
        [Test] public void FullFishEatsWhenTheRuleIsOff()
        {
            Set("fullFishIgnoreFood", false);
            First.fullness = 1;
            Assert.True(sim.Feed(First.pos));
            Seconds(1);
            Assert.AreEqual(1, First.meals);
        }

        // A fresh Goldie (fullness .55) is hungry enough for its first pellet.
        [Test] public void NewFishTakesItsFirstPellet() => Assert.Less(new Goldie().fullness, Threshold(First));

        [Test] public void FullFishLeaveFoodForHungryFish()
        {
            Tank.balance = 500;
            Assert.True(sim.Buy());
            var hungry = Tank.fish[1];
            First.pos = Vector2.zero;
            First.fullness = 1;
            hungry.pos = new Vector2(4, 0);
            hungry.fullness = .3f;
            Assert.True(sim.Feed(new Vector2(0, .2f)));
            Seconds(3);
            Assert.Zero(First.meals);
            Assert.AreEqual(1, hungry.meals);
        }

        [Test] public void LoneFullFishLetsPelletExpire()
        {
            First.fullness = 1;
            Assert.True(sim.Feed(First.pos + Vector2.up));
            for (int i = 0; i < (rules.FoodLife + .5f) * 60; i++)
            {
                First.fullness = 1;
                sim.Tick();
            }
            Assert.Zero(First.meals);
            foreach (var pellet in Tank.food) Assert.False(pellet.active);
        }

        [Test] public void CoinPulseTiming()
        {
            const float life = 10, warn = 3, rate = 2.5f, dim = .25f;
            Assert.AreEqual(1, CoinExpiry.Alpha(0, life, warn, rate, dim, false), "falling coins never warn");
            Assert.AreEqual(1, CoinExpiry.Alpha(6.99f, life, warn, rate, dim, false));
            Assert.False(CoinExpiry.Warning(6.99f, life, warn));
            Assert.True(CoinExpiry.Warning(7, life, warn));
            Assert.AreEqual(1, CoinExpiry.Alpha(7, life, warn, rate, dim, false), 1e-5f, "pulse starts bright");
            // First dim point: rate * (e + e^2 / 2w) = .5
            float e = (Mathf.Sqrt(1 + 2 * .5f / (rate * warn)) - 1) * warn;
            Assert.AreEqual(dim, CoinExpiry.Alpha(7 + e, life, warn, rate, dim, false), 1e-3f);
            Assert.AreEqual(1, CoinExpiry.Alpha(5, life, 0, rate, dim, false), "zero warning disables it");
        }

        [Test] public void CoinPulseAcceleratesAndReducedMotionFades()
        {
            const float life = 10, warn = 3, rate = 2.5f;
            // Cycles completed in the first and last second of the window.
            float Phase(float elapsed) => rate * (elapsed + elapsed * elapsed / (2 * warn));
            Assert.Greater(Phase(3) - Phase(2), 1.5f * (Phase(1) - Phase(0)));
            Assert.AreEqual(.625f, CoinExpiry.Alpha(8.5f, life, warn, rate, .25f, true), 1e-5f);
            float last = 1;
            for (float t = 7; t <= 10; t += .25f)
            {
                float alpha = CoinExpiry.Alpha(t, life, warn, rate, .25f, true);
                Assert.LessOrEqual(alpha, last);
                last = alpha;
            }
        }

        [Test] public void FloorCoinWarnsBeforeItExpires()
        {
            Tank.coins[0] = new Drop { active = true, age = 5, pos = new Vector2(2, -3), pickupId = ++Tank.lastPickup };
            Seconds(rules.FloorLife - rules.CoinWarning - .1f);
            Assert.False(CoinExpiry.Warning(Tank.coins[0].floor, rules.FloorLife, rules.CoinWarning));
            Seconds(.2f);
            Assert.True(Tank.coins[0].active);
            Assert.True(CoinExpiry.Warning(Tank.coins[0].floor, rules.FloorLife, rules.CoinWarning));
            Seconds(rules.CoinWarning);
            Assert.False(Tank.coins[0].active);
        }

        void OwnLumi()
        {
            Tank.balance = 500;
            First.stage = 1;
            First.chew = 1000;
            First.fullness = 1;
            Assert.True(sim.BuyLumi());
        }

        [Test] public void LumiBonusIsMeasuredAndHelpersCapAtOne()
        {
            OwnLumi();
            int balance = Tank.balance;
            Assert.False(sim.BuyLumi(), "one Lumi per tank");
            Assert.True(sim.BuyKoro());
            Assert.False(sim.BuyKoro(), "one Koro per tank");
            Assert.AreEqual(balance - rules.KoroPrice, Tank.balance);
            // Keep the chewing Goldie in the moving ring for the full measurement.
            for (int tick = 0; tick < 40 * 60; tick++)
            {
                First.pos = Tank.lumiPos;
                sim.Tick();
            }
            Assert.AreEqual(40 * rules.BonusRate / rules.Period, Tank.lumiBonus, .02f);
        }

        [Test] public void LumiStaysHomeUntilBought()
        {
            First.chew = 1000;
            Seconds(5);
            Assert.AreEqual(TankState.LumiPosition, Tank.lumiPos);
            Assert.Zero(Tank.lumiTime);
        }

        [Test] public void LumiDriftsWithinItsRoamAndLoops()
        {
            OwnLumi();
            Vector2 start = Tank.lumiPos;
            Seconds(5);
            Assert.Greater((Tank.lumiPos - start).magnitude, 1, "Lumi visibly moves in five seconds");
            float maxX = 0;
            for (int i = 0; i < rules.LumiLap * 60; i++)
            {
                sim.Tick();
                Vector2 offset = Tank.lumiPos - TankState.LumiPosition;
                Assert.LessOrEqual(Mathf.Abs(offset.x), rules.LumiRoam.x + 1e-4f);
                Assert.LessOrEqual(Mathf.Abs(offset.y), rules.LumiRoam.y + 1e-4f);
                maxX = Mathf.Max(maxX, offset.x);
            }
            Assert.AreEqual(rules.LumiRoam.x, maxX, .01f);
            Assert.Less(Tank.lumiTime, rules.LumiLap);
        }

        [Test] public void AuraFollowsLumiAndRestoresFromSave()
        {
            OwnLumi();
            // Lumi reaches the right edge of its figure-eight a quarter lap in.
            First.pos = TankState.LumiPosition + new Vector2(rules.LumiRoam.x + rules.Radius - .6f, 0);
            sim.Tick();
            Assert.Zero(First.boost);
            Seconds(rules.LumiLap / 4);
            Assert.AreEqual(rules.BonusRate, First.boost);

            var copy = new AquariumSimulation(rules, JsonUtility.FromJson<TankState>(JsonUtility.ToJson(Tank)));
            Assert.AreEqual(Tank.lumiPos.x, copy.State.lumiPos.x, 1e-4f);
            Assert.AreEqual(Tank.lumiPos.y, copy.State.lumiPos.y, 1e-4f);
            Assert.True(copy.State.Valid());
        }
    }
}
