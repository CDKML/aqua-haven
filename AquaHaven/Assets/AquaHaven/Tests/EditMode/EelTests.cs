using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Eelshade (#179): when it comes, what it pauses, how taps free Lumi, and that a save mid-visit resumes.
    public sealed class EelTests
    {
        CoveBalance rules;

        [SetUp] public void Init() => rules = ScriptableObject.CreateInstance<CoveBalance>();
        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        AquariumSimulation New(GameMode mode = GameMode.Forest, TankState saved = null)
        {
            var sim = new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode) { EncountersEnabled = true };
            if (saved != null) return sim;
            sim.State.lumi = sim.State.linkSeen = true;
            // Chomper stays away unless a test wants him.
            sim.State.chomper.count = 1;
            sim.State.chomper.nextIn = 1e6f;
            return sim;
        }

        static void Run(AquariumSimulation sim, float seconds)
        {
            for (int i = 0; i < Mathf.CeilToInt(seconds * 60); i++) sim.Tick();
        }

        static void RunTo(AquariumSimulation sim, EelPhase phase)
        {
            for (int i = 0; i < 60 * 120 && sim.Eel.Phase != phase; i++) sim.Tick();
            Assert.AreEqual(phase, sim.Eel.Phase);
        }

        [Test] public void ComesOnlyToTheForestOnceLumisGlowIsKnown()
        {
            var cove = New(GameMode.Adventure);
            Run(cove, rules.EelFirst + 5);
            Assert.AreEqual(EelPhase.Idle, cove.Eel.Phase, "the Cove has no eel");
            var early = New();
            early.State.linkSeen = false;
            Run(early, rules.EelFirst + 5);
            Assert.AreEqual(EelPhase.Idle, early.Eel.Phase, "no link seen yet");
            var sim = New();
            Run(sim, rules.EelFirst - 1);
            Assert.AreEqual(EelPhase.Idle, sim.Eel.Phase);
            Run(sim, 2);
            Assert.AreEqual(EelPhase.Approaching, sim.Eel.Phase);
        }

        [Test] public void CoilingPausesOnlyLumisBonus()
        {
            var sim = New();
            var fish = sim.State.fish[0];
            fish.stage = 1;
            RunTo(sim, EelPhase.Approaching);
            void Settle()
            {
                fish.pos = fish.goal = sim.State.lumiPos;
                fish.fullness = 1;
                sim.Tick();
            }
            Settle();
            Assert.Greater(fish.boost, 0, "still boosted while it swims in");
            RunTo(sim, EelPhase.Coiled);
            Settle();
            Assert.True(sim.LumiCaught);
            Assert.AreEqual(0, fish.boost);
            float before = fish.production;
            Settle();
            Assert.AreEqual(AquariumSimulation.Step, fish.production - before, 1e-4f, "ordinary production goes on");
            RunTo(sim, EelPhase.Leaving);
            Settle();
            Assert.False(sim.LumiCaught);
            Assert.Greater(fish.boost, 0, "the bonus is back");
            Assert.AreEqual(1, sim.State.fish.Count);
        }

        [Test] public void LeftAloneItLetsGoAndComesBackLater()
        {
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            Run(sim, rules.EelHold - .1f);
            Assert.AreEqual(EelPhase.Coiled, sim.Eel.Phase);
            Run(sim, .2f);
            Assert.AreEqual(EelPhase.Leaving, sim.Eel.Phase);
            Assert.False(sim.Eel.DrivenOff);
            RunTo(sim, EelPhase.Idle);
            Assert.AreEqual(1, sim.Eel.count);
            Assert.That(sim.Eel.nextIn, Is.InRange(rules.EelGap(0), rules.EelGap(1)));
            RunTo(sim, EelPhase.Approaching);
        }

        [Test] public void TwoTapsFreeLumi()
        {
            var sim = New();
            int hits = 0;
            sim.EelHit += () => hits++;
            RunTo(sim, EelPhase.Coiled);
            Assert.False(sim.HitEel(sim.Eel.pos + Vector2.right * (rules.EelHitRadius + .1f)), "a tap beside it is a miss");
            Assert.True(sim.HitEel(sim.Eel.pos));
            Assert.True(sim.LumiCaught, "the first tap only loosens it");
            Assert.True(sim.HitEel(sim.Eel.pos));
            Assert.False(sim.LumiCaught);
            Assert.True(sim.Eel.DrivenOff);
            Assert.True(sim.HitEel(sim.Eel.pos), "one tap too many is still not a meal");
            Assert.AreEqual(2, hits);
            Run(sim, .6f);
            Assert.False(sim.HitEel(sim.Eel.pos));
        }

        [Test] public void TapsOnTheWayInKeepItOffLumi()
        {
            var sim = New();
            bool caught = false;
            sim.EelChanged += (_, to) => caught |= to == EelPhase.Coiled;
            RunTo(sim, EelPhase.Approaching);
            Run(sim, rules.EelApproach * .5f);
            sim.HitEel(sim.Eel.pos);
            sim.HitEel(sim.Eel.pos);
            RunTo(sim, EelPhase.Idle);
            Assert.False(caught);
        }

        // #183: it pulls up beside Lumi, draws back, then covers the gap in a blink; taps count throughout.
        [Test] public void WindsUpBesideLumiBeforeItStrikes()
        {
            var sim = New();
            RunTo(sim, EelPhase.Approaching);
            float Gap() => (sim.Eel.pos - sim.State.lumiPos).magnitude;
            Run(sim, rules.EelApproach - rules.EelWindup - .2f);
            Assert.AreEqual(0, sim.EelWindup, "still swimming in");
            Run(sim, .25f);
            Assert.Greater(sim.EelWindup, 0);
            float arrived = Gap();
            Assert.Greater(arrived, 1.5f, "it stops short of her");
            Run(sim, rules.EelWindup * .65f);
            float drawn = Gap();
            Assert.Greater(drawn, arrived + .3f, "it draws back");
            Assert.False(sim.LumiCaught);
            float last = drawn, step = 0;
            for (int i = 0; i < 60 && sim.Eel.Phase == EelPhase.Approaching; i++)
            {
                sim.Tick();
                step = Mathf.Max(step, last - Gap());
                last = Gap();
            }
            Assert.AreEqual(EelPhase.Coiled, sim.Eel.Phase);
            Assert.AreEqual(0, last, 1e-3f);
            Assert.Less(step, 1, "a dart, not a jump");
            Assert.AreEqual(0, sim.EelWindup);
        }

        [Test] public void TapsDuringTheWindupStopTheStrike()
        {
            var sim = New();
            RunTo(sim, EelPhase.Approaching);
            Run(sim, rules.EelApproach - rules.EelWindup * .5f);
            Assert.True(sim.HitEel(sim.Eel.pos));
            Assert.True(sim.HitEel(sim.Eel.pos));
            Assert.AreEqual(EelPhase.Leaving, sim.Eel.Phase);
            Assert.AreEqual(0, sim.EelWindup);
            Assert.False(sim.LumiCaught);
        }

        [Test] public void OneVisitorAtATime()
        {
            var sim = New();
            sim.State.chomper.phase = (int)ChomperPhase.Active;
            sim.State.chomper.health = 8;
            Run(sim, rules.EelFirst + 5);
            Assert.AreEqual(EelPhase.Idle, sim.Eel.Phase, "Chomper is here");
            sim = New();
            RunTo(sim, EelPhase.Approaching);
            sim.State.chomper.nextIn = 0;
            Run(sim, 1);
            Assert.AreEqual(ChomperPhase.Idle, sim.Chomper.Phase, "Chomper waits for the eel");
            RunTo(sim, EelPhase.Idle);
            Run(sim, .1f);
            Assert.AreEqual(ChomperPhase.Warning, sim.Chomper.Phase);
        }

        [Test] public void ASaveMidVisitResumesTheSame()
        {
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            Run(sim, 1);
            string json = JsonUtility.ToJson(sim.State);
            var loaded = JsonUtility.FromJson<TankState>(json);
            Assert.True(loaded.Valid());
            var again = New(GameMode.Forest, loaded);
            Run(sim, 5);
            Run(again, 5);
            Assert.AreEqual(JsonUtility.ToJson(sim.State.eel), JsonUtility.ToJson(again.State.eel));
            loaded.eel.phase = 9;
            Assert.False(loaded.Valid());
            Assert.True(JsonUtility.FromJson<TankState>("{\"version\":1}").eel.Valid(), "older saves have no eel");
        }
    }
}
