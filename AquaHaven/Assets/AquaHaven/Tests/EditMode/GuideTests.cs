using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // The first steps (#245): each waits for the player, food is free, nothing is lost, and the danger comes later.
    public sealed class GuideTests
    {
        CoveBalance rules;
        MissionList list;
        AquariumSimulation sim;
        TankState State => sim.State;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            list = ScriptableObject.CreateInstance<MissionList>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem, GameMode.Adventure) { Missions = list };
        }

        [TearDown] public void Cleanup()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(list);
        }

        void Run(float seconds)
        {
            for (int i = 0; i < seconds / AquariumSimulation.Step; i++) sim.Tick();
        }

        // Feeds and collects for as long as a step asks for it.
        void Play(GuideStep until)
        {
            for (int i = 0; i < 20000 && sim.Guide != until; i++)
            {
                if (sim.FoodInWater == 0 && (sim.Guide == GuideStep.Feed || sim.Guide == GuideStep.Grow))
                    sim.Feed(State.fish[0].pos + Vector2.up * .5f);
                if (sim.Guide != GuideStep.Feed) sim.Sweep(new Vector2(-8, 0), new Vector2(8, 0), 9);
                sim.Tick();
            }
            Assert.AreEqual(until, sim.Guide);
        }

        [Test] public void TheStepsFollowEachOther()
        {
            sim.StartGuide();
            Play(GuideStep.Collect);
            Play(GuideStep.Grow);
            Play(GuideStep.Earn);
            Assert.Greater(State.fish[0].stage, 0);
            Play(GuideStep.Buy);
            while (!sim.CanBuy) { sim.Sweep(new Vector2(-8, 0), new Vector2(8, 0), 9); sim.Tick(); }
            Assert.True(sim.Buy());
            Play(GuideStep.Goals);
            int coins = State.balance;
            sim.GoalsSeen();
            Assert.False(sim.Guiding);
            Assert.AreEqual(coins + AquariumSimulation.GuideReward, State.balance);
            sim.GoalsSeen();
            Assert.AreEqual(coins + AquariumSimulation.GuideReward, State.balance, "paid once");
        }

        [Test] public void ItWaitsAsLongAsThePlayerNeeds()
        {
            sim.StartGuide();
            int coins = State.balance;
            Run(300);
            Assert.AreEqual(GuideStep.Feed, sim.Guide);
            Assert.AreEqual(1, State.fish.Count);
            Assert.AreEqual(-1, sim.TimeLeft(State.fish[0]), "no countdown");
            Assert.True(sim.Feed(State.fish[0].pos));
            Assert.AreEqual(coins, State.balance, "food is free");
            for (int i = 0; i < 2000 && sim.Guide == GuideStep.Feed; i++) sim.Tick();
            Run(120);
            Assert.AreEqual(GuideStep.Collect, sim.Guide);
            int waiting = 0;
            foreach (var coin in State.coins) if (coin.active) waiting++;
            Assert.Greater(waiting, 0, "its coin does not fade");
        }

        [Test] public void NoFishStarvesBeforeTheFirstLink()
        {
            Run(600);
            Assert.AreEqual(1, State.fish.Count);
            for (int i = 0; i < list.Count; i++) if ((list[i].grants & MissionUnlock.Chomper) != 0) State.goals |= 1 << i;
            Run(600);
            Assert.AreEqual(0, State.fish.Count, "from then on, food matters");
        }

        [Test] public void AStepSurvivesASave()
        {
            sim.StartGuide();
            Play(GuideStep.Collect);
            var saved = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            var again = new AquariumSimulation(rules, saved, Experiment.Ecosystem, GameMode.Adventure) { Missions = list };
            Assert.AreEqual(GuideStep.Collect, again.Guide);
        }

        [Test] public void AFullFishWantsNoFood()
        {
            State.fish[0].fullness = 1;
            Assert.False(sim.SomeoneEats);
            State.fish[0].fullness = .1f;
            Assert.True(sim.SomeoneEats);
        }

        [Test] public void AFullGrownGoldieStillEatsToLearnTheGlow()
        {
            var f = State.fish[0];
            f.fullness = 1;
            f.stage = 1;
            f.boost = .2f;
            State.lumi = true;
            Assert.True(sim.SomeoneEats);
            State.linkSeen = true;
            Assert.False(sim.SomeoneEats);
        }
    }
}
