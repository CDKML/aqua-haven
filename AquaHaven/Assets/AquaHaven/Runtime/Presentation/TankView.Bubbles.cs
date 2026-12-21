using UnityEngine;

namespace AquaHaven
{
    // Now and then a few bubbles slip out of the scenery (#160): the tilted jar or a gap between rocks, one place at a
    // time. They wobble up behind every creature and fade before the HUD. Pooled once, no per-frame allocations, with
    // their own random numbers so the simulation's stay untouched. They stop while paused and under Reduced motion.
    public sealed partial class TankView
    {
        const int BubbleCount = 4;
        // Behind the plankton and every creature, in front of the plants.
        const int BubbleOrder = -55;
        // Seconds of play before the first group, then between groups.
        public const float FirstBubbles = 4;
        const float BubbleWaitMin = 8, BubbleWaitMax = 20;

        // x and y in plate pixels, z the world height where they are gone: lower on the left, under the counters.
        static readonly Vector3[] CoveVents = { new Vector3(136, 704, 1.2f), new Vector3(1478, 712, 3), new Vector3(1290, 800, 3) };
        static readonly Vector3[] ForestVents = { new Vector3(1462, 752, 3), new Vector3(236, 752, 1.2f), new Vector3(1130, 820, 3) };
        static readonly Vector3[] KingdomVents = { new Vector3(1262, 752, 3), new Vector3(420, 640, 1.2f) };

        struct Bubble
        {
            public Vector2 from;     // on the plate, so it stays with the painting at every screen shape
            public float born, speed, size, sway, phase, top;
        }

        SpriteRenderer[] bubbles;
        readonly Bubble[] bubble = new Bubble[BubbleCount];
        System.Random bubbleDice;
        float nextBubbles;
        int lastVent = -1;
        // Bubbles on screen this frame (test hook).
        public int BubblesShown { get; private set; }

        void DrawBubbles(TankState state)
        {
            if (bubbles == null) BuildBubbles();
            BubblesShown = 0;
            bool on = !state.reducedMotion && lens && lens.orthographic;
            if (!on)
            {
                foreach (var b in bubbles) b.enabled = false;
                for (int i = 0; i < BubbleCount; i++) bubble[i].size = 0;
                nextBubbles = Mathf.Max(nextBubbles, clock + FirstBubbles);
                return;
            }
            if (clock >= nextBubbles) ReleaseBubbles();
            float z = background.transform.position.z - .01f;
            for (int i = 0; i < BubbleCount; i++)
            {
                var b = bubble[i];
                float age = clock - b.born;
                Vector2 from = background.transform.TransformPoint(b.from);
                float y = from.y + b.speed * age;
                bool show = b.size > 0 && age >= 0 && y < b.top;
                bubbles[i].enabled = show;
                if (!show) continue;
                float x = from.x + b.sway * Mathf.Min(1, age) * Mathf.Sin(age * 2.6f + b.phase) + .12f * age;
                bubbles[i].transform.position = new Vector3(x, y, z);
                // They swell a little on the way up, and wobble out of round.
                float size = b.size * Mathf.Min(1, .5f + age), wobble = .07f * Mathf.Sin(age * 8 + b.phase);
                bubbles[i].transform.localScale = new Vector3(size * (1 + wobble), size * (1 - wobble), 1);
                bubbles[i].color = new Color(.9f, 1, 1, .6f * Mathf.Clamp01(age * 4) * Mathf.Clamp01((b.top - y) / .9f));
                BubblesShown++;
            }
        }

        float Dice(float from, float to) => Mathf.Lerp(from, to, (float)bubbleDice.NextDouble());

        void ReleaseBubbles()
        {
            var vents = layout == ForestLayout ? ForestVents : layout == KingdomLayout ? KingdomVents : CoveVents;
            // Never the same place twice in a row.
            int vent = bubbleDice.Next(lastVent < 0 ? vents.Length : vents.Length - 1);
            if (lastVent >= 0 && vent >= lastVent) vent++;
            lastVent = vent;
            var from = PlateLocal(vents[vent].x, vents[vent].y);
            int count = bubbleDice.Next(2, BubbleCount + 1);
            float born = clock;
            for (int i = 0; i < BubbleCount; i++)
            {
                bubble[i] = i >= count ? default : new Bubble
                {
                    from = from, born = born, speed = Dice(.95f, 1.35f), size = Dice(.16f, .34f), sway = Dice(.08f, .2f),
                    phase = Dice(0, 6.3f), top = vents[vent].z,
                };
                born += Dice(.25f, .6f);
            }
            nextBubbles = clock + Dice(BubbleWaitMin, BubbleWaitMax);
        }

        void BuildBubbles()
        {
            bubbleDice = new System.Random(160);
            nextBubbles = clock + FirstBubbles;
            var skin = BubbleSkin(48);
            bubbles = new SpriteRenderer[BubbleCount];
            for (int i = 0; i < BubbleCount; i++)
            {
                bubbles[i] = AmbienceSprite("Bubble " + i);
                bubbles[i].sprite = skin;
                bubbles[i].sortingOrder = BubbleOrder;
            }
        }

        // A clear disc with a brighter rim and a small highlight, one unit across.
        static Sprite BubbleSkin(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float r = size * .5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var p = new Vector2(x + .5f - r, y + .5f - r) / r;
                float d = p.magnitude;
                float rim = Mathf.Clamp01(1 - Mathf.Abs(d - .82f) / .16f), fill = d < .82f ? .16f : 0;
                float shine = Mathf.Clamp01(1 - (p - new Vector2(-.34f, .36f)).magnitude / .24f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Max(fill, Mathf.Max(rim, shine))));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }
    }
}
