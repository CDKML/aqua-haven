using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // The win and play stats (#80): when the win fires, once, in Cove and (#101) Adventure; keep playing;
    // the sampled history and its bounded size; saves and older saves; the readable labels.
    public sealed class WinTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        int wins;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = New(GameMode.Cove);
            wins = 0;
            sim.Won += () => wins++;
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        AquariumSimulation New(GameMode mode, TankState saved = null) =>
            new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode);

        void Fill(AquariumSimulation s, bool grown)
        {
            s.State.balance = 100000;
            while (s.State.fish.Count < rules.Capacity) Assert.True(s.Buy());
            foreach (var f in s.State.fish) f.stage = grown ? 2 : 1;
        }

        [Test] public void WinsOnlyWithAFullTankOfGrownGoldies()
        {
            sim.Tick();
            Assert.Zero(wins, "one young Goldie");
            Fill(sim, false);
            sim.Tick();
            Assert.False(sim.TankComplete);
            Assert.Zero(wins, "full but not grown");
            State.fish[0].stage = 2;
            foreach (var f in State.fish) f.stage = 2;
            State.fish.RemoveAt(State.fish.Count - 1);
            sim.Tick();
            Assert.Zero(wins, "grown but not full");
            Assert.True(sim.Buy());
            State.fish[State.fish.Count - 1].stage = 2;
            sim.Tick();
            Assert.True(sim.TankComplete);
            Assert.AreEqual(1, wins);
            for (int i = 0; i < 120; i++) sim.Tick();
            Assert.AreEqual(1, wins, "raised once");
        }

        [Test] public void KeepPlayingCarriesOnWithoutWinningAgain()
        {
            Fill(sim, true);
            sim.Tick();
            Assert.AreEqual(1, wins);
            sim.KeepPlaying();
            Assert.True(State.won);
            for (int i = 0; i < 600; i++) sim.Tick();
            Assert.AreEqual(1, wins);
            var reloaded = New(GameMode.Cove, JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State)));
            reloaded.Won += () => wins++;
            reloaded.Tick();
            Assert.AreEqual(1, wins, "a tank that chose to keep playing never shows the win again");
        }

        [Test] public void AnUnansweredWinShowsAgainAfterReload()
        {
            Fill(sim, true);
            sim.Tick();
            var reloaded = New(GameMode.Cove, JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State)));
            reloaded.Won += () => wins++;
            reloaded.Tick();
            Assert.AreEqual(2, wins);
        }

        // Adventure shares the win (#101) once its reef is also restored (#13).
        [Test] public void AdventureWinsWithAFullGrownTankToo()
        {
            sim = New(GameMode.Adventure);
            sim.Won += () => wins++;
            sim.State.reefLevel = AquariumSimulation.ReefStageCount;
            Fill(sim, false);
            for (int i = 0; i < 10; i++) sim.Tick();
            Assert.False(sim.TankComplete, "not until every Goldie is grown");
            Assert.Zero(wins);
            Fill(sim, true);
            for (int i = 0; i < 10; i++) sim.Tick();
            Assert.True(sim.TankComplete);
            Assert.AreEqual(1, wins);
        }

        [Test] public void CountsPlayTimeAndCoinsEarned()
        {
            for (int i = 0; i < 600; i++) sim.Tick();
            Assert.AreEqual(10, State.playTime, .01f);
            State.coins[0] = new Drop { active = true, pos = Vector2.zero, pickupId = 77 };
            Assert.True(sim.TryCollect(0, 77));
            Assert.AreEqual(rules.Value, State.earned);
            State.balance = 0;
            Assert.AreEqual(rules.Value, State.earned, "spending does not lower coins earned");
        }

        [Test] public void SamplesTheTankOnAFixedInterval()
        {
            sim.Tick();
            Assert.AreEqual(1, State.coinHistory.Count, "first sample right away");
            Assert.AreEqual(1, State.fishHistory[0]);
            int ticks = Mathf.RoundToInt(AquariumSimulation.FirstSampleEvery / AquariumSimulation.Step);
            for (int i = 0; i < ticks * 3; i++) sim.Tick();
            Assert.AreEqual(4, State.coinHistory.Count);
            Assert.AreEqual(State.coinHistory.Count, State.grownHistory.Count);
            Assert.AreEqual(State.coinHistory.Count, State.fishHistory.Count);
        }

        [Test] public void HistoryStaysBoundedAsTheTankAges()
        {
            // Two hours of play: the interval doubles each time the history fills.
            int ticks = Mathf.RoundToInt(2 * 3600 / AquariumSimulation.Step);
            for (int i = 0; i < ticks; i++) sim.Tick();
            Assert.LessOrEqual(State.coinHistory.Count, AquariumSimulation.MaxSamples);
            Assert.Greater(State.coinHistory.Count, AquariumSimulation.MaxSamples / 2);
            float covered = (State.coinHistory.Count - 1) * State.statEvery;
            Assert.AreEqual(State.playTime - State.statStart, covered, State.statEvery, "samples still span the whole game");
            Assert.True(State.Valid());
        }

        [Test] public void StatsSurviveASave()
        {
            for (int i = 0; i < 4000; i++) sim.Tick();
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(State.playTime, copy.playTime);
            CollectionAssert.AreEqual(State.coinHistory, copy.coinHistory);
            CollectionAssert.AreEqual(State.grownHistory, copy.grownHistory);
            copy.fishHistory.Add(1);
            Assert.False(copy.Valid(), "series of different lengths are rejected");
        }

        [Test] public void OlderSavesCountTheirCollectedCoins()
        {
            // A save from before #80: no stats fields in the JSON.
            State.collected = 9;
            string json = JsonUtility.ToJson(State);
            var old = JsonUtility.FromJson<TankState>(json);
            old.earned = 0;
            old.playTime = 0;
            var loaded = New(GameMode.Cove, old);
            Assert.AreEqual(9 * rules.Value, loaded.State.earned);
            loaded.State.playTime = 500;
            loaded.Tick();
            Assert.AreEqual(500, loaded.State.statStart, .1f, "the timeline starts when stats began");
        }

        [TestCase(0, "0s")]
        [TestCase(42.7f, "42s")]
        [TestCase(61, "1m 01s")]
        [TestCase(3599, "59m 59s")]
        [TestCase(3600 * 3 + 60 * 5 + 9, "3h 05m")]
        public void DurationsRead(float seconds, string text) => Assert.AreEqual(text, WinStats.Duration(seconds));

        [TestCase(0, 1)]
        [TestCase(7, 10)]
        [TestCase(10, 10)]
        [TestCase(11, 20)]
        [TestCase(260, 500)]
        [TestCase(1200, 2000)]
        public void GraphTopsAreRound(float max, float top) => Assert.AreEqual(top, WinStats.NiceTop(max));

        [Test] public void SeriesEndAtThePresent()
        {
            for (int i = 0; i < 2000; i++) sim.Tick();
            var coins = new System.Collections.Generic.List<float>();
            var fish = new System.Collections.Generic.List<float>();
            var grown = new System.Collections.Generic.List<float>();
            State.earned = 345;
            float end = WinStats.Series(State, 0, coins, fish, grown);
            Assert.AreEqual(State.coinHistory.Count + 1, coins.Count);
            Assert.AreEqual(345, coins[coins.Count - 1]);
            Assert.AreEqual(State.playTime, end);
        }
    }
}
