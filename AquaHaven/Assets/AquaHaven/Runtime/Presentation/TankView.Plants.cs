using UnityEngine;

namespace AquaHaven
{
    // Swaying plants (#23, #134). Codex separated three painted plants from the Cove background
    // (ArtSource/CovePlants). The tank draws the plants-removed plate and bends each plant from its root as a small
    // mesh parented to the background, so it stretches with the plate at every aspect ratio. Fronds bend more
    // toward their tips, and the kelp is pinned at the right screen edge where its painting is cut off.
    // Reduced motion holds them straight. Meshes are built once; each frame only rewrites cached vertices.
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
            }
            PlantsShown = PlantLayout.Length;
        }

        // Plate pixels to the background's local space: the sprite is centred with 100 pixels per unit.
        static Vector3 PlateLocal(float x, float y) =>
            new Vector3((x - PlateW * .5f) / PlatePpu, (PlateH * .5f - y) / PlatePpu, -.001f);

        void DrawPlants(TankState state)
        {
            BuildPlants();
            if (plantMeshes == null) return;
            bool still = state.reducedMotion;
            float sway = 0;
            for (int k = 0; k < PlantLayout.Length; k++)
            {
                var p = PlantLayout[k];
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
                    bent[n] = rest[n] + new Vector3(dx / PlatePpu, 0, 0);
                }
                plantMeshes[k].SetVertices(bent);
            }
            PlantSway = sway;
        }
    }
}
