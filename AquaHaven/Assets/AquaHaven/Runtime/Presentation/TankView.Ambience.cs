using UnityEngine;

namespace AquaHaven
{
    // A living background (#23): faint plankton motes drift up through the water and soft sunlight patches
    // wander over the sand. Both sit just above the painted background and below every creature, stay
    // dimmer than anything the player acts on, and switch off under Reduced motion. Pooled once, no
    // per-frame allocations; positions are pure functions of the view clock.
    public sealed partial class TankView
    {
        const int MoteCount = 26, GlintCount = 3;
        // Just above the background (-100), below the helpers' rings (-4) and every fish.
        const int AmbienceOrder = -50;
        SpriteRenderer[] motes, glints;
        Vector4[] moteSeed, glintSeed;
        // Visible ambience pieces last frame (test hook).
        public int AmbienceShown { get; private set; }

        void DrawAmbience(TankState state)
        {
            if (motes == null) BuildAmbience();
            bool on = !state.reducedMotion && lens && lens.orthographic;
            AmbienceShown = 0;
            if (!on)
            {
                foreach (var m in motes) m.enabled = false;
                foreach (var g in glints) g.enabled = false;
                return;
            }
            float halfH = lens.orthographicSize, halfW = halfH * lens.aspect;
            Vector3 center = lens.transform.position;
            float z = background.transform.position.z - .01f;

            for (int i = 0; i < motes.Length; i++)
            {
                // seed: x start (0-1), phase (0-1), depth (0-1, near is larger, faster and brighter), wobble rate.
                var s = moteSeed[i];
                float speed = Mathf.Lerp(.12f, .32f, s.z);
                float rise = Mathf.Repeat(s.y + clock * speed / (2 * halfH), 1);
                float x = center.x + (s.x * 2 - 1) * halfW + .35f * Mathf.Sin(clock * s.w + s.y * 6.3f);
                float y = center.y - halfH + rise * 2 * halfH;
                var m = motes[i];
                m.transform.position = new Vector3(x, y, z);
                float size = Mathf.Lerp(.05f, .12f, s.z) / DotSize;
                m.transform.localScale = new Vector3(size, size, 1);
                // Fade in from the sand and out toward the surface, so motes never pop at the edges.
                float edge = Mathf.Clamp01(rise * 6) * Mathf.Clamp01((1 - rise) * 6);
                m.color = new Color(1, .97f, .86f, Mathf.Lerp(.14f, .3f, s.z) * edge);
                m.enabled = true;
                AmbienceShown++;
            }

            for (int i = 0; i < glints.Length; i++)
            {
                // seed: x centre (0-1), phase, size, drift rate. Patches of sunlight on the sand.
                var s = glintSeed[i];
                float x = center.x + (s.x * 1.6f - .8f) * halfW + 1.2f * Mathf.Sin(clock * s.w + s.y * 6.3f);
                float y = center.y - halfH * .78f + .15f * Mathf.Sin(clock * s.w * .7f + s.y * 3);
                var g = glints[i];
                g.transform.position = new Vector3(x, y, z);
                float w = Mathf.Lerp(2.6f, 3.8f, s.z) / glow.bounds.size.x;
                g.transform.localScale = new Vector3(w, w * .32f, 1);
                float breathe = .5f + .5f * Mathf.Sin(clock * .6f + s.y * 6.3f);
                g.color = new Color(1, .95f, .75f, .07f + .06f * breathe);
                g.enabled = true;
                AmbienceShown++;
            }
        }

        float DotSize => pipSprite.bounds.size.x;
        static Sprite glow;

        // A disc that fades smoothly from its centre to nothing, so a stretched sand light has no edge.
        static Sprite Glow(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size * .5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Clamp01(new Vector2(x + .5f - r, y + .5f - r).magnitude / r);
                float a = 1 - d * d;
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * a * a));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }

        void BuildAmbience()
        {
            pipSprite ??= Dot(32);
            glow ??= Glow(64);
            // A fixed seed keeps the layout the same every launch and in captures.
            var random = new System.Random(23);
            float Next() => (float)random.NextDouble();
            motes = new SpriteRenderer[MoteCount];
            moteSeed = new Vector4[MoteCount];
            for (int i = 0; i < MoteCount; i++)
            {
                motes[i] = AmbienceSprite("Plankton mote " + i);
                moteSeed[i] = new Vector4((i + Next()) / MoteCount, Next(), Next() * Next(), Mathf.Lerp(.25f, .6f, Next()));
            }
            glints = new SpriteRenderer[GlintCount];
            glintSeed = new Vector4[GlintCount];
            for (int i = 0; i < GlintCount; i++)
            {
                glints[i] = AmbienceSprite("Sand light " + i);
                glints[i].sprite = glow;
                glintSeed[i] = new Vector4((i + .5f) / GlintCount, Next(), Next(), Mathf.Lerp(.05f, .09f, Next()));
            }
        }

        SpriteRenderer AmbienceSprite(string name)
        {
            var node = new GameObject(name);
            node.transform.SetParent(transform, false);
            var r = node.AddComponent<SpriteRenderer>();
            r.sprite = pipSprite;
            r.sortingLayerID = background.sortingLayerID;
            r.sortingOrder = AmbienceOrder;
            r.enabled = false;
            return r;
        }
    }
}
