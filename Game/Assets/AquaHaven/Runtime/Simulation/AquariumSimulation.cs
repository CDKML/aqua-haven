using System;
using UnityEngine;

namespace AquaHaven
{
    // One fixed-step clock. The playable rectangle is independent of screen dimensions.
    public sealed class AquariumSimulation
    {
        public const float Step = 1f / 60;
        public readonly TankState State;
        readonly CoveBalance rules;
        public event Action<Goldie> Ate, Grew, Produced;
        public event Action<Vector2> Collected;
        public bool Paused { get; set; }
        public bool CanBuy => State.balance >= rules.Price && State.fish.Count < rules.Capacity;
        public bool Recovery => State.balance < rules.Food && !Any(State.coins) && !Any(State.food);

        public AquariumSimulation(CoveBalance rules, TankState saved = null)
        {
            this.rules = rules;
            State = saved ?? new TankState { balance = rules.Start };
            if (saved == null) AddFish(Vector2.zero);
        }

        static bool Any(Drop[] pool) => FreeCount(pool) != pool.Length;
        static int FreeCount(Drop[] pool)
        {
            int free = 0;
            foreach (var drop in pool) if (!drop.active) free++;
            return free;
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
            State.balance -= rules.Price;
            AddFish(Destination());
            return true;
        }

        public bool Feed(Vector2 p)
        {
            if (Paused || Mathf.Abs(p.x) > 8 || Mathf.Abs(p.y) > 3) return false;
            int price = Recovery ? 0 : rules.Food;
            if (State.balance < price || !Spawn(State.food, p)) return false;
            State.balance -= price;
            return true;
        }

        static bool Spawn(Drop[] pool, Vector2 p)
        {
            for (int i = 0; i < pool.Length; i++)
            {
                if (pool[i].active) continue;
                pool[i] = new Drop { active = true, pos = p };
                return true;
            }
            return false;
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
                d.active = false;
                State.balance = (int)Math.Min(int.MaxValue, (long)State.balance + rules.Value);
                State.collected++;
                hit = true;
                Collected?.Invoke(d.pos);
            }
            return hit;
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
                if (d.pos.y <= -3 && (d.floor += Step) >= rules.FloorLife) d.active = false;
            }
            for (int i = 0; i < State.food.Length; i++)
            {
                ref Drop d = ref State.food[i];
                if (!d.active) continue;
                d.age += Step;
                d.pos.y = Mathf.Max(-3, d.pos.y - .58f * Step);
                if (d.age >= rules.FoodLife) d.active = false;
                else if (d.owner == 0) d.owner = Reserve(d.pos);
            }
            foreach (var fish in State.fish) UpdateFish(fish);
        }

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
                if (f.chew > 0 || Target(f.id) >= 0) continue;
                float score = (f.pos - p).sqrMagnitude + f.fullness * 16;
                if (score >= best) continue;
                best = score;
                owner = f.id;
            }
            return owner;
        }

        void UpdateFish(Goldie f)
        {
            f.age += Step;
            f.fullness = Mathf.Max(0, f.fullness - Step / rules.DrainTime);
            f.chew = Mathf.Max(0, f.chew - Step);
            int slot = Target(f.id);
            if (slot >= 0)
            {
                ref Drop pellet = ref State.food[slot];
                f.pos = Vector2.MoveTowards(f.pos, pellet.pos, rules.Chase * Step);
                if ((pellet.pos - f.pos).sqrMagnitude <= .26f)
                {
                    pellet.active = false;
                    f.meals++;
                    f.chew = .65f;
                    f.fullness = Mathf.Min(1, f.fullness + rules.Nutrition);
                    Ate?.Invoke(f);
                    if (!State.firstMeal && rules.Bonus) Produce(f);
                    State.firstMeal = true;
                }
            }
            else if (f.chew <= 0)
            {
                if ((f.pos - f.goal).sqrMagnitude < .04f) f.goal = Destination();
                f.pos = Vector2.MoveTowards(f.pos, f.goal, rules.Speed * Step);
            }
            if (f.stage < 2 && f.meals >= rules.Meals(f.stage + 1) && f.age >= rules.Age(f.stage + 1))
            {
                f.stage++;
                Grew?.Invoke(f);
            }
            if (f.stage == 0) return;
            f.production += Step * (f.Hungry ? .35f : 1);
            if (f.production >= rules.Period && Produce(f)) f.production = 0;
        }

        bool Produce(Goldie f)
        {
            if (!Spawn(State.coins, f.pos)) return false;
            Produced?.Invoke(f);
            return true;
        }
    }
}
