using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Reef restoration (#13): Adventure starts bare and buys the reef back in three stages once Chomper's visits
    // begin; the Cove always has its full reef; Adventure's Sanctuary and win need the whole reef; saves keep it.
    public sealed class ReefTests
    {
        const int FirstLink = 2;
        CoveBalance rules;
        MissionList list;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            list = ScriptableObject.CreateInstance<MissionList>();
        }

        [TearDown] public void Cleanup()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(list);
        }

        AquariumSimulation New(GameMode mode, TankState saved = null) =>
            new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode) { Missions = list };

        static void Fill(AquariumSimulation sim)
        {
            sim.State.balance = 100000;
            while (sim.Buy()) { }
            foreach (var f in sim.State.fish) f.stage = 2;
            sim.State.balance = 0;
        }

        [Test] public void TheCoveAlwaysHasItsFullReef()
        {
            var sim = New(GameMode.Cove);
            sim.State.balance = 10000;
            Assert.AreEqual(3, sim.ReefStages);
            Assert.True(sim.ReefRestored);
            Assert.False(sim.UpgradeOpen(Upgrade.Reef), "nothing to buy back in the Cove");
        }

        [Test] public void AdventureBuysTheReefBackAfterTheFirstLink()
        {
            var sim = New(GameMode.Adventure);
            sim.State.balance = 10000;
            Assert.AreEqual(0, sim.ReefStages, "a new Adventure tank starts bare");
            Assert.False(sim.UpgradeOpen(Upgrade.Reef), "not before Chomper's visits begin");
            sim.State.goals |= 1 << FirstLink;
            Assert.True(sim.UpgradeOpen(Upgrade.Reef));
            int[] prices = { 120, 600, 2000 };
            for (int stage = 0; stage < 3; stage++)
            {
                Assert.AreEqual(prices[stage], sim.UpgradePrice(Upgrade.Reef));
                int before = sim.State.balance;
                Assert.True(sim.BuyUpgrade(Upgrade.Reef));
                Assert.AreEqual(before - prices[stage], sim.State.balance);
                Assert.AreEqual(stage + 1, sim.ReefStages);
            }
            Assert.True(sim.ReefRestored);
            Assert.AreEqual(0, sim.UpgradePrice(Upgrade.Reef));
            Assert.False(sim.BuyUpgrade(Upgrade.Reef), "three stages in all");
            Assert.AreEqual("Restore the reef", CoveHud.UpgradeName(Upgrade.Reef));
            Assert.AreEqual("1/3 Sea grass: fish stay full 25% longer", CoveHud.UpgradeDetail(rules, Upgrade.Reef, 0));
            Assert.AreEqual("Fullness +25%, coins +20%, Chomper -25%", CoveHud.UpgradeDetail(rules, Upgrade.Reef, 3));
        }

        // #323: every piece changes the play, one after the other, and only in Sunlit Cove's Adventure.
        [Test] public void EachPieceOfTheReefHelps()
        {
            var sim = New(GameMode.Adventure);
            for (int stage = 0; stage <= 3; stage++)
            {
                sim.State.reefLevel = stage;
                Assert.AreEqual(stage >= 1 ? 1 + rules.ReefFull : 1, sim.GrassFull, 1e-4f);
                Assert.AreEqual(stage >= 2 ? 1 + rules.ReefCoins : 1, sim.CoralCoins, 1e-4f);
                Assert.AreEqual(stage >= 3 ? 1 - rules.ReefDrag : 1, sim.KelpDrag, 1e-4f);
            }
            foreach (var mode in new[] { GameMode.Cove, GameMode.Forest, GameMode.Kingdom })
            {
                var other = New(mode);
                other.State.reefLevel = 3;
                Assert.AreEqual(3, other.GrassFull + other.CoralCoins + other.KelpDrag, 1e-4f, mode.ToString());
            }
        }

        [Test] public void FishStayFullLongerAndMakeCoinsFasterInARestoredReef()
        {
            var bare = New(GameMode.Adventure);
            var restored = New(GameMode.Adventure);
            restored.State.reefLevel = 3;
            foreach (var sim in new[] { bare, restored })
            {
                sim.State.goals = 1 << FirstLink;
                var f = sim.State.fish[0];
                f.stage = 1;
                f.fullness = 1;
                f.production = 0;
                for (int i = 0; i < 60; i++) sim.Tick();
            }
            Goldie a = bare.State.fish[0], b = restored.State.fish[0];
            Assert.AreEqual((1 - a.fullness) / (1 + rules.ReefFull), 1 - b.fullness, 1e-3f, "gets hungry more slowly");
            Assert.AreEqual(a.production * (1 + rules.ReefCoins), b.production, 1e-3f, "and makes coins faster");
        }

        [Test] public void SanctuaryAndTheWinNeedTheWholeReef()
        {
            var sim = New(GameMode.Adventure);
            int wins = 0;
            sim.Won += () => wins++;
            Fill(sim);
            for (int i = 0; i < 10; i++) sim.Tick();
            Assert.True(sim.TankComplete);
            Assert.Zero(wins, "a full tank alone is not the Adventure's end");
            int sanctuary = list.Count - 1;
            Assert.False(sim.IsDone(sanctuary));
            Assert.AreEqual("Reef 0 / 3 restored", sim.MissionProgressText(list[sanctuary]));
            sim.State.reefLevel = 3;
            for (int i = 0; i < 10; i++) sim.Tick();
            Assert.True(sim.IsDone(sanctuary));
            Assert.AreEqual(1, wins);
        }

        [Test] public void TheCoveWinIsUnchanged()
        {
            var sim = New(GameMode.Cove);
            int wins = 0;
            sim.Won += () => wins++;
            Fill(sim);
            for (int i = 0; i < 10; i++) sim.Tick();
            Assert.AreEqual(1, wins);
        }

        [Test] public void SavesKeepTheReef()
        {
            var sim = New(GameMode.Adventure);
            sim.State.reefLevel = 2;
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(sim.State));
            Assert.True(copy.Valid());
            Assert.AreEqual(2, New(GameMode.Adventure, copy).ReefStages);
            copy.reefLevel = -1;
            Assert.False(copy.Valid());
            var old = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(sim.State).Replace("\"reefLevel\":2,", ""));
            Assert.AreEqual(0, old.reefLevel, "older saves start bare");
        }
    }
}