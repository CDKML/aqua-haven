using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    public sealed class EcosystemTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState Tank => sim.State;
        Goldie Adult => Tank.fish[0];
        [SetUp] public void Setup()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules);
            Tank.balance = 300;
            Adult.stage = 1;
            Adult.pos = TankState.LumiPosition;
            Adult.chew = 100;
            Adult.fullness = 1;
        }
        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        [Test] public void EntryExitPreserveProgressAndPause()
        {
            int changes = 0;
            sim.AuraChanged += _ => changes++;
            Adult.production = 2;
            Assert.True(sim.BuyLumi());
            Assert.False(sim.BuyLumi());
            sim.Tick();
            Assert.AreEqual(rules.BonusRate, Adult.boost);
            Adult.pos = new Vector2(6,0);
            sim.Paused = true;
            sim.Tick();
            Assert.AreEqual(1,changes);
            sim.Paused = false;
            sim.Tick();
            Assert.Zero(Adult.boost);
            Assert.AreEqual(2,changes);
            // One tick in the ring at Lumi's starting boost, one outside it.
            Assert.AreEqual(2+(2+rules.BonusRate)/60,Adult.production,.00001f);
            Assert.AreEqual(200,Tank.balance);
        }

        [Test] public void BoundaryAndStrongestRegardlessOfOrder()
        {
            var a = new AuraSystem.Source(Vector2.zero, 2, .15f);
            var b = new AuraSystem.Source(Vector2.zero, 2, .25f);
            var p = Vector2.right * 2;
            Assert.AreEqual(.25f,AuraSystem.Strongest(p,new[]{a,b,b}));
            Assert.AreEqual(.25f,AuraSystem.Strongest(p,new[]{b,a}));
            Assert.Zero(AuraSystem.Strongest(p*1.01f,new[]{a,b}));
        }

        [Test] public void ClassicIgnoresHelpersAndComparisonIsMeasured()
        {
            Assert.True(sim.BuyLumi());
            Tank.koro = true;
            var baseline = new AquariumSimulation(rules,JsonUtility.FromJson<TankState>(
                JsonUtility.ToJson(Tank)),Experiment.Classic);
            Assert.False(baseline.HelpersUnlocked);
            int classic = 0, boosted = 0;
            baseline.Produced += _ => classic++;
            sim.Produced += _ => boosted++;
            // Both fish hold still inside Lumi's glow, so the comparison measures the boost, not where they wander (#152).
            for (int i=0; i<42*60; i++)
            {
                foreach (var f in baseline.State.fish) f.pos = f.goal = Tank.lumiPos;
                foreach (var f in Tank.fish) f.pos = f.goal = Tank.lumiPos;
                baseline.Tick();
                sim.Tick();
            }
            Debug.Log($"42s comparison classic={classic}, ecosystem={boosted}, Koro={Tank.koroPickups}");
            Assert.AreEqual(5,classic);
            Assert.AreEqual(6,boosted);
            Assert.Zero(baseline.State.collected);
            Assert.Greater(Tank.koroPickups,0);
        }

        void Floor(int slot)
        {
            Tank.coins[slot] = new Drop { active=true, age=5, pos=new Vector2(0,-3),
                floor=.1f, pickupId=++Tank.lastPickup };
        }

        [TestCase(true)] [TestCase(false)]
        public void SameTickClaimAndReusedSlot(bool playerFirst)
        {
            Assert.True(sim.BuyKoro());
            Floor(0);
            var coin = Tank.coins[0];
            if (playerFirst) Assert.True(sim.Sweep(coin.pos,coin.pos,.5f));
            sim.Tick();
            Assert.False(sim.Sweep(coin.pos,coin.pos,.5f));
            Assert.AreEqual(190,Tank.balance);
            Assert.AreEqual(1,Tank.collected);
            Assert.AreEqual(playerFirst ? 0 : 1,Tank.koroPickups);
            Adult.production = rules.Period;
            sim.Tick();
            Assert.True(Tank.coins[0].active);
            Assert.False(sim.TryCollect(0,coin.pickupId));
        }

        [Test] public void FloorOnlyWithFrozenCooldown()
        {
            sim.BuyKoro();
            Adult.production = rules.Period;
            sim.Tick();
            sim.Tick();
            Assert.Zero(Tank.collected);
            Floor(1);
            Floor(2);
            sim.Tick();
            Assert.AreEqual(1,Tank.collected);
            sim.Paused = true;
            for (int i=0; i<100; i++) sim.Tick();
            Assert.AreEqual(60,Tank.cooldownTicks);
            sim.Paused = false;
            for (int i=0; i<59; i++) sim.Tick();
            Assert.AreEqual(1,Tank.collected);
            sim.Tick();
            Assert.AreEqual(2,Tank.collected);
        }
    }
}
