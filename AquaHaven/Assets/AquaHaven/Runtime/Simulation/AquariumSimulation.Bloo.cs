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
        public float BlooRadius => rules.BlooRadius;
        // 1 just after an inflation, falling to 0 when Bloo is ready again: for the view (#49).
        public float BlooRecharge => rules.BlooCooldown > 0 ? State.blooCooldown / rules.BlooCooldown : 0;

        // Bloo is offered once Chomper has shown up, so the player has met the threat it answers.
        public bool BlooUnlocked =>
            Ecosystem && (State.chomper.count > 0 || State.chomper.Phase != ChomperPhase.Idle);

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
            var c = State.chomper;
            float r = rules.BlooRadius;
            if (c.Phase != ChomperPhase.Active || State.blooCooldown > 0 ||
                (c.pos - State.blooPos).sqrMagnitude > r * r) return;
            Repel(c);
        }

        // During an attack Bloo shields the fish Chomper is after; otherwise it stays with the school.
        Vector2 Guarded()
        {
            var c = State.chomper;
            if (c.Phase == ChomperPhase.Active && c.target > 0 && c.target <= State.fish.Count)
                return State.fish[c.target - 1].pos;
            Vector2 sum = Vector2.zero;
            foreach (var f in State.fish) sum += f.pos;
            return State.fish.Count > 0 ? sum / State.fish.Count : Vector2.zero;
        }

        void Repel(Encounter c)
        {
            State.blooCooldown = rules.BlooCooldown;
            State.blooRepels++;
            Vector2 away = c.pos - State.blooPos;
            if (away.sqrMagnitude < .0001f) away = Vector2.right * (c.side != 0 ? c.side : 1);
            Vector2 pushed = State.blooPos + away.normalized * (rules.BlooRadius + rules.BlooKnockback);
            c.pos = new Vector2(Mathf.Clamp(pushed.x, -9.5f, 9.5f), Mathf.Clamp(pushed.y, -2.8f, 2.8f));
            c.lungeCooldown = Mathf.Max(c.lungeCooldown, rules.BlooStun);
            c.retarget = 0;
            c.health = Mathf.Max(0, c.health - rules.BlooDamage);
            BlooRepelled?.Invoke();
            // Like taps, Bloo driving Chomper off makes him drop what he stole.
            if (c.health <= 0) Retreat(c, true);
        }
    }
}
