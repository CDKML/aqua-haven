using UnityEngine;

namespace AquaHaven
{
    // The keepsake from the daily shell (#254): it stands on the seabed behind the fish and coins. Tapping it uses its
    // power (#271): ready, it glows, and hops now and then when it could help; resting, it is dim and brightens as it recharges.
    public sealed partial class TankView
    {
        [Tooltip("Daily shell: closed, half open, open")]
        [SerializeField] Sprite[] shells;
        [Tooltip("In the order of DailyShell.Names")]
        [SerializeField] Sprite[] keepsakes;
        [Tooltip("Sand in front of a keepsake, in Sunlit Cove")]
        [SerializeField] Sprite keepsakeSand;
        // How far each painting reaches below its middle, as a share of its size, so all of them stand on the ground.
        static readonly float[] KeepsakeFoot = { .4f, .45f, .4125f, .4625f, .45f, .4f, .375f };
        // Where it stands in each painting, in plate pixels: on the sand, on the mossy boulder, on the terrace pillar (#274).
        static readonly Vector2 OnSand = new Vector2(1150, 822), OnMoss = new Vector2(1552, 652), OnPillar = new Vector2(1280, 702);
        // The colour of the water it stands in, and of the light it gives there.
        static readonly Color CoveWater = new Color(.93f, .98f, 1), ForestWater = new Color(.72f, .88f, .6f), KingdomWater = new Color(.86f, .8f, .96f);
        static readonly Color CoveLight = new Color(1, .93f, .66f), ForestLight = new Color(.86f, 1, .5f), KingdomLight = new Color(1, .8f, .72f);
        const float KeepsakeSize = 1.15f, KeepsakeTap = .85f, HopEvery = 4, KeepsakeHop = .7f;
        static readonly Color KeepsakeRest = new Color(.6f, .66f, .72f), KeepsakeShade = new Color(.02f, .06f, .05f, .5f);
        SpriteRenderer keepsakeView, keepsakeGlow, keepsakePool, keepsakeShadow, keepsakeGround;
        float keepsakeJolt;

        // The keepsake on show, or DailyShell.None.
        public int Keepsake { get; set; } = DailyShell.None;
        public Sprite Shell(int pose) => shells[pose];
        public Sprite KeepsakeSprite(int index) => keepsakes[index];
        // Its middle in tank units, for the reward popup and tests, and whether it shines (test hook).
        public Vector2 KeepsakeAt => ToTankFree(lens.WorldToScreenPoint(keepsakeView.bounds.center));
        public bool KeepsakeShines => keepsakeGlow && keepsakeGlow.enabled;

        public bool TouchesKeepsake(Vector2 screen)
        {
            if (!keepsakeView || !keepsakeView.enabled) return false;
            Vector2 away = World(ToTankFree(screen)) - keepsakeView.bounds.center;
            return away.sqrMagnitude <= KeepsakeTap * KeepsakeTap;
        }

        public void KeepsakeUsed() => keepsakeJolt = 1;

        public void DrawKeepsake(AquariumSimulation sim, float dt)
        {
            bool shows = Keepsake >= 0 && Keepsake < keepsakes.Length;
            if (!keepsakeView)
            {
                if (!shows) return;
                glow ??= Glow(64);
                keepsakeShadow = Layer("Keepsake shadow", PlantOrder + 1);
                keepsakePool = Layer("Keepsake light", PlantOrder + 2);
                keepsakeGlow = Layer("Keepsake glow", PlantOrder + 3);
                keepsakeShadow.sprite = keepsakePool.sprite = glow;
                keepsakeGlow.sprite = Glow(64, true);
                keepsakeView = Layer("Keepsake", PlantOrder + 4);
                keepsakeGround = Layer("Keepsake ground", PlantOrder + 5);
                keepsakeGround.sprite = keepsakeSand;
            }
            keepsakeJolt = Mathf.Max(0, keepsakeJolt - dt * 3);
            keepsakeView.enabled = shows;
            bool ready = sim.KeepsakeReady, lit = sim.LanternLit, calm = sim.State.reducedMotion;
            keepsakeGlow.enabled = keepsakePool.enabled = shows && (ready || lit);
            keepsakeShadow.enabled = shows;
            // The boulder and the pillar are too narrow for a strip in front.
            keepsakeGround.enabled = shows && !Forest && !Kingdom;
            if (!shows) return;
            keepsakeView.sprite = keepsakes[Keepsake];
            float beat = Mathf.Repeat(clock, HopEvery) / KeepsakeHop;
            float hop = calm || !sim.KeepsakeHelps || beat > 1 ? 0 : .16f * Mathf.Abs(Mathf.Sin(beat * Mathf.PI * 2)) * (1 - .5f * beat);
            var spot = Forest ? OnMoss : Kingdom ? OnPillar : OnSand;
            var water = Forest ? ForestWater : Kingdom ? KingdomWater : CoveWater;
            var at = background.transform.TransformPoint(PlateLocal(spot.x, spot.y));
            at.z = 0;
            keepsakeView.transform.position = at + Vector3.up * (hop + KeepsakeSize * KeepsakeFoot[Keepsake]);
            // The sand in front of its foot stays put when the keepsake hops.
            float wide = KeepsakeSize * 2 / keepsakeSand.bounds.size.x;
            keepsakeGround.transform.localScale = new Vector3(wide, wide, 1);
            keepsakeGround.transform.position = at + Vector3.up * (KeepsakeSize * .4f - keepsakeSand.bounds.size.y * wide * .5f);
            keepsakeShadow.transform.position = at + Vector3.up * .06f;
            keepsakeShadow.transform.localScale = new Vector3(1.35f - hop, .34f, 1) / glow.bounds.size.x;
            keepsakeShadow.color = KeepsakeShade;
            float size = KeepsakeSize / keepsakeView.sprite.bounds.size.y, squash = calm ? 0 : .2f * Mathf.Sin(keepsakeJolt * Mathf.PI);
            keepsakeView.transform.localScale = new Vector3(size * (1 + squash), size * (1 - squash), 1);
            // Awake, its own light brings back some of its colour.
            keepsakeView.color = ready || lit || sim.Guiding ? Color.Lerp(water, Color.white, lit ? .75f : .35f)
                : water * Color.Lerp(KeepsakeRest, Color.white, .6f * sim.KeepsakeCharge);
            if (!keepsakeGlow.enabled) return;
            float pulse = calm ? .5f : .5f + .5f * Mathf.Sin(clock * (lit ? 6 : 2.5f));
            keepsakeGlow.transform.position = keepsakeView.bounds.center;
            keepsakeGlow.transform.localScale = Vector3.one * ((lit ? 7 : 4) * (1 + .08f * pulse) / glow.bounds.size.x);
            var tint = Forest ? ForestLight : Kingdom ? KingdomLight : CoveLight;
            tint.a = lit ? .8f + .15f * pulse : .5f + .25f * pulse;
            keepsakeGlow.color = tint;
            // The same light spills over the ground it stands on.
            keepsakePool.transform.position = at + Vector3.up * .02f;
            keepsakePool.transform.localScale = new Vector3(lit ? 5 : 2.9f, lit ? 1.1f : .7f, 1) / glow.bounds.size.x;
            // The pillar's top is as narrow as the keepsake.
            if (Kingdom) keepsakePool.enabled = false;
            tint.a *= .6f;
            keepsakePool.color = tint;
        }

        SpriteRenderer Layer(string label, int order)
        {
            var layer = new GameObject(label).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(transform, false);
            layer.sortingLayerID = background.sortingLayerID;
            layer.sortingOrder = order;
            return layer;
        }
    }
}
