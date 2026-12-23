using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Momo (#280): who she feeds, what it costs, when she hides, and that she helps without playing the tank alone.
    public sealed class MomoTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            State.lumi = State.koro = true;
            State.balance = 1000;
            Assert.True(sim.BuyMomo());
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        void Run(float seconds)
        {
            for (int i = 0; i < seconds * 60; i++) sim.Tick();
        }

        [Test] public void SheIsBoughtOnce()
        {
            Assert.AreEqual(1000 - rules.MomoPrice, State.balance);
            Assert.False(sim.BuyMomo());
            Assert.True(State.Valid());
        }

        [Test] public void AGoalUnlocksHerInEveryAdventure()
        {
            foreach (var goals in new[] { MissionList.Default(), MissionList.Forest(), MissionList.Kingdom() })
                Assert.AreEqual(1, System.Array.FindAll(goals, m => (m.grants & MissionUnlock.Momo) != 0).Length);
            var list = ScriptableObject.CreateInstance<MissionList>();
            var adventure = new AquariumSimulation(rules, null, Experiment.Ecosystem, GameMode.Adventure) { Missions = list };
            Assert.False(adventure.MomoUnlocked);
            for (int i = 0; i < list.Count; i++) if ((list[i].grants & MissionUnlock.Momo) != 0) adventure.State.goals |= 1 << i;
            Assert.True(adventure.MomoUnlocked);
            Object.DestroyImmediate(list);
        }

        [Test] public void SheFeedsTheHungriestForThePriceOfFood()
        {
            State.fish.Add(new Goldie { id = 2, pos = new Vector2(3, 1), goal = new Vector2(3, 1), fullness = .1f });
            State.fish[0].fullness = .3f;
            int balance = State.balance, first = 0;
            sim.MomoFed += f => { if (first == 0) first = f.id; };
            Run(8);
            Assert.AreEqual(2, first);
            Assert.GreaterOrEqual(State.fish[1].meals, 1);
            Assert.AreEqual(balance + State.earned - rules.Food * State.momoMeals, State.balance);
        }

        [Test] public void SheLeavesFedFishAndThePlayersFoodAlone()
        {
            State.fish[0].fullness = 1;
            Run(5);
            Assert.Zero(State.momoMeals);
            State.fish[0].fullness = .1f;
            for (int i = 0; i < 600 && State.momoMeals == 0; i++) sim.Tick();
            Assert.AreEqual(1, State.momoMeals);
            Assert.Zero(sim.FoodInWater, "her pellet does not take the player's");
        }

        [Test] public void SheHidesWhileChomperHunts()
        {
            State.fish[0].fullness = .1f;
            State.chomper.phase = (int)ChomperPhase.Active;
            State.chomper.health = 8;
            State.chomper.pos = new Vector2(7, 2);
            Run(4);
            Assert.True(sim.MomoHiding);
            Assert.Zero(State.momoMeals);
        }

        [Test] public void WithoutCoinsSheWaits()
        {
            State.balance = 0;
            State.fish[0].fullness = .1f;
            Run(4);
            Assert.Zero(State.momoMeals);
            Assert.AreEqual(0, State.balance);
        }

        // Untrained she keeps a few fish fed, not a full tank; at the top she looks after all twelve.
        [Test] public void HerUpgradesDecideHowManySheFeeds()
        {
            float Hungry(int speed, int rest, int fish)
            {
                var s = new AquariumSimulation(rules, null, Experiment.Ecosystem);
                s.State.lumi = s.State.koro = true;
                s.State.balance = 1000000;
                Assert.True(s.BuyMomo());
                while (s.State.fish.Count < fish) Assert.True(s.Buy());
                foreach (var f in s.State.fish) f.fullness = .7f;
                s.State.momoSpeedLevel = speed;
                s.State.momoRestLevel = rest;
                long empty = 0;
                const int ticks = 60 * 240;
                for (int i = 0; i < ticks; i++)
                {
                    s.Tick();
                    foreach (var f in s.State.fish) if (f.fullness <= 0) empty++;
                }
                return empty / (float)ticks / fish;
            }
            int topSpeed = rules.UpgradeLevels(Upgrade.MomoSpeed) - 1, topRest = rules.UpgradeLevels(Upgrade.MomoRest) - 1;
            float few = Hungry(0, 0, 3), many = Hungry(0, 0, 12), best = Hungry(topSpeed, topRest, 12);
            Debug.Log($"MOMO share of time empty: 3 fish {few:0.00}, 12 fish {many:0.00}, 12 fish trained {best:0.00}");
            Assert.Less(few, .05f);
            Assert.Greater(many, .15f, "a full tank still needs the player");
            Assert.Less(best, .05f);
        }
    }
}
