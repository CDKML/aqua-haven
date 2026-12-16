using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Chomper's loot made readable (#95): new coins are safe for a moment and pop out of his reach,
    // a theft is announced, and driving him off spills the loot in a fan instead of a row.
    public sealed class LootTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        Encounter Chomper => sim.Chomper;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem, GameMode.Cove) { EncountersEnabled = true };
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        void StartHunt()
        {
            State.linkSeen = true;
            State.koro = true;
            for (int i = 0; i < 600 && Chomper.Phase != ChomperPhase.Active; i++) sim.Tick();
            Assert.AreEqual(ChomperPhase.Active, Chomper.Phase);
            sim.Tick();
            // Keep the fish away, so only the coins under test are near him.
            foreach (var f in State.fish) f.pos = f.goal = new Vector2(-7, 2);
            for (int i = 0; i < State.coins.Length; i++) State.coins[i].active = false;
        }

        int ActiveCoins()
        {
            int n = 0;
            foreach (var c in State.coins) if (c.active) n++;
            return n;
        }

        [Test] public void ANewCoinIsSafeForAMoment()
        {
            StartHunt();
            Chomper.pos = new Vector2(3, 0);
            State.coins[0] = new Drop { active = true, pos = Chomper.pos, pickupId = ++State.lastPickup };
            int stolen = 0;
            sim.CoinStolen += _ => stolen++;
            int graceTicks = Mathf.FloorToInt(rules.ChomperStealGrace / AquariumSimulation.Step) - 2;
            for (int i = 0; i < graceTicks; i++)
            {
                State.coins[0].pos = Chomper.pos;
                sim.Tick();
            }
            Assert.True(State.coins[0].active, "still the player's to grab");
            Assert.Zero(stolen);
            for (int i = 0; i < 4; i++)
            {
                State.coins[0].pos = Chomper.pos;
                sim.Tick();
            }
            Assert.False(State.coins[0].active, "fair game once the grace ends");
            Assert.AreEqual(1, stolen);
            Assert.AreEqual(rules.Value, Chomper.loot);
        }

        [Test] public void ATheftIsAnnouncedWithWhereTheCoinWas()
        {
            StartHunt();
            Chomper.pos = new Vector2(2, -1);
            var at = Chomper.pos + Vector2.right * .3f;
            State.coins[0] = new Drop { active = true, pos = at, pickupId = ++State.lastPickup, age = rules.ChomperStealGrace };
            Vector2? seen = null;
            sim.CoinStolen += p => seen = p;
            sim.Tick();
            Assert.True(seen.HasValue);
            Assert.AreEqual(at.x, seen.Value.x, .1f);
        }

        [Test] public void ACoinMadeByChomperPopsAwayFromHim()
        {
            StartHunt();
            var fish = State.fish[0];
            fish.stage = 1;
            fish.fullness = 1;
            fish.pos = fish.goal = new Vector2(1, 0);
            Chomper.pos = new Vector2(.6f, 0);
            Chomper.lungeCooldown = 999;
            fish.production = rules.Period;
            sim.Tick();
            int slot = -1;
            for (int i = 0; i < State.coins.Length; i++) if (State.coins[i].active) slot = i;
            Assert.GreaterOrEqual(slot, 0, "the Goldie made a coin");
            Assert.Greater(State.coins[slot].drift, 0, "pops to the side away from Chomper");
            float start = State.coins[slot].pos.x;
            for (int i = 0; i < 30; i++) sim.Tick();
            Assert.Greater(State.coins[slot].pos.x - start, .6f, "travels clear of his steal radius");
            Assert.True(State.Valid());
        }

        [Test] public void ACoinMadeFarFromChomperDoesNotPop()
        {
            StartHunt();
            var fish = State.fish[0];
            fish.stage = 1;
            fish.fullness = 1;
            Chomper.pos = new Vector2(6, 0);
            fish.production = rules.Period;
            sim.Tick();
            foreach (var c in State.coins) if (c.active) Assert.Zero(c.drift);
        }

        [Test] public void DrivenOffHeSpillsTheLootInAFan()
        {
            StartHunt();
            Chomper.pos = new Vector2(1, 0);
            Chomper.loot = rules.Value * 5;
            Chomper.health = 1;
            int settled = 0;
            bool dropped = false;
            sim.LootSettled += (n, d) => { settled = n; dropped = d; };
            Assert.True(sim.HitChomper(Chomper.pos));
            Assert.AreEqual(5, settled);
            Assert.True(dropped);
            Assert.AreEqual(5, ActiveCoins());
            int left = 0, right = 0;
            foreach (var c in State.coins)
            {
                if (!c.active) continue;
                if (c.drift < 0) left++;
                if (c.drift > 0) right++;
            }
            Assert.AreEqual(2, left);
            Assert.AreEqual(2, right);
            for (int i = 0; i < 60; i++) sim.Tick();
            float min = 99, max = -99, minY = 99, maxY = -99;
            foreach (var c in State.coins)
            {
                if (!c.active) continue;
                min = Mathf.Min(min, c.pos.x);
                max = Mathf.Max(max, c.pos.x);
                minY = Mathf.Min(minY, c.pos.y);
                maxY = Mathf.Max(maxY, c.pos.y);
            }
            Assert.Greater(max - min, 1.6f, "scattered wide, not a tidy row");
            Assert.Greater(maxY - minY, .05f, "staggered pops, not one line");
            Assert.True(State.Valid());
        }

        [Test] public void LeavingOnHisOwnReportsWhatHeGotAwayWith()
        {
            StartHunt();
            Chomper.loot = rules.Value * 3;
            int settled = 0;
            bool dropped = true;
            sim.LootSettled += (n, d) => { settled = n; dropped = d; };
            for (int i = 0; i < Mathf.CeilToInt(rules.ChomperCoveLeave * 60) + 2 && Chomper.Phase == ChomperPhase.Active; i++)
            {
                foreach (var f in State.fish) f.pos = f.goal = new Vector2(-7, 2);
                sim.Tick();
            }
            Assert.AreEqual(ChomperPhase.Retreating, Chomper.Phase);
            Assert.AreEqual(3, settled);
            Assert.False(dropped);
        }

        [Test] public void NoLootNoReport()
        {
            StartHunt();
            Chomper.loot = 0;
            Chomper.health = 1;
            int reports = 0;
            sim.LootSettled += (n, d) => reports++;
            Assert.True(sim.HitChomper(Chomper.pos));
            Assert.Zero(reports);
        }

        [Test] public void DriftIsSavedAndBounded()
        {
            State.coins[0] = new Drop { active = true, pos = Vector2.zero, pickupId = ++State.lastPickup, drift = 2 };
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(2, copy.coins[0].drift);
            copy.coins[0].drift = float.NaN;
            Assert.False(copy.Valid(), "a corrupt drift is rejected");
        }
    }
}
