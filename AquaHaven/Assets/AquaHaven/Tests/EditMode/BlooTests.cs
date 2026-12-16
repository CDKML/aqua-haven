using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Bloo's defender rules (#48): unlock and price, repel within the radius, cooldown, no stacking,
    // determinism, saves, and a measurably better encounter than without Bloo.
    public sealed class BlooTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        Encounter Chomper => sim.Chomper;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = New();
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        AquariumSimulation New(GameMode mode = GameMode.Cove) =>
            new AquariumSimulation(rules, null, Experiment.Ecosystem, mode) { EncountersEnabled = true };

        static void StartHunt(AquariumSimulation s)
        {
            s.State.linkSeen = true;
            s.State.koro = true;
            for (int i = 0; i < 600 && s.Chomper.Phase != ChomperPhase.Active; i++) s.Tick();
            Assert.AreEqual(ChomperPhase.Active, s.Chomper.Phase);
            s.Tick();
        }

        static void GiveBloo(AquariumSimulation s)
        {
            s.State.balance += 1000;
            Assert.True(s.BuyBloo());
        }

        [Test] public void OfferedOnlyOnceChomperHasAppeared()
        {
            State.balance = 1000;
            Assert.False(sim.BlooUnlocked);
            Assert.False(sim.BuyBloo(), "not before Chomper shows up");
            StartHunt(sim);
            Assert.True(sim.BlooUnlocked);
            int before = State.balance;
            Assert.True(sim.BuyBloo());
            Assert.AreEqual(before - rules.BlooPrice, State.balance);
            Assert.False(sim.BuyBloo(), "one Bloo per tank");
            Assert.AreEqual(before - rules.BlooPrice, State.balance);
        }

        [Test] public void NeedsTheCoinsAndAnEcosystemTank()
        {
            StartHunt(sim);
            State.balance = rules.BlooPrice - 1;
            Assert.False(sim.BuyBloo());
            var classic = new AquariumSimulation(rules, null, Experiment.Classic) { EncountersEnabled = true };
            classic.State.balance = 1000;
            classic.State.chomper.count = 1;
            Assert.False(classic.BlooUnlocked, "Classic has no ecosystem threat");
            Assert.False(classic.BuyBloo());
        }

        [Test] public void InflatesWhenChomperComesClose()
        {
            StartHunt(sim);
            GiveBloo(sim);
            int repelled = 0;
            sim.BlooRepelled += () => repelled++;
            State.blooPos = Vector2.zero;
            Chomper.pos = new Vector2(rules.BlooRadius * .5f, 0);
            Chomper.lungeCooldown = 0;
            int health = Chomper.health;
            sim.Tick();
            Assert.AreEqual(1, repelled);
            Assert.AreEqual(1, State.blooRepels);
            Assert.AreEqual(health - rules.BlooDamage, Chomper.health, "counts toward driving him off");
            Assert.GreaterOrEqual(Chomper.lungeCooldown, rules.BlooStun - .02f, "can't lunge for a moment");
            Assert.AreEqual(1, sim.BlooRecharge, .02f);
            // The push itself plays out over the knockback slide (#88).
            for (int i = 0; i < Mathf.CeilToInt(rules.BlooKnockTime * 60) + 1; i++) sim.Tick();
            Assert.Greater(Chomper.pos.magnitude, rules.BlooRadius, "pushed out of the radius");
        }

        [Test] public void LeavesChomperAloneOutsideTheRadius()
        {
            StartHunt(sim);
            GiveBloo(sim);
            foreach (var f in State.fish) f.pos = f.goal = new Vector2(-6, 0);
            State.blooPos = new Vector2(-6, 0);
            Chomper.pos = new Vector2(-6 + rules.BlooRadius + 1, 0);
            int health = Chomper.health;
            sim.Tick();
            Assert.Zero(State.blooRepels);
            Assert.AreEqual(health, Chomper.health);
        }

        [Test] public void CooldownAllowsOneInflationAtATime()
        {
            StartHunt(sim);
            GiveBloo(sim);
            for (int i = 0; i < Mathf.CeilToInt(rules.BlooCooldown * 60) - 2; i++)
            {
                Chomper.pos = State.blooPos;
                sim.Tick();
            }
            Assert.AreEqual(1, State.blooRepels, "no second inflation inside the cooldown");
            for (int i = 0; i < 4; i++)
            {
                Chomper.pos = State.blooPos;
                sim.Tick();
            }
            Assert.AreEqual(2, State.blooRepels, "ready again once the cooldown ends");
        }

        // #88: the knockback is a short eased slide, not a jump.
        Vector2 Shove()
        {
            StartHunt(sim);
            GiveBloo(sim);
            State.blooPos = Vector2.zero;
            Chomper.pos = new Vector2(rules.BlooRadius * .5f, 0);
            Chomper.lungeCooldown = 0;
            Vector2 start = Chomper.pos;
            sim.Tick();
            Assert.AreEqual(1, State.blooRepels);
            return start;
        }

        [Test] public void KnockbackSlidesSmoothlyToThePushedPoint()
        {
            Vector2 start = Shove();
            Vector2 end = Chomper.knockTo;
            float total = (end - start).magnitude;
            Assert.Greater(total, rules.BlooKnockback, "the push still covers the full distance");
            Assert.Less((Chomper.pos - start).magnitude, total * .5f, "no teleport on the hit tick");
            int ticks = Mathf.CeilToInt(rules.BlooKnockTime / AquariumSimulation.Step);
            float previous = (Chomper.pos - start).magnitude, firstStep = -1, lastStep = 0;
            for (int i = 0; i < ticks; i++)
            {
                sim.Tick();
                float travelled = (Chomper.pos - start).magnitude, step = travelled - previous;
                Assert.GreaterOrEqual(step, -1e-4f, "always moving away");
                Assert.Less(step, total * .25f, "no jump in any tick");
                if (firstStep < 0) firstStep = step;
                if (step > 0) lastStep = step;
                previous = travelled;
            }
            Assert.Greater(firstStep, lastStep, "eases out: fast first, slow at the end");
            Assert.Zero(Chomper.knockTime);
            Assert.AreEqual(end.x, Chomper.pos.x, .01f);
            Assert.AreEqual(end.y, Chomper.pos.y, .01f);
            Assert.True(State.Valid());
        }

        [Test] public void ReducedMotionShortensTheSlide()
        {
            State.reducedMotion = true;
            Shove();
            Assert.LessOrEqual(Chomper.knockSpan, .12f + 1e-4f);
            Assert.Less(Chomper.knockSpan, rules.BlooKnockTime);
        }

        [Test] public void ASlideSurvivesASave()
        {
            Shove();
            sim.Tick();
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            var reloaded = new AquariumSimulation(rules, copy, Experiment.Ecosystem, GameMode.Cove) { EncountersEnabled = true };
            for (int i = 0; i < 30; i++) reloaded.Tick();
            Assert.Zero(reloaded.Chomper.knockTime);
            Assert.AreEqual(copy.chomper.knockTo.x, reloaded.Chomper.pos.x, 1.5f, "finished near the pushed point");
        }

        [Test] public void ADefeatSlidesBeforeRetreating()
        {
            StartHunt(sim);
            GiveBloo(sim);
            Chomper.health = rules.BlooDamage;
            State.blooPos = Vector2.zero;
            Chomper.pos = new Vector2(rules.BlooRadius * .5f, 0);
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Retreating, Chomper.Phase);
            Assert.Greater(Chomper.knockTime, 0, "the push plays out before he swims off");
            for (int i = 0; i < Mathf.CeilToInt(rules.BlooKnockTime * 60) + 1; i++) sim.Tick();
            Assert.Zero(Chomper.knockTime);
        }

        [Test] public void InflatesOnlyDuringAnAttack()
        {
            StartHunt(sim);
            GiveBloo(sim);
            Chomper.phase = (int)ChomperPhase.Retreating;
            Chomper.pos = State.blooPos;
            sim.Tick();
            Assert.Zero(State.blooRepels);
        }

        [Test] public void DrivingHimOffDropsTheLoot()
        {
            StartHunt(sim);
            GiveBloo(sim);
            Chomper.health = rules.BlooDamage;
            Chomper.loot = rules.Value * 2;
            Chomper.pos = State.blooPos;
            sim.Tick();
            Assert.AreEqual(ChomperPhase.Retreating, Chomper.Phase);
            int coins = 0;
            foreach (var c in State.coins) if (c.active) coins++;
            Assert.GreaterOrEqual(coins, 2);
        }

        [Test] public void GuardsTheFishChomperIsAfter()
        {
            StartHunt(sim);
            State.balance = 1000;
            Assert.True(sim.Buy());
            GiveBloo(sim);
            Assert.Greater(Chomper.target, 0);
            var prey = State.fish[Chomper.target - 1];
            State.blooPos = prey.pos + new Vector2(0, 2);
            float start = (State.blooPos - prey.pos).magnitude;
            Chomper.pos = new Vector2(9, 2.5f);
            sim.Tick();
            Assert.Less((State.blooPos - State.fish[Chomper.target - 1].pos).magnitude, start + .05f);
        }

        [Test] public void SameInputsGiveTheSameDefence()
        {
            var other = New();
            foreach (var s in new[] { sim, other })
            {
                s.State.balance = 1000;
                s.Buy();
                StartHunt(s);
                GiveBloo(s);
                for (int i = 0; i < 1200; i++) s.Tick();
            }
            Assert.AreEqual(JsonUtility.ToJson(sim.State), JsonUtility.ToJson(other.State));
        }

        [Test] public void SavesKeepBlooAndOldSavesLoad()
        {
            StartHunt(sim);
            GiveBloo(sim);
            Chomper.pos = State.blooPos;
            sim.Tick();
            var json = JsonUtility.ToJson(State);
            var restored = JsonUtility.FromJson<TankState>(json);
            Assert.True(restored.Valid());
            Assert.True(restored.bloo);
            Assert.AreEqual(State.blooCooldown, restored.blooCooldown, 1e-5f);
            Assert.AreEqual(1, restored.blooRepels);
            var old = JsonUtility.FromJson<TankState>(json.Replace("\"bloo\"", "\"unused1\"")
                .Replace("\"blooPos\"", "\"unused2\"").Replace("\"blooCooldown\"", "\"unused3\""));
            Assert.True(old.Valid());
            Assert.False(old.bloo);
            restored.blooCooldown = -1;
            Assert.False(restored.Valid());
        }

        // #49: Bloo braces (inflate pose and sound) as Chomper closes in, before the shove.
        [Test] public void BracesAsChomperClosesInThenShoves()
        {
            StartHunt(sim);
            GiveBloo(sim);
            int braces = 0;
            sim.BlooBracing += () => braces++;
            foreach (var f in State.fish) f.pos = f.goal = new Vector2(-6, 0);
            State.blooPos = new Vector2(-6, 0);
            Chomper.target = 0;
            Chomper.retarget = 1000;
            Chomper.pos = new Vector2(-6 + rules.BlooRadius * (AquariumSimulation.BraceRange + .5f), 0);
            sim.Tick();
            Assert.False(sim.BlooBraced, "too far to brace");
            Chomper.pos = new Vector2(-6 + rules.BlooRadius * (AquariumSimulation.BraceRange - .2f), 0);
            sim.Tick();
            sim.Tick();
            Assert.True(sim.BlooBraced);
            Assert.AreEqual(1, braces, "one cue per approach");
            Assert.Zero(State.blooRepels, "bracing is not a shove");
            Chomper.pos = State.blooPos;
            sim.Tick();
            Assert.AreEqual(1, State.blooRepels);
            Assert.False(sim.BlooBraced, "recharging after the shove");
            Chomper.pos = State.blooPos + Vector2.right * rules.BlooRadius * 1.2f;
            sim.Tick();
            Assert.False(sim.BlooBraced, "no brace while recharging");
        }

        // The acceptance comparison (#48): the same seeded attack with and without Bloo.
        [TestCase(GameMode.Cove)]
        [TestCase(GameMode.Adventure)]
        public void BlooMeasurablyImprovesTheEncounter(GameMode mode)
        {
            var without = Run(mode, false);
            var with = Run(mode, true);
            Assert.Less(with.bites, without.bites, "fewer fish scared");
            Assert.Less(with.seconds, without.seconds, "Chomper leaves sooner");
            Assert.True(with.drivenOff, "Bloo alone drives Chomper off");
        }

        (int bites, float seconds, bool drivenOff) Run(GameMode mode, bool bloo)
        {
            var s = New(mode);
            s.State.balance = 1000;
            s.Buy();
            s.Buy();
            int bites = 0;
            bool drivenOff = false;
            s.Scared += _ => bites++;
            StartHunt(s);
            if (bloo) GiveBloo(s);
            s.ChomperChanged += phase => { if (phase == ChomperPhase.Retreating) drivenOff = s.Chomper.health <= 0; };
            int ticks = 0;
            // No taps: the outcome depends only on the tank's composition. Capped at a minute for Adventure.
            while (s.Chomper.Phase == ChomperPhase.Active && ticks < 3600)
            {
                s.Tick();
                ticks++;
            }
            return (bites, ticks / 60f, drivenOff);
        }
    }
}
