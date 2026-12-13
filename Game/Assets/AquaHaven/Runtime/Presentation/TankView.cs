using UnityEngine;

namespace AquaHaven
{
    public sealed class TankView : MonoBehaviour
    {
        [SerializeField] Camera lens;
        [SerializeField] SpriteRenderer background, pelletPrefab, coinPrefab;
        [SerializeField] GoldieView fishPrefab;
        [SerializeField] RectTransform safeHud;
        [SerializeField] RectTransform water;
        readonly GoldieView[] fish = new GoldieView[30];
        readonly SpriteRenderer[] pellets = new SpriteRenderer[16], coins = new SpriteRenderer[64];
        [SerializeField] SpriteRenderer lumi, koro, radius;
        float range, snap;
        bool ecosystem;

        public void Configure(bool enabledVariant, float auraRadius)
        {
            ecosystem = enabledVariant;
            range = auraRadius;
        }

        public void Mark(Goldie f) => fish[f.id-1]?.Mark(f.boost > 0);
        public void Snap() => snap = .4f;

        void DrawHelpers(TankState state, float dt)
        {
            lumi.enabled = radius.enabled = ecosystem && state.lumi;
            koro.enabled = ecosystem && state.koro;
            if (lumi.enabled)
            {
                var center = World(TankState.LumiPosition);
                lumi.transform.position = radius.transform.position = center;
                Vector3 edge = World(TankState.LumiPosition + Vector2.one * range);
                Vector3 span = (edge - center) * (2f / radius.sprite.bounds.size.x);
                radius.transform.localScale = new Vector3(span.x, span.y, 1);
                float pulse = state.reducedMotion ? 0 : .055f * Mathf.Sin(clock * 3);
                lumi.transform.localScale = new Vector3(1 + pulse, 1 - pulse, 1);
            }
            if (koro.enabled)
            {
                snap = Mathf.Max(0,snap-dt);
                float hop = state.reducedMotion ? 0 : .32f * Mathf.Sin(snap * Mathf.PI / .4f);
                koro.transform.position = World(new Vector2(state.koroX, -3)) + Vector3.up * hop;
                koro.transform.localRotation = Quaternion.Euler(0,0,hop * 35);
            }
        }

        Rect safe, play;
        Vector2 viewport;
        float clock;
        public bool MeshMode { get; set; }
        public Rect PlayArea => play;

        public void Layout()
        {
            Vector2 screen = new Vector2(lens.pixelWidth, lens.pixelHeight);
            Rect r = lens.targetTexture ? new Rect(Vector2.zero,screen) : Screen.safeArea;
            if (screen.x <= 0 || screen.y <= 0 || r.width <= 0 || r.height <= 0 || (r == safe && screen == viewport)) return;
            viewport = screen;
            safe = r;
            safeHud.anchorMin = r.min / screen;
            safeHud.anchorMax = r.max / screen;
            // Keep the entire stroke and all pickups between the top and bottom controls.
            play = new Rect(r.x + .09f*r.height, r.y + .212f*r.height,
                            r.width - .18f*r.height, .61f*r.height);
            water.anchorMin = new Vector2(0, .165f);
            water.anchorMax = new Vector2(1, .85f);
            Vector2 bounds = background.sprite.bounds.size;
            background.transform.localScale = new Vector3(10 * screen.x / screen.y / bounds.x, 10 / bounds.y, 1);
        }

        public Vector2 ToTank(Vector2 p) => new Vector2(
            Mathf.Clamp((p.x - play.center.x) * 16 / play.width, -8, 8),
            Mathf.Clamp((p.y - play.center.y) * 6 / play.height, -3, 3));

        public Vector2 ToScreen(Vector2 p) => play.center + Vector2.Scale(p, new Vector2(play.width/16, play.height/6));

        Vector3 World(Vector2 p)
        {
            Vector2 screen = ToScreen(p);
            return lens.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -lens.transform.position.z));
        }

        public void Eat(Goldie f) => fish[f.id-1]?.Eat();
        public void Grow(Goldie f) => fish[f.id-1]?.Grow();
        public void Produce(Goldie f) => fish[f.id-1]?.Produce();

        public void Draw(TankState state, float dt)
        {
            clock += dt;
            DrawHelpers(state, dt);
            for (int i = 0; i < state.fish.Count; i++)
            {
                if (!fish[i])
                {
                    fish[i] = Instantiate(fishPrefab, transform);
                    Mark(state.fish[i]);
                }
                var f = state.fish[i];
                fish[i].Show(f, World(f.pos), clock, dt, state.reducedMotion, MeshMode);
            }
            for (int i = state.fish.Count; i < fish.Length && fish[i]; i++)
                fish[i].gameObject.SetActive(false);
            DrawPool(state.food, pellets, pelletPrefab, false);
            DrawPool(state.coins, coins, coinPrefab, !state.reducedMotion);
        }

        void DrawPool(Drop[] pool, SpriteRenderer[] views, SpriteRenderer prefab, bool spin)
        {
            for (int i = 0; i < pool.Length; i++)
            {
                var view = views[i];
                if (!pool[i].active)
                {
                    if (view) view.enabled = false;
                    continue;
                }
                if (!view) views[i] = view = Instantiate(prefab, transform);
                view.enabled = true;
                var point = World(pool[i].pos);
                point.z = -1;
                view.transform.position = point;
                view.transform.localScale = new Vector3(spin ? .9f + .1f*Mathf.Cos(pool[i].age*6) : 1, 1, 1);
            }
        }
    }
}
