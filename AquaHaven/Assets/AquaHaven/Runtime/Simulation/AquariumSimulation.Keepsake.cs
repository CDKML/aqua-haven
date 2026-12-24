using System;
using UnityEngine;

namespace AquaHaven
{
    // In the order of DailyShell.Names; saved by number.
    public enum Keepsake { None = -1, Lantern, Float, Starfish, Wheel, Bottle, Chest, Crown }

    // What came of a tap on it: it worked, it is still resting, or it has nothing to do right now and keeps its charge.
    public enum KeepsakeUse { Used, Resting, Nothing }

    // The keepsake on show has a small power, used by tapping it (#271). It recharges only while the tank is played, never
    // by the clock on the wall. The charge belongs to the tank, not to the keepsake, so swapping them gains nothing.
    // They are a help: no goal asks for one.
    public sealed partial class AquariumSimulation
    {
        public const float LanternTime = 15;
        public const int BottleCoins = 25;
        // The lantern doubles what grown fish make.
        const float LanternBoost = 1;
        // The wheel takes this share of a full-strength Chomper and pushes him this far.
        const float WheelShare = .25f, WheelPush = 4;

        // Set by the game from the daily shell; it is the same in every aquarium.
        public Keepsake Keepsake { get; set; } = Keepsake.None;
        public float KeepsakeLeft => State.keepsakeIn;
        // 0 just after use, 1 when it can be used again.
        public float KeepsakeCharge => Keepsake == Keepsake.None ? 0 : 1 - Mathf.Clamp01(State.keepsakeIn / KeepsakeRest(Keepsake));
        public bool KeepsakeReady => Keepsake != Keepsake.None && !Guiding && State.keepsakeIn <= 0;
        // Ready, and a tap would do something now.
        public bool KeepsakeHelps => KeepsakeReady && Useful();
        public bool LanternLit => State.lantern > 0;

        public static float Recharge(Keepsake keepsake) => keepsake switch
        {
            Keepsake.Float or Keepsake.Starfish => 45,
            Keepsake.Bottle => 60,
            Keepsake.Lantern => 90,
            Keepsake.Chest => 150,
            _ => 120,
        };

        void UpdateKeepsake()
        {
            State.lantern = Mathf.Max(0, State.lantern - Step);
            State.keepsakeIn = Mathf.Max(0, State.keepsakeIn - Step);
        }

        bool Useful()
        {
            switch (Keepsake)
            {
                case Keepsake.Lantern:
                    foreach (var f in State.fish) if (f.stage > 0) return true;
                    return false;
                case Keepsake.Float: return Any(State.coins);
                case Keepsake.Starfish:
                case Keepsake.Crown: return Hungriest() != null;
                case Keepsake.Wheel:
                    return State.chomper.Phase == ChomperPhase.Active || State.crab.Phase == CrabPhase.Gripping ||
                        State.eel.Phase == EelPhase.Approaching || State.eel.Phase == EelPhase.Coiled;
                case Keepsake.Bottle: return true;
                case Keepsake.Chest: return !State.treasure.active;
                default: return false;
            }
        }

        Goldie Hungriest()
        {
            Goldie hungriest = null;
            foreach (var f in State.fish)
                if (WantsFood(f) && !CrabHolds(f) && (hungriest == null || f.fullness < hungriest.fullness ||
                    (f.fullness == hungriest.fullness && f.empty > hungriest.empty))) hungriest = f;
            return hungriest;
        }

        public KeepsakeUse UseKeepsake()
        {
            if (Paused || Guiding || Keepsake == Keepsake.None) return KeepsakeUse.Nothing;
            if (State.keepsakeIn > 0) return KeepsakeUse.Resting;
            if (!Useful()) return KeepsakeUse.Nothing;
            State.keepsakeIn = KeepsakeRest(Keepsake);
            State.keepsakeUses++;
            switch (Keepsake)
            {
                case Keepsake.Lantern:
                    State.lantern = LanternTime;
                    break;
                case Keepsake.Float:
                    for (int i = 0; i < State.coins.Length; i++) TryCollect(i, State.coins[i].pickupId);
                    break;
                case Keepsake.Starfish:
                    Eat(Hungriest());
                    break;
                case Keepsake.Crown:
                    foreach (var f in State.fish) if (WantsFood(f) && !CrabHolds(f)) Eat(f);
                    break;
                case Keepsake.Wheel:
                    TurnWheel();
                    break;
                case Keepsake.Bottle:
                    State.balance = (int)Math.Min(int.MaxValue, (long)State.balance + BottleCoins);
                    State.earned = (int)Math.Min(int.MaxValue, (long)State.earned + BottleCoins);
                    break;
                case Keepsake.Chest:
                    DropTreasure();
                    break;
            }
            return KeepsakeUse.Used;
        }

        // Chomper is hurt and thrown back; Eelshade and Reefcrab let go and leave.
        void TurnWheel()
        {
            var c = State.chomper;
            if (c.Phase == ChomperPhase.Active)
            {
                foreach (var one in new[] { State.mate, c })
                {
                    if (one.Phase != ChomperPhase.Active) continue;
                    Shove(one, one.pos + Vector2.right * (one.pos.x < 0 ? -WheelPush : WheelPush), Mathf.CeilToInt(HealthOf(one) * WheelShare));
                    if (one.health <= 0) Retreat(one, true);
                }
                return;
            }
            var crab = State.crab;
            if (crab.Phase == CrabPhase.Gripping)
            {
                var caught = crab.held > 0 ? State.fish[crab.held - 1] : null;
                LetGo(crab);
                crab.beaten = true;
                if (caught != null) CrabFreed?.Invoke(caught);
                EnterCrab(crab, CrabPhase.Leaving);
                return;
            }
            EnterEel(State.eel, EelPhase.Leaving);
        }
    }
}
