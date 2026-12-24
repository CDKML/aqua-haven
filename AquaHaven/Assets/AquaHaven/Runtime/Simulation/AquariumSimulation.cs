using System;
using UnityEngine;

namespace AquaHaven
{
    // One fixed-step clock. The playable rectangle is independent of screen dimensions.
    public sealed partial class AquariumSimulation
    {
        public const float Step = 1f / 60;
        public readonly TankState State;
        readonly CoveBalance rules;
        public readonly bool Ecosystem;
        public bool HelpersUnlocked
        {
            get
            {
                if (Ecosystem) foreach (var f in State.fish) if (f.stage > 0) return true;
                return false;
            }
        }
        public event Action<Goldie> AuraChanged;
        public event Action KoroCollected;
        readonly AuraSystem.Source[] sources = new AuraSystem.Source[1];
        public event Action<Goldie> Ate, Grew, Produced;
        public event Action<Vector2> Collected;
        // A coin that faded on the sand, and a pellet nobody ate (#236).
        public event Action CoinFaded, FoodWasted;
        public bool Paused { get; set; }
        public bool CanBuy => State.balance >= GoldiePrice && State.fish.Count < rules.Capacity;
        public bool Recovery => State.balance < rules.Food && !Any(State.coins) && !Any(State.food);

        public AquariumSimulation(CoveBalance rules, TankState saved = null, Experiment? variant = null,
            GameMode mode = GameMode.Cove)
        {
            this.rules = rules;
            Ecosystem = (variant ?? rules.Variant) == Experiment.Ecosystem;
            Mode = mode;
            State = saved ?? new TankState { balance = rules.Start };
            if (saved == null) AddFish(Vector2.zero);
            else if (State.threatVersion < ThreatVersion) ForgetOldVisits();
            State.threatVersion = ThreatVersion;
            // Tanks saved before #80 count the coins already collected as earned; their timeline starts now.
            if (State.earned == 0 && State.collected > 0) State.earned = (int)Math.Min(int.MaxValue, (long)State.collected * rules.Value);
            State.lumiPos = LumiAt();
            // Restore an M1 tank, including coins dropped before pickup IDs existed.
            for (int i = 0; i < State.coins.Length; i++)
                if (State.coins[i].active && State.coins[i].pickupId == 0) State.coins[i].pickupId = ++State.lastPickup;
        }

        static bool Any(Drop[] pool)
        {
            foreach (var drop in pool) if (drop.active) return true;
            return false;
        }

        float RandomUnit()
        {
            State.seed = unchecked(State.seed * 1664525 + 1013904223);
            return ((uint)State.seed >> 8) / 16777216f;
        }

        Vector2 Destination() => new Vector2((RandomUnit() - .5f) * 13, (RandomUnit() - .5f) * 4.6f);

        void AddFish(Vector2 position) => State.fish.Add(new Goldie
            { id = State.fish.Count + 1, pos = position, goal = Destination() });

        public bool Buy()
        {
            if (Paused || !CanBuy) return false;
            State.balance -= GoldiePrice;
            AddFish(Destination());
            return true;
        }

        public bool BuyLumi() => BuyHelper(ref State.lumi, rules.LumiPrice, LumiUnlocked);
        public bool BuyKoro() => BuyHelper(ref State.koro, rules.KoroPrice, KoroUnlocked);

        bool BuyHelper(ref bool owned, int price, bool unlocked)
        {
            if (Paused || owned || !unlocked || State.balance < price) return false;
            State.balance -= price;
            owned = true;
            return true;
        }

        public bool Feed(Vector2 p)
        {
            if (Paused || Mathf.Abs(p.x) > 8 || Mathf.Abs(p.y) > 3) return false;
            int price = Recovery || Guiding ? 0 : rules.Food;
            if (State.balance < price || FoodFull || !Spawn(State.food, p)) return false;
            State.balance -= price;
            return true;
        }

        bool Spawn(Drop[] pool, Vector2 p) => SpawnAt(pool, p) >= 0;

        // The slot the new drop took, or -1 when the pool is full.
        int SpawnAt(Drop[] pool, Vector2 p)
        {
            for (int i = 0; i < pool.Length; i++)
            {
                if (pool[i].active) continue;
                pool[i] = new Drop { active = true, pos = p, pickupId = pool == State.coins ? ++State.lastPickup : 0 };
                return i;
            }
            return -1;
        }

        // Test a whole stroke so even a fast swipe cannot skip over a coin.
        public bool Sweep(Vector2 from, Vector2 to, float radius)
        {
            if (Paused) return false;
            bool hit = false;
            Vector2 line = to - from;
            float length2 = Mathf.Max(.000001f, line.sqrMagnitude);
            for (int i = 0; i < State.coins.Length; i++)
            {
                ref Drop d = ref State.coins[i];
                if (!d.active) continue;
                float t = Mathf.Clamp01(Vector2.Dot(d.pos - from, line) / length2);
                if ((d.pos - from - line * t).sqrMagnitude > radius * radius) continue;
                hit |= TryCollect(i, d.pickupId);
            }
            hit |= SweepTreasure(from, line, length2, radius);
            return hit;
        }

        // What the last pickup was worth, and whether it was a pearl (#27), for the reward popup and its sound.
        public int LastPickupValue { get; private set; }
        public bool LastPickupPearl { get; private set; }

        // Not hungry, starving or frightened: a fish at ease (#27).
        bool Content(Goldie f) => !f.Hungry && !Starving(f) && f.scared <= 0;

        // Both callers run on the simulation thread. Retire the slot before dispatching events.
        public bool TryCollect(int slot, long id)
        {
            if (Paused || (uint)slot >= State.coins.Length) return false;
            ref Drop d = ref State.coins[slot];
            if (!d.active || d.pickupId != id) return false;
            d.active = false;
            int value = rules.ValueOf(d);
            LastPickupValue = value;
            LastPickupPearl = d.tier == Drop.Pearl;
            State.balance = (int)Math.Min(int.MaxValue, (long)State.balance + value);
            State.collected++;
            State.earned = (int)Math.Min(int.MaxValue, (long)State.earned + value);
            Collected?.Invoke(d.pos);
            return true;
        }

        // Koro takes the nearest coin on the sand. With landing sense (#114) it also heads for falling coins, which
        // fall straight down, and waits under one until it lands.
        void MoveKoro()
        {
            if (State.cooldownTicks > 0) State.cooldownTicks--;
            if (KoroInPassage()) return;
            float speed = KoroSpeed;
            // Coins on the sand come first; with the landing sense Koro waits under a falling coin
            // only when none is left to grab (#117).
            bool sense = KoroSense;
            int landed = -1, falling = -1;
            float landedDistance = float.MaxValue, fallingDistance = float.MaxValue;
            for (int i = 0; i < State.coins.Length; i++)
            {
                ref Drop coin = ref State.coins[i];
                if (!coin.active) continue;
                float dx = KoroRoute(coin.pos.x, speed, out _, out _);
                if (coin.floor > 0)
                {
                    if (dx >= landedDistance) continue;
                    landed = i;
                    landedDistance = dx;
                }
                else if (sense && dx < fallingDistance)
                {
                    falling = i;
                    fallingDistance = dx;
                }
            }
            int nearest = landed >= 0 ? landed : falling;
            if (nearest < 0) return;
            var target = State.coins[nearest];
            // Through the shell gate, when that way is quicker (#196).
            if (KoroRoute(target.pos.x, speed, out float door, out float exit) < Mathf.Abs(target.pos.x - State.koroX))
            {
                WalkToDoor(door, exit, speed);
                return;
            }
            State.koroX = Mathf.MoveTowards(State.koroX, target.pos.x, speed * Step);
            if (State.cooldownTicks != 0 || target.floor <= 0 || Mathf.Abs(State.koroX - target.pos.x) > .25f) return;
            if (!TryCollect(nearest, target.pickupId)) return;
            State.cooldownTicks = Mathf.CeilToInt(KoroPickup * 60);
            State.koroPickups++;
            KoroCollected?.Invoke();
        }

        public void Tick()
        {
            if (Paused) return;
            for (int i = 0; i < State.coins.Length; i++)
            {
                ref Drop d = ref State.coins[i];
                if (!d.active) continue;
                d.age += Step;
                float velocity = d.age < .45f ? 3.4f - 10 * d.age : -.92f;
                d.pos.y = Mathf.Clamp(d.pos.y + velocity * Step, -3, 3);
                if (d.drift != 0)
                {
                    d.pos.x = Mathf.Clamp(d.pos.x + d.drift * Step, -9.5f, 9.5f);
                    d.drift = Mathf.MoveTowards(d.drift, 0, DriftDrag * Step);
                }
                // It waits for a new player (#245).
                if (Guiding && d.floor > 0) continue;
                if (d.pos.y <= -3 && (d.floor += Step) >= rules.FloorLife)
                {
                    d.active = false;
                    CoinFaded?.Invoke();
                }
            }
            for (int i = 0; i < State.food.Length; i++)
            {
                ref Drop d = ref State.food[i];
                if (!d.active) continue;
                d.age += Step;
                d.pos.y = Mathf.Max(-3, d.pos.y - .58f * Step);
                // Uneaten food vanishes once it has lain on the sand for the grace period (#52).
                if (d.pos.y <= -3) d.floor += Step;
                if (d.age >= rules.FoodLife || d.floor >= rules.FoodOnSand)
                {
                    d.active = false;
                    FoodWasted?.Invoke();
                }
                else if (d.owner == 0) d.owner = Reserve(d.pos);
            }
            if (Ecosystem && State.koro) MoveKoro();
            if (Ecosystem && State.lumi) MoveLumi();
            // Bloo acts before Chomper hunts, so an inflation can stop a lunge in the same tick.
            if (Ecosystem && State.bloo) UpdateBloo();
            if (Ecosystem && State.momo) UpdateMomo();
            if (Ecosystem) UpdateEncounter();
            if (Ecosystem) UpdateEel();
            if (Ecosystem) UpdateCrab();
            sources[0] = new AuraSystem.Source(State.lumiPos, LumiRadius, LumiCaught ? 0 : LumiBoost);
            foreach (var fish in State.fish) UpdateFish(fish);
            UpdateKeepsake();
            UpdateStarvation();
            UpdateStats();
            if (!Guiding) UpdateTreasure();
            UpdateMissions();
            UpdateGuide();
        }

        void MoveLumi()
        {
            // Wrap per lap so the clock never loses float precision in long sessions.
            float lap = rules.LumiLap;
            // Caught, she drifts no further (#200).
            if (!LumiCaught) State.lumiTime = lap > 0 ? (State.lumiTime + Step) % lap : 0;
            State.lumiPos = LumiAt();
        }

        Vector2 LumiAt() => LumiPath.At(State.lumiTime, rules.LumiRoam, rules.LumiLap) + Vector2.down * (EelDrag * State.eel.pull);

        public bool Starving(Goldie f) => f.fullness <= 0 && Hunger.IsStarving(f.empty, rules.StarveAfter);

        int Target(int id)
        {
            for (int i = 0; i < State.food.Length; i++)
                if (State.food[i].active && State.food[i].owner == id) return i;
            return -1;
        }

        int Reserve(Vector2 p)
        {
            int owner = 0;
            float best = float.MaxValue;
            foreach (var f in State.fish)
            {
                if (f.chew > 0 || f.scared > 0 || Target(f.id) >= 0 || !WantsFood(f)) continue;
                float score = (f.pos - p).sqrMagnitude + f.fullness * 16;
                if (score >= best) continue;
                best = score;
                owner = f.id;
            }
            return owner;
        }

        // One meal, from a pellet or a keepsake (#271).
        void Eat(Goldie f)
        {
            f.meals++;
            f.chew = .65f;
            f.fullness = Mathf.Min(1, f.fullness + rules.Nutrition);
            f.empty = 0;
            Ate?.Invoke(f);
            // The first link (#149): a grown Goldie fed inside Lumi's glow, not one that merely swims in it.
            if (f.stage > 0 && f.boost > 0) State.linkSeen = true;
            if (f.warned)
            {
                f.warned = false;
                Rescued?.Invoke(f);
            }
            if (!State.firstMeal && rules.Bonus) Produce(f);
            State.firstMeal = true;
        }

        void UpdateFish(Goldie f)
        {
            f.age += Step;
            f.fullness = Mathf.Max(0, f.fullness - Step / UpgradeValue(Upgrade.Meals));
            f.empty = f.fullness > 0 ? 0 : Gentle && f.empty >= GentleEmpty ? f.empty : Mathf.Min(f.empty + Step, 1e6f);
            f.chew = Mathf.Max(0, f.chew - Step);
            f.scared = Mathf.Max(0, f.scared - Step);
            // In Reefcrab's claw it goes nowhere, eats nothing and makes no coins (#209).
            if (CrabHolds(f)) return;
            int slot = f.scared > 0 ? -1 : Target(f.id);
            if (slot >= 0)
            {
                ref Drop pellet = ref State.food[slot];
                f.pos = Vector2.MoveTowards(f.pos, pellet.pos, rules.Chase * Step);
                if ((pellet.pos - f.pos).sqrMagnitude <= .26f)
                {
                    pellet.active = false;
                    Eat(f);
                }
            }
            else if (f.chew <= 0)
            {
                if ((f.pos - f.goal).sqrMagnitude < .04f) f.goal = Destination();
                // A scared fish darts away at chase speed (#43); a starving one drifts listlessly.
                float pace = f.scared > 0 ? rules.Chase : rules.Speed * (Starving(f) ? rules.StarvingSwim : 1);
                f.pos = Vector2.MoveTowards(f.pos, f.goal, pace * Step);
            }
            if (f.stage < 2 && f.meals >= MealsToGrow(f.stage + 1) && f.age >= rules.Age(f.stage + 1))
            {
                f.stage++;
                Grew?.Invoke(f);
            }
            if (f.stage == 0) return;
            float boost = Ecosystem && State.lumi ? AuraSystem.Strongest(f.pos, sources) : 0;
            if (boost != f.boost)
            {
                f.boost = boost;
                AuraChanged?.Invoke(f);
            }
            // A scared fish makes no coins until it calms down (#43).
            float rate = f.scared > 0 ? 0 : Step * (f.Hungry ? .35f : 1);
            f.production += rate * (1 + boost) * (LanternLit ? 1 + LanternBoost : 1);
            // Coins' worth of production that Lumi added, shown in the HUD.
            State.lumiBonus += rate * boost / rules.Period;
            if (f.production >= rules.Period && Produce(f)) f.production = 0;
        }

        // How fast a drifting coin loses its sideways speed, in units per second squared (#95).
        const float DriftDrag = 4;

        bool Produce(Goldie f)
        {
            int slot = SpawnAt(State.coins, f.pos);
            if (slot < 0) return false;
            // A fully grown, content Goldie now and then makes a pearl instead (#27); Lumi speeds coins, not pearls.
            if (f.stage >= FinalStage && Content(f) && RandomUnit() < rules.PearlChance) State.coins[slot].tier = Drop.Pearl;
            // A coin made right by Chomper pops out of his reach, away from him (#95).
            var c = NearestChomper(f.pos);
            float near = rules.ChomperStealRadius * 2;
            if (c.Phase == ChomperPhase.Active && (f.pos - c.pos).sqrMagnitude <= near * near)
                State.coins[slot].drift = (f.pos.x >= c.pos.x ? 1 : -1) * rules.CoinPopSpeed;
            Produced?.Invoke(f);
            return true;
        }
    }
}
