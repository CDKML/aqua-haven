using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Sunken treasure (#28): it only comes once a Goldie has grown, spaced by the configured gap and never during a
    // Chomper visit; it sinks, rests, fades; a tap pays its coins; Koro ignores it; it is saved.
    public sealed class TreasureTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        int arrived, lost, taken;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            sim.TreasureArrived += _ => arrived++;
            sim.TreasureLost += () => lost++;
            sim.TreasureCollected += _ => taken++;
            arrived = lost = taken = 0;
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        static int Ticks(float seconds) => Mathf.CeilToInt(seconds / AquariumSimulation.Step);

        void Run(float seconds)
        {
            for (int i = 0, n = Ticks(seconds); i < n; i++)
            {
                foreach (var f in State.fish) f.fullness = 1;
                sim.Tick();
            }
        }

        void Grow() => State.fish[0].stage = 1;

        [Test] public void NoTreasureBeforeAGoldieGrowsUp()
        {
            Run(400);
            Assert.Zero(arrived);
            Assert.False(sim.TreasureShowing);
        }

        [Test] public void TreasureArrivesWithinTheConfiguredGap()
        {
            Grow();
            Run(.1f);
            Assert.That(State.treasureIn, Is.InRange(75f, 150f));
            float due = State.treasureIn;
            Run(due - 1);
            Assert.Zero(arrived, "not before its time");
            Run(1.2f);
            Assert.AreEqual(1, arrived);
            Assert.True(sim.TreasureShowing);
        }

        [Test] public void ItSinksRestsAndFadesIfLeftAlone()
        {
            Grow();
            Run(.1f);
            State.treasureIn = .05f;
            Run(.1f);
            Assert.True(sim.TreasureShowing);
            Assert.Greater(State.treasure.pos.y, 2.8f, "it arrives at the top");
            Run(4);
            Assert.Less(State.treasure.pos.y, 3, "it sinks");
            Run(20);
            Assert.False(sim.TreasureShowing);
            Assert.AreEqual(1, lost);
            Assert.Greater(State.treasureIn, 70, "the next one is scheduled");
        }

        [Test] public void ATapTakesItForItsCoins()
        {
            Grow();
            Run(.1f);
            State.treasureIn = .05f;
            Run(.1f);
            var at = State.treasure.pos;
            int balance = State.balance, earned = State.earned;
            Assert.True(sim.Sweep(at + new Vector2(.7f, 0), at + new Vector2(.7f, 0), .54f), "the shell is generous to tap");
            Assert.AreEqual(balance + rules.TreasureCoins, State.balance);
            Assert.AreEqual(earned + rules.TreasureCoins, State.earned);
            Assert.AreEqual(1, taken);
            Assert.AreEqual(1, State.treasures);
            Assert.False(sim.TreasureShowing);
        }

        [Test] public void AMissedTapLeavesIt()
        {
            Grow();
            Run(.1f);
            State.treasureIn = .05f;
            Run(.1f);
            var at = State.treasure.pos;
            Assert.False(sim.Sweep(at + new Vector2(3, 0), at + new Vector2(3, 0), .54f));
            Assert.True(sim.TreasureShowing);
        }

        [Test] public void KoroIgnoresIt()
        {
            Grow();
            State.koro = true;
            Run(.1f);
            State.treasureIn = .05f;
            Run(.1f);
            Run(7);
            Assert.True(sim.TreasureShowing || lost == 1, "Koro never takes it");
            Assert.Zero(taken);
        }

        [Test] public void NoTreasureArrivesDuringAChomperVisit()
        {
            Grow();
            Run(.1f);
            State.treasureIn = .05f;
            for (int i = 0; i < Ticks(5); i++)
            {
                State.chomper.phase = (int)ChomperPhase.Active;
                sim.Tick();
            }
            Assert.Zero(arrived);
        }

        [Test] public void TreasureIsSavedAndChecked()
        {
            Grow();
            Run(.1f);
            State.treasureIn = .05f;
            Run(.1f);
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.True(copy.treasure.active);
            copy.treasureIn = -1;
            Assert.False(copy.Valid());
        }
    }
}
