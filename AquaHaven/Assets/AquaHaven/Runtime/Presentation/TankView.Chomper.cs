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
        // 1 at the start of the knockback slide, 0 once it ends (test hook).
        public float ChomperRecoil { get; private set; }
        [SerializeField] SpriteRenderer chomper, ripple;
        float hitFlash, lunge, chomperFacing = 1, chomperTilt;
        Vector2 chomperLast;
        Color rippleBase;
        bool rippleCached;
        Sprite usualChomper;
        // The picture he wears (test hook).
        public string ChomperLook => chomper.sprite.name;

        // World units per tank unit across the screen.
        public float ToWorldUnit() => (World(Vector2.right) - World(Vector2.zero)).x;
        // The hit wave runs this long across his body; a ring spreads on the water at the tap point meanwhile.
        const float WaveTime = .6f, RingTime = .4f;
        static readonly int HitProperty = Shader.PropertyToID("_Hit");
        MaterialPropertyBlock chomperBlock;
        Vector2 waveUv, ringAt;
        float waveAge = WaveTime, ringAge = RingTime;
        bool waveCalm;

        public void ChomperHit(Vector2 at, bool calm)
        {
            hitFlash = 1;
            waveAge = ringAge = 0;
            waveCalm = calm;
            ringAt = at;
            // The tap point in sprite UV, so the wave stays on the spot of his body that was hit as he swims on.
            if (!chomper || !chomper.sprite) return;
            var local = chomper.transform.InverseTransformPoint(World(at));
            var bounds = chomper.sprite.bounds;
            waveUv = new Vector2(Mathf.InverseLerp(bounds.min.x, bounds.max.x, local.x),
                                 Mathf.InverseLerp(bounds.min.y, bounds.max.y, local.y));
        }

        // 1 at the moment of a hit, falling to 0 as the wave finishes; 0 with reduced motion.
        public float ChomperWave => waveCalm ? 0 : 1 - Mathf.Clamp01(waveAge / WaveTime);
        public void ChomperLunge() => lunge = 1;

        // 0 to 1 as Chomper closes from just beyond his lunge reach to inside it, while his lunge is ready (test hook).
        public float ChomperWindup { get; private set; }
        const float WindupLead = 1.1f;

        float Windup(AquariumSimulation sim)
        {
            var c = sim.Chomper;
            if (c.Phase != ChomperPhase.Active || c.lungeCooldown > 0 || c.target <= 0 || c.target > sim.State.fish.Count)
                return 0;
            float distance = (sim.State.fish[c.target - 1].pos - c.pos).magnitude;
            float reach = rules.ChomperLungeRange;
            return Mathf.Clamp01(Mathf.InverseLerp(reach + WindupLead, reach, distance));
        }
        public void DrawChomper(AquariumSimulation sim, float dt)
        {
            DrawChomperBody(sim, dt);
            DrawChomperPips(sim, dt);
            DrawFlights(sim, dt);
        }

        // Health pips above Chomper (#46): one per hit he can take, so taps and Bloo's shoves visibly count down
        // to driving him off. Small and quiet; a pip that empties pops once (still under Reduced motion).
        const float PipSize = .2f, PipStep = .3f, PipLift = .78f, FiercePipLift = 1.72f, PopTime = .3f;
        // Top of the play area in tank units (TankView.ToTank clamps y to 3).
        const float PipCeiling = 3;
        // The pips sit under Chomper this frame (test hook).
        public bool PipsBelow { get; private set; }
        static Sprite pipSprite;
        SpriteRenderer[] pips = System.Array.Empty<SpriteRenderer>();
        float[] pipPop = System.Array.Empty<float>();
        int pipHealth = -1;
        // Pips shown and filled last frame (test hooks).
        public int ChomperPipsShown { get; private set; }
        public int ChomperPipsFilled { get; private set; }

        void DrawChomperPips(AquariumSimulation sim, float dt)
        {
            var c = sim.Chomper;
            int max = sim.ChomperHealth;
            // A long row stays as wide as twelve pips.
            float step = Mathf.Min(PipStep, 12 * PipStep / Mathf.Max(1, max)), width = Mathf.Min(PipSize, step * .75f);
            bool show = chomper && chomper.enabled && c.Phase == ChomperPhase.Active && max > 1;
            if (pips.Length < max && show) GrowPips(max);
            int filled = Mathf.Clamp(c.health, 0, max);
            if (show && pipHealth > filled)
                for (int i = filled; i < Mathf.Min(pipHealth, max); i++) pipPop[i] = PopTime;
            pipHealth = show ? filled : -1;
            ChomperPipsShown = show ? max : 0;
            ChomperPipsFilled = show ? filled : 0;
            bool calm = sim.State.reducedMotion;
            float unit = ToWorldUnit();
            // Near the top of the water the row flips below him, so it never reaches the shop row above the tank.
            float above = sim.Fierce(sim.ChomperPower) ? FiercePipLift : PipLift;
            float lift = c.pos.y + above > PipCeiling ? -PipLift : above;
            PipsBelow = lift < 0;
            for (int i = 0; i < pips.Length; i++)
            {
                var pip = pips[i];
                pip.enabled = show && i < max;
                pipPop[i] = Mathf.Max(0, pipPop[i] - dt);
                if (!pip.enabled) continue;
                var at = c.pos + new Vector2((i - (max - 1) * .5f) * step, lift);
                pip.transform.position = World(at) + Vector3.back * .55f;
                float pop = calm ? 0 : .6f * pipPop[i] / PopTime;
                float size = width * unit / pipSprite.bounds.size.x * (1 + pop);
                pip.transform.localScale = new Vector3(size, size, 1);
                pip.color = i < filled ? new Color(1, .55f, .42f, .95f) : new Color(.08f, .1f, .16f, .45f);
                pip.sortingLayerID = chomper.sortingLayerID;
                pip.sortingOrder = chomper.sortingOrder + 1;
            }
        }

        void GrowPips(int count)
        {
            pipSprite ??= Dot(32);
            int old = pips.Length;
            System.Array.Resize(ref pips, count);
            System.Array.Resize(ref pipPop, count);
            for (int i = old; i < count; i++)
            {
                var node = new GameObject("Chomper pip " + i);
                node.transform.SetParent(transform, false);
                pips[i] = node.AddComponent<SpriteRenderer>();
                pips[i].sprite = pipSprite;
            }
        }

        // A soft-edged white disc, built once, so the pips need no asset.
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

        void DrawChomperBody(AquariumSimulation sim, float dt)
        {
            if (!chomper || !ripple) return;
            var c = sim.Chomper;
            bool calm = sim.State.reducedMotion;
            waveAge = Mathf.Min(WaveTime, waveAge + dt);
            ringAge = Mathf.Min(RingTime, ringAge + dt);
            bool ring = !calm && ringAge < RingTime && c.Phase != ChomperPhase.Idle && c.Phase != ChomperPhase.Warning;
            ripple.enabled = c.Phase == ChomperPhase.Warning || ring;
            chomper.enabled = c.Phase == ChomperPhase.Active || c.Phase == ChomperPhase.Retreating ||
                              c.Phase == ChomperPhase.Warning;
            hitFlash = Mathf.Max(0, hitFlash - dt * 4);
            lunge = Mathf.Max(0, lunge - dt * 3);
            if (!chomper.enabled) return;
            // Every visible frame, so a wave cut short when he leaves never lingers into the next visit.
            chomperBlock ??= new MaterialPropertyBlock();
            chomper.GetPropertyBlock(chomperBlock);
            chomperBlock.SetVector(HitProperty, new Vector4(waveUv.x, waveUv.y, waveAge, ChomperWave));
            chomper.SetPropertyBlock(chomperBlock);

            float unit = ToWorldUnit();
            // He grows a little with his power, and fierce he has a tall fin and amber bars (#255).
            if (!usualChomper) usualChomper = chomper.sprite;
            chomper.sprite = Look(usualChomper, 0, sim.Fierce(sim.ChomperPower));
            float scale = ChomperWidth * (1 + .04f * sim.ChomperPower) * unit / chomper.sprite.bounds.size.x;
            if (c.Phase == ChomperPhase.Warning)
            {
                // A dark shape waits at the edge he will enter from, with rings pulsing beside it.
                float t = Mathf.Clamp01(c.timer / Mathf.Max(.01f, rules.ChomperWarning));
                var edge = new Vector2(c.side * 7.4f, c.pos.y);
                chomper.transform.position = World(new Vector2(c.side * Mathf.Lerp(9.6f, 8.6f, t), c.pos.y)) + Vector3.back * .5f;
                chomper.transform.localScale = new Vector3(-c.side * scale, scale, 1);
                chomper.transform.localRotation = Quaternion.identity;
                chomper.color = new Color(.12f, .08f, .14f, .35f + .35f * t);
                if (!rippleCached)
                {
                    rippleBase = ripple.color;
                    rippleCached = true;
                }
                float beat = calm ? .5f : Mathf.Repeat(c.timer * 1.4f, 1);
                ripple.transform.position = World(edge);
                float size = unit * 2.2f / ripple.sprite.bounds.size.x * (calm ? 1 : .7f + .5f * beat);
                ripple.transform.localScale = new Vector3(size, size, 1);
                var tint = rippleBase;
                tint.a = rippleBase.a * (calm ? .8f : 1 - beat * .8f) * Mathf.Clamp01(t * 4);
                ripple.color = tint;
                chomperLast = c.pos;
                chomperFacing = -c.side;
                return;
            }

            // Face the way he swims; keep the last facing while nearly still.
            // Pushed back by Bloo (#88): he keeps facing Bloo while he slides away, nose tipped up in a recoil.
            float knock = c.knockTime > 0 && c.knockSpan > 0 ? c.knockTime / c.knockSpan : 0;
            float dx = c.pos.x - chomperLast.x;
            if (knock > 0) chomperFacing = Mathf.Sign(sim.State.blooPos.x - c.pos.x + .0001f);
            else if (Mathf.Abs(dx) > .0005f) chomperFacing = Mathf.Sign(dx);
            chomperLast = c.pos;
            float shoved = calm ? 0 : knock;
            ChomperRecoil = knock;
            float swim = calm ? 0 : Mathf.Sin(clock * 5);
            float stretch = calm ? 0 : .22f * Mathf.Sin(lunge * Mathf.PI);
            // Anticipation (#85): closing on a fish with his lunge ready, he draws back and warms in tint, so the
            // strike that follows is telegraphed. The squash eases out as the lunge stretch takes over.
            float windup = Windup(sim);
            ChomperWindup = windup;
            float coil = calm ? 0 : .14f * windup * (1 - lunge);
            float recoil = calm ? 0 : .12f * hitFlash + .16f * shoved;
            // A small puff as he swallows a stolen coin (#95).
            float puff = calm ? 0 : .1f * gulp;
            chomper.transform.position = World(c.pos) + Vector3.back * .5f;
            chomper.transform.localScale = new Vector3(chomperFacing * scale * (1 + stretch - recoil + puff - coil),
                scale * (1 - stretch * .5f + recoil + .03f * swim + puff + coil * .6f), 1);
            chomperTilt = Mathf.MoveTowards(chomperTilt, calm ? 0 : 6 * swim, 40 * dt);
            chomper.transform.localRotation = Quaternion.Euler(0, 0, chomperTilt + chomperFacing * KnockTilt * shoved);
            // Restrained hit flash toward cream; while the tap cooldown runs he stays slightly dimmed,
            // so a tap that cannot land yet reads differently. Reduced motion keeps the dim, without the flash.
            var color = Color.Lerp(Color.white, new Color(1, .93f, .8f), calm ? 0 : hitFlash * .6f);
            color = Color.Lerp(color, new Color(.62f, .58f, .66f), .45f * sim.ChomperCooldown);
            color = Color.Lerp(color, new Color(1, .72f, .62f), .35f * windup);
            color.a = 1;
            chomper.color = color;

            if (!ring) return;
            if (!rippleCached)
            {
                rippleBase = ripple.color;
                rippleCached = true;
            }
            float grow = ringAge / RingTime;
            float ringSize = unit * Mathf.Lerp(.5f, 1.6f, grow) / ripple.sprite.bounds.size.x;
            ripple.transform.position = World(ringAt) + Vector3.back * .6f;
            ripple.transform.localScale = new Vector3(ringSize, ringSize, 1);
            var ringTint = rippleBase;
            ringTint.a = rippleBase.a * (1 - grow);
            ripple.color = ringTint;
        }
    }
}
