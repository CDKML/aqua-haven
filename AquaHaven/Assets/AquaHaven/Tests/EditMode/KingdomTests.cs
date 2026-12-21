using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Forgotten Kingdom (#194): Adventure's rules with its own goals, and a palace that speeds Koro up.
    public sealed class KingdomTests
    {
        CoveBalance rules;
        MissionList list;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            list = ScriptableObject.CreateInstance<MissionList>();
            list.UseKingdom();
        }

        [TearDown] public void Cleanup()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(list);
        }

        AquariumSimulation New(GameMode mode = GameMode.Kingdom) =>
            new AquariumSimulation(rules, null, Experiment.Ecosystem, mode) { Missions = list };

        // How far Koro gets toward a far coin on the floor in half a second.
        float Walk(AquariumSimulation sim)
        {
            sim.State.koro = true;
            sim.State.koroX = -7;
            sim.State.coins[0] = new Drop { active = true, pos = new Vector2(7, -3), floor = .1f };
            for (int i = 0; i < 30; i++) sim.Tick();
            return sim.State.koroX + 7;
        }

        [Test] public void EachRestoredPieceSpeedsKoroUp()
        {
            float usual = Walk(New());
            Assert.Greater(usual, 0);
            for (int stage = 1; stage <= 3; stage++)
            {
                var sim = New();
                sim.State.reefLevel = stage;
                Assert.AreEqual(usual * (1 + rules.PalacePath * stage), Walk(sim), .01f);
                var forest = New(GameMode.Forest);
                forest.State.reefLevel = stage;
                Assert.AreEqual(usual, Walk(forest), .01f, "only the palace helps Koro");
            }
        }

        [Test] public void KoroComesFirstAndHisSweepOpensThePalace()
        {
            var sim = New();
            Assert.AreEqual(0, sim.ReefStages, "the palace starts in ruins");
            Assert.False(sim.KoroUnlocked);
            Assert.False(sim.LumiUnlocked);
            sim.State.balance = 10000;
            sim.Buy();
            sim.Buy();
            sim.Tick();
            Assert.True(sim.KoroUnlocked);
            Assert.False(sim.UpgradeOpen(Upgrade.Reef));
            Assert.AreEqual("After Koro's first sweep", sim.MissionProgressText(list[2]));
            Assert.True(sim.BuyKoro());
            sim.State.koroPickups = list[1].count;
            sim.Tick();
            Assert.True(sim.IsDone(1));
            Assert.True(sim.UpgradeOpen(Upgrade.Reef));
            Assert.True(sim.BuyUpgrade(Upgrade.Reef));
            sim.Tick();
            Assert.True(sim.IsDone(2), "Royal mosaic");
        }

        [Test] public void LumiJoinsOnceTheShoalHasGrown()
        {
            var sim = New();
            sim.State.balance = 1000000;
            for (int i = 1; i < list[4].count; i++) sim.Buy();
            foreach (var f in sim.State.fish) f.stage = 1;
            // One goal completes per tick, and owning three Goldies comes first.
            sim.Tick();
            sim.Tick();
            Assert.True(sim.IsDone(4));
            Assert.True(sim.LumiUnlocked);
        }

        [Test] public void WinningNeedsTheWholePalace()
        {
            var sim = New();
            sim.State.balance = 1000000;
            while (sim.Buy()) { }
            foreach (var f in sim.State.fish) f.stage = 2;
            sim.State.reefLevel = 2;
            Assert.False(sim.SanctuaryReached);
            sim.State.reefLevel = 3;
            Assert.True(sim.SanctuaryReached);
        }

        [Test] public void EelshadeStaysInTheForest()
        {
            var sim = New();
            sim.EncountersEnabled = true;
            sim.State.lumi = sim.State.linkSeen = true;
            for (int i = 0; i < 60 * 40; i++) sim.Tick();
            Assert.AreEqual(EelPhase.Idle, sim.Eel.Phase);
        }

        [Test] public void TanksOpenInOrder()
        {
            Assert.AreEqual(GameMode.Forest, CoveGame.NextTank(GameMode.Adventure));
            Assert.AreEqual(GameMode.Kingdom, CoveGame.NextTank(GameMode.Forest));
            Assert.IsNull(CoveGame.NextTank(GameMode.Kingdom));
            Assert.IsNull(CoveGame.NextTank(GameMode.Cove));
        }

        [Test] public void RowsNameThePalacePieces()
        {
            Assert.AreEqual("Stage 1 of 3: royal mosaic. Koro +20% speed", CoveHud.KingdomStage(0, .2f));
            Assert.AreEqual("The palace is fully restored", CoveHud.KingdomStage(3, .2f));
        }
    }
}
