using System;
using UnityEngine;

namespace AquaHaven
{
    // Chomper's encounter (#43, DECISIONS #42). Pure rules on the fixed clock; the view and input come later (#44, #45).
    // Cove: Chomper scares fish and steals coins and food, never hurts a fish, and leaves on its own after a while.
    // Driving it off with taps makes it drop what it stole. Adventure: it stays until driven off.
    public sealed partial class AquariumSimulation
    {
        // Chomper waits just off screen, outside the playable rectangle (|x| <= 8).
        const float OffScreen = 10;

        public readonly GameMode Mode;
        // Off until Chomper has art (#45), so coins never vanish without a visible cause.
        public bool EncountersEnabled { get; set; }
        public Encounter Chomper => State.chomper;
        public event Action<ChomperPhase> ChomperChanged;
        public event Action<Goldie> Scared;
        public event Action<Vector2> Stolen;
        // A coin Chomper pocketed, from where it was (#95); the view flies it into his mouth.
        public event Action<Vector2> CoinStolen;
        // When an attack ends with loot: the coins he spilled (dropped) or got away with (#95).
        public event Action<int, bool> LootSettled;
        public event Action ChomperHit;
        public float ChomperHitRadius => rules.ChomperHitRadius;
        // Where the last damaging tap landed, in tank units; the hit wave starts there (#45).
        public Vector2 ChomperHitAt { get; private set; }
        // 1 just after a hit, falling to 0 when the next tap can land: the view dims Chomper's hit flash while it runs (#44, #45).
        public float ChomperCooldown => rules.ChomperTapCooldown > 0 ? State.chomper.hitCooldown / rules.ChomperTapCooldown : 0;

        void UpdateEncounter()
        {
            var c = State.chomper;
            switch (c.Phase)
            {
                case ChomperPhase.Idle:
                    // One visitor at a time: Chomper waits while Eelshade (#179) or Reefcrab (#196) is here.
                    if (!EncountersEnabled || EelHoldsChomperOff ||
                        State.crab.Phase != CrabPhase.Idle) return;
                    // The first visit follows the first synergy: a Goldie in Lumi's ring with Koro owned (in Adventure, the
                    // mission that grants it, #107).
                    if (c.count == 0 ? !FirstVisitDue : (c.nextIn = Mathf.Max(0, c.nextIn - Step)) > 0) return;
                    c.side = RandomUnit() < .5f ? -1 : 1;
                    c.pos = new Vector2(c.side * OffScreen, (RandomUnit() - .5f) * 4);
                    c.timer = 0;
                    Enter(c, ChomperPhase.Warning);
                    return;
                case ChomperPhase.Warning:
                    if ((c.timer += Step) < rules.ChomperWarning) return;
                    c.timer = 0;
                    c.health = ChomperHealth;
                    c.retarget = 0;
                    c.loot = 0;
                    Enter(c, ChomperPhase.Active);
                    return;
                case ChomperPhase.Active:
                    Hunt(c);
                    return;
                case ChomperPhase.Retreating:
                    if (Slide(c)) return;
                    c.pos = Vector2.MoveTowards(c.pos, new Vector2(c.side * OffScreen, c.pos.y), rules.ChomperRetreatSpeed * Step);
                    if (Mathf.Abs(c.pos.x) < OffScreen) return;
                    c.count++;
                    c.nextIn = NextChomper();
                    c.target = c.loot = 0;
                    Enter(c, ChomperPhase.Idle);
                    return;
            }
        }

        void Enter(Encounter c, ChomperPhase phase)
        {
            c.phase = (int)phase;
            ChomperChanged?.Invoke(phase);
        }

        void Hunt(Encounter c)
        {
            c.timer += Step;
            c.hitCooldown = Mathf.Max(0, c.hitCooldown - Step);
            c.lungeCooldown = Mathf.Max(0, c.lungeCooldown - Step);
            if (Slide(c)) return;
            if ((c.retarget -= Step) <= 0)
            {
                c.target = MostVulnerable();
                c.retarget = rules.ChomperRetarget;
            }
            Goldie prey = c.target > 0 ? State.fish[c.target - 1] : null;
            c.pos = Vector2.MoveTowards(c.pos, prey != null ? prey.pos : Vector2.zero, ChomperSpeed * Step);
            Steal(c);
            float reach = rules.ChomperLungeRange;
            if (prey != null && c.lungeCooldown <= 0 && (prey.pos - c.pos).sqrMagnitude <= reach * reach) Bite(c, prey);
            if (Mode == GameMode.Cove && c.timer >= rules.ChomperCoveLeave) Retreat(c, false);
        }

        // Hungriest first, then the smallest, then the lowest id; fish already fleeing come last.
        int MostVulnerable()
        {
            Goldie best = null;
            foreach (var f in State.fish)
                if (best == null || MoreVulnerable(f, best)) best = f;
            return best?.id ?? 0;
        }

        static bool MoreVulnerable(Goldie a, Goldie b)
        {
            bool aScared = a.scared > 0, bScared = b.scared > 0;
            if (aScared != bScared) return bScared;
            if (a.fullness != b.fullness) return a.fullness < b.fullness;
            if (a.stage != b.stage) return a.stage < b.stage;
            return a.id < b.id;
        }

        // Cove bite: the fish flees and pauses coin production; it is never hurt (DECISIONS #42).
        // Adventure bites with real stakes need adventure-scoped fish (#7) and are not built yet.
        void Bite(Encounter c, Goldie prey)
        {
            c.lungeCooldown = rules.ChomperLungeCooldown;
            c.retarget = 0;
            prey.scared = rules.ChomperScare;
            if (Fierce(ChomperPower)) prey.fullness = Mathf.Max(0, prey.fullness - rules.FierceBite);
            Vector2 away = prey.pos - c.pos;
            if (away.sqrMagnitude < .0001f) away = Vector2.right * -c.side;
            Vector2 flee = prey.pos + away.normalized * 4;
            prey.goal = new Vector2(Mathf.Clamp(flee.x, -6.5f, 6.5f), Mathf.Clamp(flee.y, -2.3f, 2.3f));
            // Release any pellet it had claimed so another fish can take it.
            for (int i = 0; i < State.food.Length; i++)
                if (State.food[i].owner == prey.id) State.food[i].owner = 0;
            Scared?.Invoke(prey);
        }

        // Chomper eats pellets and pockets coins in its path. Retiring the slot first keeps each item counted once.
        void Steal(Encounter c)
        {
            float r2 = rules.ChomperStealRadius * rules.ChomperStealRadius;
            for (int i = 0; i < State.food.Length; i++)
            {
                ref Drop pellet = ref State.food[i];
                if (!pellet.active || (pellet.pos - c.pos).sqrMagnitude > r2) continue;
                pellet.active = false;
                Stolen?.Invoke(pellet.pos);
            }
            for (int i = 0; i < State.coins.Length; i++)
            {
                ref Drop coin = ref State.coins[i];
                // A new coin is safe for a moment, so the player always gets a chance at it (#95).
                if (!coin.active || coin.age < rules.ChomperStealGrace || (coin.pos - c.pos).sqrMagnitude > r2) continue;
                coin.active = false;
                c.loot = (int)Math.Min(int.MaxValue, (long)c.loot + rules.ValueOf(coin));
                CoinStolen?.Invoke(coin.pos);
            }
        }

        // Spreads the loot in a fan from Chomper: staggered pops, sideways speeds from -spill to +spill (#95).
        int Spill(Encounter c)
        {
            var at = new Vector2(Mathf.Clamp(c.pos.x, -7, 7), Mathf.Clamp(c.pos.y, -2.5f, 2.5f));
            int n = c.loot / rules.Value, made = 0;
            for (int i = 0; i < n; i++)
            {
                float spread = n == 1 ? 0 : i / (n - 1f) * 2 - 1;
                int slot = SpawnAt(State.coins, at + new Vector2(spread * .3f, 0));
                if (slot < 0) break;
                State.coins[slot].drift = spread * rules.LootSpillSpeed;
                State.coins[slot].age = i % 3 * .07f;
                made++;
            }
            return made;
        }

        // A tap on Chomper hits it instead of dropping food. Returns true whenever the tap landed on Chomper,
        // even during the tap cooldown, so input never also feeds or collects with it.
        public bool HitChomper(Vector2 p)
        {
            var c = State.chomper;
            float r = rules.ChomperHitRadius;
            if (Paused || c.Phase != ChomperPhase.Active || (p - c.pos).sqrMagnitude > r * r) return false;
            if (c.hitCooldown > 0) return true;
            c.hitCooldown = rules.ChomperTapCooldown;
            c.health--;
            ChomperHitAt = p;
            ChomperHit?.Invoke();
            if (c.health <= 0) Retreat(c, true);
            return true;
        }

        // Driven off, Chomper drops what it stole as coins; leaving on its own (Cove), it keeps it.
        void Retreat(Encounter c, bool drivenOff)
        {
            if (drivenOff) c.loot += ChomperBounty * rules.Value;
            int coins = c.loot / rules.Value;
            if (drivenOff && coins > 0) coins = Spill(c);
            if (drivenOff) State.drivenOff++;
            c.loot = 0;
            c.target = 0;
            c.side = c.pos.x < 0 ? -1 : 1;
            Enter(c, ChomperPhase.Retreating);
            if (coins > 0) LootSettled?.Invoke(coins, drivenOff);
        }
    }
}
