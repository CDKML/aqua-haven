using UnityEngine;

namespace AquaHaven
{
    // Swaying plants (#23, #134). Codex separated three painted plants from the Cove background
    // (ArtSource/CovePlants). The tank draws the plants-removed plate and bends each plant from its root as a small
    // mesh parented to the background, so it stretches with the plate at every aspect ratio. Fronds bend more
    // toward their tips, and the kelp is pinned at the right screen edge where its painting is cut off.
    // Reduced motion holds them straight. Meshes are built once; each frame only rewrites cached vertices.
    // Reef restoration (#13): a plant shows once its stage is restored, and a newly restored one grows up from its
    // root with a small overshoot while it fades in; Reduced motion only fades it in. A save loads its plants grown.
    // Then a warm halo pulses behind it for a few seconds (#152), so the player sees what the purchase restored.
    public sealed partial class TankView
    {
        // The plants-removed plate, and the cut-outs in art order.
        [SerializeField] Sprite plate;
        [SerializeField] Texture2D[] plants;

        // Plate pixels (1672 x 941, origin top left), from ArtSource/CovePlants/README.md.
        const float PlateW = 1672, PlateH = 941, PlatePpu = 100, PinStart = 1671, PinWidth = 120;
        // Just above the plate (-100), behind the plankton (-50) and every creature.
        const int PlantOrder = -60;

        struct Plant
        {
            public Rect crop;        // x, y from the top left, in plate pixels
            public float bend;       // most horizontal bend at the tip, in plate pixels
            public float rate, phase; // radians per second, start offset
            public int columns, rows;
            public int art;          // its cut-out in plants
            public int stage;        // the restoration stage that brings it back
        }

        // The Sunlit Cove. Each stage adds a clearly new piece (#163): the sand tuft with ribbon grass, the arch fronds
        // with a coral fan, then the kelp bed with honey tubes (stiff, so no bend). The last three are Codex's (#154).
        static readonly Plant[] CoveLayout =
        {
            new Plant { crop = new Rect(55, 637, 45, 127), bend = 3, rate = 1.3f, phase = 0, columns = 2, rows = 6, art = 0, stage = 1 },
            new Plant { crop = new Rect(1180, 696, 110, 100), bend = 4, rate = 1.1f, phase = 2, columns = 3, rows = 6, art = 1, stage = 0 },
            new Plant { crop = new Rect(1395, 347, 277, 397), bend = 12, rate = .8f, phase = 4, columns = 8, rows = 12, art = 2, stage = 2 },
            new Plant { crop = new Rect(308, 662, 164, 150), bend = 2, rate = 1.2f, phase = 1, columns = 3, rows = 6, art = 3, stage = 1 },
            new Plant { crop = new Rect(954, 696, 180, 156), bend = 5, rate = 1, phase = 3, columns = 3, rows = 6, art = 4, stage = 0 },
            new Plant { crop = new Rect(622, 742, 142, 98), bend = 0, rate = 1, phase = 0, columns = 1, rows = 1, art = 5, stage = 2 },
        };

        // Emerald Forest (#166), with its own plants (#168): jade fronds, the amber rosette, then the sun kelp. Placed for
        // the canopy painting (#186): rooted on its moss and clear of the trunks, which stay as scenery.
        static readonly Plant[] ForestLayout =
        {
            new Plant { crop = new Rect(1290, 436, 266, 378), bend = 10, rate = .9f, phase = 2, columns = 6, rows = 12, art = 6, stage = 0 },
            new Plant { crop = new Rect(890, 610, 226, 207), bend = 4, rate = 1.1f, phase = 0, columns = 4, rows = 8, art = 7, stage = 1 },
            new Plant { crop = new Rect(178, 240, 315, 572), bend = 14, rate = .7f, phase = 4, columns = 8, rows = 16, art = 8, stage = 2 },
        };

        // Forgotten Kingdom (#194), from ArtSource/Kingdom/README.md: the shell gate, the royal mosaic, then the rose coral (#321).
        // The mosaic stands further right than drawn there, clear of the Feed button. Stone keeps still.
        static readonly Plant[] KingdomLayout =
        {
            new Plant { crop = new Rect(336, 628, 344, 206), bend = 0, rate = 1, phase = 0, columns = 1, rows = 1, art = 9, stage = 1 },
            new Plant { crop = new Rect(12, 526, 210, 280), bend = 2, rate = .8f, phase = 1, columns = 3, rows = 6, art = 10, stage = 2 },
            new Plant { crop = new Rect(1322, 232, 332, 492), bend = 0, rate = 1, phase = 0, columns = 1, rows = 1, art = 11, stage = 0 },
        };

        [Tooltip("Emerald Forest's canopy painting (#166, #186)")]
        [SerializeField] Sprite forest;
        [Tooltip("Forgotten Kingdom's terrace painting (#194)")]
        [SerializeField] Sprite kingdom;
        // Set before the first Draw: the tank shows Emerald Forest instead of the Sunlit Cove.
        public bool Forest { get; set; }
        public bool Kingdom { get; set; }
        Plant[] layout;

        const float GrowTime = 1.4f, FadeTime = .4f;
        // Seconds of play a newly restored plant glows, and the last part over which the glow fades.
        public const float HaloTime = 6, HaloFade = 2;
        static readonly Color HaloColor = new Color(1, .86f, .5f);
        float[] plantHalo;
        SpriteRenderer[] halos;

        // Restored reef stages to draw; the game sets it each frame (3, the whole reef, outside Adventure).
        public int ReefStages { get; set; } = AquariumSimulation.ReefStageCount;
        int reefShown = -1;
        float[] plantGrowth;
        Color32[][] plantColors;
        MeshRenderer[] plantRenderers;
        // A plant is still growing back (test hook).
        public bool ReefGrowing { get; private set; }
        public float PlantGrowth(int plant) => plantGrowth != null ? plantGrowth[plant] : 1;
        // The halo's opacity behind a plant this frame (test hook).
        public float PlantHalo(int plant) => halos != null && halos[plant].enabled ? halos[plant].color.a : 0;

        Mesh[] plantMeshes;
        Vector3[][] plantRest, plantBent;
        // Plants drawn, and the largest bend last frame in plate pixels (test hooks).
        public int PlantsShown { get; private set; }
        public float PlantSway { get; private set; }

        // A tank's painting, for its card on the start screen (#217).
        public Sprite Painting(GameMode mode) => mode == GameMode.Forest ? forest : mode == GameMode.Kingdom ? kingdom : plate;

        void BuildPlants()
        {
            if (plantMeshes != null || !plate || plants == null || plants.Length < 12) return;
            bool woods = Forest && forest, palace = Kingdom && kingdom;
            background.sprite = woods ? forest : palace ? kingdom : plate;
            layout = woods ? ForestLayout : palace ? KingdomLayout : CoveLayout;
            plantMeshes = new Mesh[layout.Length];
            plantRest = new Vector3[layout.Length][];
            plantBent = new Vector3[layout.Length][];
            plantGrowth = new float[layout.Length];
            plantHalo = new float[layout.Length];
            halos = new SpriteRenderer[layout.Length];
            glow ??= Glow(64);
            plantColors = new Color32[layout.Length][];
            plantRenderers = new MeshRenderer[layout.Length];
            var block = new MaterialPropertyBlock();
            for (int k = 0; k < layout.Length; k++)
            {
                var p = layout[k];
                int cols = p.columns + 1, rows = p.rows + 1;
                var rest = new Vector3[cols * rows];
                var uv = new Vector2[rest.Length];
                var colors = new Color32[rest.Length];
                for (int j = 0; j < rows; j++)
                for (int i = 0; i < cols; i++)
                {
                    float u = i / (float)p.columns, v = j / (float)p.rows;
                    float x = p.crop.x + u * p.crop.width, y = p.crop.y + (1 - v) * p.crop.height;
                    rest[j * cols + i] = PlateLocal(x, y);
                    uv[j * cols + i] = new Vector2(u, v);
                    colors[j * cols + i] = new Color32(255, 255, 255, 255);
                }
                var triangles = new int[p.columns * p.rows * 6];
                for (int j = 0, t = 0; j < p.rows; j++)
                for (int i = 0; i < p.columns; i++)
                {
                    int a = j * cols + i;
                    triangles[t++] = a; triangles[t++] = a + cols; triangles[t++] = a + 1;
                    triangles[t++] = a + 1; triangles[t++] = a + cols; triangles[t++] = a + cols + 1;
                }
                var mesh = new Mesh { name = plants[p.art].name };
                mesh.MarkDynamic();
                mesh.vertices = rest;
                mesh.uv = uv;
                mesh.colors32 = colors;
                mesh.triangles = triangles;
                mesh.RecalculateBounds();
                plantMeshes[k] = mesh;
                plantRest[k] = rest;
                plantBent[k] = (Vector3[])rest.Clone();
                plantColors[k] = colors;

                var node = new GameObject("Plant " + plants[p.art].name);
                node.transform.SetParent(background.transform, false);
                node.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = node.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = background.sharedMaterial;
                renderer.sortingLayerID = background.sortingLayerID;
                renderer.sortingOrder = PlantOrder;
                block.Clear();
                block.SetTexture("_MainTex", plants[p.art]);
                renderer.SetPropertyBlock(block);
                plantRenderers[k] = renderer;

                // The halo: the soft glow disc stretched over the plant, just behind it.
                var halo = new GameObject("Halo " + plants[p.art].name).AddComponent<SpriteRenderer>();
                halo.transform.SetParent(background.transform, false);
                halo.transform.localPosition = PlateLocal(p.crop.center.x, p.crop.center.y);
                halo.transform.localScale = new Vector3(p.crop.width * 1.7f + 60, p.crop.height * 1.4f + 60, PlatePpu) / PlatePpu;
                halo.sprite = glow;
                halo.sortingLayerID = background.sortingLayerID;
                halo.sortingOrder = PlantOrder - 1;
                halo.enabled = false;
                halos[k] = halo;
            }
        }

        void DrawHalo(int k, float dt, bool still)
        {
            plantHalo[k] = Mathf.Max(0, plantHalo[k] - dt);
            var halo = halos[k];
            halo.enabled = plantHalo[k] > 0;
            if (!halo.enabled) return;
            float pulse = still ? .8f : .65f + .35f * Mathf.Sin(clock * 4 + k);
            float fade = Mathf.Clamp01(plantHalo[k] / HaloFade) * Mathf.Clamp01((HaloTime - plantHalo[k]) / .6f);
            var color = HaloColor;
            color.a = .55f * pulse * fade;
            halo.color = color;
        }

        // Plate pixels to the background's local space: the sprite is centred with 100 pixels per unit.
        static Vector3 PlateLocal(float x, float y) =>
            new Vector3((x - PlateW * .5f) / PlatePpu, (PlateH * .5f - y) / PlatePpu, -.001f);

        void DrawPlants(TankState state, float dt)
        {
            BuildPlants();
            if (plantMeshes == null) return;
            bool still = state.reducedMotion;
            // A loaded or restarted tank shows its reef as it is; only stages bought since then grow back.
            bool snap = reefShown < 0 || ReefStages < reefShown;
            float sway = 0;
            int shown = 0;
            ReefGrowing = false;
            for (int k = 0; k < layout.Length; k++)
            {
                var p = layout[k];
                bool restored = ReefStages > p.stage;
                if (!restored) plantGrowth[k] = plantHalo[k] = 0;
                else if (snap) plantGrowth[k] = 1;
                else
                {
                    // A plant that starts growing back also starts its halo.
                    if (plantGrowth[k] <= 0) plantHalo[k] = HaloTime;
                    plantGrowth[k] = Mathf.MoveTowards(plantGrowth[k], 1, dt / (still ? FadeTime : GrowTime));
                }
                DrawHalo(k, dt, still);
                plantRenderers[k].enabled = restored;
                if (!restored) continue;
                shown++;
                float t = plantGrowth[k];
                ReefGrowing |= t < 1;
                // Ease out with a small overshoot, so the plant springs up and settles.
                float rise = still ? 1 : 1 + 2.2f * Mathf.Pow(t - 1, 3) + 1.2f * Mathf.Pow(t - 1, 2);
                float root = PlateLocal(0, p.crop.y + p.crop.height).y;
                byte alpha = (byte)(255 * Mathf.Clamp01(t * (still ? 1 : 3)));
                var colors = plantColors[k];
                if (colors[0].a != alpha)
                {
                    for (int n = 0; n < colors.Length; n++) colors[n].a = alpha;
                    plantMeshes[k].colors32 = colors;
                }
                float swing = still ? 0 : Mathf.Sin(clock * p.rate + p.phase) * p.bend;
                var rest = plantRest[k];
                var bent = plantBent[k];
                int cols = p.columns + 1;
                for (int n = 0; n < rest.Length; n++)
                {
                    float v = (n / cols) / (float)p.rows;
                    float x = p.crop.x + (n % cols) / (float)p.columns * p.crop.width;
                    float pin = Mathf.Clamp01((PinStart - x) / PinWidth);
                    float dx = swing * v * v * pin * pin;
                    sway = Mathf.Max(sway, Mathf.Abs(dx));
                    bent[n] = new Vector3(rest[n].x + dx / PlatePpu, root + (rest[n].y - root) * rise, rest[n].z);
                }
                plantMeshes[k].SetVertices(bent);
            }
            PlantSway = sway;
            PlantsShown = shown;
            reefShown = ReefStages;
        }
    }
}
