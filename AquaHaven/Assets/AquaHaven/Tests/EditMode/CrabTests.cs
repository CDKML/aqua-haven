using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // The shell gate's passage and Reefcrab (#196): when Koro takes it, what he shuts and how his grip is broken.
    public sealed class CrabTests
    {
        CoveBalance rules;

        [SetUp] public void Init() => rules = ScriptableObject.CreateInstance<CoveBalance>();
        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        AquariumSimulation New(GameMode mode = GameMode.Kingdom, TankState saved = null)
        {
            var sim = new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode) { EncountersEnabled = true };
            if (saved != null) return sim;
            sim.State.koro = true;
            sim.State.reefLevel = AquariumSimulation.ReefStageCount;
            sim.State.koroPassages = 1;
            sim.State.chomper.count = 1;
            sim.State.chomper.nextIn = 1e6f;
            return sim;
        }

        static void Run(AquariumSimulation sim, float seconds)
        {
            for (int i = 0; i < Mathf.CeilToInt(seconds * 60); i++) sim.Tick();
        }

        // Keeps the fish fed, so long waits do not starve it.
        static void RunTo(AquariumSimulation sim, CrabPhase phase)
        {
            for (int i = 0; i < 60 * 120 && sim.Crab.Phase != phase; i++)
            {
                foreach (var fish in sim.State.fish) fish.fullness = 1;
                sim.Tick();
            }
            Assert.AreEqual(phase, sim.Crab.Phase);
        }

        // Seconds Koro takes to fetch a landed coin.
        static float Fetch(AquariumSimulation sim, float from, float to)
        {
            sim.State.koroX = from;
            sim.State.cooldownTicks = 0;
            for (int i = 0; i < sim.State.coins.Length; i++) sim.State.coins[i].active = false;
            sim.State.coins[0] = new Drop { active = true, pickupId = ++sim.State.lastPickup, pos = new Vector2(to, -3), floor = .1f, age = 5 };
            int picked = sim.State.koroPickups;
            for (int i = 1; i < 60 * 9; i++)
            {
                sim.Tick();
                if (sim.State.koroPickups > picked) return i / 60f;
            }
            Assert.Fail("never fetched");
            return 0;
        }

        [Test] public void TheRestoredGateIsAShortcutForKoro()
        {
            var sim = New();
            sim.State.koroPassages = 0;
            float quick = Fetch(sim, sim.MosaicDoor, sim.GateDoor);
            Assert.AreEqual(1, sim.State.koroPassages);
            Assert.Less(Fetch(sim, sim.GateDoor, sim.MosaicDoor), 1, "and back");
            Assert.AreEqual(2, sim.State.koroPassages);
            sim.State.crab.phase = (int)CrabPhase.Gripping;
            float slow = Fetch(sim, sim.MosaicDoor, sim.GateDoor);
            Assert.AreEqual(2, sim.State.koroPassages, "shut while he holds it");
            Assert.Less(quick, slow * .6f);
        }

        [Test] public void KoroWalksWhenThatIsQuicker()
        {
            var sim = New();
            Fetch(sim, 0, 2);
            Assert.AreEqual(1, sim.State.koroPassages);
            foreach (var mode in new[] { GameMode.Cove, GameMode.Adventure, GameMode.Forest })
            {
                sim = New(mode);
                Fetch(sim, sim.MosaicDoor, sim.GateDoor);
                Assert.AreEqual(1, sim.State.koroPassages, mode + " has no gate");
            }
            sim = New();
            sim.State.reefLevel = 2;
            Fetch(sim, sim.MosaicDoor, sim.GateDoor);
            Assert.AreEqual(1, sim.State.koroPassages, "the gate is still in ruins");
        }

        [Test] public void ComesOnceKoroHasUsedTheShortcut()
        {
            var sim = New();
            sim.State.koroPassages = 0;
            Run(sim, rules.CrabFirst + 5);
            Assert.AreEqual(CrabPhase.Idle, sim.Crab.Phase);
            sim.State.koroPassages = 1;
            Run(sim, rules.CrabFirst - 1);
            Assert.AreEqual(CrabPhase.Idle, sim.Crab.Phase);
            Run(sim, 2);
            Assert.AreEqual(CrabPhase.Approaching, sim.Crab.Phase);
            Assert.True(sim.ShortcutOpen);
            RunTo(sim, CrabPhase.Gripping);
            Assert.False(sim.ShortcutOpen);
        }

        [Test] public void LeftAloneHeLetsGoAndHarmsNothing()
        {
            var sim = New();
            RunTo(sim, CrabPhase.Gripping);
            int coins = sim.State.balance;
            Run(sim, rules.CrabHold - .1f);
            Assert.AreEqual(CrabPhase.Gripping, sim.Crab.Phase);
            Run(sim, .2f);
            Assert.AreEqual(CrabPhase.Leaving, sim.Crab.Phase);
            Assert.False(sim.Crab.beaten);
            Assert.True(sim.ShortcutOpen);
            RunTo(sim, CrabPhase.Idle);
            Assert.AreEqual(1, sim.Crab.count);
            Assert.That(sim.Crab.nextIn, Is.InRange(rules.CrabGap(0), rules.CrabGap(1)));
            Assert.AreEqual(1, sim.State.fish.Count);
            Assert.GreaterOrEqual(sim.State.balance, coins);
            Assert.AreEqual(AquariumSimulation.ReefStageCount, sim.ReefStages);
        }

        [Test] public void OneClawAloneGrabsAgain()
        {
            var sim = New();
            RunTo(sim, CrabPhase.Gripping);
            Assert.True(sim.HitCrab(sim.CrabClaw(1)));
            Assert.False(sim.Crab.RightHolds);
            Assert.True(sim.Crab.LeftHolds);
            for (int i = 0; i < 5; i++) Assert.True(sim.HitCrab(sim.CrabClaw(1)), "mashing it changes nothing");
            Run(sim, rules.CrabRegrab(0) + .05f);
            Assert.True(sim.Crab.RightHolds);
            Assert.AreEqual(0, sim.Crab.broken);
        }

        [Test] public void BreakingHisGripOftenEnoughDrivesHimOff([Values(-1, 1)] int first)
        {
            var sim = New();
            RunTo(sim, CrabPhase.Gripping);
            float wait = 10;
            for (int grip = 0; grip < rules.CrabGrips; grip++)
            {
                Assert.AreEqual(CrabPhase.Gripping, sim.Crab.Phase);
                Assert.Less(rules.CrabRegrab(grip), wait, "each time he is quicker");
                wait = rules.CrabRegrab(grip);
                Assert.True(sim.HitCrab(sim.CrabClaw(first)));
                Run(sim, .3f);
                Assert.True(sim.HitCrab(sim.CrabClaw(-first)));
                Assert.AreEqual(grip + 1, sim.Crab.broken);
                if (grip < rules.CrabGrips - 1) Run(sim, rules.CrabStagger + .05f);
            }
            Assert.AreEqual(CrabPhase.Leaving, sim.Crab.Phase);
            Assert.True(sim.Crab.beaten);
            Assert.True(sim.ShortcutOpen);
            Assert.True(sim.HitCrab(sim.CrabPos), "one tap too many is still not a meal");
            RunTo(sim, CrabPhase.Approaching);
            Assert.AreEqual(0, sim.Crab.broken, "the next visit starts over");
            Assert.False(sim.Crab.beaten);
        }

        [Test] public void OnlyTheClawsCountAndOnlyOnTheGate()
        {
            var sim = New();
            int glances = 0, hits = 0;
            sim.CrabGlanced += () => glances++;
            sim.CrabHit += () => hits++;
            Assert.False(sim.HitCrab(sim.GateAt), "nobody there");
            RunTo(sim, CrabPhase.Approaching);
            Run(sim, 1);
            Assert.True(sim.HitCrab(sim.CrabClaw(1)));
            RunTo(sim, CrabPhase.Gripping);
            Assert.True(sim.HitCrab(sim.CrabPos));
            Assert.False(sim.HitCrab(sim.CrabPos + Vector2.left * 4));
            Assert.AreEqual(2, glances);
            Assert.AreEqual(0, hits);
        }

        [Test] public void OneVisitorAtATime()
        {
            var sim = New();
            RunTo(sim, CrabPhase.Approaching);
            sim.State.chomper.nextIn = 0;
            Run(sim, 1);
            Assert.AreEqual(ChomperPhase.Idle, sim.Chomper.Phase);
            RunTo(sim, CrabPhase.Idle);
            Run(sim, .1f);
            Assert.AreEqual(ChomperPhase.Warning, sim.Chomper.Phase);
            sim.Crab.nextIn = 0;
            Run(sim, 1);
            Assert.AreEqual(CrabPhase.Idle, sim.Crab.Phase, "he waits for Chomper");
        }

        [Test] public void ASaveMidVisitResumesTheSame()
        {
            var sim = New();
            RunTo(sim, CrabPhase.Gripping);
            sim.HitCrab(sim.CrabClaw(-1));
            Run(sim, .2f);
            var loaded = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(sim.State));
            Assert.True(loaded.Valid());
            var again = New(GameMode.Kingdom, loaded);
            Run(sim, 5);
            Run(again, 5);
            Assert.AreEqual(JsonUtility.ToJson(sim.State.crab), JsonUtility.ToJson(again.State.crab));
            loaded.crab.phase = 9;
            Assert.False(loaded.Valid());
            Assert.True(JsonUtility.FromJson<TankState>("{\"version\":1}").crab.Valid(), "older saves have no crab");
        }
    }
}
