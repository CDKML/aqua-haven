using UnityEngine;

namespace AquaHaven
{
    public sealed partial class TankView : MonoBehaviour
    {
        [SerializeField] Camera lens;
        [SerializeField] SpriteRenderer background, pelletPrefab, coinPrefab;
        // The rare pearl (#27), drawn in a coin slot whose drop is a pearl.
        [SerializeField] Sprite pearl;
        // Sunken treasure (#28), drawn from a copy of the coin view with its own sprite.
        [SerializeField] Sprite treasure;
        SpriteRenderer treasureView;
        [SerializeField] GoldieView fishPrefab;
        [SerializeField] RectTransform safeHud;
        [SerializeField] RectTransform water;
        readonly GoldieView[] fish = new GoldieView[30];
        // Views playing a death out (#93), and finished ones waiting to be reused for the next Goldie bought.
        readonly System.Collections.Generic.List<GoldieView> dying = new System.Collections.Generic.List<GoldieView>(),
            spare = new System.Collections.Generic.List<GoldieView>();
        // Tank units: a dying fish drifts up no higher than this, clear of the HUD.
        const float DeathCeiling = 2.3f;
        readonly SpriteRenderer[] pellets = new SpriteRenderer[16], coins = new SpriteRenderer[64];
        [SerializeField] SpriteRenderer lumi, koro, radius;
        float snap, lumiTilt;
        Vector2 lumiLast;
        bool ecosystem;
        CoveBalance rules;

        public void Configure(bool enabledVariant, CoveBalance balance)
        {
            ecosystem = enabledVariant;
            rules = balance;
        }

        // The ring is drawn at the tank's radius level (#114) and shows strength with brightness. It is faint
        // most of the time, so it never competes with the fish (#204), a little brighter while it helps one, and lights
        // up in full only on arrival and on each upgrade.
        const float RingRest = .25f, RingLinked = .1f;
        float flash, ringGlow;
        Color ringBase;
        bool ringCached;

        public void Mark(Goldie f)
        {
            if (fish[f.id-1]) fish[f.id-1].Mark(f.boost > 0);
            if (f.boost > 0) flash = Mathf.Max(flash, .15f);
        }

        // How much further the regrown kelp carries Lumi's glow (#166); the game sets it each frame.
        public float KelpReach { get; set; }
        public void LumiArrived() => flash = 1.2f;
        public void Snap() => snap = HopTime;

        void DrawHelpers(TankState state, float dt)
        {
            lumi.enabled = radius.enabled = ecosystem && state.lumi;
            koro.enabled = ecosystem && state.koro;
            if (lumi.enabled)
            {
                Vector2 at = state.lumiPos;
                var center = World(at);
                lumi.transform.position = radius.transform.position = center;
                float range = rules.UpgradeValue(Upgrade.LumiRadius, state.lumiRadiusLevel) + KelpReach;
                Vector3 edge = World(at + Vector2.one * range);
                Vector3 span = (edge - center) * (2f / radius.sprite.bounds.size.x);
                radius.transform.localScale = new Vector3(span.x, span.y, 1);
                if (!ringCached)
                {
                    ringBase = radius.color;
                    ringCached = true;
                }
                bool linked = false;
                foreach (var f in state.fish) linked |= f.boost > 0;
                flash = Mathf.Max(0, flash - dt);
                ringGlow = Mathf.MoveTowards(ringGlow, linked ? 1 : 0, 2 * dt);
                float burst = Mathf.Clamp01(flash / 1.2f);
                Color ring = ringBase;
                ring.a = Mathf.Clamp01(ringBase.a * (RingRest + RingLinked * ringGlow + 2 * burst));
                // Caught by Eelshade, her glow stops working and the ring goes dim (#179).
                bool caught = state.eel.Phase == EelPhase.Coiled;
                if (caught) ring.a = ringBase.a * RingRest * CaughtRing;
                radius.color = ring;
                lumi.color = Color.Lerp(Color.white, new Color(.85f, 1, .95f, 1), Mathf.Max(burst, .5f * ringGlow));
                if (caught) lumi.color = new Color(.68f, .74f, .8f, 1);
                // Arrival hop: a quick squash-and-stretch on Lumi itself, not on the ring.
                float hop = state.reducedMotion ? 0 : .3f * burst * Mathf.Sin(flash * 9);
                float pulse = state.reducedMotion ? 0 : .055f * Mathf.Sin(clock * (3 + 2 * ringGlow)) + hop +
                    .06f * eelThreat * Mathf.Sin(clock * 40);
                lumi.transform.localScale = new Vector3(1 + pulse, 1 - pulse, 1);
                // Lean gently into the drift; a jellyfish trails its bell rather than turning.
                float lean = state.reducedMotion || dt <= 0 ? 0 : Mathf.Clamp((at.x - lumiLast.x) / dt * -9, -12, 12);
                lumiTilt = Mathf.MoveTowards(lumiTilt, lean, 30 * dt);
                lumi.transform.localRotation = Quaternion.Euler(0, 0, lumiTilt);
                SwayLumi(state, caught, dt > 0 && Mathf.Abs(at.x - lumiLast.x) < 1 ? (at.x - lumiLast.x) / dt : 0, dt);
                lumiLast = at;
            }
            if (koro.enabled) DrawKoro(state, dt);
        }

        Rect safe, play;
        Vector2 viewport;
        float clock;
        public bool MeshMode { get; set; }
        public Rect PlayArea => play;
        // The wider of the two side strips a notch, camera hole or rounded corner takes, as a share of the screen.
        public float SideInset => viewport.x > 0 ? Mathf.Max(safe.xMin, viewport.x - safe.xMax) / viewport.x : 0;
        // Stands in for the device's safe area, as shares of the screen, to test notches and camera holes (test hook).
        public Rect? SafeAreaOverride { get; set; }

        public void Layout()
        {
            SteadyLens();
            Vector2 screen = new Vector2(lens.pixelWidth, lens.pixelHeight);
            Rect r = SafeAreaOverride.HasValue
                ? new Rect(Vector2.Scale(SafeAreaOverride.Value.position, screen), Vector2.Scale(SafeAreaOverride.Value.size, screen))
                : lens.targetTexture ? new Rect(Vector2.zero,screen) : Screen.safeArea;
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

        // Screen point where a fish's hunger bubble sits, for HUD cues that follow the fish (#7).
        public Vector2 AboveFish(Goldie f)
        {
            float size = f.stage == 0 ? .6f : f.stage == 1 ? 1 : 1.4f;
            return lens.WorldToScreenPoint(World(f.pos) + Vector3.up * (size * .93f + .3f));
        }

        // Seconds a coin stays on the sand; research makes it longer (#326).
        public float CoinLife { get; set; }

        Vector3 World(Vector2 p)
        {
            Vector2 screen = ToScreen(p);
            return lens.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -lens.transform.position.z));
        }

        public void Eat(Goldie f) { if (fish[f.id-1]) fish[f.id-1].Eat(); }
        public void Grow(Goldie f) { if (fish[f.id-1]) fish[f.id-1].Grow(); }
        public void Produce(Goldie f) { if (fish[f.id-1]) fish[f.id-1].Produce(); }

        // A fish starved (#7): the views after it shift down with the ids, so each fish keeps its own animation state.
        // Its own view leaves the row and plays the death out (#93); it rejoins the pool when the death ends.
        public void Remove(Goldie dead, bool simple = false)
        {
            int i = dead.id - 1;
            var view = fish[i];
            if (!view) return;
            int last = i;
            while (last + 1 < fish.Length && fish[last + 1]) { fish[last] = fish[last + 1]; last++; }
            fish[last] = null;
            if (!view.gameObject.activeSelf)
            {
                spare.Add(view);
                return;
            }
            // Drifts up about one body length, never into the HUD band at the top of the water.
            float length = (dead.stage == 0 ? .6f : dead.stage == 1 ? 1 : 1.4f) * ToWorldUnit();
            float room = World(new Vector2(dead.pos.x, DeathCeiling)).y - view.transform.position.y;
            view.Die(Mathf.Clamp(room, 0, length), simple);
            dying.Add(view);
        }

        // Plays deaths on real time, so a death still finishes while the tank is paused behind the No fish left panel.
        public void DrawDying(float dt)
        {
            DrawLossBubbles(dt);
            for (int i = dying.Count - 1; i >= 0; i--)
            {
                if (!dying[i].Fade(dt)) continue;
                dying[i].gameObject.SetActive(false);
                spare.Add(dying[i]);
                dying.RemoveAt(i);
            }
        }

        public int Dying => dying.Count;
        // The fright pose of the fish with this id (#85, test hook).
        public float Fright(int id) => id > 0 && id <= fish.Length && fish[id - 1] ? fish[id - 1].Fright : 0;

        public GoldieView FirstDying => dying.Count > 0 ? dying[0] : null;

        public void Draw(TankState state, float dt)
        {
            clock += dt;
            DrawAmbience(state);
            DrawPlants(state, dt);
            DrawBubbles(state);
            DrawHelpers(state, dt);
            for (int i = 0; i < state.fish.Count; i++)
            {
                if (!fish[i] && spare.Count > 0)
                {
                    fish[i] = spare[spare.Count - 1];
                    spare.RemoveAt(spare.Count - 1);
                    fish[i].gameObject.SetActive(true);
                    fish[i].Revive();
                    Mark(state.fish[i]);
                }
                else if (!fish[i])
                {
                    fish[i] = Instantiate(fishPrefab, transform);
                    fish[i].Starving(rules.StarvingDroop, rules.StarvingSag, rules.StarvingBubble);
                    Mark(state.fish[i]);
                }
                // A view hidden by a death (#7) comes back fresh for the next Goldie bought.
                else if (!fish[i].gameObject.activeSelf)
                {
                    fish[i].gameObject.SetActive(true);
                    fish[i].Revive();
                    Mark(state.fish[i]);
                }
                var f = state.fish[i];
                var appetite = Hunger.Of(f.fullness, f.empty, rules.StarveAfter, rules.PeckishBelow, rules.SatedAt);
                var tint = FishTint.Of(Hunger.Need(f.fullness, rules.PeckishBelow),
                    Hunger.Warning(f.fullness, f.empty, rules.StarveAfter), appetite == Appetite.Starving,
                    clock + f.id * .37f, state.reducedMotion,
                    rules.PeckishTint, rules.HungryTint, rules.StarvingTint, rules.StarvingPulse);
                fish[i].Show(f, World(f.pos), clock, dt, state.reducedMotion, MeshMode, appetite, tint);
            }
            for (int i = state.fish.Count; i < fish.Length && fish[i]; i++)
                fish[i].gameObject.SetActive(false);
            DrawPool(state.food, pellets, pelletPrefab, false, state.reducedMotion);
            DrawPool(state.coins, coins, coinPrefab, true, state.reducedMotion);
            DrawTreasure(state.treasure, state.reducedMotion);
        }

        // The shell sways as it sinks, glints while it waits, and flashes like a coin before it fades (#28).
        void DrawTreasure(in Drop t, bool simple)
        {
            if (!t.active || !treasure)
            {
                if (treasureView) treasureView.enabled = false;
                return;
            }
            if (!treasureView)
            {
                treasureView = Instantiate(coinPrefab, transform);
                treasureView.name = "Treasure";
                treasureView.sprite = treasure;
                treasureView.sortingOrder = coinPrefab.sortingOrder + 1;
            }
            treasureView.enabled = true;
            var point = World(t.pos);
            point.z = -1.1f;
            treasureView.transform.position = point;
            bool sinking = t.floor <= 0;
            treasureView.transform.rotation = Quaternion.Euler(0, 0, simple ? 0 : sinking ? 9 * Mathf.Sin(t.age * 2.2f) : 0);
            float glint = simple ? 0 : sinking ? 0 : .07f * Mathf.Max(0, Mathf.Sin(t.age * 4.5f));
            treasureView.transform.localScale = Vector3.one * (1.55f + glint);
            Color tint = coinPrefab.color;
            tint.a *= CoinExpiry.Alpha(t.floor, rules.TreasureLife, rules.CoinWarning, rules.CoinPulse, rules.CoinDim, simple);
            treasureView.color = tint;
        }

        void DrawPool(Drop[] pool, SpriteRenderer[] views, SpriteRenderer prefab, bool coin, bool simple)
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
                bool rare = coin && pool[i].tier == Drop.Pearl && pearl;
                var sprite = rare ? pearl : prefab.sprite;
                if (view.sprite != sprite) view.sprite = sprite;
                // Coins spin; a pearl, being round, shimmers instead (#27).
                bool spin = coin && !simple && !rare;
                float shimmer = rare && !simple ? 1.16f + .05f * Mathf.Sin(pool[i].age * 3.4f) : rare ? 1.16f : 1;
                view.transform.localScale = new Vector3(spin ? .9f + .1f*Mathf.Cos(pool[i].age*6) : shimmer, spin ? 1 : shimmer, 1);
                Color tint = prefab.color;
                tint.a *= coin
                    ? CoinExpiry.Alpha(pool[i].floor, CoinLife > 0 ? CoinLife : rules.FloorLife, rules.CoinWarning, rules.CoinPulse, rules.CoinDim, simple)
                    : PelletFade.Alpha(pool[i].floor, rules.FoodOnSand, simple);
                view.color = tint;
            }
        }
    }
}
