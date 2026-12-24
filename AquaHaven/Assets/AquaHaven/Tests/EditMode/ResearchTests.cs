using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Research by the real clock (#326).
    public sealed class ResearchTests
    {
        const long Now = 200000000;

        [Test] public void AnInvestigationTakesItsTimeAndWaitsToBeCollected()
        {
            var research = new Research(false);
            long whole = Research.Minutes[0] * 60;
            Assert.False(research.Collect(Now), "nothing was started");
            Assert.True(research.Start(Now));
            Assert.False(research.Start(Now), "one at a time");
            Assert.AreEqual(whole, research.Left(Now));
            Assert.False(research.Collect(Now + whole - 1));
            Assert.True(research.Ready(Now + whole));
            Assert.Zero(research.Done);
            Assert.True(research.Collect(Now + whole + 90 * 86400), "months later it is still there");
            Assert.AreEqual(1, research.Done);
            Assert.False(research.Running);
        }

        [Test] public void AWrongClockNeverMakesItLonger()
        {
            var research = new Research(false);
            long whole = Research.Minutes[0] * 60;
            research.Start(Now + 40L * 365 * 86400);
            Assert.AreEqual(whole, research.Left(Now), "the clock went back 40 years");
            Assert.AreEqual(whole - 60, research.Left(Now + 60));
            Assert.True(research.Ready(Now + whole));
        }

        [Test] public void ItEndsAfterTheLastOne()
        {
            var research = new Research(false);
            long now = Now;
            for (int i = 0; i < Research.Minutes.Length; i++)
            {
                Assert.True(research.Start(now));
                now += Research.Minutes[i] * 60L;
                Assert.True(research.Collect(now));
            }
            Assert.True(research.Complete);
            Assert.False(research.Start(now));
            Assert.Zero(research.Left(now));
            Assert.AreEqual((int)Study.Workshop + 1, Research.Minutes.Length, "each has its effect");
        }

        [Test] public void DurationsAreShort()
        {
            Assert.AreEqual("1 min", Research.Duration(1));
            Assert.AreEqual("20 min", Research.Duration(1200));
            Assert.AreEqual("3 h", Research.Duration(3 * 3600));
            Assert.AreEqual("7 h 5 min", Research.Duration(7 * 3600 + 5 * 60));
        }

        [Test] public void TheCountdownTicksInSeconds()
        {
            Assert.AreEqual("20:00", Research.Clock(1200));
            Assert.AreEqual("19:59", Research.Clock(1199));
            Assert.AreEqual("00:07", Research.Clock(7));
            Assert.AreEqual("24:00:00", Research.Clock(24 * 3600));
            Assert.AreEqual("2:05:09", Research.Clock(2 * 3600 + 5 * 60 + 9));
            Assert.AreEqual("00:00", Research.Clock(-3));
        }

        [Test] public void EachInvestigationCostsMoreThanTheLast()
        {
            Assert.AreEqual(Research.Minutes.Length, Research.Prices.Length);
            for (int i = 1; i < Research.Prices.Length; i++) Assert.Greater(Research.Prices[i], Research.Prices[i - 1]);
            Assert.AreEqual(Research.Prices[0], new Research(false).Price);
        }

        [Test] public void WhatIsFoundWorksInTheTank()
        {
            var rules = ScriptableObject.CreateInstance<CoveBalance>();
            var sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            Assert.AreEqual(rules.FloorLife, sim.CoinLife);
            float rest = sim.KeepsakeRest(Keepsake.Crown);
            sim.Studied = 1;
            Assert.AreEqual(rules.FloorLife * 1.5f, sim.CoinLife, .001f);
            Assert.False(sim.TulaHere);
            sim.Studied = Research.Minutes.Length;
            Assert.AreEqual(rest / 2, sim.KeepsakeRest(Keepsake.Crown));
            Assert.True(sim.TulaHere);
            Object.DestroyImmediate(rules);
        }

        [Test] public void TulaDigsUpPearlsAndCalmsTheFish()
        {
            var rules = ScriptableObject.CreateInstance<CoveBalance>();
            var sim = new AquariumSimulation(rules, null, Experiment.Ecosystem) { Studied = (int)Study.Tula + 1 };
            int found = 0;
            sim.TulaFound += _ => found++;
            for (int i = 0; i < 60 * 180; i++)
            {
                sim.State.fish[0].fullness = 1;
                sim.Tick();
                Assert.True(Mathf.Abs(sim.TulaPos.x) <= 7.6f && Mathf.Abs(sim.TulaPos.y) <= 3);
            }
            Assert.That(found, Is.InRange(2, 5), "in three minutes");
            Assert.True(sim.State.Valid());
            var fish = sim.State.fish[0];
            fish.pos = fish.goal = sim.TulaPos;
            fish.scared = 4;
            for (int i = 0; i < 60; i++) sim.Tick();
            Assert.Less(fish.scared, 2, "calm again much sooner");
            Object.DestroyImmediate(rules);
        }
    }
}
