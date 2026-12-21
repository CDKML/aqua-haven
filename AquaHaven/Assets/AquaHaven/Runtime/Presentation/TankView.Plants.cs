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
    public sealed partial class TankView
    {
        // The plants-removed plate, and the cut-outs in Plant order: arch fronds, sand tuft, kelp.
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
        }

        static readonly Plant[] PlantLayout =
        {
            new Plant { crop = new Rect(55, 637, 45, 127), bend = 3, rate = 1.3f, phase = 0, columns = 2, rows = 6 },
            new Plant { crop = new Rect(1180, 696, 110, 100), bend = 4, rate = 1.1f, phase = 2, columns = 3, rows = 6 },
            new Plant { crop = new Rect(1395, 347, 277, 397), bend = 12, rate = .8f, phase = 4, columns = 8, rows = 12 },
        };

        // The reef stage that brings back each plant in PlantLayout: sand tuft first, then the arch fronds, then kelp.
        static readonly int[] PlantStage = { 1, 0, 2 };
        const float GrowTime = 1.4f, FadeTime = .4f;

        // Restored reef stages to draw; the game sets it each frame (3, the whole reef, outside Adventure).
        public int ReefStages { get; set; } = AquariumSimulation.ReefStageCount;
        int reefShown = -1;
        float[] plantGrowth;
        Color32[][] plantColors;
        MeshRenderer[] plantRenderers;
        // A plant is still growing back (test hook).
        public bool ReefGrowing { get; private set; }
        public float PlantGrowth(int plant) => plantGrowth != null ? plantGrowth[plant] : 1;

        Mesh[] plantMeshes;
        Vector3[][] plantRest, plantBent;
        // Plants drawn, and the largest bend last frame in plate pixels (test hooks).
        public int PlantsShown { get; private set; }
        public float PlantSway { get; private set; }

        void BuildPlants()
        {
            if (plantMeshes != null || !plate || plants == null || plants.Length < PlantLayout.Length) return;
            background.sprite = plate;
            plantMeshes = new Mesh[PlantLayout.Length];
            plantRest = new Vector3[PlantLayout.Length][];
            plantBent = new Vector3[PlantLayout.Length][];
            plantGrowth = new float[PlantLayout.Length];
            plantColors = new Color32[PlantLayout.Length][];
            plantRenderers = new MeshRenderer[PlantLayout.Length];
            var block = new MaterialPropertyBlock();
            for (int k = 0; k < PlantLayout.Length; k++)
            {
                var p = PlantLayout[k];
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
                var mesh = new Mesh { name = plants[k].name };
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

                var node = new GameObject("Plant " + plants[k].name);
                node.transform.SetParent(background.transform, false);
                node.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = node.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = background.sharedMaterial;
                renderer.sortingLayerID = background.sortingLayerID;
                renderer.sortingOrder = PlantOrder;
                block.Clear();
                block.SetTexture("_MainTex", plants[k]);
                renderer.SetPropertyBlock(block);
                plantRenderers[k] = renderer;
            }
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
            for (int k = 0; k < PlantLayout.Length; k++)
            {
                var p = PlantLayout[k];
                bool restored = ReefStages > PlantStage[k];
                if (!restored) plantGrowth[k] = 0;
                else if (snap) plantGrowth[k] = 1;
                else plantGrowth[k] = Mathf.MoveTowards(plantGrowth[k], 1, dt / (still ? FadeTime : GrowTime));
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
