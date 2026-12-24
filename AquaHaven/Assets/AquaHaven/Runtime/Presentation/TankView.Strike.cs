using UnityEngine;

namespace AquaHaven
{
    // Chomper's bite (#343): he draws back trembling with his mouth opening, darts at the fish with it wide open, and snaps it
    // shut in a burst of bubbles. The simulation has already decided the bite; this only shows it, and he never strays
    // further from his real place than a tap forgives. Reduced motion keeps the mouth and leaves out the movement.
    public sealed partial class TankView
    {
        [Tooltip("Chomper's mouth half and wide open, then the same for the fierce one (ArtSource/ChomperBite.ps1)")]
        [SerializeField] Sprite[] bites;
        // Seconds from the bite: reaching the fish, snapping shut, and back in place.
        const float StrikeReach = .13f, StrikeSnap = .2f, StrikeEnd = .55f;
        // In tank units: how far he draws back, and how far he darts.
        const float DrawBack = .55f, Dart = .35f;
        const int BiteBitCount = 26;

        struct BiteBit
        {
            public Vector2 at, speed;
            public float age, life, size, turn;
            public bool line;
        }

        readonly BiteBit[] biteBit = new BiteBit[BiteBitCount];
        SpriteRenderer[] biteBits;
        Sprite biteBubble;
        int nextBiteBit;

        // Darting or snapping right now, and how far from his place he is drawn, in tank units (test hooks).
        public bool ChomperStriking => Lead.strike < StrikeEnd;
        public Vector2 ChomperOffset => Lead.offset;

        public void ChomperLunge(Encounter who, Vector2 prey)
        {
            var b = BodyOf(who);
            b.lunge = 1;
            b.strike = 0;
            b.snapped = false;
            b.aim = Aim(prey - who.pos, b);
        }

        static Vector2 Aim(Vector2 way, ChomperBody b) => way.sqrMagnitude > .0001f ? way.normalized : new Vector2(b.facing, 0);

        // Moves the bite on. Returns how much he stretches along his way: above 0 darting, below 0 at the snap.
        float Strike(AquariumSimulation sim, Encounter c, ChomperBody b, float windup, bool calm, float dt)
        {
            if (c.Phase != ChomperPhase.Active) b.strike = StrikeEnd;
            bool striking = b.strike < StrikeEnd;
            if (striking) b.strike += dt;
            else if (windup > 0) b.aim = Aim(sim.State.fish[c.target - 1].pos - c.pos, b);
            // Drawn back a little behind the wind-up, and let go at once with the bite.
            b.draw = striking ? 0 : Mathf.MoveTowards(b.draw, windup, 6 * dt);
            if (striking && !b.snapped && b.strike >= StrikeSnap)
            {
                b.snapped = true;
                if (!calm)
                {
                    SnapBurst(c.pos + b.aim * (Dart + .75f), b.aim);
                    Shake(SmallShake, false);
                }
            }
            if (calm)
            {
                b.offset = Vector2.zero;
                return 0;
            }
            if (!striking)
            {
                b.offset = -b.aim * (DrawBack * b.draw) + new Vector2(0, .035f * b.draw * Mathf.Sin(clock * 60));
                return -.13f * b.draw;
            }
            if (b.strike < StrikeSnap)
            {
                float go = Mathf.Clamp01(b.strike / StrikeReach);
                go = 1 - (1 - go) * (1 - go);
                b.offset = b.aim * Mathf.Lerp(-DrawBack, Dart, go);
                if (go < 1) DartLine(c.pos + b.offset, b.aim);
                return .24f * Mathf.Sin(go * Mathf.PI * .8f);
            }
            float back = Mathf.SmoothStep(0, 1, (b.strike - StrikeSnap) / (StrikeEnd - StrikeSnap));
            b.offset = b.aim * (Dart * (1 - back));
            return -.2f * Mathf.Sin(Mathf.Clamp01((b.strike - StrikeSnap) / .16f) * Mathf.PI);
        }

        // Closed, half or wide open.
        Sprite Mouth(ChomperBody b, bool fierce, Sprite closed)
        {
            int open = b.strike < StrikeSnap ? 2 : b.strike < StrikeEnd ? 0 : b.draw > .7f ? 2 : b.draw > .15f || b.gulp > .4f ? 1 : 0;
            int at = (fierce ? 2 : 0) + open - 1;
            return open > 0 && bites != null && at < bites.Length ? bites[at] : closed;
        }

        // Nose towards the fish while he aims and bites, in degrees; positive is up.
        static float Pitch(ChomperBody b)
        {
            float held = b.strike < StrikeEnd ? 1 - Mathf.Clamp01((b.strike - StrikeSnap) / (StrikeEnd - StrikeSnap)) : b.draw;
            return Mathf.Clamp(Mathf.Asin(Mathf.Clamp(b.aim.y, -1, 1)) * Mathf.Rad2Deg, -38, 38) * held;
        }

        // Short lines around the closed jaws, and bubbles.
        void SnapBurst(Vector2 at, Vector2 aim)
        {
            float ahead = Mathf.Atan2(aim.y, aim.x);
            for (int i = 0; i < 7; i++)
            {
                float turn = ahead + (i - 3) * .42f;
                var way = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
                AddBiteBit(new BiteBit { at = at + way * .3f, speed = way * 4.2f, life = .28f, size = i % 2 == 0 ? .62f : .42f, turn = turn, line = true });
            }
            for (int i = 0; i < 9; i++)
            {
                float turn = ahead + (i - 4) * .55f;
                AddBiteBit(new BiteBit { at = at, speed = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * (1.1f + .25f * (i % 3)),
                    life = .6f + .1f * (i % 3), size = .16f + .06f * (i % 3) });
            }
        }

        // Water rushing past him as he darts.
        void DartLine(Vector2 at, Vector2 aim)
        {
            float side = nextBiteBit % 3 - 1;
            AddBiteBit(new BiteBit { at = at - aim * .9f + new Vector2(-aim.y, aim.x) * (.42f * side), speed = -aim * 1.2f, life = .22f, size = .75f,
                turn = Mathf.Atan2(aim.y, aim.x), line = true });
        }

        void AddBiteBit(BiteBit bit)
        {
            biteBit[nextBiteBit] = bit;
            nextBiteBit = (nextBiteBit + 1) % BiteBitCount;
        }

        void DrawBiteBits(float dt)
        {
            if (biteBits == null)
            {
                if (!Lead.body) return;
                pipSprite ??= Dot(32);
                biteBubble = BubbleSkin(48);
                biteBits = new SpriteRenderer[BiteBitCount];
                for (int i = 0; i < BiteBitCount; i++)
                {
                    biteBits[i] = Layer("Bite " + i, Lead.body.sortingOrder + 1);
                    biteBits[i].sortingLayerID = Lead.body.sortingLayerID;
                    biteBits[i].enabled = false;
                }
            }
            float unit = ToWorldUnit();
            for (int i = 0; i < BiteBitCount; i++)
            {
                ref var b = ref biteBit[i];
                bool on = b.life > 0 && b.age < b.life;
                biteBits[i].enabled = on;
                if (!on) continue;
                b.age += dt;
                b.at += b.speed * dt;
                if (!b.line) b.speed = Vector2.Lerp(b.speed, Vector2.up * .8f, 3 * dt);
                float left = Mathf.Clamp01(1 - b.age / b.life);
                var sprite = b.line ? pipSprite : biteBubble;
                float size = b.size * unit / sprite.bounds.size.x;
                biteBits[i].sprite = sprite;
                biteBits[i].transform.position = World(b.at) + Vector3.back * .56f;
                biteBits[i].transform.localRotation = Quaternion.Euler(0, 0, b.turn * Mathf.Rad2Deg);
                biteBits[i].transform.localScale = b.line ? new Vector3(size * (.4f + .6f * left), size * .13f, 1) : Vector3.one * size;
                biteBits[i].color = b.line ? new Color(1, .97f, .88f, .85f * left) : new Color(.9f, 1, 1, .8f * Mathf.Clamp01(left * 2));
            }
        }
    }
}
