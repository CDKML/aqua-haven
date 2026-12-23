using System;
using UnityEngine;

namespace AquaHaven
{
    // Bloo, the defender (#48, GAME_DESIGN: repels threat near allies with cooldown). Pure rules on the fixed clock;
    // art, shop slot and the danger-only radius come with #49.
    // Bloo follows the fish and, during an attack, guards Chomper's current target. When Chomper comes within
    // its radius and it is ready, Bloo inflates: Chomper is pushed away, can't lunge for a moment and takes damage
    // toward being driven off. One Bloo per tank and one inflation per cooldown, so defence never stacks.
    public sealed partial class AquariumSimulation
    {
        public event Action BlooRepelled;
        // 1 just after an inflation, falling to 0 when Bloo is ready again: for the view (#49).
        public float BlooRecharge => BlooCooldown > 0 ? Mathf.Clamp01(State.blooCooldown / BlooCooldown) : 0;

        // Bloo is offered once Chomper has shown up, so the player has met the threat it answers; in Adventure, once
        // the mission that grants it is done (#107).
        public bool BlooUnlocked => Ecosystem && (State.bloo || (missions != null ? Granted(MissionUnlock.Bloo)
            : State.chomper.count > 0 || State.chomper.Phase != ChomperPhase.Idle));

        public bool BuyBloo()
        {
            if (Paused || State.bloo || !BlooUnlocked || State.balance < rules.BlooPrice) return false;
            State.balance -= rules.BlooPrice;
            State.bloo = true;
            State.blooPos = Guarded();
            State.blooCooldown = 0;
            return true;
        }

        void UpdateBloo()
        {
            State.blooCooldown = Mathf.Max(0, State.blooCooldown - Step);
            State.blooPos = Vector2.MoveTowards(State.blooPos, Guarded(), rules.BlooSpeed * Step);
            var c = NearestChomper(State.blooPos);
            float r = BlooRadius, near = (c.pos - State.blooPos).sqrMagnitude;
            bool attack = c.Phase == ChomperPhase.Active && State.blooCooldown <= 0;
            if (attack && near <= r * r)
            {
                BlooBraced = false;
                Repel(c);
                return;
            }
            // Ready with Chomper closing in: Bloo puffs up before it shoves (#49). Not saved; a reload re-derives it.
            float brace = r * BraceRange;
            bool braced = attack && near <= brace * brace;
            if (braced && !BlooBraced) BlooBracing?.Invoke();
            BlooBraced = braced;
        }

        // Bloo starts to inflate when Chomper is within this many radii, so the shove never comes out of nowhere.
        public const float BraceRange = 1.8f;
        public event Action BlooBracing;
        public bool BlooBraced { get; private set; }
        public bool BlooOwned => Ecosystem && State.bloo;

        // During an attack Bloo stands a body length off the fish Chomper is after, on his side, so it shields
        // without hiding it (#49); otherwise it swims just above the school.
        Vector2 Guarded()
        {
            var c = NearestChomper(State.blooPos);
            float gap = rules.BlooGuardGap;
            if (c.Phase == ChomperPhase.Active && c.target > 0 && c.target <= State.fish.Count)
            {
                Vector2 prey = State.fish[c.target - 1].pos;
                Vector2 toward = c.pos - prey;
                return prey + (toward.sqrMagnitude > .0001f ? toward.normalized : Vector2.up) * gap;
            }
            Vector2 sum = Vector2.zero;
            foreach (var f in State.fish) sum += f.pos;
            Vector2 school = State.fish.Count > 0 ? sum / State.fish.Count : Vector2.zero;
            return new Vector2(school.x, Mathf.Min(2.5f, school.y + gap));
        }

        const float ReducedKnock = .12f;

        // One tick of the knockback slide; true while Chomper is still being pushed and should do nothing else.
        static bool Slide(Encounter c)
        {
            if (c.knockTime <= 0) return false;
            c.knockTime = Mathf.Max(0, c.knockTime - Step);
            float k = 1 - c.knockTime / c.knockSpan, eased = 1 - (1 - k) * (1 - k) * (1 - k);
            c.pos = Vector2.Lerp(c.knockFrom, c.knockTo, eased);
            return true;
        }

        void Repel(Encounter c)
        {
            State.blooCooldown = BlooCooldown;
            State.blooRepels++;
            Vector2 away = c.pos - State.blooPos;
            if (away.sqrMagnitude < .0001f) away = Vector2.right * (c.side != 0 ? c.side : 1);
            Vector2 pushed = State.blooPos + away.normalized * (BlooRadius + rules.BlooKnockback);
            Shove(c, pushed, BlooDamage);
            BlooRepelled?.Invoke();
            // Like taps, Bloo driving Chomper off makes him drop what he stole.
            if (c.health <= 0) Retreat(c, true);
        }

        // Throws Chomper back and stuns him; the caller sends him off when no health is left.
        void Shove(Encounter c, Vector2 pushed, int damage)
        {
            // The hit commits now; only the movement is spread over a short eased slide (#88), shorter with Reduced motion.
            c.knockFrom = c.pos;
            c.knockTo = new Vector2(Mathf.Clamp(pushed.x, -9.5f, 9.5f), Mathf.Clamp(pushed.y, -2.8f, 2.8f));
            c.knockSpan = State.reducedMotion ? Mathf.Min(ReducedKnock, rules.BlooKnockTime) : rules.BlooKnockTime;
            c.knockTime = c.knockSpan;
            if (c.knockSpan <= 0) c.pos = c.knockTo;
            c.lungeCooldown = Mathf.Max(c.lungeCooldown, rules.BlooStun);
            c.retarget = 0;
            c.health = Mathf.Max(0, c.health - damage);
        }
    }
}
