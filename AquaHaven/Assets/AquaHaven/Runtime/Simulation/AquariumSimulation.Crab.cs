using System;
using UnityEngine;

namespace AquaHaven
{
    // The Forgotten Kingdom's shell gate and its visitor (#196, HABITATS). The gate is the palace's first piece (#321)
    // and Reefcrab comes for it soon after. With the mosaic back too, a passage joins them, and Koro takes it whenever
    // that is quicker. Reefcrab grips the gate, shuts that passage and stays until
    // he is beaten. A claw that is hit lets go for a moment; freeing both at once breaks his grip, and he takes hold
    // again faster until it was broken often enough. A Goldie that swims within reach is grabbed (#209, see
    // AquariumSimulation.CrabGrab.cs). Pure rules on the fixed clock.
    public sealed partial class AquariumSimulation
    {
        public CrabVisit Crab => State.crab;
        // The phase he left and the one he entered.
        public event Action<CrabPhase, CrabPhase> CrabChanged;
        // A claw knocked loose, a tap that met no claw, both claws loose at once, and both back on the gate.
        public event Action CrabHit, CrabGlanced, CrabBroke, CrabLatched;

        // Where the gate and the mosaic stand in the tank; the game sets them from the painting on this screen.
        public Vector2 GateAt { get; set; } = new Vector2(6.95f, -1.37f);
        public float GateDoor { get; set; } = 6.95f;
        public float MosaicDoor { get; set; } = -3.5f;

        bool GateRestored => Mode == GameMode.Kingdom && ReefStages >= 1;
        public bool ShortcutOpen => GateRestored && ReefStages >= 2 && State.crab.Phase != CrabPhase.Gripping;

        // How far Koro has to go to x, in floor lengths, and the doors to use when the passage is quicker.
        float KoroRoute(float x, float speed, out float door, out float exit)
        {
            float direct = Mathf.Abs(x - State.koroX), inside = rules.KoroPassage * speed;
            door = exit = 0;
            if (!ShortcutOpen) return direct;
            float byGate = Mathf.Abs(State.koroX - GateDoor) + inside + Mathf.Abs(x - MosaicDoor);
            float byMosaic = Mathf.Abs(State.koroX - MosaicDoor) + inside + Mathf.Abs(x - GateDoor);
            if (Mathf.Min(byGate, byMosaic) >= direct) return direct;
            bool gate = byGate <= byMosaic;
            door = gate ? GateDoor : MosaicDoor;
            exit = gate ? MosaicDoor : GateDoor;
            return gate ? byGate : byMosaic;
        }

        // Inside the passage Koro is out of sight and picks nothing up. True while in there.
        bool KoroInPassage()
        {
            if (State.koroInside <= 0) return false;
            State.koroInside -= Step;
            if (State.koroInside > 0) return true;
            State.koroInside = 0;
            State.koroX = State.koroExit;
            return true;
        }

        void WalkToDoor(float door, float exit, float speed)
        {
            State.koroX = Mathf.MoveTowards(State.koroX, door, speed * Step);
            if (Mathf.Abs(State.koroX - door) > 1e-3f) return;
            State.koroInside = Mathf.Max(Step, rules.KoroPassage);
            State.koroExit = exit;
            State.koroPassages++;
        }

        // He comes soon after the gate is back, early in the aquarium (#321).
        bool CrabDue => GateRestored && EncountersEnabled;

        void UpdateCrab()
        {
            var c = State.crab;
            switch (c.Phase)
            {
                case CrabPhase.Idle:
                    // One visitor at a time: his wait stands still while Chomper is about.
                    if (!CrabDue || State.chomper.Phase != ChomperPhase.Idle) return;
                    c.timer += Step;
                    if (c.timer < (c.count == 0 ? rules.CrabFirst : c.nextIn)) return;
                    c.broken = 0;
                    c.beaten = false;
                    c.left = c.right = c.stagger = 0;
                    LetGo(c);
                    Settle(State.crabCalm, c.count, State.round);
                    EnterCrab(c, CrabPhase.Approaching);
                    return;
                case CrabPhase.Approaching:
                    if ((c.timer += Step) < rules.CrabApproach) return;
                    EnterCrab(c, CrabPhase.Gripping);
                    c.grabIn = rules.CrabGrabRest;
                    CrabLatched?.Invoke();
                    return;
                case CrabPhase.Gripping:
                    c.timer += Step;
                    if (c.stagger > 0)
                    {
                        if ((c.stagger -= Step) > 0) return;
                        c.stagger = c.left = c.right = 0;
                        CrabLatched?.Invoke();
                        return;
                    }
                    c.left = Mathf.Max(0, c.left - Step);
                    c.right = Mathf.Max(0, c.right - Step);
                    UpdateGrab(c);
                    return;
                case CrabPhase.Leaving:
                    c.timer += Step;
                    if (CrabPos.x < CrabAway) return;
                    c.count++;
                    c.nextIn = rules.CrabGap(RandomUnit());
                    EnterCrab(c, CrabPhase.Idle);
                    return;
            }
        }

        void EnterCrab(CrabVisit c, CrabPhase phase)
        {
            var from = c.Phase;
            c.phase = (int)phase;
            c.timer = 0;
            CrabChanged?.Invoke(from, phase);
        }

        // Far enough out that all of him is off screen; he walks this much lower than he stands at the gate.
        const float CrabAway = 12.5f, CrabWalkDrop = 1.2f;

        // 0 while he walks in, rising to 1 as he grabs the gate.
        public float CrabWindup => State.crab.Phase != CrabPhase.Approaching || rules.CrabWindup <= 0 ? 0
            : Mathf.Clamp01(1 - (rules.CrabApproach - State.crab.timer) / rules.CrabWindup);

        // The middle of his body: in from the left along the floor, up to the gate, and out on the right.
        public Vector2 CrabPos
        {
            get
            {
                var c = State.crab;
                if (c.Phase == CrabPhase.Leaving) return GateAt + Vector2.right * (rules.CrabLeaveSpeed * c.timer);
                if (c.Phase != CrabPhase.Approaching) return GateAt;
                float walk = rules.CrabApproach - rules.CrabWindup;
                float along = walk > 0 ? Mathf.Clamp01(c.timer / walk) : 1;
                return new Vector2(Mathf.Lerp(-CrabAway, GateAt.x, along),
                    GateAt.y - CrabWalkDrop * (1 - Mathf.SmoothStep(0, 1, (along - .75f) * 4)));
            }
        }

        // How large his art is drawn, and the raised claws' place in it from his middle (ArtSource/Kingdom/Reefcrab.md).
        public const float CrabSize = 1.425f;
        static readonly Vector2 ClawAt = new Vector2(.88f, .68f) * CrabSize;

        // Side -1 is the claw on the screen's left, 1 the one on its right.
        public Vector2 CrabClaw(int side) => CrabPos + new Vector2(side * ClawAt.x / TankScale.x, ClawAt.y / TankScale.y);

        const float CrabAfterTap = .5f;

        // True when the tap landed anywhere on him, so it never also feeds or collects. Only a claw holding the gate
        // takes a hit. The point is not clamped to the playable area: his right claw reaches past it.
        public bool HitCrab(Vector2 p)
        {
            var c = State.crab;
            if (Paused || c.Phase == CrabPhase.Idle) return false;
            bool left = Touches(p, CrabClaw(-1), ClawTap(c, -1)), right = Touches(p, CrabClaw(1), ClawTap(c, 1));
            if (!left && !right && !Touches(p, CrabPos, rules.CrabHitRadius)) return false;
            if (c.Phase == CrabPhase.Leaving) return c.beaten && c.timer < CrabAfterTap;
            if (c.Phase == CrabPhase.Approaching || (!left && !right))
            {
                if (c.stagger <= 0) CrabGlanced?.Invoke();
                return true;
            }
            if (c.stagger > 0 || (left ? c.left : c.right) > 0) return true;
            // The claw that holds a Goldie takes several hits before it opens.
            if (c.held > 0 && left == (c.heldBy < 0) && !Pry(c)) return true;
            if (left) c.left = rules.CrabRegrab(c.broken);
            else c.right = rules.CrabRegrab(c.broken);
            CrabHit?.Invoke();
            if (c.left <= 0 || c.right <= 0) return true;
            c.broken++;
            c.beaten = c.broken >= CrabGrips;
            if (!c.beaten) c.stagger = rules.CrabStagger;
            CrabBroke?.Invoke();
            if (c.beaten) EnterCrab(c, CrabPhase.Leaving);
            return true;
        }
    }

    public enum CrabPhase { Idle, Approaching, Gripping, Leaving }

    // Older saves load the defaults: idle, no visit yet.
    [Serializable]
    public sealed class CrabVisit
    {
        // How often his grip was broken this visit, and visits so far.
        public int phase, broken, count;
        // Seconds in the current phase, and how long the current wait between visits is.
        public float timer, nextIn;
        // Seconds until each claw (as seen on screen) grabs again, 0 while it holds, and how long he still reels.
        public float left, right, stagger;
        // Driven off by taps. Only a save from before #209 can hold a visit he ended himself.
        public bool beaten;
        // The Goldie he holds (#209): its id or 0, the claw's side, hits on that claw so far, seconds until it is lost,
        // and how long until he reaches for the next one.
        public int held, heldBy, pried;
        public float crushIn, grabIn;

        public CrabPhase Phase => (CrabPhase)phase;
        public bool LeftHolds => stagger <= 0 && left <= 0;
        public bool RightHolds => stagger <= 0 && right <= 0;

        public bool Valid(int fishCount) => phase >= 0 && phase <= (int)CrabPhase.Leaving && broken >= 0 && broken <= 99 && count >= 0 &&
            timer >= 0 && timer < 1e8f && nextIn >= 0 && nextIn < 1e8f && left >= 0 && left < 1e4f &&
            right >= 0 && right < 1e4f && stagger >= 0 && stagger < 1e4f && held >= 0 && held <= fishCount &&
            (held == 0 || (Phase == CrabPhase.Gripping && (heldBy == -1 || heldBy == 1))) && pried >= 0 && pried <= 99 &&
            crushIn >= 0 && crushIn < 1e4f && grabIn >= 0 && grabIn < 1e4f;
    }
}
