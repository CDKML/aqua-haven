using System;
using UnityEngine;

namespace AquaHaven
{
    // Eelshade, Emerald Forest's own visitor (#179, HABITATS). It swims in, coils around Lumi and pauses only her
    // bonus: ordinary coins keep coming and no fish is ever hurt. A marker then swings to and fro over the coil, along the
    // upper half of a ring so a finger never hides it (#217), and only a tap while it crosses the bright arc loosens its
    // grip (#200). Each hit shortens the arc, a mistimed tap starts over, and it
    // stays until it is beaten. Pure rules on the fixed clock.
    public sealed partial class AquariumSimulation
    {
        public EelVisit Eel => State.eel;
        // The phase it left and the one it entered.
        public event Action<EelPhase, EelPhase> EelChanged;
        // A well-timed tap, a mistimed one that starts the count over, and a tap before it has coiled.
        public event Action EelHit, EelMissed, EelGlanced;
        // While it coils, Lumi's glow adds nothing.
        public bool LumiCaught => State.eel.Phase == EelPhase.Coiled;

        // It comes only after the player has seen what Lumi's glow does, so its loss means something.
        bool EelDue => Mode == GameMode.Forest && EncountersEnabled && State.lumi && State.linkSeen;

        // Chomper waits for the eel, but not forever: leaving Lumi caught must not keep him away.
        bool EelHoldsChomperOff => State.eel.Phase != EelPhase.Idle &&
            !(State.eel.Phase == EelPhase.Coiled && State.eel.timer > rules.EelPatience);

        void UpdateEel()
        {
            var e = State.eel;
            e.cooldown = Mathf.Max(0, e.cooldown - Step);
            e.pull = Mathf.MoveTowards(e.pull, e.Phase == EelPhase.Coiled ? 1 : 0, 2 * Step);
            switch (e.Phase)
            {
                case EelPhase.Idle:
                    // One visitor at a time: its wait stands still while Chomper is about.
                    if (!EelDue || State.chomper.Phase != ChomperPhase.Idle) return;
                    e.timer += Step;
                    if (e.timer < (e.count == 0 ? rules.EelFirst : e.nextIn)) return;
                    e.side = RandomUnit() < .5f ? -1 : 1;
                    e.pos = new Vector2(e.side * OffScreen, State.lumiPos.y);
                    Settle(State.eelCalm, e.count, State.round);
                    e.health = EelHits;
                    EnterEel(e, EelPhase.Approaching);
                    return;
                case EelPhase.Approaching:
                    e.timer += Step;
                    // Weaves in and is beside Lumi on the dot, wherever she drifts.
                    float left = rules.EelApproach - e.timer, swim = left - rules.EelWindup;
                    if (left <= Step) e.pos = State.lumiPos;
                    else if (swim > 0) e.pos = SwimIn(e, e.timer / (e.timer + swim));
                    else e.pos = Beside(e, StrikeDistance(EelWindup));
                    if (left > Step) return;
                    e.angle = 90;
                    PlaceArc(e);
                    EnterEel(e, EelPhase.Coiled);
                    return;
                case EelPhase.Coiled:
                    e.pos = State.lumiPos;
                    e.timer = Mathf.Min(e.timer + Step, 1e6f);
                    // A visit saved while the ring was still a full circle moves to the upper half.
                    if (e.angle > HalfTurn || !ArcFits(e.arcAt))
                    {
                        e.angle = Mathf.PingPong(e.angle, HalfTurn);
                        PlaceArc(e);
                    }
                    e.angle += (e.reversed ? -1 : 1) * rules.EelSpin(EelHitsLanded) * (1 + rules.PowerSpin * EelPower) * Step;
                    if (e.angle >= HalfTurn || e.angle <= 0)
                    {
                        e.reversed = e.angle >= HalfTurn;
                        e.angle = Mathf.Clamp(e.reversed ? 2 * HalfTurn - e.angle : -e.angle, 0, HalfTurn);
                    }
                    return;
                case EelPhase.Leaving:
                    e.timer += Step;
                    e.pos = Vector2.MoveTowards(e.pos, new Vector2(e.side * OffScreen, e.pos.y), rules.EelLeaveSpeed * Step);
                    if (Mathf.Abs(e.pos.x) < OffScreen) return;
                    e.count++;
                    e.nextIn = rules.EelGap(RandomUnit());
                    EnterEel(e, EelPhase.Idle);
                    return;
            }
        }

        // Caught, Lumi is dragged down this far, so the timing ring clears the shop above the water.
        const float EelDrag = .9f;

        // The wind-up (#183): it waits this far from Lumi, draws back a little more, then darts in over the last part.
        const float EelStandoff = 1.9f, EelDrawBack = .7f;
        public const float EelStrike = .78f;

        // 0 while it swims in, rising to 1 as it reaches Lumi.
        public float EelWindup => State.eel.Phase != EelPhase.Approaching || rules.EelWindup <= 0 ? 0
            : Mathf.Clamp01(1 - (rules.EelApproach - State.eel.timer) / rules.EelWindup);

        // From the edge at 0 to beside Lumi at 1, on a wave that dies out as it arrives.
        Vector2 SwimIn(EelVisit e, float along)
        {
            var at = Vector2.Lerp(new Vector2(e.side * OffScreen, State.lumiPos.y), Beside(e, EelStandoff), along);
            at.y += rules.EelWeave * Mathf.Sin(along * Mathf.PI * 4) * Mathf.Min(1, 4 * (1 - along));
            at.y = Mathf.Clamp(at.y, -3, 3);
            return at;
        }

        // How big a tank unit is on this screen, in the art's units; the game sets it. Wide screens stretch the tank but
        // not the creatures, so taps are measured the way they are drawn.
        public Vector2 TankScale { get; set; } = Vector2.one;

        bool Touches(Vector2 p, Vector2 at, float radius) => Vector2.Scale(p - at, TankScale).sqrMagnitude <= radius * radius;

        Vector2 Beside(EelVisit e, float distance) => State.lumiPos + new Vector2(e.side * distance, 0);

        static float StrikeDistance(float windup)
        {
            if (windup < EelStrike) return EelStandoff + EelDrawBack * Mathf.SmoothStep(0, 1, windup / EelStrike);
            float dart = (windup - EelStrike) / (1 - EelStrike);
            return (EelStandoff + EelDrawBack) * (1 - dart * dart);
        }

        void EnterEel(EelVisit e, EelPhase phase)
        {
            var from = e.Phase;
            e.phase = (int)phase;
            e.timer = 0;
            if (phase == EelPhase.Approaching) e.cooldown = 0;
            EelChanged?.Invoke(from, phase);
        }

        // Well-timed taps so far in this try, and the width of the arc the next one has to meet, in degrees.
        public int EelHitsLanded => Mathf.Clamp(EelHits - State.eel.health, 0, EelHits - 1);
        public float EelArc => rules.EelArc(EelHitsLanded);

        // Taps this close outside the arc still count: a finger lands a moment after the eye decides.
        const float EelForgiveness = 6;
        public bool EelInArc => Mathf.Abs(Mathf.DeltaAngle(State.eel.angle, State.eel.arcAt)) <= EelArc * .5f + EelForgiveness;

        // The marker's path, from the right end (0) over the top to the left end.
        const float HalfTurn = 180, ArcGap = 10;
        bool ArcFits(float at) => at >= EelArc * .5f - .1f && at <= HalfTurn - EelArc * .5f + .1f;

        // The next arc lies on the side with more room, clear of the marker, which first swings away from it: there is
        // always time to see it.
        void PlaceArc(EelVisit e)
        {
            float half = EelArc * .5f, clear = half + EelForgiveness + ArcGap;
            bool left = e.angle < HalfTurn * .5f || (e.angle == HalfTurn * .5f && RandomUnit() < .5f);
            float near = left ? e.angle + clear : e.angle - clear, end = left ? HalfTurn - half : half;
            e.arcAt = Mathf.Lerp(left ? Mathf.Min(near, end) : Mathf.Max(near, end), end, RandomUnit());
            e.reversed = left;
        }

        // An extra tap just after the last one lands here too, so it never buys food by accident.
        const float EelAfterTap = .5f;

        // True when the tap landed on the eel or its ring, so it never also feeds or collects. Where on the ring does
        // not matter, only when.
        public bool HitEel(Vector2 p)
        {
            var e = State.eel;
            if (Paused || e.Phase == EelPhase.Idle) return false;
            bool coiled = e.Phase == EelPhase.Coiled;
            if (!Touches(p, e.pos, coiled ? rules.EelTapRadius : rules.EelHitRadius)) return false;
            if (e.Phase == EelPhase.Leaving) return e.timer < EelAfterTap;
            if (e.cooldown > 0) return true;
            e.cooldown = rules.EelTapCooldown;
            if (!coiled)
            {
                EelGlanced?.Invoke();
                return true;
            }
            if (!EelInArc)
            {
                e.health = EelHits;
                PlaceArc(e);
                EelMissed?.Invoke();
                return true;
            }
            e.health = Mathf.Min(e.health, EelHits) - 1;
            if (e.health > 0) PlaceArc(e);
            EelHit?.Invoke();
            if (e.health <= 0) EnterEel(e, EelPhase.Leaving);
            return true;
        }
    }

    public enum EelPhase { Idle, Approaching, Coiled, Leaving }

    // Older saves load the defaults: idle, no visit yet.
    [Serializable]
    public sealed class EelVisit
    {
        // health is how many well-timed taps are still missing.
        public int phase, health, count, side;
        // Seconds in the current phase, and how long the current wait between visits is.
        public float timer, nextIn;
        public Vector2 pos;
        // The marker on the ring and the middle of the arc, in degrees counterclockwise from the right end; which way the
        // marker goes; the wait until the next tap counts; and how far Lumi has been dragged down, 0 to 1.
        public float angle, arcAt, cooldown, pull;
        public bool reversed;

        public EelPhase Phase => (EelPhase)phase;

        public bool Valid() => phase >= 0 && phase <= (int)EelPhase.Leaving && health >= 0 && health <= 99 &&
            count >= 0 && side >= -1 && side <= 1 && (phase != (int)EelPhase.Leaving || side != 0) &&
            timer >= 0 && timer < 1e8f && nextIn >= 0 && nextIn < 1e8f &&
            angle >= 0 && angle <= 360 && arcAt >= 0 && arcAt <= 360 && pull >= 0 && pull <= 1 &&
            cooldown >= 0 && cooldown < 1e8f && Mathf.Abs(pos.x) <= 11 && Mathf.Abs(pos.y) <= 3;
    }
}
