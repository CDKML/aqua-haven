using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Beginning again with permanent upgrades (#332).
    public sealed class RoundTests
    {
        CoveBalance rules;
        MissionList missions;

        [SetUp] public void SetUp()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            missions = ScriptableObject.CreateInstance<MissionList>();
        }

        [TearDown] public void TearDown()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(missions);
        }

        AquariumSimulation Tank(TankState state = null, GameMode mode = GameMode.Adventure) =>
            new AquariumSimulation(rules, state, Experiment.Ecosystem, mode) { Missions = missions };

        [Test] public void OnlyARestoredAquariumEarnsAnUpgrade()
        {
            var sim = Tank();
            Assert.False(sim.RoundReady);
            var again = sim.Again(Boon.Koro);
            Assert.Zero(again.round);
            Assert.False(again.koro);
            sim.State.won = true;
            Assert.True(sim.RoundReady);
            again = sim.Again(Boon.Koro);
            Assert.AreEqual(1, again.round);
            Assert.True(again.koro);
            Assert.False(again.won);
            Assert.True(again.Valid());
            var cove = Tank(null, GameMode.Cove);
            cove.State.won = true;
            Assert.False(cove.RoundReady, "Relaxed Cove never ends");
        }

        [Test] public void UpgradesStayThroughAnyRestartAndTheSave()
        {
            var sim = Tank();
            sim.State.won = true;
            var saved = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(sim.Again(Boon.Savings)));
            Assert.True(saved.Valid());
            Assert.AreEqual(rules.Start + AquariumSimulation.SavingsCoins, saved.balance);
            var second = Tank(saved);
            Assert.False(second.RoundReady, "this round is not finished");
            var again = second.Again(null);
            Assert.AreEqual(1, again.round);
            Assert.AreEqual(rules.Start + AquariumSimulation.SavingsCoins, again.balance, "a plain restart keeps them, and adds none");
        }

        [Test] public void OlderSavesStartInTheFirstRound()
        {
            var old = JsonUtility.FromJson<TankState>("{\"balance\":10}");
            Assert.AreEqual(1, Tank(old).Round);
            Assert.Zero(Tank(old).BoonLevel(Boon.Taps));
        }

        // Every upgrade can be had, whatever is chosen, and the offer never holds one that is complete.
        [Test] public void EveryUpgradeIsReachable([Values(0, 1, 2)] int pick)
        {
            var sim = Tank();
            int rounds = 0, all = sim.BoonsLeft;
            sim.State.won = true;
            for (; sim.RoundReady && rounds < 60; rounds++)
            {
                var offer = sim.BoonOffer();
                CollectionAssert.AreEqual(offer, sim.BoonOffer(), "nothing to reroll");
                Assert.AreEqual(offer.Count, offer.Distinct().Count());
                Assert.AreEqual(Mathf.Min(offer.Count, AquariumSimulation.BoonsOffered), offer.Count);
                sim = Tank(sim.Again(offer[Mathf.Min(pick, offer.Count - 1)]));
                sim.State.won = true;
            }
            Assert.AreEqual(all, rounds);
            var s = sim.State;
            Assert.True(s.koro && s.lumi && s.bloo && s.momo);
            Assert.AreEqual(4, s.fish.Count);
            Assert.True(s.Valid());
            Assert.AreEqual(3, s.fish.Count(f => f.stage == 1));
        }

        [Test] public void EachUpgradeDoesWhatItSays()
        {
            var sim = Tank();
            sim.State.boons[(int)Boon.Scales] = 2;
            sim.State.boons[(int)Boon.Taps] = 2;
            sim.State.boons[(int)Boon.Bellies] = 2;
            var plain = Tank();
            foreach (var s in new[] { sim, plain })
            {
                s.State.coins[0] = new Drop { active = true, pickupId = 1, pos = Vector2.zero };
                Assert.True(s.TryCollect(0, 1));
                s.State.fish[0].fullness = 1;
                for (int i = 0; i < 600; i++) s.Tick();
                var c = s.State.chomper;
                c.phase = (int)ChomperPhase.Active;
                c.pos = Vector2.zero;
                c.health = 9;
                Assert.True(s.HitChomper(c.pos));
            }
            Assert.AreEqual(Mathf.RoundToInt(plain.LastPickupValue * 1.4f), sim.LastPickupValue);
            Assert.AreEqual((1 - plain.State.fish[0].fullness) / 1.5f, 1 - sim.State.fish[0].fullness, .001f);
            Assert.AreEqual(8, plain.State.chomper.health);
            Assert.AreEqual(6, sim.State.chomper.health);
        }

        [Test] public void LaterRoundsAreHarder()
        {
            var sim = Tank();
            int first = sim.ChomperHealth;
            sim.State.round = 1;
            Assert.Greater(sim.ChomperHealth, first);
            Assert.AreEqual(1, sim.EelPower);
            sim.State.round = 50;
            Assert.AreEqual(rules.ChomperHealth + rules.PowerHealth * rules.ThreatMax + AquariumSimulation.MostRoundHealth, sim.ChomperHealth, "but never without end");
        }
    }
}
