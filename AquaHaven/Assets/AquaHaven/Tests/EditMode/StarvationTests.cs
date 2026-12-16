using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Adventure starvation (#7): Cove and persistent fish never die; the warning and death timing; a feeding rescue;
    // ids, food and Chomper's target after a death; the stranded empty tank; saves mid-countdown.
    public sealed class StarvationTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        int warned, rescued, starved, stranded;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = New(GameMode.Adventure);
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        AquariumSimulation New(GameMode mode, TankState saved = null)
        {
            var s = new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode);
            warned = rescued = starved = stranded = 0;
            s.StarveWarned += _ => warned++;
            s.Rescued += _ => rescued++;
            s.Starved += _ => starved++;
            s.Stranded += () => stranded++;
            return s;
        }

        void Seconds(float seconds, System.Action each = null)
        {
            int ticks = Mathf.RoundToInt(seconds / AquariumSimulation.Step);
            for (int i = 0; i < ticks; i++)
            {
                each?.Invoke();
                sim.Tick();
            }
        }

        static void Empty(Goldie f)
        {
            f.fullness = 0;
            f.empty = 0;
        }

        [Test] public void DeathTakesLongerThanTheStarvingThreshold()
        {
            Assert.Greater(rules.StarveDeath, rules.StarveAfter);
        }

        [Test] public void CoveFishNeverDie()
        {
            sim = New(GameMode.Cove);
            Empty(State.fish[0]);
            Seconds(rules.StarveDeath * 3);
            Assert.AreEqual(1, State.fish.Count);
            Assert.True(sim.Starving(State.fish[0]), "the soft starving state only");
            Assert.Less(sim.TimeLeft(State.fish[0]), 0);
            Assert.Zero(warned + starved + stranded);
        }

        [Test] public void WarnsWhenStarvingThenDiesAtTheEndOfTheGracePeriod()
        {
            State.balance = rules.Price;
            var f = State.fish[0];
            Empty(f);
            Seconds(rules.StarveAfter - .5f);
            Assert.Less(sim.TimeLeft(f), 0, "hungry is not yet in danger");
            Assert.Zero(warned);
            Seconds(1);
            Assert.AreEqual(1, warned, "the countdown starts once the fish starves");
            Assert.True(f.warned);
            Assert.AreEqual(rules.StarveDeath - rules.StarveAfter - .5f, sim.TimeLeft(f), .05f);
            Seconds(rules.StarveDeath - rules.StarveAfter - 1);
            Assert.AreEqual(1, State.fish.Count, "still alive just before the end");
            Assert.AreEqual(1, warned, "warned once");
            Seconds(.6f);
            Assert.Zero(State.fish.Count);
            Assert.AreEqual(1, starved);
            Assert.True(State.Valid(), "an empty Adventure tank is a valid save");
            Assert.Zero(stranded, "enough coins for another Goldie");
        }

        [Test] public void FeedingInTimeRescues()
        {
            var f = State.fish[0];
            Empty(f);
            Seconds(rules.StarveDeath - 4);
            Assert.True(f.warned);
            State.balance = 100;
            Assert.True(sim.Feed(f.pos + Vector2.up * .5f));
            for (int i = 0; i < 600 && rescued == 0; i++) sim.Tick();
            Assert.AreEqual(1, rescued);
            Assert.False(f.warned);
            Assert.Less(sim.TimeLeft(f), 0);
            Seconds(10);
            Assert.AreEqual(1, State.fish.Count);
            Assert.Zero(starved);
        }

        [Test] public void PersistentFavouritesNeverDie()
        {
            State.fish[0].persistent = true;
            Empty(State.fish[0]);
            Seconds(rules.StarveDeath * 2);
            Assert.AreEqual(1, State.fish.Count);
            Assert.Zero(warned + starved);
        }

        [Test] public void ADeathShiftsIdsFoodAndChomperTarget()
        {
            State.balance = 10000;
            Assert.True(sim.Buy());
            Assert.True(sim.Buy());
            var second = State.fish[1];
            var third = State.fish[2];
            Empty(second);
            Seconds(rules.StarveDeath - .1f, () => State.fish[0].fullness = third.fullness = 1);
            Assert.AreEqual(3, State.fish.Count);
            // Far from every fish, so nothing is eaten in the last few ticks.
            State.food[0] = new Drop { active = true, pos = new Vector2(7.5f, 2.9f), owner = 3 };
            State.food[1] = new Drop { active = true, pos = new Vector2(-7.5f, 2.9f), owner = 2 };
            State.chomper.target = 3;
            Seconds(.2f);
            Assert.AreEqual(2, State.fish.Count);
            Assert.AreSame(third, State.fish[1]);
            Assert.AreEqual(2, third.id);
            Assert.AreEqual(2, State.food[0].owner, "the third fish's pellet follows it");
            Assert.AreNotEqual(1, State.food[1].owner, "the dead fish's pellet is free, not handed to the first fish by its old id");
            Assert.AreEqual(2, State.chomper.target);
            Assert.True(State.Valid());
        }

        [Test] public void AnEmptyTankThatCannotBuyIsStranded()
        {
            State.balance = rules.Price - 1;
            Empty(State.fish[0]);
            Seconds(rules.StarveDeath + .5f);
            Assert.True(sim.IsStranded);
            Assert.AreEqual(1, stranded);
            Seconds(2);
            Assert.AreEqual(1, stranded, "raised once");
        }

        [Test] public void CoinsStillInTheWaterKeepTheTankPlayable()
        {
            State.balance = rules.Price - rules.Value;
            var f = State.fish[0];
            Empty(f);
            Seconds(rules.StarveDeath + .5f, () => State.coins[0] = new Drop { active = true, pos = Vector2.zero, pickupId = 9 });
            Assert.Zero(State.fish.Count);
            Assert.False(sim.IsStranded, "one more coin buys a Goldie");
            Assert.Zero(stranded);
            Assert.True(sim.TryCollect(0, 9));
            Assert.True(sim.Buy());
            Assert.AreEqual(1, State.fish.Count);
            Assert.AreEqual(1, State.fish[0].id);
        }

        [Test] public void ACountdownSurvivesASave()
        {
            Empty(State.fish[0]);
            Seconds(rules.StarveAfter + 5);
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            sim = New(GameMode.Adventure, copy);
            Assert.True(State.fish[0].warned);
            Assert.AreEqual(rules.StarveDeath - rules.StarveAfter - 5, sim.TimeLeft(State.fish[0]), .05f);
            Seconds(rules.StarveDeath - rules.StarveAfter - 4);
            Assert.Zero(warned, "not warned twice after a reload");
            Assert.AreEqual(1, starved);
        }
    }
}
