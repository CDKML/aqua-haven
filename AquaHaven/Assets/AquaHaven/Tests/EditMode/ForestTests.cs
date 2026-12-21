using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Emerald Forest (#166): Adventure's rules with its own goals, and kelp that carries Lumi's glow further.
    public sealed class ForestTests
    {
        CoveBalance rules;
        MissionList list;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            list = ScriptableObject.CreateInstance<MissionList>();
            list.UseForest();
        }

        [TearDown] public void Cleanup()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(list);
        }

        AquariumSimulation New(GameMode mode, TankState saved = null) =>
            new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode) { Missions = list };

        [Test] public void PlaysByAdventureRules()
        {
            var sim = New(GameMode.Forest);
            Assert.AreSame(list, sim.Missions);
            Assert.AreEqual(0, sim.ReefStages, "the forest starts bare");
            Assert.False(sim.LumiUnlocked);
            Assert.False(sim.UpgradeOpen(Upgrade.Reef));
            Assert.AreEqual(New(GameMode.Adventure).CanStarve(sim.State.fish[0]), sim.CanStarve(sim.State.fish[0]));
        }

        [Test] public void EachRegrownStageCarriesLumisGlowFurther()
        {
            var forest = New(GameMode.Forest);
            var cove = New(GameMode.Adventure);
            float start = forest.LumiRadius;
            Assert.AreEqual(cove.LumiRadius, start, "the same ring before anything grows");
            for (int stage = 1; stage <= 3; stage++)
            {
                forest.State.reefLevel = cove.State.reefLevel = stage;
                Assert.AreEqual(start + stage * rules.KelpReach, forest.LumiRadius, 1e-4f);
                Assert.AreEqual(start, cove.LumiRadius, "only the forest has kelp");
            }
        }

        [Test] public void ThreeGoldiesBringLumiAndRegrowingIsAGoal()
        {
            var sim = New(GameMode.Forest);
            sim.State.balance = 10000;
            sim.Buy();
            sim.Buy();
            sim.Tick();
            Assert.True(sim.IsDone(0));
            Assert.True(sim.LumiUnlocked);
            sim.State.goals |= 1 << 1;
            Assert.True(sim.UpgradeOpen(Upgrade.Reef));
            Assert.False(sim.IsDone(2));
            Assert.True(sim.BuyUpgrade(Upgrade.Reef));
            int before = sim.State.balance;
            sim.Tick();
            Assert.True(sim.IsDone(2), "Green shoots");
            Assert.AreEqual(before + list[2].reward, sim.State.balance);
        }

        [Test] public void WinningNeedsTheWholeForest()
        {
            var sim = New(GameMode.Forest);
            sim.State.balance = 1000000;
            while (sim.Buy()) { }
            foreach (var f in sim.State.fish) f.stage = 2;
            sim.State.reefLevel = 2;
            Assert.False(sim.SanctuaryReached);
            sim.State.reefLevel = 3;
            Assert.True(sim.SanctuaryReached);
        }

        [Test] public void RowsNameTheForestStages()
        {
            Assert.AreEqual("Stage 1 of 3: ribbon grass. Lumi's glow +0.4", CoveHud.ForestStage(0, .4f));
            Assert.AreEqual("The forest is fully regrown", CoveHud.ForestStage(3, .4f));
        }
    }
}
