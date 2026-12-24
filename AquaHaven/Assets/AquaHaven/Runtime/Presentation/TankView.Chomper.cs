using UnityEngine;

namespace AquaHaven
{
    // Chomper's placeholder view (#45): warning ripple, swim, lunge, hit flash, cooldown dim and retreat.
    // Reads the simulation's encounter state every frame; the simulation stays authoritative.
    public sealed partial class TankView
    {
        // Body width in tank units; it stays inside the 1.2-unit hit radius so the hitbox is always larger.
        const float ChomperWidth = 2.1f;
        // Degrees Chomper tips nose-up at the start of Bloo's knockback (#88).
        const float KnockTilt = 22;
        // What is drawn of one Chomper. The first always shows the one the simulation follows; a pair adds the second (#279).
        sealed class ChomperBody
        {
            public Encounter who;
            public SpriteRenderer body, ripple;
            public MaterialPropertyBlock block;
            public float strike = StrikeEnd, draw;
            public bool snapped;
            public Vector2 aim, offset;
            public float hitFlash, lunge, facing = 1, tilt, gulp, recoil, windup, waveAge = WaveTime, ringAge = RingTime;
            public Vector2 last, waveUv, ringAt;
            public SpriteRenderer[] pips = System.Array.Empty<SpriteRenderer>();
            public float[] pipPop = System.Array.Empty<float>();
            public int pipHealth = -1, pipsShown, pipsFilled;
            public bool pipsBelow;
        }

        // Each of a pair is a little smaller than one who comes alone.
        const float PairSize = .85f;
        readonly ChomperBody[] chompers = { new ChomperBody(), new ChomperBody() };
        ChomperBody Lead => chompers[0];
        ChomperBody BodyOf(Encounter who) => who != null && chompers[1].who == who ? chompers[1] : chompers[0];
        // How many are in sight (test hook).
        public int ChompersShown
        {
            get
            {
                int n = 0;
                foreach (var b in chompers) if (b.body && b.body.enabled) n++;
                return n;
            }
        }

        // 1 at the start of the knockback slide, 0 once it ends (test hook).
        public float ChomperRecoil => Lead.recoil;
        [SerializeField] SpriteRenderer chomper, ripple;
        Color rippleBase;
        bool rippleCached;
        Sprite usualChomper;
        // The picture he wears (test hook).
        public string ChomperLook => Lead.body.sprite.name;

        // World units per tank unit across the screen.
        public float ToWorldUnit() => (World(Vector2.right) - World(Vector2.zero)).x;
        // The hit wave runs this long across his body; a ring spreads on the water at the tap point meanwhile.
        const float WaveTime = .6f, RingTime = .4f;
        static readonly int HitProperty = Shader.PropertyToID("_Hit");
        bool waveCalm;

        public void ChomperHit(Encounter who, Vector2 at, bool calm)
        {
            var b = BodyOf(who);
            b.hitFlash = 1;
            b.waveAge = b.ringAge = 0;
            waveCalm = calm;
            b.ringAt = at;
            // The tap point in sprite UV, so the wave stays on the spot of his body that was hit as he swims on.
            if (!b.body || !b.body.sprite) return;
            var local = b.body.transform.InverseTransformPoint(World(at));
            var bounds = b.body.sprite.bounds;
            b.waveUv = new Vector2(Mathf.InverseLerp(bounds.min.x, bounds.max.x, local.x),
                                 Mathf.InverseLerp(bounds.min.y, bounds.max.y, local.y));
        }

        // 1 at the moment of a hit, falling to 0 as the wave finishes; 0 with reduced motion.
        public float ChomperWave => Wave(Lead);
        float Wave(ChomperBody b) => waveCalm ? 0 : 1 - Mathf.Clamp01(b.waveAge / WaveTime);

        // 0 to 1 as Chomper closes from just beyond his lunge reach to inside it, while his lunge is ready (test hook).
        public float ChomperWindup => Lead.windup;
        const float WindupLead = 1.1f;

        float Windup(AquariumSimulation sim, Encounter c)
        {
            if (c.Phase != ChomperPhase.Active || c.lungeCooldown > 0 || c.target <= 0 || c.target > sim.State.fish.Count)
                return 0;
            float distance = (sim.State.fish[c.target - 1].pos - c.pos).magnitude;
            float reach = rules.ChomperLungeRange;
            return Mathf.Clamp01(Mathf.InverseLerp(reach + WindupLead, reach, distance));
        }
        public void DrawChomper(AquariumSimulation sim, float dt)
        {
            // When one of a pair flees, the other becomes the one the simulation follows: his body goes with him.
            if (chompers[1].who == sim.Chomper) (chompers[0], chompers[1]) = (chompers[1], chompers[0]);
            chompers[0].who = sim.Chomper;
            chompers[1].who = sim.Mate;
            foreach (var b in chompers)
            {
                if (!b.body)
                {
                    if (!chomper || !ripple) continue;
                    bool first = b == Lead;
                    if (!first && b.who.Phase == ChomperPhase.Idle) continue;
                    if (!usualChomper) usualChomper = chomper.sprite;
                    b.body = first ? chomper : Instantiate(chomper, chomper.transform.parent);
                    b.ripple = first ? ripple : Instantiate(ripple, ripple.transform.parent);
                }
                DrawChomperBody(sim, dt, b.who, b);
                DrawChomperPips(sim, dt, b.who, b);
            }
            DrawBiteBits(dt);
            DrawFlights(sim, dt);
        }

        // Health pips above Chomper (#46): one per hit he can take, so taps and Bloo's shoves visibly count down
        // to driving him off. Small and quiet; a pip that empties pops once (still under Reduced motion).
        const float PipSize = .2f, PipStep = .3f, PipLift = .78f, FiercePipLift = 1.72f, PopTime = .3f;
        // Top of the play area in tank units (TankView.ToTank clamps y to 3).
        const float PipCeiling = 3;
        // The pips sit under Chomper this frame (test hook).
        public bool PipsBelow => Lead.pipsBelow;
        static Sprite pipSprite;
        // Pips shown and filled last frame (test hooks).
        public int ChomperPipsShown => Lead.pipsShown;
        public int ChomperPipsFilled => Lead.pipsFilled;

        void DrawChomperPips(AquariumSimulation sim, float dt, Encounter c, ChomperBody b)
        {
            int max = sim.HealthOf(c);
            // A long row stays as wide as twelve b.pips.
            float step = Mathf.Min(PipStep, 12 * PipStep / Mathf.Max(1, max)), width = Mathf.Min(PipSize, step * .75f);
            bool show = b.body && b.body.enabled && c.Phase == ChomperPhase.Active && max > 1;
            if (b.pips.Length < max && show) GrowPips(b, max);
            int filled = Mathf.Clamp(c.health, 0, max);
            if (show && b.pipHealth > filled)
                for (int i = filled; i < Mathf.Min(b.pipHealth, max); i++) b.pipPop[i] = PopTime;
            b.pipHealth = show ? filled : -1;
            b.pipsShown = show ? max : 0;
            b.pipsFilled = show ? filled : 0;
            bool calm = sim.State.reducedMotion;
            float unit = ToWorldUnit();
            // Near the top of the water the row flips below him, so it never reaches the shop row above the tank.
            float above = sim.Fierce(sim.ChomperPower) ? FiercePipLift : PipLift;
            float lift = c.pos.y + above > PipCeiling ? -PipLift : above;
            b.pipsBelow = lift < 0;
            for (int i = 0; i < b.pips.Length; i++)
            {
                var pip = b.pips[i];
                pip.enabled = show && i < max;
                b.pipPop[i] = Mathf.Max(0, b.pipPop[i] - dt);
                if (!pip.enabled) continue;
                var at = c.pos + new Vector2((i - (max - 1) * .5f) * step, lift);
                pip.transform.position = World(at) + Vector3.back * .55f;
                float pop = calm ? 0 : .6f * b.pipPop[i] / PopTime;
                float size = width * unit / pipSprite.bounds.size.x * (1 + pop);
                pip.transform.localScale = new Vector3(size, size, 1);
                pip.color = i < filled ? new Color(1, .55f, .42f, .95f) : new Color(.08f, .1f, .16f, .45f);
                pip.sortingLayerID = b.body.sortingLayerID;
                pip.sortingOrder = b.body.sortingOrder + 1;
            }
        }

        void GrowPips(ChomperBody b, int count)
        {
            pipSprite ??= Dot(32);
            int old = b.pips.Length;
            System.Array.Resize(ref b.pips, count);
            System.Array.Resize(ref b.pipPop, count);
            for (int i = old; i < count; i++)
            {
                var node = new GameObject("Chomper pip " + i);
                node.transform.SetParent(transform, false);
                b.pips[i] = node.AddComponent<SpriteRenderer>();
                b.pips[i].sprite = pipSprite;
            }
        }

        // A soft-edged white disc, built once, so the b.pips need no asset.
        static Sprite Dot(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size * .5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x + .5f - r, y + .5f - r).magnitude;
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(r - d)));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }

        void DrawChomperBody(AquariumSimulation sim, float dt, Encounter c, ChomperBody b)
        {
            if (!b.body || !b.ripple) return;
            bool calm = sim.State.reducedMotion;
            b.waveAge = Mathf.Min(WaveTime, b.waveAge + dt);
            b.ringAge = Mathf.Min(RingTime, b.ringAge + dt);
            bool ring = !calm && b.ringAge < RingTime && c.Phase != ChomperPhase.Idle && c.Phase != ChomperPhase.Warning;
            b.ripple.enabled = c.Phase == ChomperPhase.Warning || ring;
            b.body.enabled = c.Phase == ChomperPhase.Active || c.Phase == ChomperPhase.Retreating ||
                              c.Phase == ChomperPhase.Warning;
            b.hitFlash = Mathf.Max(0, b.hitFlash - dt * 4);
            b.lunge = Mathf.Max(0, b.lunge - dt * 3);
            if (!b.body.enabled) return;
            // Every visible frame, so a wave cut short when he leaves never lingers into the next visit.
            b.block ??= new MaterialPropertyBlock();
            b.body.GetPropertyBlock(b.block);
            b.block.SetVector(HitProperty, new Vector4(b.waveUv.x, b.waveUv.y, b.waveAge, Wave(b)));
            b.body.SetPropertyBlock(b.block);

            float unit = ToWorldUnit();
            // He grows a little with his power, and fierce he has a tall fin and amber bars (#255).
            if (!usualChomper) usualChomper = b.body.sprite;
            b.body.sprite = Look(usualChomper, 0, sim.Fierce(sim.ChomperPower));
            float scale = ChomperWidth * (1 + .04f * sim.ChomperPower) * (sim.HealthOf(c) < sim.ChomperHealth ? PairSize : 1) * unit / b.body.sprite.bounds.size.x;
            if (c.Phase == ChomperPhase.Warning)
            {
                // A dark shape waits at the edge he will enter from, with rings pulsing beside it.
                float t = Mathf.Clamp01(c.timer / Mathf.Max(.01f, rules.ChomperWarning));
                var edge = new Vector2(c.side * 7.4f, c.pos.y);
                b.body.transform.position = World(new Vector2(c.side * Mathf.Lerp(9.6f, 8.6f, t), c.pos.y)) + Vector3.back * .5f;
                b.body.transform.localScale = new Vector3(-c.side * scale, scale, 1);
                b.body.transform.localRotation = Quaternion.identity;
                b.body.color = new Color(.12f, .08f, .14f, .35f + .35f * t);
                if (!rippleCached)
                {
                    rippleBase = b.ripple.color;
                    rippleCached = true;
                }
                float beat = calm ? .5f : Mathf.Repeat(c.timer * 1.4f, 1);
                b.ripple.transform.position = World(edge);
                float size = unit * 2.2f / b.ripple.sprite.bounds.size.x * (calm ? 1 : .7f + .5f * beat);
                b.ripple.transform.localScale = new Vector3(size, size, 1);
                var tint = rippleBase;
                tint.a = rippleBase.a * (calm ? .8f : 1 - beat * .8f) * Mathf.Clamp01(t * 4);
                b.ripple.color = tint;
                b.last = c.pos;
                b.facing = -c.side;
                return;
            }

            // Face the way he swims; keep the last facing while nearly still.
            // Pushed back by Bloo (#88): he keeps facing Bloo while he slides away, nose tipped up in a recoil.
            float knock = c.knockTime > 0 && c.knockSpan > 0 ? c.knockTime / c.knockSpan : 0;
            float dx = c.pos.x - b.last.x;
            if (knock > 0) b.facing = Mathf.Sign(sim.State.blooPos.x - c.pos.x + .0001f);
            else if (Mathf.Abs(dx) > .0005f) b.facing = Mathf.Sign(dx);
            b.last = c.pos;
            float shoved = calm ? 0 : knock;
            b.recoil = knock;
            float swim = calm ? 0 : Mathf.Sin(clock * 5);
            // Anticipation (#85): closing on a fish with his bite ready, he draws back, opens his mouth and warms in tint, so
            // the strike that follows is telegraphed (TankView.Strike).
            float windup = Windup(sim, c);
            b.windup = windup;
            float stretch = Strike(sim, c, b, windup, calm, dt);
            b.body.sprite = Mouth(b, sim.Fierce(sim.ChomperPower), b.body.sprite);
            if (knock <= 0 && (b.strike < StrikeEnd || b.draw > .3f) && Mathf.Abs(b.aim.x) > .15f) b.facing = Mathf.Sign(b.aim.x);
            float recoil = calm ? 0 : .12f * b.hitFlash + .16f * shoved;
            // A small puff as he swallows a stolen coin (#95).
            float puff = calm ? 0 : .1f * b.gulp;
            b.body.transform.position = World(c.pos + b.offset) + Vector3.back * .5f;
            b.body.transform.localScale = new Vector3(b.facing * scale * (1 + stretch - recoil + puff),
                scale * (1 - stretch * .5f + recoil + .03f * swim + puff), 1);
            b.tilt = Mathf.MoveTowards(b.tilt, calm ? 0 : 6 * swim, 40 * dt);
            b.body.transform.localRotation = Quaternion.Euler(0, 0, b.tilt + b.facing * (KnockTilt * shoved + (calm ? 0 : Pitch(b))));
            // Restrained hit flash toward cream; while the tap cooldown runs he stays slightly dimmed,
            // so a tap that cannot land yet reads differently. Reduced motion keeps the dim, without the flash.
            var color = Color.Lerp(Color.white, new Color(1, .93f, .8f), calm ? 0 : b.hitFlash * .6f);
            color = Color.Lerp(color, new Color(.62f, .58f, .66f), .45f * sim.CooldownOf(c));
            color = Color.Lerp(color, new Color(1, .72f, .62f), .35f * windup);
            color.a = 1;
            b.body.color = color;

            if (!ring) return;
            if (!rippleCached)
            {
                rippleBase = b.ripple.color;
                rippleCached = true;
            }
            float grow = b.ringAge / RingTime;
            float ringSize = unit * Mathf.Lerp(.5f, 1.6f, grow) / b.ripple.sprite.bounds.size.x;
            b.ripple.transform.position = World(b.ringAt) + Vector3.back * .6f;
            b.ripple.transform.localScale = new Vector3(ringSize, ringSize, 1);
            var ringTint = rippleBase;
            ringTint.a = rippleBase.a * (1 - grow);
            b.ripple.color = ringTint;
        }
    }
}
