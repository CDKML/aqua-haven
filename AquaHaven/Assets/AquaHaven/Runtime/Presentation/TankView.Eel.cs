using UnityEngine;

namespace AquaHaven
{
    // Eelshade's view (#179): it swims in, coils around Lumi while her ring goes dim, and leaves startled once beaten.
    // Reads the simulation every frame; the poses alone tell the story with sound off or Reduced motion on.
    public sealed partial class TankView
    {
        [SerializeField] Sprite eelSwim, eelCoil, eelStartled;
        [Tooltip("Fierce visitors (#255): Chomper, Eelshade swimming, coiled, startled, then Reefcrab walking, both claws, left, right, startled")]
        [SerializeField] Sprite[] strong;
        // Their power changes only between visits, so a visitor keeps one look from arrival to retreat.
        Sprite Look(Sprite usual, int pose, bool fierce) => fierce && strong.Length > pose ? strong[pose] : usual;
        // The visitor each later aquarium is known for (#253).
        public Sprite Visitor(GameMode mode) => mode == GameMode.Kingdom ? crabWalk : eelSwim;
        // Lumi's ring keeps this share of its strength while she is caught: still there, clearly not working.
        const float CaughtRing = .3f;
        SpriteRenderer eel, eelRing;
        // How far into its wind-up it is, 0 to 1; Lumi shivers with it.
        float eelHit, eelThreat;
        static readonly Color ThreatRing = new Color(1, .74f, .4f), ThreatTint = new Color(1, .66f, .52f);

        public void EelHit() => eelHit = timingGood = 1;
        // The size of a tank unit on this screen, for judging taps on art that does not stretch with the tank.
        public Vector2 TankScale => World(Vector2.one) - World(Vector2.zero);
        // The pose on screen, or null while the eel is away (test hook).
        public string EelPose => eel && eel.enabled ? eel.sprite.name : null;
        // The ring closing on Lumi is on screen (test hook).
        public bool EelRingShown => eelRing && eelRing.enabled;

        public void DrawEel(AquariumSimulation sim, float dt)
        {
            var e = sim.Eel;
            bool show = e.Phase != EelPhase.Idle && lumi && eelSwim && eelCoil && eelStartled;
            if (!eel)
            {
                if (!show) return;
                var node = new GameObject("Eelshade");
                node.transform.SetParent(transform, false);
                eel = node.AddComponent<SpriteRenderer>();
                eel.sortingLayerID = lumi.sortingLayerID;
                eel.sortingOrder = lumi.sortingOrder + 1;
                eelRing = new GameObject("Eelshade ring").AddComponent<SpriteRenderer>();
                eelRing.transform.SetParent(transform, false);
                eelRing.sprite = Hoop(128);
                eelRing.sortingLayerID = lumi.sortingLayerID;
                eelRing.sortingOrder = lumi.sortingOrder;
            }
            eel.enabled = show;
            eelHit = Mathf.Max(0, eelHit - dt * 4);
            eelThreat = sim.EelWindup;
            DrawEelRing(sim);
            DrawTiming(sim, dt);
            if (!show) return;
            bool calm = sim.State.reducedMotion, coiled = e.Phase == EelPhase.Coiled;
            bool fierce = sim.Fierce(sim.EelPower);
            eel.sprite = coiled ? Look(eelCoil, 2, fierce) : e.Phase == EelPhase.Leaving ? Look(eelStartled, 3, fierce) : Look(eelSwim, 1, fierce);
            // The art faces left. It keeps looking at Lumi while it draws back, and turns tail to leave.
            // The coil never mirrors, so its opening stays over Lumi's face.
            float facing = e.Phase == EelPhase.Leaving ? e.side : -e.side;
            eel.flipX = !coiled && facing > 0;
            // Each hit leaves the coil a little looser.
            float loose = coiled ? 1 + .08f * sim.EelHitsLanded : 1;
            float squeeze = calm ? 0 : coiled ? .03f * Mathf.Sin(clock * 6) : 0;
            float jolt = calm ? 0 : .12f * eelHit;
            // Wind-up (#183): it bunches up, trembles and warms in tint, then stretches out as it darts.
            float strike = Mathf.InverseLerp(AquariumSimulation.EelStrike, 1, eelThreat);
            float bunch = strike > 0 ? 1 - strike : Mathf.SmoothStep(0, 1, eelThreat / AquariumSimulation.EelStrike);
            float dart = calm ? 0 : Mathf.Sin(strike * Mathf.PI), coil = calm ? 0 : bunch;
            eel.transform.position = World(e.pos) + Vector3.back * .3f;
            eel.transform.localScale = new Vector3(loose + squeeze + jolt - .24f * coil + .22f * dart,
                loose + squeeze - jolt + .16f * coil - .12f * dart, 1);
            float sway = calm || coiled ? 0 : 7 * Mathf.Sin(clock * 7) * (1 - coil) + 3 * Mathf.Sin(clock * 45) * coil;
            eel.transform.localRotation = Quaternion.Euler(0, 0, sway);
            eel.color = Color.Lerp(Color.Lerp(Color.white, ThreatTint, .8f * bunch), new Color(1, .85f, .7f), calm ? 0 : eelHit);
        }

        // One bold ring with soft edges, clear at phone size where Chomper's ripple is too thin (#183).
        static Sprite Hoop(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size * .5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x + .5f - r, y + .5f - r).magnitude / r;
                float a = Mathf.Clamp01((.09f - Mathf.Abs(d - .89f)) / .035f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * a));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }

        // A warm ring closes on Lumi through the wind-up and meets her as it strikes. Reduced motion holds the ring at
        // one size and lets it brighten instead.
        void DrawEelRing(AquariumSimulation sim)
        {
            eelRing.enabled = eelThreat > 0;
            if (!eelRing.enabled) return;
            bool calm = sim.State.reducedMotion;
            float size = ToWorldUnit() * (calm ? 2 : Mathf.Lerp(4.4f, 1.5f, eelThreat)) / eelRing.sprite.bounds.size.x;
            eelRing.transform.position = World(sim.State.lumiPos) + Vector3.back * .2f;
            eelRing.transform.localScale = new Vector3(size, size, 1);
            var tint = ThreatRing;
            tint.a = calm ? .35f + .65f * eelThreat : Mathf.Clamp01(eelThreat * 5);
            eelRing.color = tint;
        }
    }
}
