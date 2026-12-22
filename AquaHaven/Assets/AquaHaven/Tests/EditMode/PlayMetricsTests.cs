using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Play data (#216): nothing is recorded without a yes or from before it, totals cover one stretch of play, and the
    // events match the list defined in the Unity Dashboard.
    public sealed class PlayMetricsTests
    {
        sealed class FakeTelemetry : ITelemetry
        {
            public readonly List<string> names = new List<string>();
            public readonly List<Dictionary<string, object>> events = new List<Dictionary<string, object>>();
            public int flushed;
            public ShareChoice Choice { get; set; }
            public AgeAnswer Age { get; private set; }
            public void AnswerAge(bool sixteenOrOver) => Age = sixteenOrOver ? AgeAnswer.SixteenOrOver : AgeAnswer.Under16;
            public void Choose(bool share) => Choice = share ? ShareChoice.Yes : ShareChoice.No;
            public void Flush() => flushed++;

            public void Record(string name, params (string key, object value)[] values)
            {
                var all = new Dictionary<string, object>();
                foreach (var (key, value) in values) all.Add(key, value);
                names.Add(name);
                events.Add(all);
            }

            public Dictionary<string, object> Last(string name) => events[names.LastIndexOf(name)];
        }

        CoveBalance rules;
        MissionList list;
        AquariumSimulation sim;
        FakeTelemetry telemetry;
        PlayMetrics metrics;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            list = ScriptableObject.CreateInstance<MissionList>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem, GameMode.Adventure) { Missions = list };
            sim.State.balance = 10000;
            telemetry = new FakeTelemetry();
            metrics = new PlayMetrics(telemetry, sim);
        }

        [TearDown] public void Cleanup()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(list);
        }

        void Buy()
        {
            Assert.True(sim.Buy());
            metrics.BoughtGoldie();
        }

        // The answer, what the game remembers about erasure, and what Unity's SDK does.
        [TestCase(ShareChoice.Unasked, 0, 0, false)]
        [TestCase(ShareChoice.No, 0, 0, false)]
        [TestCase(ShareChoice.Yes, 1, 0, true)]
        [TestCase(ShareChoice.No, 1, 0, true)]
        [TestCase(ShareChoice.No, 2, 1, true)]
        [TestCase(ShareChoice.No, 2, 2, false)]
        public void UnityStartsOnlyWhenSharingOrErasing(ShareChoice choice, int erasure, int unityStatus, bool starts) =>
            Assert.AreEqual(starts, UnityTelemetry.NeedsServices(choice, erasure, unityStatus));

        [TestCase(ShareChoice.Yes, AgeAnswer.SixteenOrOver, ShareChoice.Yes)]
        [TestCase(ShareChoice.No, AgeAnswer.SixteenOrOver, ShareChoice.No)]
        [TestCase(ShareChoice.Unasked, AgeAnswer.SixteenOrOver, ShareChoice.Unasked)]
        [TestCase(ShareChoice.Yes, AgeAnswer.Unasked, ShareChoice.Unasked)]
        [TestCase(ShareChoice.Yes, AgeAnswer.Under16, ShareChoice.No)]
        [TestCase(ShareChoice.Unasked, AgeAnswer.Under16, ShareChoice.No)]
        public void AYesHoldsOnlyFrom16(ShareChoice saved, AgeAnswer age, ShareChoice allowed) =>
            Assert.AreEqual(allowed, UnityTelemetry.Allowed(saved, age));

        [TestCase(ShareChoice.Unasked)]
        [TestCase(ShareChoice.No)]
        public void NothingIsRecordedWithoutAYes(ShareChoice choice)
        {
            telemetry.Choice = choice;
            metrics.Playing();
            Buy();
            Buy();
            sim.Tick();
            metrics.Bought("Lumi", 1);
            metrics.Leave("hidden");
            Assert.IsEmpty(telemetry.names);
            Assert.Zero(telemetry.flushed);
        }

        [Test] public void PlayFromBeforeTheYesIsLeftOut()
        {
            telemetry.Choice = ShareChoice.No;
            metrics.Playing();
            Buy();
            telemetry.Choice = ShareChoice.Yes;
            metrics.Playing();
            Buy();
            metrics.Leave("home");
            Assert.AreEqual(1, telemetry.Last("tankLeft")["fishBought"], "only the Goldie bought after the yes");
        }

        [Test] public void StoppingDropsTheStretchInProgress()
        {
            telemetry.Choice = ShareChoice.Yes;
            metrics.Playing();
            telemetry.Choice = ShareChoice.No;
            Buy();
            Buy();
            sim.Tick();
            metrics.Leave("hidden");
            CollectionAssert.AreEqual(new[] { "tankStarted" }, telemetry.names);
        }

        [Test] public void AStretchOfPlayStartsOnceAndEndsWithItsTotals()
        {
            telemetry.Choice = ShareChoice.Yes;
            metrics.Playing();
            metrics.Playing();
            CollectionAssert.AreEqual(new[] { "tankStarted" }, telemetry.names);
            Assert.AreEqual("Adventure", telemetry.Last("tankStarted")["tank"]);
            Buy();
            for (int i = 0; i < 120; i++) sim.Tick();
            metrics.Leave("hidden");
            metrics.Leave("closed");
            CollectionAssert.AreEqual(new[] { "tankStarted", "goldieBought", "tankLeft" }, telemetry.names, "a stretch ends once");
            var left = telemetry.Last("tankLeft");
            Assert.AreEqual("hidden", left["reason"]);
            Assert.AreEqual(1, left["fishBought"]);
            Assert.AreEqual(2, left["fishCount"]);
            Assert.AreEqual(2, left["playSeconds"]);
            Assert.AreEqual(1, telemetry.flushed);
            metrics.Playing();
            metrics.Leave("home");
            Assert.AreEqual(0, telemetry.Last("tankLeft")["fishBought"], "totals start again");
        }

        [Test] public void GoalsAndLossesAreReported()
        {
            telemetry.Choice = ShareChoice.Yes;
            metrics.Playing();
            Buy();
            Buy();
            sim.Tick();
            var goal = telemetry.Last("goalCompleted");
            Assert.AreEqual(1, goal["goal"]);
            Assert.AreEqual(1, goal["goalsDone"]);
            foreach (var fish in sim.State.fish)
            {
                fish.fullness = 0;
                fish.empty = 100000;
            }
            sim.State.balance = 0;
            for (int i = 0; i < 6000 && !telemetry.names.Contains("tankFinished"); i++) sim.Tick();
            var loss = telemetry.Last("goldieLost");
            Assert.AreEqual("starved", loss["reason"]);
            Assert.AreEqual(1, loss["fishStage"]);
            Assert.AreEqual("none", loss["enemy"]);
            Assert.AreEqual(3, telemetry.names.FindAll(n => n == "goldieLost").Count);
            Assert.AreEqual("noFish", telemetry.Last("tankFinished")["result"]);
            metrics.Leave("restarted");
            Assert.AreEqual(3, telemetry.Last("tankLeft")["fishLost"]);
        }

        [Test] public void PurchasesSayWhatIsLeftToSpend()
        {
            telemetry.Choice = ShareChoice.Yes;
            metrics.Playing();
            Buy();
            var goldie = telemetry.Last("goldieBought");
            Assert.AreEqual(2, goldie["fishCount"]);
            Assert.AreEqual(sim.State.balance, goldie["balance"]);
            metrics.Bought("Koro", 1);
            var bought = telemetry.Last("itemBought");
            Assert.AreEqual("Koro", bought["boughtItem"]);
            Assert.False(bought.ContainsKey("item"), "Unity keeps this name for an object and rejects text in it");
        }

        [Test] public void TotalsCoverMissedCoinsFoodAndTreasure()
        {
            telemetry.Choice = ShareChoice.Yes;
            sim.State.earned = 500;
            sim.State.koroPickups = 7;
            sim.State.treasures = 2;
            metrics.Playing();
            sim.State.coins[0] = new Drop { active = true, pickupId = 900, pos = new Vector2(7, -3), age = 10, floor = 1000 };
            sim.State.coins[1] = new Drop { active = true, pickupId = 901, pos = new Vector2(-7, 2) };
            Assert.True(sim.TryCollect(1, 901));
            sim.State.food[0] = new Drop { active = true, pos = new Vector2(7, -3), age = 1000 };
            sim.State.treasure = new Drop { active = true, pos = new Vector2(7, -3), floor = 1000 };
            sim.State.fish[0].fullness = 1;
            sim.Tick();
            metrics.Leave("home");
            var left = telemetry.Last("tankLeft");
            Assert.AreEqual(1, left["coins"]);
            Assert.AreEqual(rules.Value, left["coinsEarned"], "only what this stretch earned");
            Assert.AreEqual(1, left["coinsMissed"]);
            Assert.AreEqual(1, left["foodWasted"]);
            Assert.AreEqual(0, left["koroCoins"]);
            Assert.AreEqual(0, left["treasures"]);
            Assert.AreEqual(1, left["treasuresMissed"]);
            Assert.AreEqual(0, left["hungryFish"]);
            Assert.AreEqual("none", left["enemy"]);
        }

        [Test] public void AVisitReportsItsFight()
        {
            telemetry.Choice = ShareChoice.Yes;
            sim.EncountersEnabled = true;
            var chomper = sim.State.chomper;
            chomper.count = 1;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Warning, chomper.Phase);
            metrics.Playing();
            metrics.Leave("hidden");
            Assert.AreEqual("Chomper", telemetry.Last("tankLeft")["enemy"], "who was there when the player left");
            metrics.Playing();
            for (int i = 0; i < 6000 && chomper.Phase != ChomperPhase.Active; i++) sim.Tick();
            int needed = chomper.health;
            sim.State.coins[5] = new Drop { active = true, pickupId = 902, pos = chomper.pos, age = 100 };
            sim.Tick();
            for (int i = 0; i < 6000 && chomper.Phase == ChomperPhase.Active; i++)
            {
                sim.HitChomper(chomper.pos);
                sim.Tick();
            }
            var visit = telemetry.Last("enemyVisit");
            Assert.AreEqual("Chomper", visit["enemy"]);
            Assert.AreEqual(true, visit["beaten"]);
            Assert.AreEqual(needed, visit["hits"]);
            Assert.AreEqual(0, visit["misses"]);
            Assert.AreEqual(1, visit["coinsStolen"]);
            Assert.AreEqual(false, visit["blooOwned"]);
        }

        // Unity drops events and parameters it has no definition for, so the written list must stay complete.
        [Test] public void EveryEventIsInTheDocumentedList()
        {
            telemetry.Choice = ShareChoice.Yes;
            GoalsAndLossesAreReported();
            metrics.Playing();
            metrics.Bought("Reef", 2);
            string documented = File.ReadAllText(Path.GetFullPath("../Documentation/TELEMETRY.md"));
            for (int i = 0; i < telemetry.names.Count; i++)
            {
                StringAssert.Contains($"`{telemetry.names[i]}`", documented);
                foreach (var key in telemetry.events[i].Keys) StringAssert.Contains($"`{key}`", documented);
            }
            foreach (var name in new[] { "enemyVisit", "hits", "misses", "coinsStolen", "blooOwned" })
                StringAssert.Contains($"`{name}`", documented);
        }

        // On a linked project this old module sent phone details at launch, before the player had answered.
        [Test] public void TheOldAnalyticsModuleStaysOut() => StringAssert.DoesNotContain(
            "com.unity.modules.unityanalytics", File.ReadAllText(Path.GetFullPath("Packages/manifest.json")));

        // Engine diagnostics are sent from launch whatever the player answers, so they stay off (#216).
        [Test] public void EngineDiagnosticsStayOff()
        {
            string settings = File.ReadAllText(Path.GetFullPath("ProjectSettings/UnityConnectSettings.asset"));
            StringAssert.Contains("m_EngineDiagnosticsEnabled: 0", settings);
            StringAssert.Contains("m_EnableCloudDiagnosticsReporting: 0", settings);
        }
    }
}
