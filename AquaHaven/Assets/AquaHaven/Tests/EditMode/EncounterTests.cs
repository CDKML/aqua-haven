using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Chomper's encounter rules (#43): trigger, warning, target choice, Cove bite and theft, taps, leaving, saves.
    public sealed class EncounterTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        Encounter Chomper => sim.Chomper;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = New(GameMode.Cove);
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        AquariumSimulation New(GameMode mode, TankState saved = null) =>
            new AquariumSimulation(rules, saved, Experiment.Ecosystem, mode) { EncountersEnabled = true };

        void Ticks(int count, AquariumSimulation on = null)
        {
            for (int i = 0; i < count; i++) (on ?? sim).Tick();
        }

        static int Ticks(float seconds) => Mathf.CeilToInt(seconds * 60);

        void Synergy()
        {
            State.linkSeen = true;
            State.koro = true;
        }

        // Synergy, through the warning, then one hunting tick so a target is chosen.
        void StartHunt(AquariumSimulation on = null)
        {
            var s = on ?? sim;
            s.State.linkSeen = true;
            s.State.koro = true;
            for (int i = 0; i < 600 && s.Chomper.Phase != ChomperPhase.Active; i++) s.Tick();
            Assert.AreEqual(ChomperPhase.Active, s.Chomper.Phase);
            s.Tick();
        }

        // Keeps every fish on the far side from Chomper's entry, out of lunge range while a test looks.
        void FishFarLeft()
        {
            foreach (var f in State.fish) f.pos = f.goal = new Vector2(-6, f.id * .5f);
        }

        [Test] public void FirstVisitWaitsForTheFirstSynergy()
        {
            Ticks(60);
            Assert.AreEqual(ChomperPhase.Idle, Chomper.Phase, "no synergy yet");
            sim.EncountersEnabled = false;
            Synergy();
            Ticks(60);
            Assert.AreEqual(ChomperPhase.Idle, Chomper.Phase, "off until Chomper has art (#45)");
            var classic = new AquariumSimulation(rules, null, Experiment.Classic) { EncountersEnabled = true };
            classic.State.linkSeen = classic.State.koro = true;
            Ticks(60, classic);
            Assert.AreEqual(ChomperPhase.Idle, classic.Chomper.Phase, "Classic has no ecosystem threat");
            sim.EncountersEnabled = true;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Warning, Chomper.Phase);
        }

        [Test] public void WarningTelegraphsThenChomperEntersAtFullHealth()
        {
            ChomperPhase? changed = null;
            sim.ChomperChanged += phase => changed = phase;
            Synergy();
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Warning, changed);
            Assert.AreEqual(10, Mathf.Abs(Chomper.pos.x), 1e-4f, "waits off screen on its entry side");
            Ticks(Ticks(rules.ChomperWarning) - 2);
            Assert.AreEqual(ChomperPhase.Warning, Chomper.Phase);
            Assert.False(sim.HitChomper(Chomper.pos), "cannot be hit during the warning");
            Ticks(3);
            Assert.AreEqual(ChomperPhase.Active, changed);
            Assert.AreEqual(rules.ChomperHealth, Chomper.health);
        }

        [Test] public void HuntsTheMostVulnerableFish()
        {
            State.balance = 1000;
            Assert.True(sim.Buy());
            Assert.True(sim.Buy());
            Goldie a = State.fish[0], b = State.fish[1], c = State.fish[2];
            a.fullness = .8f;
            b.fullness = .3f;
            c.fullness = .3f;
            b.stage = 1;
            FishFarLeft();
            StartHunt();
            Chomper.pos = new Vector2(9, 0);
            Assert.AreEqual(3, Chomper.target, "hungriest, then smallest");
            c.stage = 1;
            Ticks(Ticks(rules.ChomperRetarget) + 1);
            Assert.AreEqual(2, Chomper.target, "then the lowest id");
            b.scared = c.scared = 5;
            Ticks(Ticks(rules.ChomperRetarget) + 1);
            Assert.AreEqual(1, Chomper.target, "fleeing fish come last");
        }

        [Test] public void CoveBiteScaresWithoutHurtingAndPausesCoins()
        {
            var fish = State.fish[0];
            fish.stage = 1;
            FishFarLeft();
            StartHunt();
            fish.production = 2;
            Goldie bitten = null;
            sim.Scared += f => bitten = f;
            Chomper.pos = fish.pos + Vector2.right * .2f;
            float fullness = fish.fullness;
            sim.Tick();
            Assert.AreSame(fish, bitten);
            Assert.AreEqual(rules.ChomperScare, fish.scared, .05f);
            Assert.AreEqual(1, State.fish.Count, "no fish is ever lost in the Cove");
            Assert.AreEqual(fullness, fish.fullness, .01f, "a bite takes no fullness");
            Assert.Greater(Chomper.lungeCooldown, 0);
            Chomper.lungeCooldown = 1000; // no second bite while the scare runs out
            Ticks(60);
            Assert.AreEqual(2, fish.production, 1e-4f, "no coin production while scared");
            Ticks(Ticks(rules.ChomperScare));
            Assert.Zero(fish.scared);
        }

        [Test] public void StealsCoinsAndFoodInItsPath()
        {
            StartHunt();
            State.fish[0].pos = new Vector2(-6, 2);
            Chomper.pos = new Vector2(3, -1);
            // Old enough to steal: a fresh coin is safe for a moment (#95).
            State.coins[0] = new Drop { active = true, pos = Chomper.pos, pickupId = ++State.lastPickup, age = rules.ChomperStealGrace };
            State.food[0] = new Drop { active = true, pos = Chomper.pos + Vector2.up * .3f };
            int balance = State.balance;
            sim.Tick();
            Assert.False(State.coins[0].active);
            Assert.False(State.food[0].active);
            Assert.AreEqual(rules.Value, Chomper.loot);
            Assert.AreEqual(balance, State.balance, "stolen coins never reach the player");
            Assert.False(sim.TryCollect(0, State.coins[0].pickupId), "a stolen coin cannot also be collected");
        }

        [Test] public void EightTapsDriveItOffAndItDropsWhatItStole()
        {
            StartHunt();
            Chomper.pos = new Vector2(2, 0);
            Chomper.loot = rules.Value * 2;
            Assert.False(sim.HitChomper(Chomper.pos + Vector2.right * (rules.ChomperHitRadius + .1f)), "a miss");
            int hits = 0;
            sim.ChomperHit += () => hits++;
            for (int i = 0; i < rules.ChomperHealth; i++)
            {
                Assert.True(sim.HitChomper(Chomper.pos));
                if (i == 0)
                {
                    Assert.True(sim.HitChomper(Chomper.pos), "a tap during the cooldown still lands on Chomper");
                    Assert.AreEqual(1, hits, "but deals no damage");
                }
                if (Chomper.Phase == ChomperPhase.Active) Ticks(Ticks(rules.ChomperTapCooldown) + 1);
            }
            Assert.AreEqual(rules.ChomperHealth, hits);
            Assert.AreEqual(ChomperPhase.Retreating, Chomper.Phase);
            Assert.Zero(Chomper.loot);
            int dropped = 0;
            foreach (var coin in State.coins) if (coin.active) dropped++;
            Assert.AreEqual(2, dropped, "the stolen coins come back");
        }

        [Test] public void CooldownSignalRunsFromOneToZero()
        {
            StartHunt();
            Assert.Zero(sim.ChomperCooldown);
            Assert.True(sim.HitChomper(Chomper.pos));
            Assert.AreEqual(1, sim.ChomperCooldown, 1e-4f, "full right after a hit");
            sim.Tick();
            Assert.That(sim.ChomperCooldown, Is.InRange(.01f, .99f));
            Ticks(Ticks(rules.ChomperTapCooldown) + 1);
            Assert.Zero(sim.ChomperCooldown, "ready for the next tap");
        }

        [Test] public void InTheCoveItLeavesOnItsOwnKeepingTheLoot()
        {
            StartHunt();
            State.fish[0].pos = new Vector2(-6, 2);
            Chomper.loot = rules.Value;
            Ticks(Ticks(rules.ChomperCoveLeave) - 10);
            Assert.AreEqual(ChomperPhase.Active, Chomper.Phase);
            Ticks(12);
            Assert.AreEqual(ChomperPhase.Retreating, Chomper.Phase);
            foreach (var coin in State.coins) Assert.False(coin.active, "leaving on its own, it keeps what it stole");
            Ticks(Ticks(20 / rules.ChomperRetreatSpeed) + 1);
            Assert.AreEqual(ChomperPhase.Idle, Chomper.Phase);
            Assert.AreEqual(1, Chomper.count);
            Assert.That(Chomper.nextIn, Is.InRange(180f, 300f));
        }

        [Test] public void InAdventureItStaysUntilDrivenOff()
        {
            var adventure = New(GameMode.Adventure);
            StartHunt(adventure);
            Ticks(Ticks(rules.ChomperCoveLeave * 2), adventure);
            Assert.AreEqual(ChomperPhase.Active, adventure.Chomper.Phase);
        }

        [Test] public void LaterVisitsFollowTheGap()
        {
            StartHunt();
            Chomper.health = 1;
            Assert.True(sim.HitChomper(Chomper.pos));
            Ticks(Ticks(20 / rules.ChomperRetreatSpeed) + 1);
            Assert.AreEqual(ChomperPhase.Idle, Chomper.Phase);
            Chomper.nextIn = .5f;
            Ticks(20);
            Assert.AreEqual(ChomperPhase.Idle, Chomper.Phase);
            Ticks(15);
            Assert.AreEqual(ChomperPhase.Warning, Chomper.Phase);
        }

        [Test] public void SavesMidEncounterRestoreTheSameHunt()
        {
            StartHunt();
            Ticks(90);
            var json = JsonUtility.ToJson(State);
            var restored = JsonUtility.FromJson<TankState>(json);
            Assert.True(restored.Valid());
            var copy = New(GameMode.Cove, restored);
            Ticks(300);
            Ticks(300, copy);
            Assert.AreEqual(JsonUtility.ToJson(State), JsonUtility.ToJson(copy.State), "replays stay deterministic");
            // A tank saved before Chomper existed loads idle.
            var old = JsonUtility.FromJson<TankState>(json.Replace("\"chomper\"", "\"unused\""));
            Assert.True(old.Valid());
            Assert.AreEqual(ChomperPhase.Idle, old.chomper.Phase);
            restored.chomper.phase = 7;
            Assert.False(restored.Valid());
        }
    }
}
