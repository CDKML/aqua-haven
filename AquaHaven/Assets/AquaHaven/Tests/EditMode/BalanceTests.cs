using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Visitors grow stronger (#255) and Goldies cost more the more there are (#256), measured on whole adventures.
    // A steady player acts three times a second, a slow one twice: hits a visitor first, feeds the hungriest fish, picks up a coin,
    // and buys the next useful thing. Real players are slower and enjoy the view, so these times are a floor.
    public sealed class BalanceTests
    {
        // The numbers up to 0.1.91, for comparison.
        const string Before = "{\"goldieGrowth\":1,\"threatMax\":0,\"adventureChomperGap\":{\"x\":180,\"y\":300}," +
            "\"eelGap\":{\"x\":60,\"y\":100},\"crabGap\":{\"x\":60,\"y\":100}}";

        CoveBalance rules;

        [SetUp] public void SetUp() => rules = ScriptableObject.CreateInstance<CoveBalance>();
        [TearDown] public void TearDown() => Object.DestroyImmediate(rules);

        AquariumSimulation New(GameMode mode, CoveBalance with = null)
        {
            var missions = ScriptableObject.CreateInstance<MissionList>();
            if (mode == GameMode.Forest) missions.UseForest();
            if (mode == GameMode.Kingdom) missions.UseKingdom();
            return new AquariumSimulation(with ? with : rules, null, Experiment.Ecosystem, mode) { Missions = missions, EncountersEnabled = true };
        }

        struct Run
        {
            public float third, full, done;
            public int visits, lost;
            public float attacked;
            public override string ToString() =>
                $"3 fish {third:0.0}, full tank {full:0.0}, complete {done:0.0} min, {visits} visits, {attacked:0}% under attack, {lost} fish lost";
        }

        // every: ticks between actions, so a larger number is a slower player.
        Run Play(GameMode mode, CoveBalance with, int every, int rounds = 0)
        {
            var sim = New(mode, with);
            // Earlier rounds (#332), taking the first upgrade offered each time.
            for (int i = 0; i < rounds; i++)
            {
                sim.State.won = true;
                sim = new AquariumSimulation(with, sim.Again(sim.BoonOffer()[0]), Experiment.Ecosystem, mode) { Missions = sim.Missions, EncountersEnabled = true };
            }
            var state = sim.State;
            var run = new Run();
            sim.Starved += _ => run.lost++;
            sim.Crushed += _ => run.lost++;
            int busy = 0, tick = 0, last = 60 * 60 * 90;
            for (; tick < last && run.done == 0; tick++)
            {
                sim.Tick();
                if (state.chomper.Phase == ChomperPhase.Active || state.eel.Phase == EelPhase.Coiled || state.crab.Phase == CrabPhase.Gripping) busy++;
                float minute = tick / 3600f;
                if (run.third == 0 && state.fish.Count >= 3) run.third = minute;
                if (run.full == 0 && state.fish.Count >= with.Capacity) run.full = minute;
                if (sim.SanctuaryReached) run.done = minute;
                if (state.eel.Phase == EelPhase.Coiled && sim.EelInArc && tick % 7 == 0) sim.HitEel(state.eel.pos);
                if (tick % every != 0) continue;
                if (sim.HitChomper(state.chomper.pos)) continue;
                if (state.crab.Phase == CrabPhase.Gripping && state.crab.stagger <= 0)
                {
                    int side = state.crab.held > 0 ? state.crab.heldBy : state.crab.LeftHolds ? -1 : 1;
                    sim.HitCrab(sim.CrabClaw(side));
                    continue;
                }
                Goldie hungry = null;
                foreach (var f in state.fish) if (f.fullness < .45f && (hungry == null || f.fullness < hungry.fullness)) hungry = f;
                // Koro's own goal needs a few coins left for him.
                bool leave = mode == GameMode.Kingdom && state.koro && state.koroPickups < 10;
                if ((hungry == null || !sim.Feed(hungry.pos)) && !leave)
                    foreach (var coin in state.coins)
                        if (coin.active && sim.Sweep(coin.pos, coin.pos, .3f)) break;
                if (sim.BuyLumi() || sim.BuyKoro() || sim.BuyBloo()) continue;
                // One more pellet for every third fish, the next Goldie, then the reef.
                if (state.foodLevel < Mathf.Min(3, state.fish.Count / 3) && sim.BuyUpgrade(Upgrade.Food)) continue;
                if (state.fish.Count < with.Capacity)
                {
                    if (state.balance >= sim.GoldiePrice + 20) sim.Buy();
                }
                else sim.BuyUpgrade(Upgrade.Reef);
            }
            run.visits = state.chomper.count + state.eel.count + state.crab.count;
            run.attacked = 100f * busy / tick;
            return run;
        }

        [Test] public void AdventuresStayBrisk([Values(GameMode.Adventure, GameMode.Forest, GameMode.Kingdom)] GameMode mode)
        {
            var before = ScriptableObject.CreateInstance<CoveBalance>();
            JsonUtility.FromJsonOverwrite(Before, before);
            var was = Play(mode, before, 20);
            var now = Play(mode, rules, 20);
            var slow = Play(mode, rules, 30);
            Object.DestroyImmediate(before);
            Debug.Log($"BALANCE {mode} was: {was}\nBALANCE {mode} now: {now}\nBALANCE {mode} now, slow player: {slow}");
            Assert.Greater(now.done, 0, "can be completed");
            Assert.Greater(slow.done, 0, "by a slow player too");
            Assert.Less(now.third, was.third + 1, "the first Goldies come as quickly as before");
            Assert.Less(now.done, was.done * 1.6f, "and it does not drag on");
            Assert.Greater(now.visits / now.done, 1.5f * was.visits / was.done, "visitors come clearly more often");
            Assert.Less(now.attacked, 40, "with quiet time in between");
        }

        // #332: with their permanent upgrades, later rounds go faster and can always be finished, stronger visitors or not.
        [Test] public void LaterRoundsAreQuickerButStillAGame([Values(GameMode.Adventure, GameMode.Forest, GameMode.Kingdom)] GameMode mode)
        {
            var first = Play(mode, rules, 30);
            string report = $"ROUNDS {mode} 1: {first}";
            foreach (int rounds in new[] { 1, 3, 8, 15 })
            {
                var run = Play(mode, rules, 30, rounds);
                report += $"\nROUNDS {mode} {rounds + 1}: {run}";
                Assert.Greater(run.done, 0, report);
                Assert.Less(run.done, first.done * 1.25f, report);
                Assert.Greater(run.visits, 0, report);
            }
            Debug.Log(report);
        }

        [Test] public void EachGoldieCostsMoreThanTheLast()
        {
            var sim = New(GameMode.Adventure);
            Assert.AreEqual(75, sim.GoldiePrice, "the lesson's price stands");
            int previous = 0;
            while (sim.State.fish.Count < rules.Capacity)
            {
                int price = sim.GoldiePrice;
                if (sim.State.fish.Count > 2) Assert.Greater(price, previous);
                Assert.Zero(price % 5);
                sim.State.balance = price - 1;
                Assert.False(sim.Buy());
                sim.State.balance = price;
                Assert.True(sim.Buy());
                Assert.Zero(sim.State.balance);
                previous = price;
            }
            sim.State.fish.Clear();
            Assert.AreEqual(75, sim.GoldiePrice, "after a disaster the first one is cheap again");
        }

        [Test] public void ChomperGrowsStrongerWithEveryVisit()
        {
            var sim = New(GameMode.Adventure);
            Assert.AreEqual(rules.ChomperHealth, sim.ChomperHealth, "the first visit is as before");
            Assert.False(sim.Fierce(sim.ChomperPower));
            sim.State.chomper.count = rules.FierceFrom;
            Assert.True(sim.Fierce(sim.ChomperPower));
            Assert.Greater(sim.ChomperHealth, rules.ChomperHealth);
            int most = sim.State.chomper.count = 500;
            Assert.AreEqual(rules.ChomperHealth + rules.PowerHealth * rules.ThreatMax, sim.ChomperHealth, "but never without end");
            Assert.Greater(New(GameMode.Kingdom).ChomperHealth, New(GameMode.Forest).ChomperHealth, "and starts stronger in a later aquarium");
            var cove = New(GameMode.Cove);
            cove.State.chomper.count = most;
            Assert.AreEqual(rules.ChomperHealth, cove.ChomperHealth, "Relaxed Cove stays relaxed");
        }

        // #279: strong, he swims faster and on every other visit brings a second one.
        [Test] public void StrongChompersHuntInPairs()
        {
            var sim = New(GameMode.Adventure);
            sim.EncountersEnabled = true;
            sim.State.goals = ~(1 << 31);
            var c = sim.State.chomper;
            for (int visits = 1; visits < 8; visits++)
            {
                c.count = visits;
                Assert.AreEqual(visits >= rules.PairFrom && (visits - rules.PairFrom) % 2 == 0, sim.PairDue, visits + " visits");
            }
            c.count = 500;
            Assert.AreEqual(rules.PairFrom % 2 == 0, sim.PairDue, "it goes on for ever");
            sim.State.fish.Add(new Goldie { id = 2, pos = new Vector2(2, 0), goal = new Vector2(2, 0), fullness = 1 });
            c.count = rules.PairFrom;
            c.nextIn = 0;
            for (int i = 0; i < 1000 && c.Phase != ChomperPhase.Active; i++) sim.Tick();
            var m = sim.State.mate;
            Assert.AreEqual(ChomperPhase.Active, m.Phase);
            Assert.AreEqual(-c.side, m.side, "from the other side");
            Assert.Less(sim.HealthOf(m), sim.ChomperHealth);
            sim.Tick();
            Assert.AreNotEqual(c.target, m.target, "each after his own fish");
            Assert.True(sim.State.Valid());

            int broken = 0, left = 0;
            sim.PairBroken += () => broken++;
            sim.ChomperChanged += p => { if (p == ChomperPhase.Retreating) left++; };
            c.pos = new Vector2(-5, 2);
            m.pos = new Vector2(5, -2);
            c.health = m.health = 1;
            Assert.True(sim.HitChomper(c.pos));
            Assert.AreEqual(1, broken);
            Assert.Zero(left, "the visit goes on");
            Assert.AreSame(m, sim.Chomper, "the game follows the one still hunting");
            Assert.AreEqual(rules.PairFrom, sim.Chomper.count, "he keeps the count of the visits");
            sim.Tick();
            Assert.True(sim.HitChomper(m.pos));
            Assert.AreEqual(1, left);
            for (int i = 0; i < 1000 && sim.Chomper.Phase != ChomperPhase.Idle; i++) sim.Tick();
            Assert.AreEqual(rules.PairFrom + 1, sim.Chomper.count, "one visit, not two");
            Assert.False(sim.Paired);
            Assert.AreEqual(ChomperPhase.Idle, sim.Mate.Phase);
        }

        // #306: whoever loses Goldies meets weaker visitors, so starting over is never the better way on.
        [Test] public void EachGoldieLostMakesTheNextVisitAStepWeaker()
        {
            var sim = New(GameMode.Adventure);
            sim.EncountersEnabled = true;
            sim.State.goals = ~(1 << 31);
            for (int i = 2; i <= 4; i++) sim.State.fish.Add(new Goldie { id = i, pos = new Vector2(i, 0), goal = new Vector2(i, 0), fullness = 1 });
            var c = sim.State.chomper;
            c.count = 40;
            c.nextIn = 1000;
            Assert.AreEqual(rules.ThreatMax, sim.ChomperPower);
            foreach (var f in new[] { sim.State.fish[3], sim.State.fish[2] })
            {
                f.fullness = 0;
                f.empty = rules.StarveDeath;
            }
            sim.Tick();
            Assert.AreEqual(2, sim.State.fish.Count);
            Assert.AreEqual(rules.ThreatMax, sim.ChomperPower, "not before he comes");
            c.nextIn = 0;
            for (int i = 0; i < 5 && c.Phase == ChomperPhase.Idle; i++) sim.Tick();
            Assert.AreEqual(ChomperPhase.Warning, c.Phase);
            Assert.AreEqual(rules.ThreatMax - 2, sim.ChomperPower);
            Assert.True(sim.State.Valid());
            c.count++;
            Assert.AreEqual(rules.ThreatMax - 1, sim.ChomperPower, "and he grows again");
        }

        [Test] public void DrivingAStrongChomperOffPaysMore()
        {
            var sim = New(GameMode.Adventure);
            var c = sim.State.chomper;
            c.count = 4;
            c.phase = (int)ChomperPhase.Active;
            c.pos = Vector2.zero;
            c.health = 1;
            Assert.True(sim.HitChomper(c.pos));
            int coins = 0;
            foreach (var coin in sim.State.coins) if (coin.active) coins++;
            Assert.AreEqual(4 * rules.PowerBounty, coins);
        }
    }
}
