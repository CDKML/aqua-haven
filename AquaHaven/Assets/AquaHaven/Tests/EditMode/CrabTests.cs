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

        // Drives him off with well-timed taps, rescuing whatever he holds on the way.
        static void Beat(AquariumSimulation sim)
        {
            for (int i = 0; i < 60 * 30 && sim.Crab.Phase == CrabPhase.Gripping; i++)
            {
                sim.HitCrab(sim.CrabClaw(-1));
                sim.HitCrab(sim.CrabClaw(1));
                sim.Tick();
            }
            Assert.True(sim.Crab.beaten);
        }

        // He holds the gate and has just grabbed the only Goldie with the chosen claw.
        AquariumSimulation Grab(int side, out Goldie fish)
        {
            var sim = New();
            RunTo(sim, CrabPhase.Gripping);
            fish = sim.State.fish[0];
            sim.Crab.grabIn = 0;
            fish.fullness = 1;
            fish.pos = fish.goal = new Vector2(Mathf.Min(8, sim.GateAt.x + side * .5f), sim.GateAt.y);
            sim.Tick();
            Assert.AreEqual(fish.id, sim.Crab.held);
            Assert.AreEqual(side, sim.Crab.heldBy);
            return sim;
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
            sim.State.reefLevel = 1;
            Fetch(sim, sim.MosaicDoor, sim.GateDoor);
            Assert.AreEqual(1, sim.State.koroPassages, "the mosaic is still in ruins");
            sim.State.reefLevel = 2;
            Fetch(sim, sim.MosaicDoor, sim.GateDoor);
            Assert.AreEqual(2, sim.State.koroPassages, "gate and mosaic make the shortcut");
        }

        [Test] public void ComesSoonAfterTheGateIsRestored()
        {
            var sim = New();
            sim.State.koroPassages = 0;
            sim.State.reefLevel = 0;
            Run(sim, rules.CrabFirst + 5);
            Assert.AreEqual(CrabPhase.Idle, sim.Crab.Phase, "nothing to grab in the ruins");
            sim.State.reefLevel = 1;
            Run(sim, rules.CrabFirst - 1);
            Assert.AreEqual(CrabPhase.Idle, sim.Crab.Phase);
            Run(sim, 2);
            Assert.AreEqual(CrabPhase.Approaching, sim.Crab.Phase);
            float first = sim.CrabCrush;
            sim.Crab.count = 1;
            Assert.Greater(first, 1.5f * sim.CrabCrush, "more time to free a Goldie on his first visit");
            sim.State.reefLevel = 2;
            Assert.True(sim.ShortcutOpen);
            RunTo(sim, CrabPhase.Gripping);
            Assert.False(sim.ShortcutOpen);
        }

        [Test] public void HeStaysUntilBeaten()
        {
            var sim = New();
            RunTo(sim, CrabPhase.Gripping);
            for (int i = 0; i < 60 * 180; i++)
            {
                foreach (var f in sim.State.fish) { f.fullness = 1; f.pos = f.goal = new Vector2(-6, 0); }
                sim.Tick();
            }
            Assert.AreEqual(CrabPhase.Gripping, sim.Crab.Phase);
            Assert.AreEqual(1, sim.State.fish.Count, "out of reach, out of danger");
            Beat(sim);
            Assert.True(sim.ShortcutOpen);
            RunTo(sim, CrabPhase.Idle);
            Assert.AreEqual(1, sim.Crab.count);
            Assert.That(sim.Crab.nextIn, Is.InRange(rules.CrabGap(0), rules.CrabGap(1)));
            Assert.AreEqual(AquariumSimulation.ReefStageCount, sim.ReefStages);
        }

        [Test] public void AGrabbedGoldieIsFreedByHittingThatClaw([Values(-1, 1)] int side)
        {
            var sim = Grab(side, out var fish);
            int freed = 0, lost = 0;
            sim.CrabFreed += _ => freed++;
            sim.Crushed += _ => lost++;
            Run(sim, 1);
            Assert.Less(Vector2.Distance(fish.pos, sim.CrabClaw(side)), 1, "it is in the claw");
            for (int i = 1; i < rules.CrabPry; i++) Assert.True(sim.HitCrab(sim.CrabClaw(side)));
            Assert.AreEqual(fish.id, sim.Crab.held, "not enough yet");
            Assert.True(side < 0 ? sim.Crab.LeftHolds : sim.Crab.RightHolds);
            Assert.True(sim.HitCrab(sim.CrabClaw(side)));
            Assert.AreEqual(1, freed);
            Assert.AreEqual(0, sim.Crab.held);
            Assert.False(side < 0 ? sim.Crab.LeftHolds : sim.Crab.RightHolds, "that claw is loose, so the other one comes next");
            Run(sim, rules.CrabGrabRest - .1f);
            Assert.AreEqual(0, sim.Crab.held);
            Assert.Greater(Vector2.Distance(fish.pos, sim.CrabPos), rules.CrabReach, "it gets clear before he reaches again");
            Assert.AreEqual(0, lost);
        }

        [Test] public void TooSlowAndTheGoldieIsLost()
        {
            var sim = Grab(-1, out var fish);
            for (int i = 0; i < 3; i++)
                sim.State.fish.Add(new Goldie { id = i + 2, pos = new Vector2(-6, 0), goal = new Vector2(-6, 0), fullness = 1 });
            int lost = 0, starved = 0;
            sim.Crushed += f => { lost++; Assert.AreEqual(1, f.id); };
            sim.Starved += _ => starved++;
            for (int i = 1; i < rules.CrabPry; i++) sim.HitCrab(sim.CrabClaw(-1));
            sim.HitCrab(sim.CrabClaw(1));
            Run(sim, sim.CrabCrush - .1f);
            Assert.AreEqual(4, sim.State.fish.Count);
            Run(sim, .2f);
            Assert.AreEqual(1, lost);
            Assert.AreEqual(0, starved);
            Assert.AreEqual(3, sim.State.fish.Count);
            Assert.False(sim.State.fish.Contains(fish));
            Assert.AreEqual(0, sim.Crab.held);
            Assert.True(sim.State.Valid());
        }

        [Test] public void FavouritesAndLooseClawsAreSafe()
        {
            var sim = New();
            RunTo(sim, CrabPhase.Gripping);
            var fish = sim.State.fish[0];
            fish.pos = fish.goal = sim.GateAt;
            sim.Crab.grabIn = 0;
            fish.persistent = true;
            sim.Tick();
            Assert.AreEqual(0, sim.Crab.held);
            fish.persistent = false;
            sim.Crab.left = sim.Crab.right = 1;
            sim.Tick();
            Assert.AreEqual(0, sim.Crab.held);
        }

        // Another fish starving meanwhile shifts the ids; he must keep the same Goldie.
        [Test] public void HeKeepsHoldOfTheSameGoldie()
        {
            var sim = Grab(-1, out var fish);
            sim.State.fish.Insert(0, new Goldie { id = 1, pos = new Vector2(-6, 0), goal = new Vector2(-6, 0), fullness = 0, empty = 1e5f });
            fish.id = 2;
            sim.Crab.held = 2;
            Run(sim, .1f);
            Assert.AreEqual(1, sim.State.fish.Count);
            Assert.AreEqual(1, sim.Crab.held);
            Assert.AreSame(fish, sim.State.fish[0]);
        }

        // A busy tank left alone: he catches often enough to matter, but not at once.
        [Test] public void AFullTankIsInRealDanger()
        {
            var sim = New();
            for (int i = 0; i < 7; i++)
                sim.State.fish.Add(new Goldie { id = i + 2, pos = new Vector2(i - 5, 0), goal = new Vector2(i - 5, 1) });
            RunTo(sim, CrabPhase.Gripping);
            int lost = 0;
            float first = 0;
            sim.Crushed += _ => lost++;
            for (int i = 1; i <= 3600; i++)
            {
                foreach (var f in sim.State.fish) f.fullness = 1;
                sim.Tick();
                if (first == 0 && sim.Crab.held > 0) first = i / 60f;
            }
            Debug.Log($"[CrabDanger] first grab after {first:0.0} s, {lost} of 8 lost in a minute");
            Assert.That(first, Is.InRange(rules.CrabGrabRest - .1f, 25));
            Assert.That(lost, Is.InRange(1, 7));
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
            RunTo(sim, CrabPhase.Gripping);
            Beat(sim);
            RunTo(sim, CrabPhase.Idle);
            Run(sim, .1f);
            Assert.AreEqual(ChomperPhase.Warning, sim.Chomper.Phase);
            sim.Crab.nextIn = 0;
            Run(sim, 1);
            Assert.AreEqual(CrabPhase.Idle, sim.Crab.Phase, "he waits for Chomper");
        }

        [Test] public void ASaveMidVisitResumesTheSame()
        {
            var sim = Grab(-1, out _);
            sim.HitCrab(sim.CrabClaw(-1));
            Run(sim, .2f);
            Assert.Greater(sim.Crab.held, 0);
            var loaded = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(sim.State));
            Assert.True(loaded.Valid());
            var again = New(GameMode.Kingdom, loaded);
            Run(sim, 5);
            Run(again, 5);
            Assert.AreEqual(JsonUtility.ToJson(sim.State.crab), JsonUtility.ToJson(again.State.crab));
            Assert.True(loaded.Valid());
            loaded.crab.held = 9;
            Assert.False(loaded.Valid());
            loaded.crab.held = 0;
            loaded.crab.phase = 9;
            Assert.False(loaded.Valid());
            Assert.True(JsonUtility.FromJson<TankState>("{\"version\":1}").crab.Valid(0), "older saves have no crab");
        }
    }
}
