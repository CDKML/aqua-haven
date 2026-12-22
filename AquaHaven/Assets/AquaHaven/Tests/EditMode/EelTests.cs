using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Eelshade (#179, #200): when it comes, what it pauses, how well-timed taps free Lumi, and that a save resumes.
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

        // Waits until the marker is inside the arc, or well clear of it, then taps the eel.
        void Tap(AquariumSimulation sim, bool inside)
        {
            for (int i = 0; i < 60 * 10; i++)
            {
                float off = Mathf.Abs(Mathf.DeltaAngle(sim.Eel.angle, sim.Eel.arcAt));
                if (sim.Eel.cooldown <= 0 && (inside ? off < sim.EelArc * .4f : off > sim.EelArc * .5f + 20)) break;
                sim.Tick();
            }
            Assert.AreEqual(inside, sim.EelInArc);
            Assert.True(sim.HitEel(sim.Eel.pos));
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
            for (int i = 0; i < rules.EelHits; i++) Tap(sim, true);
            Settle();
            Assert.False(sim.LumiCaught);
            Assert.Greater(fish.boost, 0, "the bonus is back");
            Assert.AreEqual(1, sim.State.fish.Count);
        }

        [Test] public void WellTimedTapsFreeLumiAndTheArcShrinks()
        {
            var sim = New();
            int hits = 0;
            sim.EelHit += () => hits++;
            RunTo(sim, EelPhase.Coiled);
            Assert.False(sim.HitEel(sim.Eel.pos + Vector2.right * (rules.EelTapRadius + .1f)), "a tap beside the ring is a miss");
            float arc = 361, speed = 0;
            for (int i = 0; i < rules.EelHits; i++)
            {
                Assert.True(sim.LumiCaught, "it hangs on until the last hit");
                Assert.Less(sim.EelArc, arc);
                Assert.GreaterOrEqual(rules.EelSpin(i), speed);
                arc = sim.EelArc;
                speed = rules.EelSpin(i);
                Tap(sim, true);
            }
            Assert.AreEqual(rules.EelHits, hits);
            Assert.AreEqual(EelPhase.Leaving, sim.Eel.Phase);
            Assert.True(sim.HitEel(sim.Eel.pos), "one tap too many is still not a meal");
            Run(sim, .6f);
            Assert.False(sim.HitEel(sim.Eel.pos));
            RunTo(sim, EelPhase.Idle);
            Assert.AreEqual(1, sim.Eel.count);
            Assert.That(sim.Eel.nextIn, Is.InRange(rules.EelGap(0), rules.EelGap(1)));
            RunTo(sim, EelPhase.Approaching);
        }

        [Test] public void AMistimedTapStartsOver()
        {
            var sim = New();
            int missed = 0;
            sim.EelMissed += () => missed++;
            RunTo(sim, EelPhase.Coiled);
            float first = sim.EelArc;
            for (int i = 0; i < rules.EelHits - 1; i++) Tap(sim, true);
            Assert.Less(sim.EelArc, first);
            Tap(sim, false);
            Assert.AreEqual(1, missed);
            Assert.AreEqual(rules.EelHits, sim.Eel.health);
            Assert.AreEqual(first, sim.EelArc);
            Assert.True(sim.LumiCaught);
        }

        [Test] public void NeverLeavesUntilBeaten()
        {
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            for (int i = 0; i < 60 * 300; i++)
            {
                sim.State.fish[0].fullness = 1;
                sim.Tick();
            }
            Assert.AreEqual(EelPhase.Coiled, sim.Eel.Phase);
        }

        // Every arc stays open long enough to react to, and lies ahead of the marker when it appears.
        [Test] public void EveryArcCanBeHit()
        {
            for (int i = 0; i < rules.EelHits; i++)
                Assert.Greater(rules.EelArc(i) / rules.EelSpin(i), .25f, $"seconds inside arc {i}");
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            for (int i = 0; i < 20; i++)
            {
                Assert.False(sim.EelInArc, "a second tap at once never counts by luck");
                Assert.That(sim.Eel.arcAt, Is.InRange(sim.EelArc * .5f - .1f, 180 - sim.EelArc * .5f + .1f), "all of it on the upper half");
                Tap(sim, i % 3 != 2);
                if (sim.Eel.Phase == EelPhase.Leaving) RunTo(sim, EelPhase.Coiled);
            }
        }

        // #217: the marker swings along the upper half, end to end, where a finger never hides it.
        [Test] public void TheMarkerStaysOnTheUpperHalf()
        {
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            float low = 180, high = 0;
            for (int i = 0; i < 60 * 5; i++)
            {
                sim.Tick();
                low = Mathf.Min(low, sim.Eel.angle);
                high = Mathf.Max(high, sim.Eel.angle);
            }
            Assert.That(low, Is.InRange(0f, 5f));
            Assert.That(high, Is.InRange(175f, 180f));
            // A visit saved on the old full circle carries on.
            sim.Eel.angle = 300;
            sim.Eel.arcAt = 250;
            sim.Tick();
            Assert.That(sim.Eel.angle, Is.InRange(0f, 180f));
            Assert.That(sim.Eel.arcAt, Is.InRange(0f, 180f));
            for (int i = 0; i < rules.EelHits; i++) Tap(sim, true);
            Assert.AreEqual(EelPhase.Leaving, sim.Eel.Phase);
        }

        [Test] public void MashingInsideOneArcCountsOnce()
        {
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            Tap(sim, true);
            for (int i = 0; i < 5; i++) Assert.True(sim.HitEel(sim.Eel.pos));
            Assert.AreEqual(rules.EelHits - 1, sim.Eel.health);
        }

        [Test] public void TapsOnTheWayInDoNothingButNeverFeed()
        {
            var sim = New();
            int hits = 0, glances = 0;
            sim.EelHit += () => hits++;
            sim.EelGlanced += () => glances++;
            RunTo(sim, EelPhase.Approaching);
            Run(sim, rules.EelApproach * .5f);
            Assert.True(sim.HitEel(sim.Eel.pos));
            Assert.AreEqual(1, glances);
            Assert.AreEqual(0, hits);
            RunTo(sim, EelPhase.Coiled);
            Assert.AreEqual(rules.EelHits, sim.Eel.health);
        }

        // Wide screens stretch the tank but not the ring: the same drawn distance counts everywhere.
        [Test] public void TheRingIsTheSizeItLooks()
        {
            var sim = New();
            sim.TankScale = new Vector2(1.3f, 1);
            RunTo(sim, EelPhase.Coiled);
            Assert.False(sim.HitEel(sim.Eel.pos + Vector2.right * (rules.EelTapRadius / 1.3f + .05f)));
            Assert.True(sim.HitEel(sim.Eel.pos + Vector2.right * (rules.EelTapRadius / 1.3f - .05f)));
        }

        // The ring needs room under the shop, so she is dragged down and held, and floats back once free.
        [Test] public void LumiIsDraggedDownAndHeldWhileCaught()
        {
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            float time = sim.State.lumiTime, high = sim.State.lumiPos.y;
            Run(sim, 2);
            Assert.AreEqual(time, sim.State.lumiTime);
            Assert.AreEqual(high - .9f, sim.State.lumiPos.y, 1e-3f);
            Assert.LessOrEqual(sim.State.lumiPos.y, 1.15f);
            for (int i = 0; i < rules.EelHits; i++) Tap(sim, true);
            Run(sim, 1);
            Assert.AreEqual(0, sim.Eel.pull);
            Assert.Greater(sim.State.lumiTime, time);
        }

        [Test] public void WeavesOnTheWayIn()
        {
            var sim = New();
            RunTo(sim, EelPhase.Approaching);
            float high = 0, low = 0;
            for (int i = 0; i < 60 * 5 && sim.EelWindup <= 0; i++)
            {
                sim.Tick();
                high = Mathf.Max(high, sim.Eel.pos.y - sim.State.lumiPos.y);
                low = Mathf.Min(low, sim.Eel.pos.y - sim.State.lumiPos.y);
                Assert.That(sim.Eel.pos.y, Is.InRange(-3f, 3f));
            }
            Assert.Greater(high - low, 1);
        }

        // #183: it pulls up beside Lumi, draws back, then covers the gap in a blink.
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

        [Test] public void OneVisitorAtATimeButAnIgnoredEelIsNoShield()
        {
            var sim = New();
            sim.State.chomper.phase = (int)ChomperPhase.Active;
            sim.State.chomper.health = 8;
            Run(sim, rules.EelFirst + 5);
            Assert.AreEqual(EelPhase.Idle, sim.Eel.Phase, "Chomper is here");
            sim = New();
            RunTo(sim, EelPhase.Approaching);
            sim.State.chomper.nextIn = 0;
            RunTo(sim, EelPhase.Coiled);
            Run(sim, rules.EelPatience - 1);
            Assert.AreEqual(ChomperPhase.Idle, sim.Chomper.Phase, "Chomper waits for the eel");
            Run(sim, 2);
            Assert.AreEqual(ChomperPhase.Warning, sim.Chomper.Phase, "but not forever");
        }

        [Test] public void ASaveMidVisitResumesTheSame()
        {
            var sim = New();
            RunTo(sim, EelPhase.Coiled);
            Tap(sim, true);
            Run(sim, 1);
            var loaded = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(sim.State));
            Assert.True(loaded.Valid());
            var again = New(GameMode.Forest, loaded);
            Assert.AreEqual(sim.State.lumiPos.y, again.State.lumiPos.y, 1e-3f, "she is held down after loading too");
            Run(sim, 5);
            Run(again, 5);
            Assert.AreEqual(JsonUtility.ToJson(sim.State.eel), JsonUtility.ToJson(again.State.eel));
            // A visit saved before #200 had more hits to go.
            loaded.eel.health = 4;
            Assert.AreEqual(rules.EelArc(0), New(GameMode.Forest, loaded).EelArc);
            loaded.eel.phase = 9;
            Assert.False(loaded.Valid());
            Assert.True(JsonUtility.FromJson<TankState>("{\"version\":1}").eel.Valid(), "older saves have no eel");
        }
    }
}
