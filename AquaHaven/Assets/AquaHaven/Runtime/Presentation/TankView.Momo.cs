using UnityEngine;

namespace AquaHaven
{
    // Momo's view (#280, #295): she swims in strokes with a beating tail, leans into her way, turns around instead of
    // flipping, winds up and throws the pellet in an arc, and loops for joy when a fish has eaten. A dash to her corner
    // leaves bubbles. Her paws and legs are drawn frames (#296); the tail bends here. Reads the simulation; decides nothing.
    // Reduced motion keeps one still picture per pose and the pellet's way.
    public sealed partial class TankView
    {
        enum MomoPose { Swim, Carry, Drop, Tuck }
        [Tooltip("Momo, one still picture each: swimming, carrying, letting go, tucked")]
        [SerializeField] Sprite[] momoPoses;
        [Tooltip("Momo's stroke, her stroke with a pellet, and wind-up, release and follow-through (#296)")]
        [SerializeField] Sprite[] momoPaddle, momoCarries, momoThrows;
        [SerializeField] Sprite momoBlink;
        const float MomoWidth = 1.95f, MomoWindUp = .3f, MomoCheer = 1.1f, MomoLoop = .75f, MomoPop = .28f, MomoRelease = .47f, MomoBlinks = .12f;
        const int MomoOrder = 8, MomoBitCount = 18;
        // Her tail starts behind the pouch.
        static readonly Vector4 MomoTail = new Vector4(.33f, .3f, 1, 1.1f);

        // Between her stretched paws, from the middle of the picture, in the tank's units (Documentation/Momo).
        static readonly Vector2 MomoPaws = new Vector2(.4f, -.29f) * MomoWidth;

        // A bubble she leaves behind, or a crumb where a pellet arrived.
        struct MomoBit
        {
            public Vector2 at, speed;
            public float age, life, size;
            public bool crumb;
        }

        SpriteRenderer momoView, momoPellet;
        SpriteRenderer[] momoBits;
        readonly MomoBit[] momoBit = new MomoBit[MomoBitCount];
        Sprite momoBubble;
        MomoPose momoPose;
        int momoNextBit;
        float momoFacing = 1, momoTurn = 1, momoTilt, momoPhase, momoPace, momoCheer, momoLoop, momoPop, momoTrail, momoTrick = 6, momoBlinkIn = 3;

        public Sprite MomoPortrait => momoPoses[0];
        // The pose on show, or null, whether her pellet is in the air, and her loose bits (test hooks).
        public string MomoLook => momoView && momoView.enabled ? momoView.sprite.name : null;
        public bool MomoPelletFlying => momoPellet && momoPellet.enabled;
        public bool MomoLooping => momoLoop > 0;

        // Her pellet reached the fish.
        public void MomoServed(Goldie fish, bool calm)
        {
            momoCheer = MomoCheer;
            if (calm) return;
            momoLoop = MomoLoop;
            for (int i = 0; i < 6; i++)
            {
                float turn = i * 1.05f + .4f;
                Shed(fish.pos, new Vector2(Mathf.Cos(turn), Mathf.Sin(turn) + .3f) * 1.3f, .5f, .13f, true);
            }
        }

        // Her pictures for the window that introduces her (#344): with a pellet, winding up, letting go.
        public Sprite MomoScene(int step) => step == 0 ? momoCarries[0] : step == 1 ? momoThrows[0] : momoThrows[2];

        // While she shows what she does, moving dots lead from her to the fish she is about to feed.
        const int MomoPathDots = 9;
        SpriteRenderer[] momoPath;
        public bool MomoPathShowing => momoPath != null && momoPath[0].enabled;

        void DrawMomoPath(AquariumSimulation sim, Vector2 at, bool calm)
        {
            var guest = sim.MomoGuest;
            bool shows = guest != null && sim.State.momoLesson == AquariumSimulation.MomoShows && sim.MomoThrowing < 0 && sim.MomoLessonQuiet;
            if (momoPath == null)
            {
                if (!shows) return;
                pipSprite ??= Dot(32);
                momoPath = new SpriteRenderer[MomoPathDots];
                for (int i = 0; i < MomoPathDots; i++)
                {
                    momoPath[i] = Layer("Momo's way " + i, MomoOrder - 1);
                    momoPath[i].sprite = pipSprite;
                }
            }
            for (int i = 0; i < MomoPathDots; i++)
            {
                momoPath[i].enabled = shows;
                if (!shows) continue;
                float t = (i + (calm ? .5f : Mathf.Repeat(clock * 1.6f, 1))) / MomoPathDots;
                var spot = Vector2.Lerp(at, guest.pos, t) + Vector2.up * (2.4f * t * (1 - t));
                momoPath[i].transform.position = World(spot) + Vector3.back * .45f;
                momoPath[i].transform.localScale = Vector3.one * ((.13f + .09f * t) * ToWorldUnit() / pipSprite.bounds.size.x);
                // Hidden under Momo and the fish.
                momoPath[i].color = new Color(1, .85f, .36f, .95f * Mathf.Clamp01(t * 6 - .8f) * Mathf.Clamp01((1 - t) * 6));
            }
        }

        // She joins with a loop.
        public void MomoJoined() => momoTrick = 1.2f;

        public void DrawMomo(AquariumSimulation sim, float dt)
        {
            bool shows = sim.State.momo;
            if (!momoView)
            {
                if (!shows) return;
                BuildMomoView();
            }
            momoView.enabled = shows;
            if (!shows)
            {
                if (momoPath != null) foreach (var dot in momoPath) dot.enabled = false;
                return;
            }
            bool calm = sim.State.reducedMotion;
            Vector2 at = sim.State.momoPos, way = sim.MomoVelocity;
            float throwing = sim.MomoThrowing;
            var guest = sim.MomoGuest;
            momoCheer = Mathf.Max(0, momoCheer - dt);
            momoPop = Mathf.Max(0, momoPop - dt / MomoPop);
            momoPace = Mathf.MoveTowards(momoPace, Mathf.Clamp01(way.magnitude / 3), 3 * dt);

            // The pose first: everything else follows from it.
            bool tucked = sim.MomoHiding && (at - AquariumSimulation.MomoCorner).sqrMagnitude < 1;
            var pose = throwing >= 0 ? throwing < MomoWindUp ? MomoPose.Carry : MomoPose.Drop
                : tucked ? MomoPose.Tuck : sim.MomoHiding ? MomoPose.Swim : momoCheer > 0 ? MomoPose.Drop
                : sim.MomoCarrying ? MomoPose.Carry : MomoPose.Swim;
            if (pose != momoPose) momoPop = 1;
            momoPose = pose;

            if (throwing >= 0 && guest != null) momoFacing = Mathf.Sign(guest.pos.x - at.x);
            else if (momoCheer <= 0 && Mathf.Abs(way.x) > .15f) momoFacing = Mathf.Sign(way.x);
            momoTurn = calm ? momoFacing : Mathf.MoveTowards(momoTurn, momoFacing, 8 * dt);

            // Now and then a loop just for fun, while nobody needs her.
            momoTrick -= dt;
            if (momoTrick <= 0)
            {
                bool free = !sim.MomoHiding && throwing < 0 && !sim.MomoCarrying;
                if (free && !calm) momoLoop = MomoLoop;
                momoTrick = free ? 9 + 4 * Mathf.Sin(clock * 7.3f) : 1;
            }
            if (sim.MomoHiding || throwing >= 0 || calm) momoLoop = 0;
            momoLoop = Mathf.Max(0, momoLoop - dt);
            float loop = momoLoop > 0 ? 1 - momoLoop / MomoLoop : 0, around = loop * loop * (3 - 2 * loop);

            momoPhase = Mathf.Repeat(momoPhase + Mathf.Lerp(6, 14, momoPace) * dt, 2 * Mathf.PI);
            momoBlinkIn -= dt;
            if (momoBlinkIn < -MomoBlinks) momoBlinkIn = 3 + 1.5f * Mathf.Sin(clock * 5.1f);
            momoView.sprite = calm ? momoPoses[(int)pose] : MomoFrame(pose, throwing);
            float stroke = calm ? 0 : Mathf.Sin(momoPhase);
            float lean = calm ? 0 : Mathf.Clamp(way.y * 11, -26, 26) + stroke * Mathf.Lerp(2, 5, momoPace);
            // Back with the pellet, then a quick swing forward.
            if (!calm && throwing >= 0) lean = throwing < MomoWindUp ? 20 * throwing / MomoWindUp
                : Mathf.Lerp(-22, 0, (throwing - MomoWindUp) / (1 - MomoWindUp));
            momoTilt = calm ? 0 : Mathf.MoveTowards(momoTilt, lean, (throwing >= 0 ? 420 : 110) * dt);

            // Longer and slimmer with each stroke; a soft pop when the pose changes.
            float stretch = stroke * Mathf.Lerp(.025f, .07f, momoPace), pop = calm ? 0 : .16f * Mathf.Sin(momoPop * Mathf.PI);
            float scale = MomoWidth * ToWorldUnit() / momoView.sprite.bounds.size.x;
            // Seen from the front halfway through a turn, never paper thin.
            float width = Mathf.Max(.22f, Mathf.Abs(momoTurn)) * (momoTurn < 0 ? -1 : 1);
            var offset = calm ? Vector2.zero : new Vector2(momoFacing * .06f * stroke * momoPace, .07f * Mathf.Sin(clock * 2.3f));
            if (loop > 0) offset += new Vector2(-momoFacing * Mathf.Sin(around * 2 * Mathf.PI), 1 - Mathf.Cos(around * 2 * Mathf.PI)) * .45f;
            if (tucked && !calm) offset += new Vector2(.03f * Mathf.Sin(clock * 43), 0);
            momoView.transform.position = World(at + offset) + Vector3.back * .4f;
            momoView.transform.localScale = new Vector3(width * scale * (1 + stretch + pop), scale * (1 - stretch + pop * .5f), 1);
            momoView.transform.localRotation = Quaternion.Euler(0, 0, momoFacing * (momoTilt + 360 * around));
            SwayPart(momoView, MomoTail, momoPhase, calm || tucked ? 0 : Mathf.Lerp(.03f, .06f, momoPace), 0);

            DrawMomoPellet(at, guest, throwing, calm);
            DrawMomoPath(sim, at, calm);
            momoTrail -= dt * (momoPace + (loop > 0 ? 1 : 0));
            if (!calm && momoTrail <= 0 && (momoPace > .35f || loop > 0))
            {
                momoTrail = sim.MomoHiding ? .05f : .11f;
                Shed(at + offset - new Vector2(momoFacing * .7f, .1f), new Vector2(-way.x * .12f, .55f), 1, .12f + .07f * Mathf.Abs(stroke), false);
            }
            DrawMomoBits(dt);
        }

        // The drawn frame of a pose: strokes follow her speed, and she blinks while she takes it easy.
        Sprite MomoFrame(MomoPose pose, float throwing)
        {
            if (throwing >= 0) return momoThrows[throwing < MomoWindUp ? 0 : throwing < MomoRelease ? 1 : 2];
            switch (pose)
            {
                case MomoPose.Tuck: return momoPoses[(int)pose];
                case MomoPose.Drop: return momoThrows[2];
                case MomoPose.Carry: return Stroke(momoCarries);
                default: return momoBlinkIn <= 0 && momoPace < .4f ? momoBlink : Stroke(momoPaddle);
            }
        }

        Sprite Stroke(Sprite[] frames) => frames[Mathf.Min(frames.Length - 1, (int)(momoPhase / (2 * Mathf.PI) * frames.Length))];

        // From her paws over to the fish's mouth.
        void DrawMomoPellet(Vector2 at, Goldie guest, float throwing, bool calm)
        {
            momoPellet.enabled = throwing >= MomoWindUp && guest != null;
            if (!momoPellet.enabled) return;
            float t = (throwing - MomoWindUp) / (1 - MomoWindUp);
            // The paws lean with her.
            var paws = calm ? MomoPaws : (Vector2)(Quaternion.Euler(0, 0, momoTilt) * MomoPaws);
            var from = at + new Vector2(momoFacing * paws.x, paws.y);
            var spot = Vector2.Lerp(from, guest.pos, t) + Vector2.up * (4 * .75f * t * (1 - t));
            momoPellet.transform.position = World(spot) + Vector3.back * 1.1f;
            momoPellet.transform.localScale = Vector3.one * (calm ? 1.2f : 1.2f + .35f * Mathf.Sin(t * Mathf.PI));
        }

        void Shed(Vector2 at, Vector2 speed, float life, float size, bool crumb)
        {
            momoBit[momoNextBit] = new MomoBit { at = at, speed = speed, life = life, size = size, crumb = crumb };
            momoNextBit = (momoNextBit + 1) % MomoBitCount;
        }

        void DrawMomoBits(float dt)
        {
            float unit = ToWorldUnit();
            for (int i = 0; i < MomoBitCount; i++)
            {
                ref var b = ref momoBit[i];
                bool on = b.life > 0 && b.age < b.life;
                momoBits[i].enabled = on;
                if (!on) continue;
                b.age += dt;
                b.at += b.speed * dt;
                if (b.crumb) b.speed += Vector2.down * (2.4f * dt);
                var sprite = b.crumb ? pelletPrefab.sprite : momoBubble;
                momoBits[i].sprite = sprite;
                momoBits[i].transform.position = World(b.at) + Vector3.back * .5f;
                momoBits[i].transform.localScale = Vector3.one * (b.size * unit / sprite.bounds.size.x);
                float left = 1 - b.age / b.life;
                momoBits[i].color = b.crumb ? new Color(1, 1, 1, Mathf.Clamp01(left * 2)) : new Color(.9f, 1, 1, .7f * Mathf.Clamp01(left * 2));
            }
        }

        void BuildMomoView()
        {
            momoView = Layer("Momo", MomoOrder);
            momoPellet = Layer("Momo's pellet", MomoOrder + 2);
            momoPellet.sprite = pelletPrefab.sprite;
            momoPellet.enabled = false;
            momoBubble = BubbleSkin(48);
            momoBits = new SpriteRenderer[MomoBitCount];
            for (int i = 0; i < MomoBitCount; i++)
            {
                momoBits[i] = Layer("Momo's bubble " + i, MomoOrder - 1);
                momoBits[i].enabled = false;
            }
        }
    }
}
