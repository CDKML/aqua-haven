using System;
using UnityEngine;

namespace AquaHaven
{
    // Eelshade, Emerald Forest's own visitor (#179, HABITATS). It swims in, coils around Lumi and pauses only her
    // bonus: ordinary coins keep coming and no fish is ever hurt. Two taps drive it off, on its way in or while it
    // coils; left alone, it lets go after a few seconds. Pure rules on the fixed clock.
    public sealed partial class AquariumSimulation
    {
        public EelVisit Eel => State.eel;
        // The phase it left and the one it entered.
        public event Action<EelPhase, EelPhase> EelChanged;
        public event Action EelHit;
        // While it coils, Lumi's glow adds nothing.
        public bool LumiCaught => State.eel.Phase == EelPhase.Coiled;

        // It comes only after the player has seen what Lumi's glow does, so its loss means something.
        bool EelDue => Mode == GameMode.Forest && EncountersEnabled && State.lumi && State.linkSeen;

        void UpdateEel()
        {
            var e = State.eel;
            switch (e.Phase)
            {
                case EelPhase.Idle:
                    // One visitor at a time: its wait stands still while Chomper is about.
                    if (!EelDue || State.chomper.Phase != ChomperPhase.Idle) return;
                    e.timer += Step;
                    if (e.timer < (e.count == 0 ? rules.EelFirst : e.nextIn)) return;
                    e.side = RandomUnit() < .5f ? -1 : 1;
                    e.pos = new Vector2(e.side * OffScreen, State.lumiPos.y);
                    e.health = rules.EelHealth;
                    EnterEel(e, EelPhase.Approaching);
                    return;
                case EelPhase.Approaching:
                    e.timer += Step;
                    // Closes the gap in the time that is left, so it is beside Lumi on the dot wherever she drifts.
                    float left = rules.EelApproach - e.timer, swim = left - rules.EelWindup;
                    if (left <= Step) e.pos = State.lumiPos;
                    else if (swim > 0) e.pos = Vector2.Lerp(e.pos, Beside(e, EelStandoff), Mathf.Min(1, Step / swim));
                    else e.pos = Beside(e, StrikeDistance(EelWindup));
                    if (left <= Step) EnterEel(e, EelPhase.Coiled);
                    return;
                case EelPhase.Coiled:
                    e.pos = State.lumiPos;
                    if ((e.timer += Step) >= rules.EelHold) EnterEel(e, EelPhase.Leaving);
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

        // The wind-up (#183): it waits this far from Lumi, draws back a little more, then darts in over the last part.
        const float EelStandoff = 1.9f, EelDrawBack = .7f;
        public const float EelStrike = .78f;

        // 0 while it swims in, rising to 1 as it reaches Lumi.
        public float EelWindup => State.eel.Phase != EelPhase.Approaching || rules.EelWindup <= 0 ? 0
            : Mathf.Clamp01(1 - (rules.EelApproach - State.eel.timer) / rules.EelWindup);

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
            EelChanged?.Invoke(from, phase);
        }

        // An extra tap just after the last one lands here too, so it never buys food by accident.
        const float EelAfterTap = .5f;

        // True when the tap landed on the eel, so it never also feeds or collects.
        public bool HitEel(Vector2 p)
        {
            var e = State.eel;
            float r = rules.EelHitRadius;
            if (Paused || e.Phase == EelPhase.Idle || (p - e.pos).sqrMagnitude > r * r) return false;
            if (e.Phase == EelPhase.Leaving) return e.health <= 0 && e.timer < EelAfterTap;
            e.health--;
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
        public int phase, health, count, side;
        // Seconds in the current phase, and how long the current wait between visits is.
        public float timer, nextIn;
        public Vector2 pos;

        public EelPhase Phase => (EelPhase)phase;
        // Driven off by taps, rather than leaving on its own.
        public bool DrivenOff => Phase == EelPhase.Leaving && health <= 0;

        public bool Valid() => phase >= 0 && phase <= (int)EelPhase.Leaving && health >= 0 && health <= 99 &&
            count >= 0 && side >= -1 && side <= 1 && (phase != (int)EelPhase.Leaving || side != 0) &&
            timer >= 0 && timer < 1e8f && nextIn >= 0 && nextIn < 1e8f &&
            Mathf.Abs(pos.x) <= 11 && Mathf.Abs(pos.y) <= 3;
    }
}
