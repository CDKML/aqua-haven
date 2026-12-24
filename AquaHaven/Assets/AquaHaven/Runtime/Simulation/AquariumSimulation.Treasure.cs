using System;
using UnityEngine;

namespace AquaHaven
{
    // Sunken treasure (#28): now and then a shell drifts down and rests on the sand for a few seconds. A tap pays a lump
    // of coins; left alone it fades. It is a reward for attention: Koro and Chomper ignore it. The first one comes once a
    // Goldie has grown up, so a new player is not distracted, and none arrives while Chomper is in the tank. Gaps come
    // from the saved seed and only count down while playing.
    public sealed partial class AquariumSimulation
    {
        public event Action<Vector2> TreasureArrived, TreasureCollected;
        public event Action TreasureLost;
        const float TreasureTop = 3, TreasureSpan = 6;

        public bool TreasureShowing => State.treasure.active;

        bool TreasureDue
        {
            get
            {
                foreach (var f in State.fish) if (f.stage > 0) return true;
                return false;
            }
        }

        void UpdateTreasure()
        {
            ref Drop t = ref State.treasure;
            if (t.active)
            {
                t.age += Step;
                t.pos.y = Mathf.Max(-3, t.pos.y - rules.TreasureSink * Step);
                if (t.pos.y > -3 || (t.floor += Step) < rules.TreasureLife) return;
                t.active = false;
                ScheduleTreasure();
                TreasureLost?.Invoke();
                return;
            }
            if (!TreasureDue) return;
            if (State.treasureIn <= 0)
            {
                ScheduleTreasure();
                return;
            }
            if (State.chomper.Phase != ChomperPhase.Idle) return;
            if ((State.treasureIn -= Step) > 0) return;
            DropTreasure();
        }

        void DropTreasure()
        {
            State.treasureIn = 0;
            ref Drop t = ref State.treasure;
            t = new Drop { active = true, pos = new Vector2((RandomUnit() * 2 - 1) * TreasureSpan, TreasureTop),
                pickupId = ++State.lastPickup };
            TreasureArrived?.Invoke(t.pos);
        }

        void ScheduleTreasure() => State.treasureIn = Mathf.Max(Step, rules.TreasureGap(RandomUnit()) * TreasureWait);

        // A tap or swipe that passes near the shell takes it; the shell is larger than a coin, so the reach is too.
        bool SweepTreasure(Vector2 from, Vector2 line, float length2, float radius)
        {
            ref Drop t = ref State.treasure;
            if (!t.active) return false;
            float reach = radius + rules.TreasureReach;
            float along = Mathf.Clamp01(Vector2.Dot(t.pos - from, line) / length2);
            if ((t.pos - from - line * along).sqrMagnitude > reach * reach) return false;
            t.active = false;
            int value = rules.TreasureCoins;
            State.balance = (int)Math.Min(int.MaxValue, (long)State.balance + value);
            State.earned = (int)Math.Min(int.MaxValue, (long)State.earned + value);
            State.treasures++;
            ScheduleTreasure();
            TreasureCollected?.Invoke(t.pos);
            return true;
        }
    }
}
